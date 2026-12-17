using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Win32;
using Excel = Microsoft.Office.Interop.Excel;

namespace DBI_Scripting.Forms.Analytics
{
    /// <summary>
    /// Interaction logic for FrmTableLink2.xaml
    ///
    /// Builds a hyperlinked table of contents ("Index" sheet) for a table workbook.
    /// All Excel work happens in ONE Excel instance on a background STA thread:
    /// columns A:B are read in a single call, the whole layout is planned in memory,
    /// and row inserts / cell writes / formatting are pushed back in batches.
    /// The workbook is only saved when the whole run succeeds.
    /// </summary>
    public partial class FrmTableLink2 : Window
    {
        private const string DefaultTableSheet = "Table";
        private const string DefaultIndexSheet = "Index";
        private const string StandardFormat = "Standard Format";
        private const string GeneralFormat = "General Format";
        private const string BackupFolderName = "Originals";

        private readonly ObservableCollection<TableFileItem> files = new ObservableCollection<TableFileItem>();
        private bool isRunning;
        private volatile bool cancelRequested;

        public FrmTableLink2()
        {
            InitializeComponent();
            gridFiles.ItemsSource = files;
            Closing += (s, e) =>
            {
                if (isRunning)
                {
                    e.Cancel = true;
                    MessageBox.Show("Please wait until the current run finishes (or press Cancel).", Title, MessageBoxButton.OK, MessageBoxImage.Information);
                }
            };
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            txtRowNo.Text = "2";
            txtColumnNo.Text = "2";
            txtLinkSheetName.Text = DefaultIndexSheet;

            radioTableIndex.IsChecked = true;

            comLinkFormat.Items.Add(GeneralFormat);
            comLinkFormat.Items.Add(StandardFormat);
            comLinkFormat.Text = StandardFormat;

            comPreparedBy.Items.Add("Arrowhead Research Pvt. Ltd.");
            comPreparedBy.Items.Add("SmartSurveyBD Pvt. Ltd.");
            comPreparedBy.Items.Add("DBI Research Private Ltd.");

            string saved = Properties.Settings.Default.PreparedBy;
            comPreparedBy.Text = string.IsNullOrWhiteSpace(saved) ? "Arrowhead Research Pvt. Ltd." : saved;

            lblStatus.Text = "Add one or more table Excel files: Add Files, Add Folder, or drag them onto this window.";
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // =====================================================================
        //  File list
        // =====================================================================

        private static string StartupFolder
        {
            get
            {
                string p = Properties.Settings.Default.StartupPath;
                return !string.IsNullOrWhiteSpace(p) && Directory.Exists(p) ? p : "";
            }
        }

        private static void RememberFolder(string folder)
        {
            if (string.IsNullOrEmpty(folder)) return;
            Properties.Settings.Default.StartupPath = folder;
            Properties.Settings.Default.Save();
        }

        private void btnAddFiles_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dlg = new OpenFileDialog
                {
                    Title = "Select table Excel files (Ctrl or Shift + click to select several)",
                    InitialDirectory = StartupFolder,
                    Filter = "Excel File (*.xlsx)|*.xlsx|All Files (*.*)|*.*",
                    Multiselect = true
                };
                if (dlg.ShowDialog(this) != true || dlg.FileNames.Length == 0)
                    return;

                RememberFolder(Path.GetDirectoryName(dlg.FileNames[0]));
                AddPaths(dlg.FileNames);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAddFolder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var dlg = new System.Windows.Forms.FolderBrowserDialog())
                {
                    dlg.Description = chkSubfolders.IsChecked == true
                        ? "Select a folder: every .xlsx in it and in its subfolders will be added"
                        : "Select a folder: every .xlsx in it will be added";
                    dlg.SelectedPath = StartupFolder;
                    dlg.ShowNewFolderButton = false;
                    if (dlg.ShowDialog() != System.Windows.Forms.DialogResult.OK)
                        return;

                    RememberFolder(dlg.SelectedPath);
                    AddPaths(new[] { dlg.SelectedPath });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Window_DragOver(object sender, DragEventArgs e)
        {
            e.Effects = !isRunning && e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
            e.Handled = true;
        }

        private void Window_Drop(object sender, DragEventArgs e)
        {
            if (isRunning || !e.Data.GetDataPresent(DataFormats.FileDrop))
                return;
            var paths = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (paths != null && paths.Length > 0)
                AddPaths(paths);
        }

        /// <summary>Adds files and the .xlsx files of folders, checks each one, and skips duplicates and Excel lock files.</summary>
        private void AddPaths(IEnumerable<string> paths)
        {
            bool subfolders = chkSubfolders.IsChecked == true;
            var found = new List<string>();
            foreach (string p in paths)
            {
                if (Directory.Exists(p))
                {
                    try
                    {
                        found.AddRange(Directory.EnumerateFiles(p, "*.xlsx", subfolders ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly)
                                                .Where(f => !IsInBackupFolder(f))
                                                .OrderBy(f => f, StringComparer.OrdinalIgnoreCase));
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Could not read the folder '{p}':\n{ex.Message}", Title, MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
                else if (File.Exists(p))
                {
                    found.Add(p);
                }
            }

            int added = 0, duplicates = 0, ignored = 0;
            Cursor = Cursors.Wait;
            try
            {
                foreach (string f in found)
                {
                    string name = Path.GetFileName(f);
                    if (name.StartsWith("~$") || !string.Equals(Path.GetExtension(f), ".xlsx", StringComparison.OrdinalIgnoreCase))
                    {
                        ignored++;
                        continue;
                    }
                    string full = Path.GetFullPath(f);
                    if (files.Any(x => string.Equals(x.FilePath, full, StringComparison.OrdinalIgnoreCase)))
                    {
                        duplicates++;
                        continue;
                    }
                    var item = new TableFileItem(full);
                    Inspect(item);
                    files.Add(item);
                    added++;
                }
            }
            finally
            {
                Cursor = null;
            }

            progressBar1.Value = 0;
            var parts = new List<string> { $"{added} file(s) added" };
            if (duplicates > 0) parts.Add($"{duplicates} already in the list");
            if (ignored > 0) parts.Add($"{ignored} skipped (not .xlsx or an Excel temp file)");
            if (found.Count == 0) parts = new List<string> { "No .xlsx files found" };
            lblStatus.Text = string.Join(", ", parts) + $". {files.Count(x => x.Include)} of {files.Count} file(s) ticked.";
        }

        /// <summary>Backups made by this window sit in an "Originals" folder: never index them again from a folder scan.</summary>
        private static bool IsInBackupFolder(string path)
        {
            string dir = Path.GetFileName(Path.GetDirectoryName(path) ?? "");
            return string.Equals(dir, BackupFolderName, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Reads the file without Excel: sheet names, table sheet guess, lock and "already indexed" checks.</summary>
        private static void Inspect(TableFileItem item)
        {
            List<string> sheets = ReadSheetNames(item.FilePath);
            if (sheets == null)
            {
                item.Sheets = new List<string>();
                item.TableSheet = DefaultTableSheet;
                item.Include = false;
                item.SetStatus("Cannot read this file (not a valid .xlsx, or password protected)", "Error");
                return;
            }

            item.Sheets = sheets.Where(s => !string.Equals(s, DefaultIndexSheet, StringComparison.OrdinalIgnoreCase)).ToList();
            item.TableSheet = GuessTableSheet(sheets);

            string actual = FindName(sheets, item.TableSheet) ?? (item.TableSheet == DefaultTableSheet ? FindName(sheets, "Sheet1") : null);
            if (actual == null || (item.TableSheet != DefaultTableSheet && FindName(sheets, DefaultTableSheet) == null && FindName(sheets, "Sheet1") == null))
            {
                item.Include = false;
                item.SetStatus(item.TableSheet.Length == 0
                    ? "No table sheet found"
                    : $"No \"Table\" sheet: \"{item.TableSheet}\" picked. Check the Table Sheet, then tick the file", "Warn");
                return;
            }

            if (IsFileLocked(item.FilePath))
            {
                item.SetStatus("Open in another program (Excel?). Close it before Run", "Warn");
                return;
            }

            string a1 = ReadCellA1(item.FilePath, actual);
            if (a1 != null && a1.StartsWith("Project : "))
                item.SetStatus("Already indexed: will be re-indexed", "Info");
            else
                item.SetStatus("Ready", "Ok");
        }

        private static string FindName(List<string> sheets, string name)
        {
            return sheets.FirstOrDefault(s => string.Equals(s, name, StringComparison.OrdinalIgnoreCase));
        }

        private void btnRemove_Click(object sender, RoutedEventArgs e)
        {
            RemoveSelected();
        }

        private void RemoveSelected()
        {
            if (isRunning) return;
            foreach (TableFileItem item in gridFiles.SelectedItems.Cast<TableFileItem>().ToList())
                files.Remove(item);
            lblStatus.Text = $"{files.Count} file(s) in the list.";
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            if (isRunning) return;
            files.Clear();
            progressBar1.Value = 0;
            lblStatus.Text = "List cleared.";
        }

        private void gridFiles_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Delete && !(e.OriginalSource is System.Windows.Controls.TextBox))
            {
                RemoveSelected();
                e.Handled = true;
            }
        }

        private void chkAll_Click(object sender, RoutedEventArgs e)
        {
            bool on = ((System.Windows.Controls.CheckBox)sender).IsChecked == true;
            foreach (TableFileItem item in files)
                item.Include = on;
        }

        /// <summary>Double-click a row (not its tick box or sheet box) to open the file.</summary>
        private void gridFiles_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (isRunning) return;
            for (DependencyObject d = e.OriginalSource as DependencyObject; d != null && d != gridFiles; d = VisualTreeHelper.GetParent(d))
            {
                if (d is System.Windows.Controls.ComboBox || d is System.Windows.Controls.CheckBox) return;
                var row = d as DataGridRow;
                if (row != null)
                {
                    var item = row.Item as TableFileItem;
                    if (item != null && File.Exists(item.FilePath))
                    {
                        try { Process.Start(new ProcessStartInfo(item.FilePath) { UseShellExecute = true }); }
                        catch (Exception ex) { MessageBox.Show(ex.Message); }
                    }
                    return;
                }
            }
        }

        // =====================================================================
        //  Reading the .xlsx package (no Excel needed)
        // =====================================================================

        /// <summary>Reads worksheet names straight from the .xlsx package. Returns null if unreadable.</summary>
        private static List<string> ReadSheetNames(string path)
        {
            try
            {
                // Package.Open(path, ...) accepts only FileShare.Read/None, which fails while Excel has the file open:
                // open the file through a stream shared for read/write instead.
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (Package pkg = Package.Open(fs, FileMode.Open, FileAccess.Read))
                {
                    PackagePart part = pkg.GetPart(new Uri("/xl/workbook.xml", UriKind.Relative));
                    using (Stream s = part.GetStream(FileMode.Open, FileAccess.Read))
                    {
                        XDocument doc = XDocument.Load(s);
                        XNamespace ns = doc.Root.Name.Namespace;
                        return doc.Root.Element(ns + "sheets").Elements(ns + "sheet")
                                  .Select(x => (string)x.Attribute("name"))
                                  .ToList();
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        /// <summary>Text of cell A1 of a sheet, read from the package; null if empty or unreadable.</summary>
        private static string ReadCellA1(string path, string sheetName)
        {
            try
            {
                // Package.Open(path, ...) accepts only FileShare.Read/None, which fails while Excel has the file open:
                // open the file through a stream shared for read/write instead.
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (Package pkg = Package.Open(fs, FileMode.Open, FileAccess.Read))
                {
                    var wbUri = new Uri("/xl/workbook.xml", UriKind.Relative);
                    PackagePart wbPart = pkg.GetPart(wbUri);
                    XDocument wbDoc;
                    using (Stream s = wbPart.GetStream(FileMode.Open, FileAccess.Read))
                        wbDoc = XDocument.Load(s);

                    XElement sheet = wbDoc.Descendants().FirstOrDefault(x => x.Name.LocalName == "sheet" &&
                                         string.Equals((string)x.Attribute("name"), sheetName, StringComparison.OrdinalIgnoreCase));
                    XAttribute rid = sheet?.Attributes().FirstOrDefault(a => a.Name.LocalName == "id");
                    if (rid == null) return null;

                    PackageRelationship rel = wbPart.GetRelationship(rid.Value);
                    PackagePart sheetPart = pkg.GetPart(PackUriHelper.ResolvePartUri(wbUri, rel.TargetUri));

                    string type = null, value = null, inline = null;
                    bool found = false;
                    using (Stream s = sheetPart.GetStream(FileMode.Open, FileAccess.Read))
                    using (XmlReader xr = XmlReader.Create(s))
                    {
                        while (xr.Read())
                        {
                            if (xr.NodeType != XmlNodeType.Element) continue;
                            if (xr.LocalName == "row")
                            {
                                string r = xr.GetAttribute("r");
                                if (r != null && r != "1") return null;   // row 1 has no A1 cell
                            }
                            else if (xr.LocalName == "c")
                            {
                                if (xr.GetAttribute("r") != "A1") return null;   // first cell is not A1
                                type = xr.GetAttribute("t");
                                XElement c = (XElement)XNode.ReadFrom(xr);
                                value = c.Elements().FirstOrDefault(x => x.Name.LocalName == "v")?.Value;
                                inline = string.Concat(c.Descendants().Where(x => x.Name.LocalName == "t").Select(x => x.Value));
                                found = true;
                                break;
                            }
                        }
                    }
                    if (!found) return null;
                    if (type == "inlineStr") return inline;
                    if (type != "s") return value;

                    int index;
                    if (!int.TryParse(value, out index)) return null;
                    PackageRelationship ssRel = wbPart.GetRelationshipsByType(
                        "http://schemas.openxmlformats.org/officeDocument/2006/relationships/sharedStrings").FirstOrDefault();
                    if (ssRel == null) return null;
                    PackagePart ssPart = pkg.GetPart(PackUriHelper.ResolvePartUri(wbUri, ssRel.TargetUri));
                    using (Stream s = ssPart.GetStream(FileMode.Open, FileAccess.Read))
                    using (XmlReader xr = XmlReader.Create(s))
                    {
                        int i = -1;
                        while (xr.Read())
                        {
                            if (xr.NodeType == XmlNodeType.Element && xr.LocalName == "si" && ++i == index)
                            {
                                XElement si = (XElement)XNode.ReadFrom(xr);
                                return string.Concat(si.Descendants().Where(x => x.Name.LocalName == "t" &&
                                                                                 x.Parent.Name.LocalName != "rPh").Select(x => x.Value));
                            }
                        }
                    }
                    return null;
                }
            }
            catch
            {
                return null;
            }
        }

        private static string GuessTableSheet(List<string> sheets)
        {
            if (sheets == null || FindName(sheets, DefaultTableSheet) != null || FindName(sheets, "Sheet1") != null)
                return DefaultTableSheet;   // "Sheet1" is renamed to "Table" on Run
            return sheets.FirstOrDefault(s => !string.Equals(s, DefaultIndexSheet, StringComparison.OrdinalIgnoreCase)) ?? "";
        }

        private static bool IsFileLocked(string path)
        {
            try
            {
                using (File.Open(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { }
                return false;
            }
            catch (IOException)
            {
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                return true;
            }
        }

        // =====================================================================
        //  Run
        // =====================================================================

        private async void btnRun_Click(object sender, RoutedEventArgs e)
        {
            // Commit a Table Sheet the user is still typing in.
            gridFiles.CommitEdit(DataGridEditingUnit.Row, true);

            if (files.Count == 0)
            {
                MessageBox.Show("Please add one or more Excel files first.", Title, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            List<TableFileItem> jobs = files.Where(f => f.Include).ToList();
            if (jobs.Count == 0)
            {
                MessageBox.Show("No file is ticked. Tick the files to index.", Title, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            TableLinkOptions shared = ReadSharedOptions();
            if (shared == null)
                return;
            bool backup = chkBackup.IsChecked == true;

            Properties.Settings.Default.PreparedBy = shared.PreparedBy;
            Properties.Settings.Default.Save();

            foreach (TableFileItem item in jobs)
                item.SetStatus("Waiting", "Info");

            cancelRequested = false;
            SetBusy(true);
            BatchResult result = null;
            try
            {
                result = await RunOnStaThread(() => RunBatch(jobs, shared, backup));
            }
            catch (Exception ex)
            {
                progressBar1.Value = 0;
                lblStatus.Text = "Failed: " + ex.Message;
                MessageBox.Show("The run could not continue.\n\n" + ex.Message, Title, MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                SetBusy(false);
            }
            if (result == null)
                return;

            progressBar1.Value = progressBar1.Maximum;
            string summary = result.Summary();
            lblStatus.Text = "Complete: " + summary;

            string message = jobs.Count == 1 && result.Done == 1
                ? "Index for table has been created successfully."
                : "Index run finished.\n\n" + summary.Replace(", ", "\n");
            if (result.Failed + result.Skipped > 0)
                message += "\n\nSee the Status column for the reason of each file.";
            if (backup && result.Done > 0)
                message += $"\n\nOriginals were copied to the \"{BackupFolderName}\" folder next to each file.";
            MessageBox.Show(message, Title, MessageBoxButton.OK,
                            result.Failed + result.Skipped > 0 ? MessageBoxImage.Warning : MessageBoxImage.Information);
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            cancelRequested = true;
            btnCancel.IsEnabled = false;
            lblStatus.Text = "Cancelling: stopping after the file that is being indexed now...";
        }

        /// <summary>Settings shared by every file. Returns null (after telling the user) when one is invalid.</summary>
        private TableLinkOptions ReadSharedOptions()
        {
            bool standard = comLinkFormat.Text != GeneralFormat;

            int startRow, startColumn;
            int minRow = standard ? 2 : 1;
            if (!int.TryParse(txtRowNo.Text.Trim(), out startRow) || startRow < minRow || startRow > 1000)
            {
                MessageBox.Show($"Index Start Row must be a whole number between {minRow} and 1000.");
                txtRowNo.Focus();
                return null;
            }
            if (!int.TryParse(txtColumnNo.Text.Trim(), out startColumn) || startColumn < 1 || startColumn > 100)
            {
                MessageBox.Show("Index Start Column must be a whole number between 1 and 100.");
                txtColumnNo.Focus();
                return null;
            }

            string indexSheet = txtLinkSheetName.Text.Trim();
            if (indexSheet.Length == 0)
            {
                MessageBox.Show("Please enter the Link sheet name.");
                txtLinkSheetName.Focus();
                return null;
            }

            return new TableLinkOptions
            {
                IndexSheet = indexSheet,
                PreparedBy = comPreparedBy.Text.Trim(),
                StartRow = startRow,
                StartColumn = startColumn,
                StandardFormat = standard,
                LinkOnTitle = radioTableTitle.IsChecked == true
            };
        }

        private sealed class BatchResult
        {
            public int Done, Failed, Skipped, Cancelled;

            public string Summary()
            {
                var parts = new List<string> { $"{Done} indexed" };
                if (Failed > 0) parts.Add($"{Failed} failed");
                if (Skipped > 0) parts.Add($"{Skipped} skipped");
                if (Cancelled > 0) parts.Add($"{Cancelled} not run (cancelled)");
                return string.Join(", ", parts);
            }
        }

        /// <summary>
        /// Runs on the STA worker thread. One Excel instance is shared by all files; each file is opened,
        /// indexed and saved on its own, so a failure leaves that file unchanged and the run moves on.
        /// </summary>
        private BatchResult RunBatch(List<TableFileItem> jobs, TableLinkOptions shared, bool backup)
        {
            // Excel is quit only after RunJobs has returned: then no local of the per-file loop can still
            // hold a COM reference (Debug builds keep locals alive to the end of their method), and
            // EXCEL.EXE exits as soon as the run ends.
            var excel = new ExcelSession();
            try
            {
                return RunJobs(jobs, shared, backup, excel);
            }
            finally
            {
                excel.Dispose();
            }
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        private BatchResult RunJobs(List<TableFileItem> jobs, TableLinkOptions shared, bool backup, ExcelSession excel)
        {
            var result = new BatchResult();
            {
                for (int i = 0; i < jobs.Count; i++)
                {
                    TableFileItem item = jobs[i];
                    if (cancelRequested)
                    {
                        SetItemStatus(item, "Not run (cancelled)", "Warn");
                        result.Cancelled++;
                        continue;
                    }

                    int index = i;
                    string prefix = jobs.Count > 1 ? $"File {i + 1} of {jobs.Count} ({item.FileName}): " : "";
                    Action<string, double> progress = (text, percent) =>
                        ReportProgress(prefix + text, (index + Math.Max(0, Math.Min(100, percent)) / 100.0) / jobs.Count * 100);

                    string sheet = (item.TableSheet ?? "").Trim();
                    string skip = null;
                    if (!File.Exists(item.FilePath)) skip = "Skipped: the file no longer exists";
                    else if (sheet.Length == 0) skip = "Skipped: no Table Sheet given";
                    else if (string.Equals(sheet, shared.IndexSheet, StringComparison.OrdinalIgnoreCase))
                        skip = "Skipped: Table Sheet and Link Sheet must be different sheets";
                    else if (IsFileLocked(item.FilePath)) skip = "Skipped: open in another program (Excel?). Close it and run again";
                    if (skip != null)
                    {
                        SetItemStatus(item, skip, "Error");
                        result.Skipped++;
                        continue;
                    }

                    SetItemStatus(item, "Indexing...", "Busy");
                    progress("Starting...", 0);
                    try
                    {
                        if (backup)
                            BackupOriginal(item.FilePath);

                        TableLinkOptions opt = shared.For(item.FilePath, sheet);
                        int count = new TableLinkBuilder(opt, progress, excel.App).Run();

                        SetItemStatus(item, $"Done: {count} table(s) indexed" + (backup ? ", original backed up" : ""), "Done");
                        result.Done++;
                    }
                    catch (TableLinkException ex)
                    {
                        SetItemStatus(item, "Not indexed: " + OneLine(ex.Message), "Error");
                        result.Failed++;
                    }
                    catch (Exception ex)
                    {
                        SetItemStatus(item, "Failed, file not changed: " + OneLine(ex.Message), "Error");
                        result.Failed++;
                        excel.DropIfDead();   // Excel crashed: start a new instance for the next file
                    }
                }
            }
            return result;
        }

        private static string OneLine(string s)
        {
            return (s ?? "").Replace("\r", " ").Replace("\n", " ").Replace("  ", " ").Trim();
        }

        /// <summary>Copies the file into an "Originals" folder beside it, never overwriting an earlier backup.</summary>
        private static void BackupOriginal(string path)
        {
            string dir = Path.Combine(Path.GetDirectoryName(path), BackupFolderName);
            Directory.CreateDirectory(dir);
            string target = Path.Combine(dir, Path.GetFileName(path));
            if (File.Exists(target))
                target = Path.Combine(dir, Path.GetFileNameWithoutExtension(path) + "_" +
                                           DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) +
                                           Path.GetExtension(path));
            File.Copy(path, target, false);
        }

        private void SetItemStatus(TableFileItem item, string text, string kind)
        {
            Dispatcher.BeginInvoke(new Action(() => item.SetStatus(text, kind)));
        }

        private void SetBusy(bool busy)
        {
            isRunning = busy;
            btnRun.IsEnabled = !busy;
            btnCancel.IsEnabled = busy;
            btnClose.IsEnabled = !busy;
            btnAddFiles.IsEnabled = !busy;
            btnAddFolder.IsEnabled = !busy;
            btnRemove.IsEnabled = !busy;
            btnClear.IsEnabled = !busy;
            chkSubfolders.IsEnabled = !busy;
            chkBackup.IsEnabled = !busy;
            comPreparedBy.IsEnabled = !busy;
            txtLinkSheetName.IsEnabled = !busy;
            txtRowNo.IsEnabled = !busy;
            txtColumnNo.IsEnabled = !busy;
            comLinkFormat.IsEnabled = !busy;
            radioTableTitle.IsEnabled = !busy;
            radioTableIndex.IsEnabled = !busy;
            foreach (TableFileItem item in files)
                item.CanEdit = !busy;
            Cursor = busy ? Cursors.AppStarting : null;
            if (busy)
            {
                progressBar1.Minimum = 0;
                progressBar1.Maximum = 100;
                progressBar1.Value = 0;
            }
        }

        private void ReportProgress(string text, double percent)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (!cancelRequested || !isRunning)
                    lblStatus.Text = text;
                progressBar1.Value = Math.Max(0, Math.Min(100, percent));
            }));
        }

        /// <summary>Excel interop is happiest on an STA thread; this keeps the UI responsive while it runs.</summary>
        private static Task<T> RunOnStaThread<T>(Func<T> work)
        {
            var tcs = new TaskCompletionSource<T>();
            var thread = new Thread(() =>
            {
                try { tcs.SetResult(work()); }
                catch (Exception ex) { tcs.SetException(ex); }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.IsBackground = true;
            thread.Start();
            return tcs.Task;
        }

        // =====================================================================
        //  File list row
        // =====================================================================

        public sealed class TableFileItem : INotifyPropertyChanged
        {
            private bool include = true, canEdit = true;
            private string tableSheet = "", status = "", statusKind = "Ok";
            private List<string> sheets = new List<string>();

            public TableFileItem(string path)
            {
                FilePath = path;
                FileName = Path.GetFileName(path);
                Folder = Path.GetDirectoryName(path);
            }

            public string FilePath { get; private set; }
            public string FileName { get; private set; }
            public string Folder { get; private set; }

            public bool Include { get { return include; } set { include = value; Changed("Include"); } }
            public bool CanEdit { get { return canEdit; } set { canEdit = value; Changed("CanEdit"); } }
            public string TableSheet { get { return tableSheet; } set { tableSheet = value; Changed("TableSheet"); } }
            public List<string> Sheets { get { return sheets; } set { sheets = value; Changed("Sheets"); } }
            public string Status { get { return status; } }
            /// <summary>Ok, Info, Warn, Error, Busy or Done: picks the colour of the status text.</summary>
            public string StatusKind { get { return statusKind; } }

            public void SetStatus(string text, string kind)
            {
                status = text;
                statusKind = kind;
                Changed("Status");
                Changed("StatusKind");
            }

            public event PropertyChangedEventHandler PropertyChanged;

            private void Changed(string name)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            }
        }

        // =====================================================================
        //  Worker
        // =====================================================================

        private sealed class TableLinkOptions
        {
            public string FilePath, ProjectName, TableSheet, IndexSheet, PreparedBy;
            public int StartRow, StartColumn;
            public bool StandardFormat, LinkOnTitle;

            /// <summary>A copy of the shared settings for one file.</summary>
            public TableLinkOptions For(string filePath, string tableSheet)
            {
                var o = (TableLinkOptions)MemberwiseClone();
                o.FilePath = filePath;
                o.ProjectName = Path.GetFileNameWithoutExtension(filePath);
                o.TableSheet = tableSheet;
                return o;
            }
        }

        /// <summary>A user-facing problem (bad input, nothing to do). Nothing is saved.</summary>
        private sealed class TableLinkException : Exception
        {
            public TableLinkException(string message) : base(message) { }
        }

        /// <summary>
        /// One hidden Excel instance for a whole run, started on first use. Disposing it quits Excel
        /// and releases the COM objects so EXCEL.EXE really exits.
        /// </summary>
        private sealed class ExcelSession : IDisposable
        {
            private Excel.Application app;

            public Excel.Application App
            {
                get
                {
                    if (app == null)
                    {
                        app = new Excel.Application();
                        app.Visible = false;
                        app.DisplayAlerts = false;
                        app.ScreenUpdating = false;
                        app.EnableEvents = false;
                    }
                    return app;
                }
            }

            /// <summary>After a failure: if Excel no longer answers, drop it so the next file starts a new one.</summary>
            public void DropIfDead()
            {
                if (app == null) return;
                try
                {
                    string v = app.Version;
                }
                catch
                {
                    try { Marshal.ReleaseComObject(app); } catch { }
                    app = null;
                }
            }

            public void Dispose()
            {
                if (app != null)
                {
                    try { app.Quit(); } catch { }
                    try { Marshal.ReleaseComObject(app); } catch { }
                    app = null;
                }
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        private sealed class TableInfo
        {
            public int LabelRow;        // original row of a "Table N" label (re-index of a formatted sheet, 0 = none)
            public int TitleRow;        // original row of "Table N: ..." (or of the title under the label)
            public int BaseRow;         // original row of the first Base/Total row (0 = none)
            public string Title;
            public int FilterRow;       // original row of first "Base : ..." (0 = none)
            public string Filter;
            public bool HasBase;
            public object Base;         // column B of the first Base/Total row
            public int HomeRow;         // original row of the last "Home" inside this table (0 = none)
            public int LinkRow;         // final row the Index hyperlink jumps to
        }

        private sealed class TableLinkBuilder
        {
            private const int TitleMergeColumns = 21;       // A:U
            private const int MaxAddressLength = 250;       // Excel's Range("a,b,c") limit is 255
            private const int MaxFormulaText = 255;         // string-literal limit inside a formula

            private readonly TableLinkOptions opt;
            private readonly Action<string, double> progress;
            private int lastReportTick;

            private readonly Excel.Application app;   // shared by the whole run (ExcelSession); not quit here
            private Excel.Workbook wb;

            public TableLinkBuilder(TableLinkOptions options, Action<string, double> progress, Excel.Application app)
            {
                opt = options;
                this.progress = progress;
                this.app = app;
            }

            /// <summary>Opens, indexes and saves one workbook, then closes it. On any error it is closed unsaved.</summary>
            public int Run()
            {
                try
                {
                    Report("Opening workbook...", 2, true);
                    wb = app.Workbooks.Open(opt.FilePath, 0, false);

                    Excel.XlCalculation? oldCalc = null;
                    try { oldCalc = app.Calculation; app.Calculation = Excel.XlCalculation.xlCalculationManual; }
                    catch { }

                    int count = Build();

                    if (oldCalc.HasValue)
                        try { app.Calculation = oldCalc.Value; } catch { }

                    Report("Saving file...", 96, true);
                    wb.Save();
                    return count;
                }
                finally
                {
                    Cleanup();
                }
            }

            private void Cleanup()
            {
                if (wb != null)
                {
                    try { wb.Close(false); } catch { }
                    try { Marshal.ReleaseComObject(wb); } catch { }
                    wb = null;
                }
                // Release this workbook's sheet/range RCWs before the next file; Excel itself stays open.
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }

            private int Build()
            {
                bool standard = opt.StandardFormat;

                // ---------------------------------------------------------- sheets
                Excel.Worksheet tableWs = ResolveTableSheet();
                Excel.Worksheet indexWs = ResolveIndexSheet();

                // ---------------------------------------------------------- remove DummyTotal column B if present
                Report("Checking for dummy column...", 4, true);
                RemoveDummyColumn(tableWs);

                // ---------------------------------------------------------- read A:B in one call
                Report("Reading table sheet...", 5, true);
                Excel.Range used = tableWs.UsedRange;
                int lastRow = used.Row + used.Rows.Count - 1;
                object[,] ab = (object[,])tableWs.Range["A1", "B" + lastRow].Value2;

                string[] text = new string[lastRow + 2];
                bool[] dummy = new bool[lastRow + 2];
                var sigRows = new List<int>();
                for (int r = 1; r <= lastRow; r++)
                {
                    object v = ab[r, 1];
                    if (v == null) continue;
                    string s = Convert.ToString(v, CultureInfo.CurrentCulture).Replace("\"", "");
                    text[r] = s;
                    if (s.Trim() == "DUMMY ROW") dummy[r] = true;
                    else if (s == "S.TEST" || s == "SIG. TEST") sigRows.Add(r);
                }
                bool hasSigTest = sigRows.Count > 0;

                // Effective content after DUMMY ROWs are treated as blank.
                Func<int, string> eff = r => (r < 1 || r > lastRow || dummy[r]) ? null : text[r];
                Func<int, bool> hasValue = r => r >= 1 && r <= lastRow && !dummy[r] && ab[r, 1] != null
                    && Convert.ToString(ab[r, 1], CultureInfo.CurrentCulture).Trim().Length > 0;

                // A sheet that was already formatted with Standard Format starts with "Project : ".
                // It is re-indexed in place: no header block or table-gap rows are added again.
                bool reformat = standard && text[1] != null && text[1].StartsWith("Project : ");

                // ---------------------------------------------------------- find tables
                Report(reformat ? "Sheet was indexed before — re-indexing the existing layout..." : "Scanning tables...", 10, true);
                var tables = new List<TableInfo>();
                TableInfo cur = null;
                int skipRow = 0;   // title row under a "Table N" label (re-index only)
                for (int r = 1; r <= lastRow; r++)
                {
                    string t = eff(r);
                    if (t == null || r == skipRow) continue;

                    if (reformat && TableLabelRegex.IsMatch(t.Trim()))
                    {
                        // "Table N" label, title on the next row.
                        cur = new TableInfo { LabelRow = r, TitleRow = r + 1, Title = (eff(r + 1) ?? "").Trim() };
                        tables.Add(cur);
                        skipRow = r + 1;
                    }
                    else if (t.StartsWith("Table ") && (!standard || t.Contains(":")))
                    {
                        cur = new TableInfo { TitleRow = r, Title = ParseTitle(t) };
                        tables.Add(cur);
                    }
                    else if (cur == null)
                    {
                        continue;
                    }
                    else if (IsBaseTitle(t))
                    {
                        if (cur.FilterRow == 0 && !cur.HasBase) { cur.FilterRow = r; cur.Filter = t.Trim(); }
                    }
                    else if (standard ? IsStandardBaseRow(t) : IsGeneralBaseRow(t))
                    {
                        if (!cur.HasBase) { cur.HasBase = true; cur.BaseRow = r; cur.Base = CleanValue(ab[r, 2]); }
                    }
                    else if (t == "Home")
                    {
                        cur.HomeRow = r;
                    }
                }

                if (tables.Count == 0)
                    throw new TableLinkException(
                        $"No tables were found in sheet '{tableWs.Name}' (column A lines starting with \"Table \"). Nothing was changed.");

                // ---------------------------------------------------------- plan spacing rows (Standard)
                var inserts = new SortedDictionary<int, int>();   // original row -> rows inserted above it
                Action<int, int> addInsert = (row, n) =>
                {
                    int c;
                    inserts.TryGetValue(row, out c);
                    inserts[row] = c + n;
                };

                // First Base/Total row of each table: a blank row goes under it.
                var firstBaseRows = new HashSet<int>(tables.Where(x => x.BaseRow > 0).Select(x => x.BaseRow));

                if (reformat)
                {
                    // Re-index: only add a spacing row where one is still missing, so a re-run never doubles them.
                    Func<int, bool> needBelow = r => hasValue(r + 1) && (eff(r + 1) ?? "") != "Home";
                    for (int r = 1; r <= lastRow; r++)
                    {
                        string t = eff(r);
                        if (t == null) continue;

                        if (firstBaseRows.Contains(r) || t == "Total")
                        {
                            if (needBelow(r)) addInsert(r + 1, 1);
                        }
                        else if (t.StartsWith("Mean") || t.StartsWith("MEAN") || t == "Detractors [0-6]" ||
                                 t == "TOP 2 BOX [5/4]" || t == "TOP 2 BOX [1/2]" || t == "TOP 2 BOX [09/10]")
                        {
                            if (!inserts.ContainsKey(r) && hasValue(r - 1)) addInsert(r, 1);
                        }
                        else if (t == "Promoters [9-10]" || t == "BOTTOM 2 BOX [1/2]" || t == "BOTTOM 2 BOX [4/5]" ||
                                 t == "BOTTOM 3 BOX [01/02/03]")
                        {
                            if (needBelow(r)) addInsert(r + 1, 1);
                        }
                    }
                }
                else if (standard)
                {
                    int lastContentRow = lastRow;
                    while (lastContentRow > 0 && !hasValue(lastContentRow)) lastContentRow--;

                    addInsert(1, 5);   // project header block
                    for (int r = 1; r <= lastRow; r++)
                    {
                        string t = eff(r);
                        if (t == null) continue;

                        if (t == "Total")
                        {
                            if ((eff(r + 1) ?? "") != "Home") addInsert(r + 1, 1);
                        }
                        else if (firstBaseRows.Contains(r))
                        {
                            // First base row already labelled "Base" (not "Total").
                            if (hasValue(r + 1) && (eff(r + 1) ?? "") != "Home") addInsert(r + 1, 1);
                        }
                        else if (t.StartsWith("Mean") || t.StartsWith("MEAN"))
                        {
                            if (!inserts.ContainsKey(r) && hasValue(r - 1)) addInsert(r, 1);
                        }
                        else if (t == "Detractors [0-6]") addInsert(r, 1);
                        else if (t == "Promoters [9-10]") addInsert(r + 1, 1);
                        else if (t == "TOP 2 BOX [5/4]" || t == "TOP 2 BOX [1/2]") addInsert(r, 1);
                        else if (t == "TOP 2 BOX [09/10]") addInsert(r, 1);
                        else if (t == "BOTTOM 2 BOX [1/2]" || t == "BOTTOM 2 BOX [4/5]") addInsert(r + 1, 1);
                        else if (t == "BOTTOM 3 BOX [01/02/03]") addInsert(r + 1, 1);
                        else if (t == "Home" && r < lastContentRow) addInsert(r + 1, 4);
                    }
                }

                // original row -> final row
                int[] newRow = new int[lastRow + 2];
                int shift = 0;
                for (int r = 1; r <= lastRow + 1; r++)
                {
                    int c;
                    if (inserts.TryGetValue(r, out c)) shift += c;
                    newRow[r] = r + shift;
                }
                int finalLastRow = lastRow + shift;
                int[] origAt = new int[finalLastRow + 2];
                for (int r = 1; r <= lastRow; r++) origAt[newRow[r]] = r;

                // ---------------------------------------------------------- plan column-A writes (final rows)
                var writes = new SortedDictionary<int, object>();
                var labelRows = new List<int>();
                var titleRows = new List<int>();
                var filterRows = new List<int>();

                foreach (int r in sigRows) writes[newRow[r]] = "";

                int gridTop = standard ? opt.StartRow + 6 : opt.StartRow + 1;

                if (reformat)
                {
                    writes[1] = "Project : " + opt.ProjectName;
                    for (int r = 1; r <= lastRow; r++)
                        if (eff(r) == "Total") writes[newRow[r]] = "Base";

                    for (int k = 1; k <= tables.Count; k++)
                    {
                        TableInfo tb = tables[k - 1];
                        if (tb.LabelRow == 0)
                        {
                            // Title kept inline ("Table N: ...") on the first run — renumber it in place.
                            int T0 = newRow[tb.TitleRow];
                            writes[T0] = AsText("Table " + k + ": " + tb.Title);
                            tb.LinkRow = T0;
                            continue;
                        }

                        int L = newRow[tb.LabelRow], R = newRow[tb.TitleRow];
                        writes[L] = "Table " + k;
                        labelRows.Add(L);
                        titleRows.Add(R);
                        tb.LinkRow = R;

                        // Base title belongs on the row under the title. Move it there when it was left
                        // inside the table (e.g. "Base:" not recognised on the earlier run) and that row is free.
                        int frOrig = tb.LabelRow + 2;
                        if (tb.FilterRow == frOrig)
                        {
                            filterRows.Add(newRow[frOrig]);
                        }
                        else if (tb.FilterRow > frOrig && !hasValue(frOrig))
                        {
                            writes[newRow[frOrig]] = AsText(tb.Filter);
                            writes[newRow[tb.FilterRow]] = "";
                            filterRows.Add(newRow[frOrig]);
                        }
                    }
                }
                else if (standard)
                {
                    writes[1] = "Project : " + opt.ProjectName;
                    for (int r = 1; r <= lastRow; r++)
                        if (eff(r) == "Total") writes[newRow[r]] = "Base";

                    for (int k = 1; k <= tables.Count; k++)
                    {
                        TableInfo tb = tables[k - 1];
                        int T = newRow[tb.TitleRow];
                        int F = tb.FilterRow > 0 ? newRow[tb.FilterRow] : T + 1;
                        int L = F - 4, R = F - 3, FR = F - 2;

                        if (L < 2)
                        {
                            writes[T] = AsText("Table " + k + ": " + tb.Title);
                            tb.LinkRow = T;
                            continue;
                        }

                        writes[T] = "";
                        if (tb.FilterRow > 0) writes[F] = "";

                        writes[L] = "Table " + k;
                        writes[R] = AsText(tb.Title);
                        labelRows.Add(L);
                        titleRows.Add(R);
                        if (tb.Filter != null)
                        {
                            writes[FR] = AsText(tb.Filter);
                            filterRows.Add(FR);
                        }
                        tb.LinkRow = R;
                    }
                }
                else
                {
                    for (int k = 1; k <= tables.Count; k++)
                    {
                        TableInfo tb = tables[k - 1];
                        int T = newRow[tb.TitleRow];
                        writes[T] = AsText("Table " + k + ": " + tb.Title);
                        titleRows.Add(T);
                        tb.LinkRow = T;
                    }
                }

                // "Home" links
                for (int k = 1; k <= tables.Count; k++)
                {
                    TableInfo tb = tables[k - 1];
                    int home = 0;
                    if (tb.HomeRow > 0)
                    {
                        home = newRow[tb.HomeRow];
                    }
                    else if (k < tables.Count && !reformat)
                    {
                        int c = newRow[tables[k].TitleRow] - (standard ? 6 : 2);
                        int o = c >= 1 && c <= finalLastRow ? origAt[c] : -1;
                        if (c > tb.LinkRow && c > newRow[tb.TitleRow] && o >= 0 && (o == 0 || !hasValue(o)) && !writes.ContainsKey(c))
                            home = c;
                    }
                    if (home > 0)
                        writes[home] = Hyperlink(opt.IndexSheet, CellName(gridTop + k, opt.StartColumn + 1), "Home");
                }

                // ---------------------------------------------------------- apply to table sheet
                if (inserts.Count > 0)
                    InsertRows(tableWs, inserts);

                // Collect dummy row positions (ascending); actual deletion is deferred until after all
                // Table-sheet writes so that newRow[r] addresses remain valid throughout.
                var dummySortedPositions = new List<int>();
                for (int r = 1; r <= lastRow; r++)
                    if (dummy[r]) dummySortedPositions.Add(newRow[r]);

                Report("Writing table titles and links...", 60, true);
                WriteColumnA(tableWs, writes);

                Report("Formatting table sheet...", 70, true);
                if (standard)
                {
                    Excel.Range a1 = tableWs.Range["A1"];
                    a1.Font.Size = 14;
                    a1.Font.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.DarkBlue);
                    a1.Font.Bold = true;
                    ((Excel.Style)a1.Style).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;

                    ForEachBatch(tableWs, labelRows.Select(r => "A" + r), rng =>
                    {
                        rng.Font.Size = 12;
                        rng.Font.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Red);
                        rng.Font.Italic = true;
                        rng.Font.Bold = true;
                    });
                    ForEachBatch(tableWs, titleRows.Select(r => "A" + r), rng =>
                    {
                        rng.Font.Size = 10;
                        rng.Font.Italic = true;
                        rng.Font.Bold = true;
                        rng.WrapText = false;
                    });
                    ForEachBatch(tableWs, filterRows.Select(r => "A" + r), rng =>
                    {
                        rng.Font.Size = 10;
                        rng.Font.Italic = true;
                        rng.WrapText = false;
                    });

                    string lastMergeCol = ColumnName(TitleMergeColumns);
                    ForEachBatch(tableWs, titleRows.Select(r => "A" + r + ":" + lastMergeCol + r), rng => rng.Merge());

                    ((Excel.Range)tableWs.Columns["A:A"]).ColumnWidth = 45;
                    tableWs.Range["1:" + finalLastRow].Rows.AutoFit();
                    HideGridlines(tableWs);
                }
                else
                {
                    tableWs.UsedRange.Font.Bold = false;
                    ForEachBatch(tableWs, titleRows.Select(r => "A" + r),
                                 rng => rng.HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft);
                }

                // ---------------------------------------------------------- delete DUMMY ROWs
                // Deferred to here so all Table-sheet writes used correct pre-deletion row numbers.
                // Delete bottom-to-top so each deletion doesn't shift the rows still to be deleted.
                // Then adjust each table's LinkRow so Index hyperlinks land on correct post-deletion rows.
                if (dummySortedPositions.Count > 0)
                {
                    Report($"Deleting {dummySortedPositions.Count} DUMMY ROW(s)...", 82, true);
                    var dummyAddrs = new List<string>();
                    for (int i = dummySortedPositions.Count - 1; i >= 0; i--)
                        dummyAddrs.Add(dummySortedPositions[i] + ":" + dummySortedPositions[i]);
                    ForEachBatch(tableWs, dummyAddrs, rng => rng.EntireRow.Delete(Excel.XlDeleteShiftDirection.xlShiftUp));

                    foreach (TableInfo tb in tables)
                        tb.LinkRow -= dummySortedPositions.Count(dp => dp < tb.LinkRow);
                }

                // ---------------------------------------------------------- index sheet
                Report("Writing index sheet...", 85, true);
                if (standard)
                    WriteStandardIndex(indexWs, tables, gridTop, hasSigTest, tableWs.Name);
                else
                    WriteGeneralIndex(indexWs, tables, gridTop, tableWs.Name);

                HideGridlines(indexWs);
                return tables.Count;
            }

            // ------------------------------------------------------------------ sheets

            private Excel.Worksheet FindSheet(string name)
            {
                foreach (Excel.Worksheet ws in wb.Worksheets)
                    if (string.Equals(ws.Name, name, StringComparison.OrdinalIgnoreCase))
                        return ws;
                return null;
            }

            private Excel.Worksheet ResolveTableSheet()
            {
                Excel.Worksheet ws = FindSheet(opt.TableSheet);
                if (ws == null && opt.TableSheet == DefaultTableSheet)
                {
                    ws = FindSheet("Sheet1");
                    if (ws != null) ws.Name = DefaultTableSheet;
                }
                if (ws == null)
                    throw new TableLinkException($"Sheet '{opt.TableSheet}' was not found in the workbook. Nothing was changed.");
                return ws;
            }

            private Excel.Worksheet ResolveIndexSheet()
            {
                Excel.Worksheet ws = FindSheet(opt.IndexSheet);
                if (ws == null)
                {
                    ws = (Excel.Worksheet)wb.Worksheets.Add(Before: wb.Worksheets[1]);
                    ws.Name = opt.IndexSheet;
                }
                else
                {
                    ws.Cells.Clear();
                    ws.Rows.RowHeight = ws.StandardHeight;
                }
                return ws;
            }

            /// <summary>Checks column B for "DummyTotal" and deletes the column if found.</summary>
            private static void RemoveDummyColumn(Excel.Worksheet ws)
            {
                Excel.Range used = ws.UsedRange;
                int lastRow = used.Row + used.Rows.Count - 1;
                int checkRows = Math.Min(lastRow, 100);
                object[,] colB = (object[,])ws.Range["B1", "B" + checkRows].Value2;
                if (colB == null) return;
                for (int r = 1; r <= colB.GetLength(0); r++)
                {
                    if (colB[r, 1]?.ToString() == "DummyTotal")
                    {
                        ((Excel.Range)ws.Columns["B:B"]).Delete(Excel.XlDeleteShiftDirection.xlShiftToLeft);
                        return;
                    }
                }
            }

            private void HideGridlines(Excel.Worksheet ws)
            {
                try
                {
                    ws.Activate();
                    app.ActiveWindow.DisplayGridlines = false;
                }
                catch { }
            }

            // ------------------------------------------------------------------ index writers

            private void WriteStandardIndex(Excel.Worksheet ws, List<TableInfo> tables, int gridTop, bool hasSigTest, string tableSheet)
            {
                int sc = opt.StartColumn;

                SetHeaderCell(ws, 1, sc, "Project : " + opt.ProjectName, 14, System.Drawing.Color.DarkBlue, bold: true);
                SetHeaderCell(ws, 2, sc, "Table of Contents", 14, System.Drawing.Color.Black, bold: true);
                SetHeaderCell(ws, 3, sc, AsText("Prepared By : " + opt.PreparedBy), 11, System.Drawing.Color.Black, italic: true);
                SetHeaderCell(ws, 4, sc, "Date : " + Today(), 11, System.Drawing.Color.Black, italic: true);
                Excel.Range hint = SetHeaderCell(ws, 6, sc, "Click on Hyperlink to go to table", 10, System.Drawing.Color.DarkBlue);
                hint.Font.Underline = true;

                if (hasSigTest)
                {
                    SetHeaderCell(ws, 2, sc + 2, "Notes of Sig Test", 11, System.Drawing.Color.DarkBlue, bold: true);
                    SetHeaderCell(ws, 3, sc + 2, "Capital Letter = 95% CL", 11, System.Drawing.Color.DarkRed, italic: true);
                    SetHeaderCell(ws, 4, sc + 2, "Small Letter = 90% CL", 11, System.Drawing.Color.DarkRed, italic: true);
                }

                WriteGrid(ws, tables, gridTop, tableSheet);

                if (sc > 1) ((Excel.Range)ws.Columns[1]).ColumnWidth = 2;
                ((Excel.Range)ws.Columns[sc]).ColumnWidth = 10;
                ((Excel.Range)ws.Columns[sc + 1]).ColumnWidth = 115;
                ((Excel.Range)ws.Columns[sc + 2]).ColumnWidth = 22;
                ((Excel.Range)ws.Columns[sc + 3]).ColumnWidth = 10;
                ((Excel.Range)ws.Rows[5]).RowHeight = 5;
                ((Excel.Range)ws.Rows[7]).RowHeight = 5;

                StyleGrid(ws, gridTop, tables.Count, System.Drawing.Color.SkyBlue);
            }

            private void WriteGeneralIndex(Excel.Worksheet ws, List<TableInfo> tables, int gridTop, string tableSheet)
            {
                int sc = opt.StartColumn;
                int bannerRow = gridTop - 1;

                ws.Range[CellName(bannerRow, sc)].Value2 = AsText("Project : " + opt.ProjectName);
                Excel.Range banner = ws.Range[CellName(bannerRow, sc), CellName(bannerRow, sc + 3)];
                banner.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                banner.BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThick);
                banner.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.PaleTurquoise);
                banner.Font.Bold = true;
                banner.Merge();
                banner.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                WriteGrid(ws, tables, gridTop, tableSheet);

                int n = tables.Count;
                ws.Range[CellName(gridTop + n + 1, sc)].Value2 = AsText("Prepared By : " + opt.PreparedBy);
                ws.Range[CellName(gridTop + n + 2, sc)].Value2 = "Date : " + Today();

                ((Excel.Range)ws.Columns[sc]).ColumnWidth = 10;
                ((Excel.Range)ws.Columns[sc + 1]).ColumnWidth = 80;
                ((Excel.Range)ws.Columns[sc + 2]).ColumnWidth = 22;
                ((Excel.Range)ws.Columns[sc + 3]).ColumnWidth = 10;

                StyleGrid(ws, gridTop, n, System.Drawing.Color.PaleTurquoise);
            }

            /// <summary>Header + one row per table, written as a single array.</summary>
            private void WriteGrid(Excel.Worksheet ws, List<TableInfo> tables, int gridTop, string tableSheet)
            {
                int n = tables.Count;
                var grid = new object[n + 1, 4];
                grid[0, 0] = "Table No.";
                grid[0, 1] = "Table Title";
                grid[0, 2] = "Filter";
                grid[0, 3] = "Base";

                for (int i = 0; i < n; i++)
                {
                    TableInfo tb = tables[i];
                    string no = "Table " + (i + 1).ToString().PadLeft(2, '0');
                    string target = CellName(tb.LinkRow, 1);
                    if (opt.LinkOnTitle)
                    {
                        grid[i + 1, 0] = no;
                        grid[i + 1, 1] = Hyperlink(tableSheet, target, tb.Title);
                    }
                    else
                    {
                        grid[i + 1, 0] = Hyperlink(tableSheet, target, no);
                        grid[i + 1, 1] = AsText(tb.Title);
                    }
                    grid[i + 1, 2] = tb.Filter == null ? null : AsText(tb.Filter);
                    grid[i + 1, 3] = tb.Base;
                }

                int sc = opt.StartColumn;
                ws.Range[CellName(gridTop, sc), CellName(gridTop + n, sc + 3)].Value2 = grid;
            }

            private void StyleGrid(Excel.Worksheet ws, int gridTop, int n, System.Drawing.Color headerColor)
            {
                int sc = opt.StartColumn;
                Excel.Range all = ws.Range[CellName(gridTop, sc), CellName(gridTop + n, sc + 3)];
                all.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                all.BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThick);

                Excel.Range head = ws.Range[CellName(gridTop, sc), CellName(gridTop, sc + 3)];
                head.Interior.Color = System.Drawing.ColorTranslator.ToOle(headerColor);
                head.Font.Bold = true;

                ws.Range[CellName(gridTop, sc + 3), CellName(gridTop + n, sc + 3)].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
            }

            private static Excel.Range SetHeaderCell(Excel.Worksheet ws, int row, int col, string value, int size,
                                                     System.Drawing.Color color, bool bold = false, bool italic = false)
            {
                Excel.Range c = ws.Range[CellName(row, col)];
                c.Value2 = value;
                c.Font.Size = size;
                c.Font.Color = System.Drawing.ColorTranslator.ToOle(color);
                c.Font.Bold = bold;
                c.Font.Italic = italic;
                return c;
            }

            // ------------------------------------------------------------------ batched COM helpers

            private void InsertRows(Excel.Worksheet ws, SortedDictionary<int, int> inserts)
            {
                var batches = new List<string>();
                var sb = new StringBuilder();
                int prevTop = int.MaxValue;
                foreach (KeyValuePair<int, int> kv in inserts.Reverse())
                {
                    int top = kv.Key, bottom = kv.Key + kv.Value - 1;
                    string area = top == bottom ? "A" + top : "A" + top + ":A" + bottom;
                    bool touches = bottom >= prevTop - 1;
                    if (sb.Length > 0 && (touches || sb.Length + 1 + area.Length > MaxAddressLength))
                    {
                        batches.Add(sb.ToString());
                        sb.Clear();
                    }
                    if (sb.Length > 0) sb.Append(',');
                    sb.Append(area);
                    prevTop = top;
                }
                if (sb.Length > 0) batches.Add(sb.ToString());

                for (int i = 0; i < batches.Count; i++)
                {
                    Report($"Inserting spacing rows ({i + 1}/{batches.Count})...", 15 + 38.0 * (i + 1) / batches.Count);
                    try
                    {
                        ws.Range[batches[i]].EntireRow.Insert(Excel.XlInsertShiftDirection.xlShiftDown);
                    }
                    catch (COMException)
                    {
                        foreach (string area in batches[i].Split(','))
                            ws.Range[area].EntireRow.Insert(Excel.XlInsertShiftDirection.xlShiftDown);
                    }
                }
            }

            private static void WriteColumnA(Excel.Worksheet ws, SortedDictionary<int, object> writes)
            {
                var rows = writes.Keys.ToList();
                int i = 0;
                while (i < rows.Count)
                {
                    int j = i;
                    while (j + 1 < rows.Count && rows[j + 1] == rows[j] + 1) j++;
                    var block = new object[j - i + 1, 1];
                    for (int k = i; k <= j; k++) block[k - i, 0] = writes[rows[k]];
                    ws.Range["A" + rows[i], "A" + rows[j]].Value2 = block;
                    i = j + 1;
                }
            }

            private static void ForEachBatch(Excel.Worksheet ws, IEnumerable<string> addresses, Action<Excel.Range> action)
            {
                var sb = new StringBuilder();
                foreach (string a in addresses)
                {
                    if (sb.Length > 0 && sb.Length + 1 + a.Length > MaxAddressLength)
                    {
                        action(ws.Range[sb.ToString()]);
                        sb.Clear();
                    }
                    if (sb.Length > 0) sb.Append(',');
                    sb.Append(a);
                }
                if (sb.Length > 0) action(ws.Range[sb.ToString()]);
            }

            private void Report(string text, double percent, bool force = false)
            {
                int now = Environment.TickCount;
                if (!force && unchecked(now - lastReportTick) < 100) return;
                lastReportTick = now;
                progress(text, percent);
            }

            // ------------------------------------------------------------------ text helpers

            private static readonly Regex TableLabelRegex = new Regex(@"^Table\s+\d+$");
            private static readonly Regex BaseTitleRegex = new Regex(@"^Base\s*:");

            /// <summary>Base title line: "Base : All respondents" or "Base: All respondents".</summary>
            private static bool IsBaseTitle(string t)
            {
                return BaseTitleRegex.IsMatch(t.TrimStart());
            }

            private static string ParseTitle(string line)
            {
                int colon = line.IndexOf(':');
                return (colon >= 0 ? line.Substring(colon + 1) : line.Substring("Table ".Length)).Trim();
            }

            /// <summary>
            /// "Total" / "Base", also with a qualifier in brackets such as "Base (valid responses)"
            /// (the base row of mean-only tables) — but not answer labels such as "Base coat".
            /// </summary>
            private static bool IsStandardBaseRow(string t)
            {
                t = t.Trim();
                foreach (string word in new[] { "Total", "Base" })
                {
                    if (t == word) return true;
                    if (t.StartsWith(word) && t.Substring(word.Length).TrimStart().StartsWith("(")) return true;
                }
                return false;
            }

            private static bool IsGeneralBaseRow(string t)
            {
                return t.StartsWith("Base") && (t.Length == 4 || !char.IsLetter(t[4]));
            }

            private static object CleanValue(object v)
            {
                string s = v as string;
                return s == null ? v : s.Replace("\"", "");
            }

            private static string AsText(string s)
            {
                if (!string.IsNullOrEmpty(s) && "=+-@".IndexOf(s[0]) >= 0) return "'" + s;
                return s;
            }

            private static string Hyperlink(string sheet, string cell, string text)
            {
                string label = (text ?? "").Replace("\"", "");
                if (label.Length > MaxFormulaText) label = label.Substring(0, MaxFormulaText - 3) + "...";
                return "=HYPERLINK(\"#'" + sheet.Replace("'", "''") + "'!" + cell + "\",\"" + label + "\")";
            }

            private static string Today()
            {
                return DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);
            }

            private static string ColumnName(int columnNumber)
            {
                string name = "";
                while (columnNumber > 0)
                {
                    int modulo = (columnNumber - 1) % 26;
                    name = Convert.ToChar('A' + modulo) + name;
                    columnNumber = (columnNumber - modulo) / 26;
                }
                return name;
            }

            private static string CellName(int row, int column)
            {
                return ColumnName(column) + row;
            }
        }
    }
}
