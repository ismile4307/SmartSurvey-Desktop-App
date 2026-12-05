using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace DBI_Scripting.Classes
{
    public class ServerEntry
    {
        public string Name { get; set; }
        public string Url { get; set; }
    }

    /// <summary>
    /// The list of servers the user can switch between, and which one is in use.
    /// Kept in %AppData%\Smart Survey\servers.json so it survives a new build of the exe
    /// (the .NET user settings file is tied to the exe's version and location).
    /// </summary>
    static class ServerStore
    {
        private class ServerFile
        {
            public string Selected { get; set; }
            public List<ServerEntry> Servers { get; set; }
        }

        private static readonly string[] DefaultUrls =
        {
            "https://smartsurveybd.com",
            "https://rms.luminariesbd.xyz",
            "https://surveyhive.dbibd.xyz",
            "https://surveyhive.dbibd.com",
            "https://surveydevs.com"
        };

        public static string FilePath
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "Smart Survey", "servers.json");
            }
        }

        /// <summary>
        /// Trims the address, adds https:// when no scheme was typed and drops a trailing slash,
        /// because every caller appends paths such as "/api/desk/login".
        /// </summary>
        public static string Normalize(string url)
        {
            url = (url ?? "").Trim();
            if (url == "")
                return "";
            if (url.IndexOf("://", StringComparison.Ordinal) < 0)
                url = "https://" + url;
            return url.TrimEnd('/');
        }

        /// <summary>Null when the address is usable, otherwise what is wrong with it.</summary>
        public static string Validate(string url)
        {
            if (string.IsNullOrEmpty(url))
                return "Server address should not be blank";
            Uri uri;
            if (!Uri.TryCreate(url, UriKind.Absolute, out uri)
                || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
                || uri.Host == "")
                return "Server address is not a valid web address, e.g. https://survey.example.com";
            return null;
        }

        public static bool SameUrl(string a, string b)
        {
            return string.Equals(Normalize(a), Normalize(b), StringComparison.OrdinalIgnoreCase);
        }

        private static ServerFile ReadFile()
        {
            ServerFile file = null;
            try
            {
                if (File.Exists(FilePath))
                    file = JsonConvert.DeserializeObject<ServerFile>(File.ReadAllText(FilePath, Encoding.UTF8));
            }
            catch
            {
                file = null;   // unreadable file: fall back to the defaults below
            }

            if (file == null)
                file = new ServerFile();
            if (file.Servers == null)
                file.Servers = new List<ServerEntry>();

            // Clean up whatever was read
            var clean = new List<ServerEntry>();
            foreach (ServerEntry s in file.Servers)
            {
                if (s == null) continue;
                string url = Normalize(s.Url);
                if (Validate(url) != null || clean.Any(c => SameUrl(c.Url, url))) continue;
                string name = (s.Name ?? "").Trim();
                clean.Add(new ServerEntry { Name = name == "" ? DefaultName(url) : name, Url = url });
            }
            file.Servers = clean;

            // First run: start from the addresses the old drop-down offered
            if (file.Servers.Count == 0)
                foreach (string url in DefaultUrls)
                    file.Servers.Add(new ServerEntry { Name = DefaultName(url), Url = url });

            // The server in use: the file's, else the one saved by older builds
            string selected = Normalize(file.Selected);
            if (Validate(selected) != null)
                selected = Normalize(Properties.Settings.Default.ServerAddress);
            if (Validate(selected) != null)
                selected = file.Servers[0].Url;
            if (!file.Servers.Any(s => SameUrl(s.Url, selected)))
                file.Servers.Add(new ServerEntry { Name = DefaultName(selected), Url = selected });
            file.Selected = selected;

            return file;
        }

        private static void WriteFile(ServerFile file)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
            File.WriteAllText(FilePath, JsonConvert.SerializeObject(file, Formatting.Indented), Encoding.UTF8);
        }

        public static string DefaultName(string url)
        {
            Uri uri;
            return Uri.TryCreate(url, UriKind.Absolute, out uri) ? uri.Host : url;
        }

        public static List<ServerEntry> LoadServers()
        {
            return ReadFile().Servers;
        }

        public static void SaveServers(List<ServerEntry> servers)
        {
            ServerFile file = ReadFile();
            file.Servers = servers;
            WriteFile(file);
        }

        /// <summary>The address of the server in use.</summary>
        public static string GetSelected()
        {
            return ReadFile().Selected;
        }

        /// <summary>
        /// Makes url the server in use, for this run and the next ones. The login of the previous
        /// server is dropped, so the caller should check the user's credentials again.
        /// </summary>
        public static void Activate(string url)
        {
            url = Normalize(url);

            ServerFile file = ReadFile();
            file.Selected = url;
            if (!file.Servers.Any(s => SameUrl(s.Url, url)))
                file.Servers.Add(new ServerEntry { Name = DefaultName(url), Url = url });
            WriteFile(file);

            // Older builds read the address from here
            Properties.Settings.Default.ServerAddress = url;
            Properties.Settings.Default.Save();

            StaticClass.SERVER_URL = url;
            StaticClass.DESK_API_TOKEN = "";
            StaticClass.USER_ID = "";
            StaticClass.USER_TYPE_ID = "";
            StaticClass.ORG_ID = "";
        }

        /// <summary>
        /// Checks that url answers like a Smart Survey server by calling the credential check with no
        /// credentials. Returns null when it does, otherwise the reason it does not.
        /// Blocking call (up to about 15 seconds); run it off the UI thread.
        /// </summary>
        public static string TestConnection(string url)
        {
            url = Normalize(url);
            string problem = Validate(url);
            if (problem != null)
                return problem;

            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

                byte[] body = Encoding.UTF8.GetBytes("UserId=&Passcode=");
                var request = (HttpWebRequest)WebRequest.Create(url + "/deskapi/checkcredential.php");
                request.Method = "POST";
                request.ContentType = "application/x-www-form-urlencoded";
                request.ContentLength = body.Length;
                request.Timeout = 15000;
                request.ReadWriteTimeout = 15000;
                using (Stream stream = request.GetRequestStream())
                    stream.Write(body, 0, body.Length);

                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    // A redirect to another host means this is not the server itself
                    if (!string.Equals(response.ResponseUri.Host, new Uri(url).Host, StringComparison.OrdinalIgnoreCase))
                        return "The address redirects to " + response.ResponseUri.Host;
                    return null;
                }
            }
            catch (WebException wex)
            {
                var http = wex.Response as HttpWebResponse;
                if (http != null)
                    return "The server answered, but the desk API was not found there (HTTP "
                           + (int)http.StatusCode + ")";
                return wex.Message;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
