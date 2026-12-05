using DBI_Scripting.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace DBI_Scripting.Forms
{
    /// <summary>
    /// Lets the user keep a list of servers and pick the one to work with.
    /// DialogResult is true when the server in use was changed.
    /// </summary>
    public partial class FrmServerAddress : Window
    {
        private class ServerRow
        {
            public string InUse { get; set; }
            public string Name { get; set; }
            public string Url { get; set; }
        }

        private List<ServerEntry> servers = new List<ServerEntry>();
        private bool busy = false;

        public FrmServerAddress()
        {
            InitializeComponent();
        }

        private void frmServerAddress_Loaded(object sender, RoutedEventArgs e)
        {
            servers = ServerStore.LoadServers();
            RefreshList(StaticClass.SERVER_URL);
        }

        /// <summary>Redraws the list and selects the entry with selectUrl (none when null).</summary>
        private void RefreshList(string selectUrl)
        {
            lblInUse.Content = "In use : " + StaticClass.SERVER_URL;

            var rows = servers.Select(s => new ServerRow
            {
                InUse = ServerStore.SameUrl(s.Url, StaticClass.SERVER_URL) ? "  ✔" : "",
                Name = s.Name,
                Url = s.Url
            }).ToList();

            lstServers.ItemsSource = rows;
            lstServers.SelectedItem = selectUrl == null ? null : rows.FirstOrDefault(r => ServerStore.SameUrl(r.Url, selectUrl));
            if (lstServers.SelectedItem != null)
                lstServers.ScrollIntoView(lstServers.SelectedItem);
            else
            {
                txtName.Text = "";
                txtAddress.Text = "";
            }
        }

        private ServerEntry SelectedEntry()
        {
            var row = lstServers.SelectedItem as ServerRow;
            return row == null ? null : servers.FirstOrDefault(s => ServerStore.SameUrl(s.Url, row.Url));
        }

        private void ShowStatus(string text, bool isError)
        {
            txtStatus.Text = text;
            txtStatus.Foreground = isError ? Brushes.Firebrick : Brushes.DarkGreen;
        }

        private void SetBusy(bool value)
        {
            busy = value;
            btnNew.IsEnabled = btnSaveEntry.IsEnabled = btnRemove.IsEnabled = !value;
            btnTest.IsEnabled = btnSave.IsEnabled = lstServers.IsEnabled = !value;
            txtName.IsEnabled = txtAddress.IsEnabled = !value;
            Mouse.OverrideCursor = value ? Cursors.Wait : null;
        }

        private void lstServers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ServerEntry entry = SelectedEntry();
            if (entry == null) return;
            txtName.Text = entry.Name;
            txtAddress.Text = entry.Url;
            txtStatus.Text = "";
        }

        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            lstServers.SelectedItem = null;
            txtName.Text = "";
            txtAddress.Text = "";
            txtStatus.Text = "";
            txtName.Focus();
        }

        /// <summary>
        /// Adds the typed server, or updates the selected entry. Returns the saved address,
        /// or null when the boxes do not hold a usable server.
        /// </summary>
        private string SaveEntry()
        {
            string url = ServerStore.Normalize(txtAddress.Text);
            string problem = ServerStore.Validate(url);
            if (problem != null)
            {
                ShowStatus(problem, true);
                return null;
            }

            string name = txtName.Text.Trim();
            if (name == "")
                name = ServerStore.DefaultName(url);

            ServerEntry entry = SelectedEntry();

            if (servers.Any(s => s != entry && ServerStore.SameUrl(s.Url, url)))
            {
                ShowStatus("This server address is already in the list", true);
                return null;
            }

            if (entry == null)
            {
                servers.Add(new ServerEntry { Name = name, Url = url });
            }
            else
            {
                if (ServerStore.SameUrl(entry.Url, StaticClass.SERVER_URL) && !ServerStore.SameUrl(entry.Url, url))
                {
                    ShowStatus("This server is in use. Switch to another server before changing its address, or add the new address as a new entry.", true);
                    return null;
                }
                entry.Name = name;
                entry.Url = url;
            }

            try
            {
                ServerStore.SaveServers(servers);
            }
            catch (Exception ex)
            {
                ShowStatus("The server list could not be saved: " + ex.Message, true);
                return null;
            }

            RefreshList(url);
            return url;
        }

        private void btnSaveEntry_Click(object sender, RoutedEventArgs e)
        {
            if (SaveEntry() != null)
                ShowStatus("Saved to the list", false);
        }

        private void btnRemove_Click(object sender, RoutedEventArgs e)
        {
            ServerEntry entry = SelectedEntry();
            if (entry == null)
            {
                ShowStatus("Select a server in the list first", true);
                return;
            }
            if (ServerStore.SameUrl(entry.Url, StaticClass.SERVER_URL))
            {
                ShowStatus("This server is in use. Switch to another server before removing it.", true);
                return;
            }
            if (MessageBox.Show("Remove \"" + entry.Name + "\" (" + entry.Url + ") from the list?", "Remove Server",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            servers.Remove(entry);
            try
            {
                ServerStore.SaveServers(servers);
            }
            catch (Exception ex)
            {
                ShowStatus("The server list could not be saved: " + ex.Message, true);
                return;
            }
            RefreshList(null);
            ShowStatus("Removed from the list", false);
        }

        private async void btnTest_Click(object sender, RoutedEventArgs e)
        {
            string url = ServerStore.Normalize(txtAddress.Text);
            string problem = ServerStore.Validate(url);
            if (problem != null)
            {
                ShowStatus(problem, true);
                return;
            }

            SetBusy(true);
            ShowStatus("Testing " + url + " ...", false);
            try
            {
                problem = await Task.Run(() => ServerStore.TestConnection(url));
            }
            finally
            {
                SetBusy(false);
            }

            if (problem == null)
                ShowStatus("Connection OK: " + url, false);
            else
                ShowStatus("Connection failed: " + problem, true);
        }

        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Whatever is in the boxes goes to the list first, so a typed address can be used directly
            string url = SaveEntry();
            if (url == null)
                return;

            if (ServerStore.SameUrl(url, StaticClass.SERVER_URL))
            {
                ShowStatus("This server is already in use", false);
                return;
            }

            SetBusy(true);
            ShowStatus("Testing " + url + " ...", false);
            string problem;
            try
            {
                problem = await Task.Run(() => ServerStore.TestConnection(url));
            }
            finally
            {
                SetBusy(false);
            }

            if (problem != null)
            {
                ShowStatus("Connection failed: " + problem, true);
                if (MessageBox.Show("The server could not be reached:\n" + problem + "\n\nUse this server anyway?",
                        "Server Address", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                    return;
            }

            try
            {
                ServerStore.Activate(url);
            }
            catch (Exception ex)
            {
                ShowStatus("The server could not be saved: " + ex.Message, true);
                return;
            }

            this.DialogResult = true;   // closes the window; the main window checks the login again
        }

        private void lstServers_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (!busy && SelectedEntry() != null)
                btnSave_Click(sender, e);
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            if (busy)
                e.Cancel = true;   // a connection test is still running
            base.OnClosing(e);
        }
    }
}
