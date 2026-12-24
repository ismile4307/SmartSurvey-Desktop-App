using DBI_Scripting.Classes;
using DBI_Scripting.Model;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using Excel = Microsoft.Office.Interop.Excel;

namespace DBI_Scripting.Forms.Scripting
{
    /// <summary>
    /// Interaction logic for FrmBuildScript.xaml
    /// </summary>
    public partial class FrmBuildScript : Window
    {
        #region Define global variables
        // Written to T_ProjectInfo.WebServerAddress: the server in use when the script is built
        private String serverAddress = StaticClass.SERVER_URL;
        private String myPath;

        ProjectInfoScript projectInfoScript;
        Dictionary<String, List<AttributeMain>> dicListNameVsList;
        Dictionary<String, List<AttributeMain>> dicQidVsAttributeList;
        Dictionary<String, List<AttributeMain>> dicQidVsAttributeListLan1;
        Dictionary<String, List<AttributeMain>> dicQidVsAttributeListLan2;
        Dictionary<String, List<AttributeMain>> dicQidVsAttributeListLan3;

        Dictionary<String, List<AttributeMain>> dicQidVsAttributeListLan4;
        Dictionary<String, List<AttributeMain>> dicQidVsAttributeListLan5;
        Dictionary<String, List<AttributeMain>> dicQidVsAttributeListLan6;
        Dictionary<String, List<AttributeMain>> dicQidVsAttributeListLan7;
        Dictionary<String, List<AttributeMain>> dicQidVsAttributeListLan8;
        Dictionary<String, List<AttributeMain>> dicQidVsAttributeListLan9;

        List<Question> listOfQuestion;
        List<Question> listOfQuestionLan1;
        List<Question> listOfQuestionLan2;
        List<Question> listOfQuestionLan3;

        List<Question> listOfQuestionLan4;
        List<Question> listOfQuestionLan5;
        List<Question> listOfQuestionLan6;
        List<Question> listOfQuestionLan7;
        List<Question> listOfQuestionLan8;
        List<Question> listOfQuestionLan9;

        List<AttributeFilter> listOfAttributeFilter;
        List<AutoResponse> listOfAutoResponse;
        List<LogicalSyntax> listOfLogicalSyntax;
        Question currentQuestion;
        Question currentQuestionLan1;
        Question currentQuestionLan2;
        Question currentQuestionLan3;

        Question currentQuestionLan4;
        Question currentQuestionLan5;
        Question currentQuestionLan6;
        Question currentQuestionLan7;
        Question currentQuestionLan8;
        Question currentQuestionLan9;


        Dictionary<String, List<GridInfo>> dicGridListNameVsList;
        Dictionary<String, List<GridInfo>> dicGridListNameVsListLan1;
        Dictionary<String, List<GridInfo>> dicGridListNameVsListLan2;
        Dictionary<String, List<GridInfo>> dicGridListNameVsListLan3;

        Dictionary<String, List<GridInfo>> dicGridListNameVsListLan4;
        Dictionary<String, List<GridInfo>> dicGridListNameVsListLan5;
        Dictionary<String, List<GridInfo>> dicGridListNameVsListLan6;
        Dictionary<String, List<GridInfo>> dicGridListNameVsListLan7;
        Dictionary<String, List<GridInfo>> dicGridListNameVsListLan8;
        Dictionary<String, List<GridInfo>> dicGridListNameVsListLan9;
        List<String> listOfLanguage;

        List<String> listOfKeyWords;
        List<string> listOfQuestionIdForReject;

        Boolean preparedScript = false;
        String scriptFilePath = "";

        // Incremented once per *REPEAT *ROT block encountered during a build.
        // Provides the auto-assigned *BLOCK number written to ResumeQntrJump for
        // every question generated inside a *REPEAT *ROT expansion.
        private int _repeatRotBlockNo = 0;

        String silentRecording = "";

        // All QIds registered during the current build — used for {QId} / {QId.N} validation
        List<string> _globalQIds = new List<string>();
        private static readonly Regex _curlyRefRegex = new Regex(@"\{([^}]+)\}", RegexOptions.Compiled);

        CheckLogicalExp checkLogicalExp;


        private bool hasEnd = false;
        private bool hasTerminate = false;

        // Panel data fields
        private string _selectedPanelSheet = "";
        private string _panelTempPath = "";
        private List<string> lstOutletId;
        private List<string> lstOutletName;
        private List<string> lstPnlData3, lstPnlData4, lstPnlData5, lstPnlData6, lstPnlData7;
        private List<string> lstPnlData8, lstPnlData9, lstPnlData10, lstPnlData11, lstPnlData12;
        private List<string> lstPnlData13, lstPnlData14, lstPnlData15, lstPnlData16, lstPnlData17;
        private List<string> lstPnlData18, lstPnlData19, lstPnlData20, lstPnlData21, lstPnlData22;
        private List<string> lstPnlData23, lstPnlData24, lstPnlData25, lstPnlData26, lstPnlData27;
        private List<string> lstPnlData28, lstPnlData29, lstPnlData30, lstPnlData31, lstPnlData32;
        private List<string> lstPnlData33, lstPnlData34, lstPnlData35, lstPnlData36, lstPnlData37;
        private List<string> lstPnlData38, lstPnlData39, lstPnlData40, lstPnlData41, lstPnlData42;
        private List<string> lstPnlData43, lstPnlData44, lstPnlData45, lstPnlData46, lstPnlData47;
        private List<string> lstPnlData48, lstPnlData49, lstPnlData50;
        private List<string> lstPnlData51;   // sheet column AY -> pdata50

        // Panel list (*USELIST "Panel.<field>..." on a *SR question)
        // header name -> pdata number (sheet column B = 1, C = 2, ...), names matched in any case
        private Dictionary<string, int> _panelFieldMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private string[] _panelHeaders = new string[0];
        private bool _panelDataLoaded = false;   // panel sheet already read in this build (PreparePanelData)
        private HashSet<string> _panelQIds = new HashSet<string>();   // questions whose options come from T_PanelData
        // Warnings do not block the build: they are kept out of BuildResult.txt until the
        // "file is empty" success check is done, then appended.
        private List<string> _buildWarnings = new List<string>();
        #endregion

        public FrmBuildScript()
        {
            InitializeComponent();
        }

        private void btnBrowse_Click(object sender, RoutedEventArgs e)
        {
            ClearBuildOutput();
            try
            {
                string sTemp;

                sTemp = Properties.Settings.Default.StartupPath;

                OpenFileDialog openFileDialog1 = new OpenFileDialog();
                openFileDialog1.InitialDirectory = sTemp;
                openFileDialog1.FileName = "";
                openFileDialog1.Filter = "Script File (*.q)|*.q|All Files (*.*)|*.*";
                if (openFileDialog1.ShowDialog() == true)
                {
                    txtScriptPath.Text = openFileDialog1.FileName;
                    myPath = txtScriptPath.Text.Substring(0, txtScriptPath.Text.LastIndexOf('\\'));

                    Properties.Settings.Default.StartupPath = myPath;
                    Properties.Settings.Default.Save();
                }
                else
                    txtScriptPath.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private async void btnExecute_Click(object sender, RoutedEventArgs e)
        {
            ClearBuildOutput();
            SetUIState(running: true);
            await Task.Yield(); // let UI refresh before synchronous build starts
            Mouse.OverrideCursor = Cursors.Wait;
            try
            {
                // Derive myPath from the script text box if the user typed the path directly
                // (Browse button sets myPath, but typing bypasses it)
                if (string.IsNullOrEmpty(myPath) && !string.IsNullOrEmpty(txtScriptPath.Text)
                    && txtScriptPath.Text.Contains('\\'))
                    myPath = txtScriptPath.Text.Substring(0, txtScriptPath.Text.LastIndexOf('\\'));

                if (string.IsNullOrEmpty(txtScriptPath.Text) || !File.Exists(txtScriptPath.Text))
                {
                    AppendResult("Script file not found: " + txtScriptPath.Text, true);
                    SetUIState(running: false);
                    return;
                }

                #region Define local variables
                checkLogicalExp = new CheckLogicalExp();
                _repeatRotBlockNo = 0; // reset for each build run

                projectInfoScript = new ProjectInfoScript();
                dicListNameVsList = new Dictionary<string, List<AttributeMain>>();
                dicQidVsAttributeList = new Dictionary<string, List<AttributeMain>>();
                dicQidVsAttributeListLan1 = new Dictionary<string, List<AttributeMain>>();
                dicQidVsAttributeListLan2 = new Dictionary<string, List<AttributeMain>>();
                dicQidVsAttributeListLan3 = new Dictionary<string, List<AttributeMain>>();

                dicQidVsAttributeListLan4 = new Dictionary<string, List<AttributeMain>>();
                dicQidVsAttributeListLan5 = new Dictionary<string, List<AttributeMain>>();
                dicQidVsAttributeListLan6 = new Dictionary<string, List<AttributeMain>>();
                dicQidVsAttributeListLan7 = new Dictionary<string, List<AttributeMain>>();
                dicQidVsAttributeListLan8 = new Dictionary<string, List<AttributeMain>>();
                dicQidVsAttributeListLan9 = new Dictionary<string, List<AttributeMain>>();

                listOfQuestion = new List<Question>();
                listOfQuestionLan1 = new List<Question>();
                listOfQuestionLan2 = new List<Question>();
                listOfQuestionLan3 = new List<Question>();

                listOfQuestionLan4 = new List<Question>();
                listOfQuestionLan5 = new List<Question>();
                listOfQuestionLan6 = new List<Question>();
                listOfQuestionLan7 = new List<Question>();
                listOfQuestionLan8 = new List<Question>();
                listOfQuestionLan9 = new List<Question>();

                listOfAttributeFilter = new List<AttributeFilter>();
                listOfAutoResponse = new List<AutoResponse>();
                listOfLogicalSyntax = new List<LogicalSyntax>();
                dicGridListNameVsList = new Dictionary<string, List<GridInfo>>();
                dicGridListNameVsListLan1 = new Dictionary<string, List<GridInfo>>();
                dicGridListNameVsListLan2 = new Dictionary<string, List<GridInfo>>();
                dicGridListNameVsListLan3 = new Dictionary<string, List<GridInfo>>();

                dicGridListNameVsListLan4 = new Dictionary<string, List<GridInfo>>();
                dicGridListNameVsListLan5 = new Dictionary<string, List<GridInfo>>();
                dicGridListNameVsListLan6 = new Dictionary<string, List<GridInfo>>();
                dicGridListNameVsListLan7 = new Dictionary<string, List<GridInfo>>();
                dicGridListNameVsListLan8 = new Dictionary<string, List<GridInfo>>();
                dicGridListNameVsListLan9 = new Dictionary<string, List<GridInfo>>();

                listOfLanguage = new List<String>();

                List<string> listOfQuestionIdForDupliCheck = new List<string>();
                List<string> listOfGridListForDupliCheck = new List<string>();



                List<string> listOfQuestionIdForDupliCheckLan2 = new List<string>();
                List<string> listOfGridListForDupliCheckLan2 = new List<string>();

                List<string> listOfQuestionIdForDupliCheckLan3 = new List<string>();
                List<string> listOfGridListForDupliCheckLan3 = new List<string>();

                List<string> listOfQuestionIdForDupliCheckLan4 = new List<string>();
                List<string> listOfGridListForDupliCheckLan4 = new List<string>();

                List<string> listOfQuestionIdForDupliCheckLan5 = new List<string>();
                List<string> listOfGridListForDupliCheckLan5 = new List<string>();

                List<string> listOfQuestionIdForDupliCheckLan6 = new List<string>();
                List<string> listOfGridListForDupliCheckLan6 = new List<string>();

                List<string> listOfQuestionIdForDupliCheckLan7 = new List<string>();
                List<string> listOfGridListForDupliCheckLan7 = new List<string>();

                List<string> listOfQuestionIdForDupliCheckLan8 = new List<string>();
                List<string> listOfGridListForDupliCheckLan8 = new List<string>();

                List<string> listOfQuestionIdForDupliCheckLan9 = new List<string>();
                List<string> listOfGridListForDupliCheckLan9 = new List<string>();


                listOfQuestionIdForReject = new List<string>();
                listOfQuestionIdForReject.Add("UNION");
                listOfQuestionIdForReject.Add("ABS");
                listOfQuestionIdForReject.Add("JOIN");
                listOfQuestionIdForReject.Add("SELECT");
                listOfQuestionIdForReject.Add("INTO");
                listOfQuestionIdForReject.Add("WHERE");
                listOfQuestionIdForReject.Add("IF");
                listOfQuestionIdForReject.Add("EXISTS");
                listOfQuestionIdForReject.Add("ORDER");
                listOfQuestionIdForReject.Add("BY");
                listOfQuestionIdForReject.Add("UPDATE");
                listOfQuestionIdForReject.Add("DELETE");
                listOfQuestionIdForReject.Add("MAX");
                listOfQuestionIdForReject.Add("MIN");

                bool hasDKCS = false;
                bool hasFIFS = false;
                bool hasSingleDropdown = false;
                preparedScript = false;
                _globalQIds = new List<string>();

                // take all syntax in a list due to have facility to back tracking
                List<String> lines = new List<string>();
                List<String> linesLanguage1 = new List<string>();
                List<String> linesLanguage2 = new List<string>();
                List<String> linesLanguage3 = new List<string>();


                List<String> linesLanguage4 = new List<string>();
                List<String> linesLanguage5 = new List<string>();
                List<String> linesLanguage6 = new List<string>();
                List<String> linesLanguage7 = new List<string>();
                List<String> linesLanguage8 = new List<string>();
                List<String> linesLanguage9 = new List<string>();
                #endregion

                #region Reading the script line by line
                TextReader txtReader = new StreamReader(txtScriptPath.Text);
                String strline = txtReader.ReadLine();
                Dictionary<int, int> dicLine = new Dictionary<int, int>();

                TextWriter txtWriter = new StreamWriter(myPath + "\\BuildResult.txt");


                int a = 0;
                int b = 0;
                while (strline != null)
                {
                    b++;
                    if (strline.ToUpper().Contains("@LANGUAGE"))
                    {
                        string[] langArray = strline.Split('"');
                        if (langArray.Length == 3)
                            listOfLanguage.Add(langArray[1]);
                        else
                            MessageBox.Show("Invalid @LANGUAGE Syntax");

                        break;
                    }
                    else
                    {
                        if (strline.Trim() != "" && strline.Substring(0, 1) != "#" && strline.Substring(0, 1) != "$")
                        {
                            a++;
                            lines.Add(Regex.Replace(strline.Trim(), @"\s+", " "));
                            dicLine.Add(a, b);
                        }
                    }
                    strline = txtReader.ReadLine();

                }

                // Languages 1-9 — read each section using unified helper
                ReadLanguageSection(txtReader, linesLanguage1, ref a, ref b, dicLine);
                ReadLanguageSection(txtReader, linesLanguage2, ref a, ref b, dicLine);
                ReadLanguageSection(txtReader, linesLanguage3, ref a, ref b, dicLine);
                ReadLanguageSection(txtReader, linesLanguage4, ref a, ref b, dicLine);
                ReadLanguageSection(txtReader, linesLanguage5, ref a, ref b, dicLine);
                ReadLanguageSection(txtReader, linesLanguage6, ref a, ref b, dicLine);
                ReadLanguageSection(txtReader, linesLanguage7, ref a, ref b, dicLine);
                ReadLanguageSection(txtReader, linesLanguage8, ref a, ref b, dicLine);
                ReadLanguageSection(txtReader, linesLanguage9, ref a, ref b, dicLine);


                txtReader.Close();
                #endregion

                // Panel list: read the panel sheet header (field name -> pdata number) before parsing
                this.PreparePanelData(lines, dicLine, txtWriter);

                #region Prepare English Question

                int j = 0;
                for (int i = 0; i < lines.Count; i++)
                {
                    strline = lines[i];

                    #region Script Info

                    if (strline.ToUpper().Contains("PROJECT NAME") && strline.Contains(":"))
                    {
                        projectInfoScript.ProjectName = strline.Split(':')[1].Trim();
                        goto next;
                    }
                    else if (strline.ToUpper().Contains("PROJECT CODE") && strline.Contains(":"))
                    {
                        projectInfoScript.ProjectCode = strline.Split(':')[1].Trim();
                        goto next;
                    }
                    else if (strline.ToUpper().Contains("SCRIPT VERSION") && strline.Contains(":"))
                    {
                        projectInfoScript.ScriptVersion = strline.Split(':')[1].Trim();
                        goto next;
                    }
                    else if (strline.ToUpper().Contains("SCRIPT NAME") && strline.Contains(":"))
                    {
                        projectInfoScript.DatabaseName = strline.Split(':')[1].Trim();
                        goto next;
                    }
                    else if (strline.ToUpper().Contains("SCRIPTED BY") && strline.Contains(":"))
                    {
                        projectInfoScript.ScriptedBy = strline.Split(':')[1].Trim();
                        goto next;
                    }

                    if (projectInfoScript.ProjectName == null)
                        txtWriter.WriteLine("Line : 3 Project Name Missing");
                    if (projectInfoScript.ProjectCode == null)
                        txtWriter.WriteLine("Line : 4 Project Code Missing");
                    if (projectInfoScript.ScriptVersion == null)
                        txtWriter.WriteLine("Line : 5 Script Version Missing");
                    if (projectInfoScript.DatabaseName == null)
                        txtWriter.WriteLine("Line : 6 Script Name Missing");
                    if (projectInfoScript.ScriptedBy == null)
                        txtWriter.WriteLine("Line : 8 Scripted by name Missing");

                    #endregion

                    if (strline.Substring(0, 1) == "*")
                    {
                        #region Prepare LIST
                        if (strline.Split(' ')[0].ToUpper() == "*LIST")
                        {
                            //PreparList function is called
                            i = this.prepareList(lines, i, txtWriter, dicLine);
                            strline = lines[i];

                        }
                        #endregion

                        #region Prepare GRIDLIST
                        if (strline.Split(' ')[0].ToUpper() == "*GRIDLIST")
                        {
                            i = this.prepareGridList(lines, i, listOfGridListForDupliCheck, txtWriter, dicLine);
                            strline = lines[i];
                        }
                        #endregion

                        #region Prepare IF
                        //if (strline.Trim().Split(' ')[0].ToUpper() == "*IF" && !strline.ToUpper().Contains("REGULAREXPOF"))
                        if (strline.Trim().Split(' ')[0].ToUpper() == "*IF")
                        {
                            List<AutoResponse> listOfAutoResponseTemp = new List<AutoResponse>();
                            List<LogicalSyntax> listOfLogicalSyntaxTemp = new List<LogicalSyntax>();

                            i = this.prepareIf(lines, i, listOfQuestionIdForDupliCheck, listOfAutoResponseTemp, listOfLogicalSyntaxTemp, txtWriter, dicLine);
                            strline = lines[i];

                            for (int x = 0; x < listOfAutoResponseTemp.Count; x++)
                            {
                                listOfAutoResponse.Add(listOfAutoResponseTemp[x]);
                            }

                            for (int x = 0; x < listOfLogicalSyntaxTemp.Count; x++)
                            {
                                listOfLogicalSyntax.Add(listOfLogicalSyntaxTemp[x]);
                            }


                        }
                        #endregion

                        #region Prepare INCLUDE && EXCLUDE
                        if (strline.Trim().Split(' ')[0].Trim().ToUpper() == "*INCLUDE" || strline.Trim().Split(' ')[0].Trim().ToUpper() == "*EXCLUDE")
                        {
                            List<AutoResponse> listOfAutoResponseTemp = new List<AutoResponse>();

                            i = this.prepareIncludeExclude(lines, i, listOfQuestionIdForDupliCheck, listOfAutoResponseTemp, txtWriter, dicLine);
                            strline = lines[i];

                            for (int x = 0; x < listOfAutoResponseTemp.Count; x++)
                            {
                                listOfAutoResponse.Add(listOfAutoResponseTemp[x]);
                            }
                        }
                        #endregion

                        #region RECORDING
                        if (strline.Trim().Split(' ')[0].ToUpper() == "*STARTREC")
                        {
                            string[] xyz = strline.Split('"');
                            if (xyz.Length != 3)
                            {
                                txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + strline);
                            }
                            else
                            {
                                silentRecording = xyz[1];
                            }
                        }
                        if (strline.Trim().Split(' ')[0].ToUpper() == "*ENDREC")
                        {
                            if (strline.Trim().Length != 7)
                            {
                                txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + strline);
                            }
                            else
                            {
                                silentRecording = "";
                            }
                        }
                        #endregion

                        #region Prepare REPEAT BLOCK
                        if (strline.Trim().Split(' ')[0].ToUpper() == "*REPEAT")
                        {
                            int bStart = strline.IndexOf('[');
                            int bEnd = strline.IndexOf(']');
                            if (bStart < 0 || bEnd <= bStart)
                            {
                                txtWriter.WriteLine("Line : " + dicLine[i + 1] + " *REPEAT syntax invalid — missing [source]");
                                i++;
                                while (i < lines.Count && lines[i].Trim().Split(' ')[0].ToUpper() != "*ENDREPEAT") i++;
                                goto next;
                            }
                            string repeatSource = strline.Substring(bStart + 1, bEnd - bStart - 1).Trim();

                            // Detect *ROT after the closing bracket: "*REPEAT [source] *ROT"
                            // Uses a word-boundary regex to avoid matching *ROTATION or *QROT.
                            string afterBracket = strline.Substring(bEnd + 1).Trim();
                            bool repeatRot = Regex.IsMatch(afterBracket, @"(?:^|\s)\*ROT(?:\s|$)", RegexOptions.IgnoreCase);

                            // collect buffer until *ENDREPEAT (track actual file line numbers)
                            List<string> repeatBuffer = new List<string>();
                            List<int> repeatLineNums = new List<int>();
                            bool foundEndRepeat = false;
                            i++;
                            while (i < lines.Count)
                            {
                                if (lines[i].Trim().Split(' ')[0].ToUpper() == "*ENDREPEAT")
                                { foundEndRepeat = true; break; }
                                repeatBuffer.Add(lines[i]);
                                repeatLineNums.Add(dicLine[i + 1]);
                                i++;
                            }
                            if (!foundEndRepeat)
                            {
                                txtWriter.WriteLine("*REPEAT block not closed with *ENDREPEAT");
                                goto next;
                            }

                            // build iteration list and expand
                            List<string> iterationList = BuildRepeatIterationList(repeatSource, txtWriter, dicLine[i + 1]);
                            if (iterationList != null && iterationList.Count > 0)
                            {
                                int rotBlockNo = repeatRot ? ++_repeatRotBlockNo : 0;
                                ExpandRepeatBlockEnglish(repeatBuffer, repeatLineNums, iterationList,
                                    listOfQuestionIdForDupliCheck, listOfGridListForDupliCheck, txtWriter,
                                    repeatRot, rotBlockNo);
                            }

                            strline = lines[i]; // i → *ENDREPEAT line
                        }
                        #endregion

                        #region Prepare QUESTION
                        if (strline.Split(' ')[0].ToUpper() == "*QUESTION")
                        {
                            // Inline *QUESTION *REPEAT [QId] mechanism (Pronab) — superseded by the
                            // block-level *REPEAT [source] ... *ENDREPEAT approach and commented out.
                            // Bug in hasRepeat detection (else-reset) was also fixed in case this is
                            // ever re-enabled; see prepareQuestionForLanguage for the same pattern.
                            //
                            //List<AttributeMain> listOfAttributeTemp = new List<AttributeMain>();
                            //bool hasRepeat = false;
                            //string[] word = strline.Split('*');
                            //for (int n = 1; n < word.Length; n++)
                            //{
                            //    string myText = "*" + word[n];
                            //    if (myText.ToUpper().Trim().Contains("*REPEAT"))
                            //    {
                            //        string[] xyz = word[n].Trim().Split(' ');
                            //        if (xyz.Length == 2)
                            //        {
                            //            string[] abc = xyz[1].Trim().Split(new Char[] { '[', ']' });
                            //            if (Regex.Match(abc[1].Trim(), "^[a-zA-Z0-9]+$").Success)
                            //            {
                            //                if (!dicQidVsAttributeList.ContainsKey(abc[1].Trim()))
                            //                    txtWriter.WriteLine("Line : " + dicLine[i + 1] + " *REPEAT references unknown QId '" + abc[1].Trim() + "'");
                            //                else
                            //                    listOfAttributeTemp = dicQidVsAttributeList[abc[1].Trim()];
                            //            }
                            //        }
                            //        hasRepeat = true;
                            //        // Bug fix: no "else hasRepeat = false" here — that reset the flag
                            //        // whenever *REPEAT was not the last token on the line.
                            //    }
                            //}
                            //if (hasRepeat)
                            //{
                            //    int iStart = i;
                            //    for (int k = 0; k < listOfAttributeTemp.Count; k++)
                            //    {
                            //        if (listOfAttributeTemp[k].AttributeEnglish.Contains("None"))
                            //            break;
                            //        AttributeMain attributeMainR = new AttributeMain();
                            //        attributeMainR.AttributeEnglish = listOfAttributeTemp[k].AttributeEnglish;
                            //        attributeMainR.AttributeValue = listOfAttributeTemp[k].AttributeValue;
                            //        currentQuestion = new Question();
                            //        List<LogicalSyntax> listOfLogicalSyntaxTemp = new List<LogicalSyntax>();
                            //        List<Question> listOfQuestionTemp = new List<Question>();
                            //        Question currentQuestionTemp = new Question();
                            //        Dictionary<String, List<AttributeMain>> dicQidVsAttributeListTemp = new Dictionary<String, List<AttributeMain>>();
                            //        List<AttributeFilter> listOfAttributeFilterTemp = new List<AttributeFilter>();
                            //        i = iStart;
                            //        i = this.prepareQuestion(lines, i, listOfQuestionIdForDupliCheck, listOfGridListForDupliCheck, listOfLogicalSyntaxTemp, listOfQuestionTemp, currentQuestionTemp, dicQidVsAttributeListTemp, listOfAttributeFilterTemp, txtWriter, dicLine, attributeMainR);
                            //        strline = lines[i];
                            //        for (int x = 0; x < listOfLogicalSyntaxTemp.Count; x++)
                            //            listOfLogicalSyntax.Add(listOfLogicalSyntaxTemp[x]);
                            //        for (int x = 0; x < listOfQuestionTemp.Count; x++)
                            //            listOfQuestion.Add(listOfQuestionTemp[x]);
                            //        currentQuestion = listOfQuestionTemp[0];
                            //        foreach (KeyValuePair<String, List<AttributeMain>> pair in dicQidVsAttributeListTemp)
                            //            dicQidVsAttributeList.Add(pair.Key, pair.Value);
                            //        for (int x = 0; x < listOfAttributeFilterTemp.Count; x++)
                            //            listOfAttributeFilter.Add(listOfAttributeFilterTemp[x]);
                            //    }
                            //}
                            //else  ← removed; block below is now the only path
                            {
                                currentQuestion = new Question();

                                List<LogicalSyntax> listOfLogicalSyntaxTemp = new List<LogicalSyntax>();
                                List<Question> listOfQuestionTemp = new List<Question>();
                                Question currentQuestionTemp = new Question();

                                Dictionary<String, List<AttributeMain>> dicQidVsAttributeListTemp = new Dictionary<String, List<AttributeMain>>();
                                List<AttributeFilter> listOfAttributeFilterTemp = new List<AttributeFilter>();

                                i = this.prepareQuestion(lines, i, listOfQuestionIdForDupliCheck, listOfGridListForDupliCheck, listOfLogicalSyntaxTemp, listOfQuestionTemp, currentQuestionTemp, dicQidVsAttributeListTemp, listOfAttributeFilterTemp, txtWriter, dicLine);
                                strline = lines[i];

                                for (int x = 0; x < listOfLogicalSyntaxTemp.Count; x++)
                                {
                                    listOfLogicalSyntax.Add(listOfLogicalSyntaxTemp[x]);
                                }

                                for (int x = 0; x < listOfQuestionTemp.Count; x++)
                                {
                                    listOfQuestion.Add(listOfQuestionTemp[x]);
                                }
                                currentQuestion = listOfQuestionTemp[0];
                                //currentQuestion = currentQuestionTemp;

                                foreach (KeyValuePair<String, List<AttributeMain>> pair in dicQidVsAttributeListTemp)
                                {
                                    dicQidVsAttributeList.Add(pair.Key, pair.Value);
                                }


                                for (int x = 0; x < listOfAttributeFilterTemp.Count; x++)
                                {
                                    listOfAttributeFilter.Add(listOfAttributeFilterTemp[x]);
                                }
                            }
                        }
                        #endregion

                    }
                next:
                    j++;
                }

                // ****************** Check mandatory qid ***********************************
                if (!listOfQuestionIdForDupliCheck.Contains("RespName"))
                    txtWriter.WriteLine("RespName question is missing..");
                if (!listOfQuestionIdForDupliCheck.Contains("RespMobile"))
                    txtWriter.WriteLine("RespMobile question is missing..");
                if (!listOfQuestionIdForDupliCheck.Contains("Centre"))
                    txtWriter.WriteLine("Centre question is missing..");
                if (!listOfQuestionIdForDupliCheck.Contains("FIFSInfo"))
                    txtWriter.WriteLine("FIFSInfo question is missing..");

                #endregion

                #region Prepare Language1 Question

                if (linesLanguage1.Count > 0)
                {
                    int ln1 = lines.Count;
                    j = 0;
                    for (int i = 0; i < linesLanguage1.Count; i++)
                    {
                        strline = linesLanguage1[i];

                        if (strline.Substring(0, 1) == "*")
                        {
                            #region Prepare LIST
                            if (strline.Split(' ')[0].ToUpper() == "*LIST")
                            {
                                i = this.prepareListForLanguage(linesLanguage1, i, txtWriter, dicLine, ln1, 1);
                                strline = linesLanguage1[i];
                            }
                            #endregion

                            #region Prepare GRIDLIST
                            if (strline.Split(' ')[0].ToUpper() == "*GRIDLIST")
                            {
                                i = this.prepareGridListForLanguage(linesLanguage1, i, txtWriter, dicLine, ln1, 1);
                                strline = linesLanguage1[i];
                            }
                            #endregion

                            #region Prepare QUESTION
                            if (strline.Split(' ')[0].ToUpper() == "*QUESTION")
                            {
                                i = this.prepareQuestionForLanguage(linesLanguage1, i, txtWriter, dicLine, ln1, 1);
                            }
                            #endregion

                            #region Prepare REPEAT BLOCK
                            if (strline.Trim().Split(' ')[0].ToUpper() == "*REPEAT")
                                CollectAndExpandLanguageRepeatBlock(linesLanguage1, ref i, ln1, 1, dicLine, txtWriter);
                            #endregion

                        }
                        //next:
                        j++;
                    }
                }
                #endregion

                #region Prepare Language2 Question

                if (linesLanguage2.Count > 0)
                {
                    int ln2 = lines.Count + linesLanguage1.Count;

                    j = 0;
                    for (int i = 0; i < linesLanguage2.Count; i++)
                    {
                        strline = linesLanguage2[i];

                        if (strline.Substring(0, 1) == "*")
                        {
                            #region Prepare LIST
                            if (strline.Split(' ')[0].ToUpper() == "*LIST")
                            {
                                i = this.prepareListForLanguage(linesLanguage2, i, txtWriter, dicLine, ln2, 2);
                                strline = linesLanguage2[i];
                            }
                            #endregion

                            #region Prepare GRIDLIST
                            if (strline.Split(' ')[0].ToUpper() == "*GRIDLIST")
                            {
                                i = this.prepareGridListForLanguage(linesLanguage2, i, txtWriter, dicLine, ln2, 2);
                                strline = linesLanguage2[i];
                            }
                            #endregion

                            #region Prepare QUESTION
                            if (strline.Split(' ')[0].ToUpper() == "*QUESTION")
                            {
                                i = this.prepareQuestionForLanguage(linesLanguage2, i, txtWriter, dicLine, ln2, 2);
                            }
                            #endregion

                            #region Prepare REPEAT BLOCK
                            if (strline.Trim().Split(' ')[0].ToUpper() == "*REPEAT")
                                CollectAndExpandLanguageRepeatBlock(linesLanguage2, ref i, ln2, 2, dicLine, txtWriter);
                            #endregion

                        }
                        //next:
                        j++;
                    }


                }
                #endregion

                #region Prepare Language3 Question

                if (linesLanguage3.Count > 0)
                {
                    int ln3 = lines.Count + linesLanguage1.Count + linesLanguage2.Count;
                    j = 0;
                    for (int i = 0; i < linesLanguage3.Count; i++)
                    {
                        strline = linesLanguage3[i];

                        if (strline.Substring(0, 1) == "*")
                        {
                            #region Prepare LIST
                            if (strline.Split(' ')[0].ToUpper() == "*LIST")
                            {
                                i = this.prepareListForLanguage(linesLanguage3, i, txtWriter, dicLine, ln3, 3);
                                strline = linesLanguage3[i];
                            }
                            #endregion

                            #region Prepare GRIDLIST
                            if (strline.Split(' ')[0].ToUpper() == "*GRIDLIST")
                            {
                                i = this.prepareGridListForLanguage(linesLanguage3, i, txtWriter, dicLine, ln3, 3);
                                strline = linesLanguage3[i];
                            }
                            #endregion

                            #region Prepare QUESTION
                            if (strline.Split(' ')[0].ToUpper() == "*QUESTION")
                            {
                                i = this.prepareQuestionForLanguage(linesLanguage3, i, txtWriter, dicLine, ln3, 3);
                            }
                            #endregion

                            #region Prepare REPEAT BLOCK
                            if (strline.Trim().Split(' ')[0].ToUpper() == "*REPEAT")
                                CollectAndExpandLanguageRepeatBlock(linesLanguage3, ref i, ln3, 3, dicLine, txtWriter);
                            #endregion

                        }
                        //next:
                        j++;
                    }
                }
                #endregion

                #region Prepare Language4 Question

                if (linesLanguage4.Count > 0)
                {
                    int ln4 = lines.Count + linesLanguage1.Count + linesLanguage2.Count + linesLanguage3.Count;

                    j = 0;
                    for (int i = 0; i < linesLanguage4.Count; i++)
                    {
                        strline = linesLanguage4[i];

                        if (strline.Substring(0, 1) == "*")
                        {
                            #region Prepare LIST
                            if (strline.Split(' ')[0].ToUpper() == "*LIST")
                            {
                                i = this.prepareListForLanguage(linesLanguage4, i, txtWriter, dicLine, ln4, 4);
                                strline = linesLanguage4[i];
                            }
                            #endregion

                            #region Prepare GRIDLIST
                            if (strline.Split(' ')[0].ToUpper() == "*GRIDLIST")
                            {
                                i = this.prepareGridListForLanguage(linesLanguage4, i, txtWriter, dicLine, ln4, 4);
                                strline = linesLanguage4[i];
                            }
                            #endregion

                            #region Prepare QUESTION
                            if (strline.Split(' ')[0].ToUpper() == "*QUESTION")
                            {
                                i = this.prepareQuestionForLanguage(linesLanguage4, i, txtWriter, dicLine, ln4, 4);
                            }
                            #endregion

                            #region Prepare REPEAT BLOCK
                            if (strline.Trim().Split(' ')[0].ToUpper() == "*REPEAT")
                                CollectAndExpandLanguageRepeatBlock(linesLanguage4, ref i, ln4, 4, dicLine, txtWriter);
                            #endregion

                        }
                        //next:
                        j++;
                    }
                }
                #endregion

                #region Prepare Language5 Question

                if (linesLanguage5.Count > 0)
                {
                    int ln5 = lines.Count + linesLanguage1.Count + linesLanguage2.Count + linesLanguage3.Count + linesLanguage4.Count;
                    j = 0;
                    for (int i = 0; i < linesLanguage5.Count; i++)
                    {
                        strline = linesLanguage5[i];

                        if (strline.Substring(0, 1) == "*")
                        {
                            #region Prepare LIST
                            if (strline.Split(' ')[0].ToUpper() == "*LIST")
                            {
                                i = this.prepareListForLanguage(linesLanguage5, i, txtWriter, dicLine, ln5, 5);
                                strline = linesLanguage5[i];
                            }
                            #endregion

                            #region Prepare GRIDLIST
                            if (strline.Split(' ')[0].ToUpper() == "*GRIDLIST")
                            {
                                i = this.prepareGridListForLanguage(linesLanguage5, i, txtWriter, dicLine, ln5, 5);
                                strline = linesLanguage5[i];
                            }
                            #endregion

                            #region Prepare QUESTION
                            if (strline.Split(' ')[0].ToUpper() == "*QUESTION")
                            {
                                i = this.prepareQuestionForLanguage(linesLanguage5, i, txtWriter, dicLine, ln5, 5);
                            }
                            #endregion

                            #region Prepare REPEAT BLOCK
                            if (strline.Trim().Split(' ')[0].ToUpper() == "*REPEAT")
                                CollectAndExpandLanguageRepeatBlock(linesLanguage5, ref i, ln5, 5, dicLine, txtWriter);
                            #endregion

                        }
                        //next:
                        j++;
                    }
                }
                #endregion

                #region Prepare Language6 Question

                if (linesLanguage6.Count > 0)
                {
                    int ln6 = lines.Count + linesLanguage1.Count + linesLanguage2.Count + linesLanguage3.Count + linesLanguage4.Count + linesLanguage5.Count;
                    j = 0;
                    for (int i = 0; i < linesLanguage6.Count; i++)
                    {
                        strline = linesLanguage6[i];

                        if (strline.Substring(0, 1) == "*")
                        {
                            #region Prepare LIST
                            if (strline.Split(' ')[0].ToUpper() == "*LIST")
                            {
                                i = this.prepareListForLanguage(linesLanguage6, i, txtWriter, dicLine, ln6, 6);
                                strline = linesLanguage6[i];
                            }
                            #endregion

                            #region Prepare GRIDLIST
                            if (strline.Split(' ')[0].ToUpper() == "*GRIDLIST")
                            {
                                i = this.prepareGridListForLanguage(linesLanguage6, i, txtWriter, dicLine, ln6, 6);
                                strline = linesLanguage6[i];
                            }
                            #endregion

                            #region Prepare QUESTION
                            if (strline.Split(' ')[0].ToUpper() == "*QUESTION")
                            {
                                i = this.prepareQuestionForLanguage(linesLanguage6, i, txtWriter, dicLine, ln6, 6);
                            }
                            #endregion

                            #region Prepare REPEAT BLOCK
                            if (strline.Trim().Split(' ')[0].ToUpper() == "*REPEAT")
                                CollectAndExpandLanguageRepeatBlock(linesLanguage6, ref i, ln6, 6, dicLine, txtWriter);
                            #endregion

                        }
                        //next:
                        j++;
                    }
                }
                #endregion

                #region Prepare Language7 Question

                if (linesLanguage7.Count > 0)
                {
                    int ln7 = lines.Count + linesLanguage1.Count + linesLanguage2.Count + linesLanguage3.Count + linesLanguage4.Count + linesLanguage5.Count + linesLanguage6.Count;
                    j = 0;
                    for (int i = 0; i < linesLanguage7.Count; i++)
                    {
                        strline = linesLanguage7[i];

                        if (strline.Substring(0, 1) == "*")
                        {
                            #region Prepare LIST
                            if (strline.Split(' ')[0].ToUpper() == "*LIST")
                            {
                                i = this.prepareListForLanguage(linesLanguage7, i, txtWriter, dicLine, ln7, 7);
                                strline = linesLanguage7[i];
                            }
                            #endregion

                            #region Prepare GRIDLIST
                            if (strline.Split(' ')[0].ToUpper() == "*GRIDLIST")
                            {
                                i = this.prepareGridListForLanguage(linesLanguage7, i, txtWriter, dicLine, ln7, 7);
                                strline = linesLanguage7[i];
                            }
                            #endregion

                            #region Prepare QUESTION
                            if (strline.Split(' ')[0].ToUpper() == "*QUESTION")
                            {
                                i = this.prepareQuestionForLanguage(linesLanguage7, i, txtWriter, dicLine, ln7, 7);
                            }
                            #endregion

                            #region Prepare REPEAT BLOCK
                            if (strline.Trim().Split(' ')[0].ToUpper() == "*REPEAT")
                                CollectAndExpandLanguageRepeatBlock(linesLanguage7, ref i, ln7, 7, dicLine, txtWriter);
                            #endregion

                        }
                        //next:
                        j++;
                    }
                }
                #endregion

                #region Prepare Language8 Question

                if (linesLanguage8.Count > 0)
                {
                    int ln8 = lines.Count + linesLanguage1.Count + linesLanguage2.Count + linesLanguage3.Count + linesLanguage4.Count + linesLanguage5.Count + linesLanguage6.Count + linesLanguage7.Count;
                    j = 0;
                    for (int i = 0; i < linesLanguage8.Count; i++)
                    {
                        strline = linesLanguage8[i];

                        if (strline.Substring(0, 1) == "*")
                        {
                            #region Prepare LIST
                            if (strline.Split(' ')[0].ToUpper() == "*LIST")
                            {
                                i = this.prepareListForLanguage(linesLanguage8, i, txtWriter, dicLine, ln8, 8);
                                strline = linesLanguage8[i];
                            }
                            #endregion

                            #region Prepare GRIDLIST
                            if (strline.Split(' ')[0].ToUpper() == "*GRIDLIST")
                            {
                                i = this.prepareGridListForLanguage(linesLanguage8, i, txtWriter, dicLine, ln8, 8);
                                strline = linesLanguage8[i];
                            }
                            #endregion

                            #region Prepare QUESTION
                            if (strline.Split(' ')[0].ToUpper() == "*QUESTION")
                            {
                                i = this.prepareQuestionForLanguage(linesLanguage8, i, txtWriter, dicLine, ln8, 8);
                            }
                            #endregion

                            #region Prepare REPEAT BLOCK
                            if (strline.Trim().Split(' ')[0].ToUpper() == "*REPEAT")
                                CollectAndExpandLanguageRepeatBlock(linesLanguage8, ref i, ln8, 8, dicLine, txtWriter);
                            #endregion

                        }
                        //next:
                        j++;
                    }
                }
                #endregion

                #region Prepare Language9 Question

                if (linesLanguage9.Count > 0)
                {
                    int ln9 = lines.Count + linesLanguage1.Count + linesLanguage2.Count + linesLanguage3.Count + linesLanguage4.Count + linesLanguage5.Count + linesLanguage6.Count + linesLanguage7.Count + linesLanguage8.Count;

                    j = 0;
                    for (int i = 0; i < linesLanguage9.Count; i++)
                    {
                        strline = linesLanguage9[i];

                        if (strline.Substring(0, 1) == "*")
                        {
                            #region Prepare LIST
                            if (strline.Split(' ')[0].ToUpper() == "*LIST")
                            {
                                i = this.prepareListForLanguage(linesLanguage9, i, txtWriter, dicLine, ln9, 9);
                                strline = linesLanguage9[i];
                            }
                            #endregion

                            #region Prepare GRIDLIST
                            if (strline.Split(' ')[0].ToUpper() == "*GRIDLIST")
                            {
                                i = this.prepareGridListForLanguage(linesLanguage9, i, txtWriter, dicLine, ln9, 9);
                                strline = linesLanguage9[i];
                            }
                            #endregion

                            #region Prepare QUESTION
                            if (strline.Split(' ')[0].ToUpper() == "*QUESTION")
                            {
                                i = this.prepareQuestionForLanguage(linesLanguage9, i, txtWriter, dicLine, ln9, 9);
                            }
                            #endregion

                            #region Prepare REPEAT BLOCK
                            if (strline.Trim().Split(' ')[0].ToUpper() == "*REPEAT")
                                CollectAndExpandLanguageRepeatBlock(linesLanguage9, ref i, ln9, 9, dicLine, txtWriter);
                            #endregion

                        }
                        //next:
                        j++;
                    }
                }
                #endregion

                #region end question and error checks
                //********************************************************************************
                List<string> listOfErrmsg = checkScript();
                if (listOfErrmsg.Count > 0)
                {
                    for (int x = 0; x < listOfErrmsg.Count; x++)
                        txtWriter.WriteLine(listOfErrmsg[x]);
                }
                //********************************************************************************

                if (hasEnd == false)
                    txtWriter.WriteLine("End Question not exist");
                if (hasTerminate == false)
                    txtWriter.WriteLine("Terminate Question not exist");


                //********************************************************************************
                #endregion

                #region checking languages
                if (linesLanguage1.Count > 0)
                    this.checkEnglishBengaliScript(txtWriter, listOfQuestionLan1, dicQidVsAttributeListLan1, dicGridListNameVsListLan1, 1);
                if (linesLanguage2.Count > 0)
                    this.checkEnglishBengaliScript(txtWriter, listOfQuestionLan2, dicQidVsAttributeListLan2, dicGridListNameVsListLan2, 2);
                if (linesLanguage3.Count > 0)
                    this.checkEnglishBengaliScript(txtWriter, listOfQuestionLan3, dicQidVsAttributeListLan3, dicGridListNameVsListLan3, 3);
                if (linesLanguage4.Count > 0)
                    this.checkEnglishBengaliScript(txtWriter, listOfQuestionLan4, dicQidVsAttributeListLan4, dicGridListNameVsListLan4, 4);
                if (linesLanguage5.Count > 0)
                    this.checkEnglishBengaliScript(txtWriter, listOfQuestionLan5, dicQidVsAttributeListLan5, dicGridListNameVsListLan5, 5);
                if (linesLanguage6.Count > 0)
                    this.checkEnglishBengaliScript(txtWriter, listOfQuestionLan6, dicQidVsAttributeListLan6, dicGridListNameVsListLan6, 6);
                if (linesLanguage7.Count > 0)
                    this.checkEnglishBengaliScript(txtWriter, listOfQuestionLan7, dicQidVsAttributeListLan7, dicGridListNameVsListLan7, 7);
                if (linesLanguage8.Count > 0)
                    this.checkEnglishBengaliScript(txtWriter, listOfQuestionLan8, dicQidVsAttributeListLan8, dicGridListNameVsListLan8, 8);
                if (linesLanguage9.Count > 0)
                    this.checkEnglishBengaliScript(txtWriter, listOfQuestionLan9, dicQidVsAttributeListLan9, dicGridListNameVsListLan9, 9);


                //********************************************************************************

                txtWriter.Close();

                if (File.ReadAllLines(myPath + "\\BuildResult.txt").Length == 0)
                {
                    TextWriter txtWrite2 = new StreamWriter(myPath + "\\BuildResult.txt");
                    txtWrite2.WriteLine("Build successful...");
                    for (int x = 0; x < _buildWarnings.Count; x++)
                        txtWrite2.WriteLine(_buildWarnings[x]);

                    txtWrite2.Close();

                    this.prepareScriptDB();

                    if (linesLanguage1.Count > 0)
                    {
                        this.updateBengaliTranslation();
                    }
                    if (linesLanguage2.Count > 0)
                    {
                        this.update3rdTranslation();
                    }
                    if (linesLanguage3.Count > 0)
                    {
                        this.update4thTranslation();
                    }
                    if (linesLanguage4.Count > 0)
                    {
                        this.update5thTranslation();
                    }
                    if (linesLanguage5.Count > 0)
                    {
                        this.update6thTranslation();
                    }
                    if (linesLanguage6.Count > 0)
                    {
                        this.update7thTranslation();
                    }
                    if (linesLanguage7.Count > 0)
                    {
                        this.update8thTranslation();
                    }
                    if (linesLanguage8.Count > 0)
                    {
                        this.update9thTranslation();
                    }
                    if (linesLanguage9.Count > 0)
                    {
                        this.update10thTranslation();
                    }
                    preparedScript = true;

                }
                else if (_buildWarnings.Count > 0)
                {
                    File.AppendAllLines(myPath + "\\BuildResult.txt", _buildWarnings);
                }


                GC.Collect();
                GC.WaitForPendingFinalizers();

                DisplayBuildResult(myPath + "\\BuildResult.txt");

                // Auto-insert panel data if an Excel file was provided.
                // Only after a successful build: a failed build leaves no new script database, and
                // scriptFilePath would still point at the database of the previous build.
                // Runs after DisplayBuildResult (which clears the output box) so its result line stays visible.
                if (preparedScript && txtPanelExcel.Text != "" && _selectedPanelSheet != "")
                {
                    this.InsertPanelData();
                }

                SetUIState(running: false);
                #endregion
            } // end try
            catch (Exception ex)
            {
                AppendResult("Unexpected build error: " + ex.Message, true);
                AppendResult("Location: " + ex.StackTrace, true);
                SetUIState(running: false);
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }
        }


        // Helper: reads one language section from the script file into targetLines
        private void ReadLanguageSection(TextReader txtReader, List<String> targetLines, ref int a, ref int b, Dictionary<int, int> dicLine)
        {
            String strline = txtReader.ReadLine();
            while (strline != null)
            {
                b++;
                if (strline.ToUpper().Contains("@LANGUAGE"))
                {
                    string[] langArray = strline.Split('"');
                    if (langArray.Length == 3)
                        listOfLanguage.Add(langArray[1]);
                    else
                        MessageBox.Show("Invalid @LANGUAGE Syntax");
                    break;
                }
                else
                {
                    if (strline.Trim() != "" && strline.Substring(0, 1) != "#" && strline.Substring(0, 1) != "$")
                    {
                        a++;
                        targetLines.Add(Regex.Replace(strline.Trim(), @"\s+", " "));
                        dicLine.Add(a, b);
                    }
                }
                strline = txtReader.ReadLine();
            }
        }

        private int prepareList(List<String> lines, int i, TextWriter txtWriter, Dictionary<int, int> dicLine)
        {

            ///////////////////////////////////////////////////////////
            //     *LIST "YesNo"
            //     1:Yes
            //     2:No
            //
            //     *LIST "NameAge"
            //     1:Name *ALPHA *MANDATORY
            //     2:Aag *NUMBER *MIN 15 *MAX 65
            ///////////////////////////////////////////////////////////

            int index = 1;
            String strline = lines[i];
            List<String> listOfAttributeValueForDupliCheck = new List<string>();
            List<String> listOfAttributeLabelForDupliCheck = new List<string>();

            string listName = strline.Split(' ')[1].Split('"')[1];
            List<AttributeMain> listOfAttributeMainTemp = new List<AttributeMain>();

            // "Panel" and "Panel.<field>" are reserved for the panel list (*USELIST "Panel.<field>")
            if (isPanelListName(listName))
                txtWriter.WriteLine("Line : " + dicLine[i + 1] + " List name \"" + listName + "\" is reserved for the panel list, use another list name");

            strline = lines[++i];
            if (strline.Contains(":"))
            {
                while (!strline.Trim().Substring(0, 1).Contains("*"))
                {
                    if (strline.Contains(":") && strline.Split(':').Length == 2)
                    {
                        AttributeMain attributeMain = new AttributeMain();
                        String[] word = strline.Split(':');

                        if (Regex.Match(word[0].Trim(), @"^\d+$").Success)
                        {
                            if (!listOfAttributeValueForDupliCheck.Contains(word[0].Trim()))
                            {
                                attributeMain.AttributeValue = word[0].Trim();
                                attributeMain.AttributeOrder = word[0].Trim(); //index.ToString();
                                index++;

                                //Add value in list
                                listOfAttributeValueForDupliCheck.Add(word[0].Trim());

                                //if (attributeMain.AttributeValue == "123")
                                //    MessageBox.Show("");

                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Attribute value " + word[0].Trim() + " is duplicate");

                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Attribute value " + word[0].Trim() + " is Non numeric");



                        //If Attribute has any properties like 1:Name *ALPHA *MANDATORY
                        if (!word[1].Contains("*"))
                        {
                            if (!listOfAttributeLabelForDupliCheck.Contains(word[1].Trim().ToUpper()))
                            {
                                attributeMain.AttributeEnglish = word[1].Trim().Replace("'", "''");
                                //Add value in list
                                listOfAttributeLabelForDupliCheck.Add(word[1].Trim().ToUpper());
                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Attribute label " + word[0].Trim() + " is duplicate");
                        }
                        else //start Pronab added
                        {
                            if (!listOfAttributeLabelForDupliCheck.Contains(word[1].Split('*')[0].Trim().ToUpper()))
                            {
                                attributeMain.AttributeEnglish = word[1].Split('*')[0].Trim().Replace("'", "''");
                                //Add value in list
                                listOfAttributeLabelForDupliCheck.Add(word[1].Split('*')[0].Trim().ToUpper());
                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Attribute label " + word[0].Trim() + " is duplicate");


                            string[] myKey = word[1].Split('*');
                            if (myKey.Length > 1)
                            {
                                // Every flag after the label is applied, in any order. The old loop only ever
                                // read the first one or two flags, so "*ALPHA *MANDATORY" lost *MANDATORY.
                                // *PICT / *VIDEO and *MANDATORY share ForceAndMsgOpt: the first of them keeps
                                // it, which is what the old code did.
                                for (int x = 1; x < myKey.Length; x++)
                                {
                                    string prop = myKey[x].Trim();
                                    string propName = prop.Split(' ')[0].ToUpper();

                                    if (propName.StartsWith("OPEN"))
                                        attributeMain.TakeOpenended = "1";
                                    else if (propName.StartsWith("ALPHA"))
                                        attributeMain.LinkId1 = "3";
                                    else if (propName.StartsWith("NUMBER"))
                                        attributeMain.LinkId1 = "4";
                                    else if (propName.StartsWith("NMUL"))
                                        attributeMain.IsExclusive = "1";
                                    else if (propName.StartsWith("MANDATORY"))
                                    {
                                        if (string.IsNullOrEmpty(attributeMain.ForceAndMsgOpt))
                                            attributeMain.ForceAndMsgOpt = "11";
                                    }
                                    else if (propName.StartsWith("PICT") || propName.StartsWith("VIDEO"))
                                    {
                                        string flag = propName.StartsWith("PICT") ? "PICT" : "VIDEO";
                                        string[] xy = prop.Split(' ');
                                        if (xy.Length == 2)
                                        {
                                            string[] xyz = xy[1].Split('"');
                                            if (xyz.Length != 3)
                                                txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xy[1]);
                                            else if (string.IsNullOrEmpty(attributeMain.ForceAndMsgOpt))
                                                attributeMain.ForceAndMsgOpt = xyz[1].Trim();
                                        }
                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *" + flag + " is invalid ");
                                    }
                                    else if (propName.StartsWith("MIN") || propName.StartsWith("MAX"))
                                    {
                                        bool isMin = propName.StartsWith("MIN");
                                        string[] xyz = prop.Split(' ');
                                        if (xyz.Length >= 2)
                                        {
                                            if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success || Regex.Match(xyz[1].Trim(), @"^\d.+$").Success)
                                            {
                                                if (isMin) attributeMain.MinValue = xyz[1].Trim();
                                                else attributeMain.MaxValue = xyz[1].Trim();
                                            }
                                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                                        }
                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *" + (isMin ? "MIN" : "Max") + " is invalid ");
                                    }
                                }
                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Attribute label " + word[0].Trim() + " is incorrect");








                        } //end Pronab added


                        listOfAttributeMainTemp.Add(attributeMain);

                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Not proper attribute syntax : " + strline);

                    strline = lines[++i];
                }

                if ((strline.Split(' ')[0].ToUpper() == "*GRIDLIST" || strline.Split(' ')[0].ToUpper() == "*LIST") && i < lines.Count - 1)
                    i--;
            }
            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Not proper attribute syntax : " + strline);

            if (!dicListNameVsList.ContainsKey(listName))
                dicListNameVsList.Add(listName, listOfAttributeMainTemp);
            else
                txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Duplicate list name : " + listName);

            return i;
        }

        private int prepareListForLanguage(List<String> linesLanguage, int i, TextWriter txtWriter, Dictionary<int, int> dicLine, int ln1, int languageNo)
        {

            ///////////////////////////////////////////////////////////
            //     *LIST "YesNo"
            //     1:Yes
            //     2:No
            //
            //     *LIST "NameAge"
            //     1:Name
            //     2:Aag
            ///////////////////////////////////////////////////////////

            String strline = linesLanguage[i];
            List<String> listOfAttributeValueForDupliCheckLan1 = new List<string>();
            List<String> listOfAttributeLabelForDupliCheckLan1 = new List<string>();

            string listName = strline.Split(' ')[1].Split('"')[1];
            List<AttributeMain> listOfAttributeMainLanX = new List<AttributeMain>();
            strline = linesLanguage[++i];

            if (isAttribute(strline))
            {
                while (!strline.Trim().Substring(0, 1).Contains("*"))
                {
                    if (strline.Contains(":") && strline.Split(':').Length == 2)
                    {

                        AttributeMain attributeMainLanX = new AttributeMain();
                        String[] word = strline.Split(':');

                        if (Regex.Match(word[0].Trim(), @"^\d+$").Success)
                        {
                            if (!listOfAttributeValueForDupliCheckLan1.Contains(word[0].Trim()))
                            {
                                attributeMainLanX.AttributeValue = word[0].Trim();
                                attributeMainLanX.AttributeOrder = word[0].Trim(); //index.ToString();
                                //Add value in list
                                listOfAttributeValueForDupliCheckLan1.Add(word[0].Trim());

                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Attribute value " + word[0].Trim() + " is duplicate");

                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Attribute value " + word[0].Trim() + " is Non numeric");

                        if (!word[1].Contains("*"))
                        {
                            if (!listOfAttributeLabelForDupliCheckLan1.Contains(word[1].Trim().ToUpper()))
                            {
                                attributeMainLanX.AttributeEnglish = word[1].Trim().Replace("'", "''");
                                //Add value in list
                                listOfAttributeLabelForDupliCheckLan1.Add(word[1].Trim().ToUpper());
                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Attribute label " + word[0].Trim() + " is duplicate");
                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Attribute label " + word[0].Trim() + " is incorrect, Attribute parameter should not be exist");

                        listOfAttributeMainLanX.Add(attributeMainLanX);

                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Not proper attribute syntax : " + strline);

                    strline = linesLanguage[++i];
                }

                if ((strline.Split(' ')[0].ToUpper() == "*GRIDLIST" || strline.Split(' ')[0].ToUpper() == "*LIST") && i < linesLanguage.Count - 1)
                    i--;
            }
            else txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Not proper attribute syntax : " + strline);

            if (languageNo == 1) dicQidVsAttributeListLan1.Add(listName, listOfAttributeMainLanX);
            else if (languageNo == 2) dicQidVsAttributeListLan2.Add(listName, listOfAttributeMainLanX);
            else if (languageNo == 3) dicQidVsAttributeListLan3.Add(listName, listOfAttributeMainLanX);
            else if (languageNo == 4) dicQidVsAttributeListLan4.Add(listName, listOfAttributeMainLanX);
            else if (languageNo == 5) dicQidVsAttributeListLan5.Add(listName, listOfAttributeMainLanX);
            else if (languageNo == 6) dicQidVsAttributeListLan6.Add(listName, listOfAttributeMainLanX);
            else if (languageNo == 7) dicQidVsAttributeListLan7.Add(listName, listOfAttributeMainLanX);
            else if (languageNo == 8) dicQidVsAttributeListLan8.Add(listName, listOfAttributeMainLanX);
            else if (languageNo == 9) dicQidVsAttributeListLan9.Add(listName, listOfAttributeMainLanX);

            return i;
        }

        private int prepareGridList(List<String> lines, int i, List<string> listOfGridListForDupliCheck, TextWriter txtWriter, Dictionary<int, int> dicLine)
        {
            try
            {
                ///////////////////////////////////////////////////////////
                //     *GRIDLIST "YesNo"
                //     1:Yes
                //     2:No
                ///////////////////////////////////////////////////////////

                int index = 1;
                String strline = lines[i];
                List<String> listOfAttributeValueForDupliCheck = new List<string>();
                List<String> listOfAttributeLabelForDupliCheck = new List<string>();

                string gridListName = strline.Split(' ')[1].Split('"')[1];
                List<GridInfo> listOfGridInfo = new List<GridInfo>();
                strline = lines[++i];
                if (strline.Contains(":"))
                {
                    while (!strline.Trim().Substring(0, 1).Contains("*"))
                    {
                        if (strline.Contains(":") && strline.Split(':').Length == 2)
                        {
                            GridInfo gridInfo = new GridInfo();
                            String[] word = strline.Split(':');

                            if (Regex.Match(word[0].Trim(), @"^\d+$").Success)
                            {
                                if (!listOfAttributeValueForDupliCheck.Contains(word[0].Trim()))
                                {
                                    gridInfo.AttributeValue = word[0].Trim();
                                    gridInfo.AttributeOrder = word[0].Trim(); //index.ToString();
                                    index++;

                                    //Add value in list
                                    listOfAttributeValueForDupliCheck.Add(word[0].Trim());

                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Attribute value " + word[0].Trim() + " is duplicate");

                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Attribute value " + word[0].Trim() + " is Non numeric");

                            if (!word[1].Contains("*"))
                            {
                                if (!listOfAttributeLabelForDupliCheck.Contains(word[1].Trim().ToUpper()))
                                {
                                    gridInfo.AttributeEnglish = word[1].Trim();
                                    //Add value in list
                                    listOfAttributeLabelForDupliCheck.Add(word[1].Trim().ToUpper());
                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Attribute label " + word[0].Trim() + " is duplicate");
                            }
                            else if (word[1].Contains("*"))
                            {
                                // Every property after the label is handled, in any order and combination
                                // (the old code only read the first one or two, so e.g. "*OPEN *MANDATORY"
                                // lost *OPEN and a lone "*MIN n" was ignored).
                                string[] myKey = word[1].Split('*');
                                gridInfo.AttributeEnglish = myKey[0].Trim();
                                bool hasOpen = false, hasNmul = false, hasVideo = false, isSr = false;
                                string cellType = null;     // *GRIDHYBRID column type: "4" = number, "3" = text, "5" = single response
                                string optionList = null;   // *SR column: the *GRIDLIST holding its options

                                for (int x = 1; x < myKey.Length; x++)
                                {
                                    string prop = myKey[x].Trim();
                                    string[] parts = prop.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                                    string propName = parts.Length > 0 ? parts[0].ToUpper() : "";

                                    if (propName == "OPEN")
                                        hasOpen = true;
                                    else if (propName == "NMUL")
                                    {
                                        hasNmul = true;
                                        gridInfo.IsExclusive = "1";
                                    }
                                    else if (propName == "SR")
                                        isSr = true;
                                    else if (propName == "USEGRIDLIST")
                                    {
                                        string[] xyz = prop.Split('"');
                                        if (xyz.Length == 3 && Regex.Match(xyz[1].Trim(), "^[a-zA-Z0-9]+$").Success)
                                            optionList = xyz[1].Trim();
                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *USEGRIDLIST is invalid, use *USEGRIDLIST \"ListName\"");
                                    }
                                    else if (propName == "MANDATORY")
                                        gridInfo.ForceAndMsgOpt = "11";
                                    else if (propName == "NUMBER" || propName == "ALPHA")
                                    {
                                        if (cellType != null)
                                            txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Grid attribute " + word[0].Trim() + " can be either *NUMBER or *ALPHA, not both");
                                        cellType = propName == "NUMBER" ? "4" : "3";
                                    }
                                    else if (propName == "PICT" || propName == "VIDEO")
                                    {
                                        string[] xy = prop.Split(' ');
                                        if (xy.Length == 2)
                                        {
                                            string[] xyz = xy[1].Split('"');
                                            if (xyz.Length != 3)
                                                txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xy[1]);
                                            else if (propName == "PICT")
                                                gridInfo.Comments = xyz[1].Trim();   // column image; ForceAndMsgOpt stays free for *MANDATORY
                                            else
                                            {
                                                hasVideo = true;
                                                gridInfo.ForceAndMsgOpt = xyz[1].Trim();
                                            }
                                        }
                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *" + propName + " is invalid ");
                                    }
                                    else if (propName == "MIN" || propName == "MAX")
                                    {
                                        if (parts.Length >= 2)
                                        {
                                            if (Regex.Match(parts[1].Trim(), @"^\d+$").Success || Regex.Match(parts[1].Trim(), @"^\d.+$").Success)
                                            {
                                                if (propName == "MIN") gridInfo.MinValue = parts[1].Trim();
                                                else gridInfo.MaxValue = parts[1].Trim();
                                            }
                                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + parts[1].Trim());
                                        }
                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *" + propName + " is invalid ");
                                    }
                                }

                                string at = "Line : " + dicLine[i + 1] + " Grid attribute " + word[0].Trim();
                                if (isSr)
                                {
                                    if (cellType != null)
                                        txtWriter.WriteLine(at + " : *SR cannot be combined with *NUMBER/*ALPHA");
                                    else if (optionList == null)
                                        txtWriter.WriteLine(at + " : *SR needs *USEGRIDLIST \"ListName\" for its options");
                                    else
                                    {
                                        cellType = "5";
                                        gridInfo.IsExclusive = optionList;   // the app reads the option list name here
                                    }
                                }
                                else if (optionList != null)
                                    txtWriter.WriteLine(at + " : *USEGRIDLIST on a grid list attribute needs *SR");

                                if (cellType != null || isSr)
                                {
                                    if (hasOpen) txtWriter.WriteLine(at + " cannot combine *OPEN with *NUMBER/*ALPHA/*SR");
                                    if (hasNmul) txtWriter.WriteLine(at + " cannot combine *NMUL with *NUMBER/*ALPHA/*SR");
                                    if (hasVideo) txtWriter.WriteLine(at + " cannot combine *VIDEO with *NUMBER/*ALPHA/*SR");
                                }
                                gridInfo.TakeOpenended = cellType ?? (hasOpen ? "1" : null);

                                if (gridInfo.AttributeEnglish == "")
                                    txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Attribute label " + word[0].Trim() + " is incorrect");

                                bool hasMin = !string.IsNullOrEmpty(gridInfo.MinValue), hasMax = !string.IsNullOrEmpty(gridInfo.MaxValue);
                                if ((cellType == "3" || cellType == "5") && (hasMin || hasMax))
                                    txtWriter.WriteLine(at + " : *MIN/*MAX can only be used with *NUMBER");
                                else if (cellType == "4" && hasMin != hasMax)
                                    txtWriter.WriteLine(at + " : a *NUMBER column needs both *MIN and *MAX (the app checks the range only when both are given)");
                                else if (cellType == "4" && hasMin)
                                {
                                    decimal minV, maxV;
                                    if (decimal.TryParse(gridInfo.MinValue, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out minV)
                                        && decimal.TryParse(gridInfo.MaxValue, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out maxV)
                                        && minV > maxV)
                                        txtWriter.WriteLine(at + " : *MIN " + gridInfo.MinValue + " is greater than *MAX " + gridInfo.MaxValue);
                                }
                            }


                            listOfGridInfo.Add(gridInfo);

                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Not proper attribute syntax : " + strline);

                        strline = lines[++i];
                    }
                    if ((strline.Split(' ')[0].ToUpper() == "*GRIDLIST" || strline.Split(' ')[0].ToUpper() == "*LIST") && i < lines.Count - 1)
                        i--;
                }
                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Not proper attribute syntax : " + strline);

                dicGridListNameVsList.Add(gridListName, listOfGridInfo);

                listOfGridListForDupliCheck.Add(gridListName);

                return i;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Line : " + dicLine[i + 1] + ": Syntax Error in for Grid/Same Grid name exist");
                return i;
            }
        }

        private int prepareGridListForLanguage(List<String> linesLanguage, int i, TextWriter txtWriter, Dictionary<int, int> dicLine, int ln1, int languageNo)
        {
            try
            {
                ///////////////////////////////////////////////////////////
                //     *GRIDLIST "YesNo"
                //     1:Yes
                //     2:No
                ///////////////////////////////////////////////////////////

                //int index = 1;
                String strline = linesLanguage[i];
                List<string> listOfGridListForDupliCheckLan = new List<string>();
                List<String> listOfAttributeValueForDupliCheckLan1 = new List<string>();
                List<String> listOfAttributeLabelForDupliCheckLan1 = new List<string>();

                string gridListName = strline.Split(' ')[1].Split('"')[1];
                List<GridInfo> listOfGridInfoLanX = new List<GridInfo>();
                strline = linesLanguage[++i];
                if (isAttribute(strline))
                {
                    while (!strline.Trim().Substring(0, 1).Contains("*"))
                    {
                        //if (strline.Contains(":") && strline.Split(':').Length == 2)
                        if (strline.Contains(":"))
                        {
                            GridInfo gridInfoLanX = new GridInfo();
                            String[] word = strline.Split(':');

                            if (Regex.Match(word[0].Trim(), @"^\d+$").Success)
                            {
                                if (!listOfAttributeValueForDupliCheckLan1.Contains(word[0].Trim()))
                                {
                                    gridInfoLanX.AttributeValue = word[0].Trim();
                                    gridInfoLanX.AttributeOrder = word[0].Trim(); //index.ToString();
                                    //index++;

                                    //Add value in list
                                    listOfAttributeValueForDupliCheckLan1.Add(word[0].Trim());

                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Attribute value " + word[0].Trim() + " is duplicate");

                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Attribute value " + word[0].Trim() + " is Non numeric");

                            if (!word[1].Contains("*"))
                            {
                                if (!listOfAttributeLabelForDupliCheckLan1.Contains(word[1].Trim().ToUpper()))
                                {
                                    gridInfoLanX.AttributeEnglish = word[1].Trim();
                                    //Add value in list
                                    listOfAttributeLabelForDupliCheckLan1.Add(word[1].Trim().ToUpper());
                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Attribute label " + word[1].Trim() + " is duplicate");
                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Attribute label " + word[1].Trim() + " is incorrect, Attribute parameter should not be exist");

                            listOfGridInfoLanX.Add(gridInfoLanX);

                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Not proper attribute syntax : " + strline);

                        strline = linesLanguage[++i];
                    }
                    //if (strline.Split(' ')[0].ToUpper() == "*GRIDLIST" && i < linesLanguage.Count - 1)
                    if ((strline.Split(' ')[0].ToUpper() == "*GRIDLIST" || strline.Split(' ')[0].ToUpper() == "*LIST") && i < linesLanguage.Count - 1)
                        //if (i < linesLanguage.Count - 1)
                        i--;
                }
                else txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Not proper attribute syntax : " + strline);

                listOfGridListForDupliCheckLan.Add(gridListName);

                if (languageNo == 1) dicGridListNameVsListLan1.Add(gridListName, listOfGridInfoLanX);
                else if (languageNo == 2) dicGridListNameVsListLan2.Add(gridListName, listOfGridInfoLanX);
                else if (languageNo == 3) dicGridListNameVsListLan3.Add(gridListName, listOfGridInfoLanX);
                else if (languageNo == 4) dicGridListNameVsListLan4.Add(gridListName, listOfGridInfoLanX);
                else if (languageNo == 5) dicGridListNameVsListLan5.Add(gridListName, listOfGridInfoLanX);
                else if (languageNo == 6) dicGridListNameVsListLan6.Add(gridListName, listOfGridInfoLanX);
                else if (languageNo == 7) dicGridListNameVsListLan7.Add(gridListName, listOfGridInfoLanX);
                else if (languageNo == 8) dicGridListNameVsListLan8.Add(gridListName, listOfGridInfoLanX);
                else if (languageNo == 9) dicGridListNameVsListLan9.Add(gridListName, listOfGridInfoLanX);


                return i;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Line : " + dicLine[i + 1] + ": Syntax Error in for Grid/Same Grid name exist");
                return i;
            }
        }

        private int prepareIf(List<String> lines, int i, List<string> listOfQuestionIdForDupliCheck, List<AutoResponse> listOfAutoResponseTemp, List<LogicalSyntax> listOfLogicalSyntaxTemp, TextWriter txtWriter, Dictionary<int, int> dicLine)
        {
            String strline = lines[i];
            if (strline.Trim().Split(' ')[0].ToUpper() == "*IF" && !strline.ToUpper().Contains("REGULAREXPOF"))
            {

                LogicalSyntax myLogicalSyntax;// = new LogicalSyntax();

                string[] pqr = strline.Trim().Split('*');
                if (pqr.Length == 3)
                {

                    string[] mno = pqr[1].Split(' ');
                    //string ifCondition = pqr[1].Split(new Char[] { '[', ']' })[1];

                    string ifCondition = pqr[1].Substring(pqr[1].IndexOf('[') + 1);//pqr[1].Split(new Char[] { '[', ']' })[1];
                    ifCondition = ifCondition.Substring(0, ifCondition.LastIndexOf(']'));

                    // Check logical Expression
                    if (!checkLogicalExp.checkIfCondition(ifCondition, listOfQuestionIdForDupliCheck))
                        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax/Incorrect Qid " + ifCondition);


                    //*IF [Q5=1] *GOTO Q2
                    if (pqr[2].Trim().Contains("GOTO"))
                    {
                        myLogicalSyntax = new LogicalSyntax();
                        string[] xyz = pqr[2].Split(' ');
                        if (xyz.Length != 2)
                        {
                            txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + pqr[2]);
                        }
                        else
                        {
                            //if (listOfQuestionIdForDupliCheck.Contains(xyz[1]))
                            //{
                            if (Regex.Match(xyz[1].Trim(), "^[a-zA-Z0-9]+$").Success)
                            {
                                myLogicalSyntax.ThenValue = xyz[1].Trim();
                                myLogicalSyntax.QId = currentQuestion.QId;
                                myLogicalSyntax.LogicTypeId = "3";
                                myLogicalSyntax.IfCondition = ifCondition;

                                //Add in list
                                listOfLogicalSyntaxTemp.Add(myLogicalSyntax);
                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Question Id " + xyz[1].Trim() + " Question Id must be followed by a Alpha Char");

                            //}
                            //else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Question Id " + xyz[1]);

                        }
                    }
                    //*IF [Q5=1] *MSG "Mobile Number should be correct"
                    else if (pqr[2].Trim().Contains("MSG"))
                    {
                        myLogicalSyntax = new LogicalSyntax();
                        string[] xyz = pqr[2].Split('"');
                        if (xyz.Length != 3)
                        {
                            txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + pqr[2]);
                        }
                        else
                        {
                            //if (listOfQuestionIdForDupliCheck.Contains(xyz[1]))
                            //{
                            //if (Regex.Match(xyz[1].Trim(), "\"[^\"]*\"").Success)
                            //{
                            myLogicalSyntax.ThenValue = xyz[1];
                            myLogicalSyntax.QId = currentQuestion.QId;
                            myLogicalSyntax.LogicTypeId = "2";
                            myLogicalSyntax.IfCondition = ifCondition;

                            //Add in list
                            listOfLogicalSyntaxTemp.Add(myLogicalSyntax);
                            //}
                            //else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Question Id " + xyz[1].Trim() + " Question Id must be followed by a Alpha Char");

                            //}
                            //else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Question Id " + xyz[1]);

                        }
                    }
                    //*IF [Q5=1] *INCLUDE Q3Dummy [01;03;04;05]
                    else if (pqr[2].Trim().Contains("INCLUDE") || pqr[2].Trim().Contains("EXCLUDE"))
                    {
                        AutoResponse myAutoResponse = new AutoResponse();

                        myAutoResponse.IfCondition = ifCondition;

                        String IncludeExclude = "";
                        if (pqr[2].Trim().Split(' ')[0].Trim().ToUpper() == "INCLUDE")
                            IncludeExclude = "Include";
                        else
                            IncludeExclude = "Exclude";


                        string[] abc = pqr[2].Trim().Split(' ');
                        if (abc.Length != 3 && abc.Length != 5)
                        {
                            txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + strline);
                        }
                        else if (abc.Length == 3)
                        {
                            if (!abc[2].Trim().Contains("["))
                            {
                                //*INCLUDE Q3Dummy Q1
                                if (Regex.Match(abc[1].Trim(), "^[a-zA-Z0-9]+$").Success)
                                {
                                    if (listOfQuestionIdForDupliCheck.Contains(abc[1].Trim()))
                                        myAutoResponse.QId = abc[1].Trim();
                                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid QId " + abc[1].Trim());
                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid QId " + abc[1].Trim() + ", Must be started with Alpha");

                                myAutoResponse.LogicId = "1";

                                if (Regex.Match(abc[2].Trim(), "^[a-zA-Z0-9.]+$").Success)
                                {
                                    if (listOfQuestionIdForDupliCheck.Contains(abc[2].Trim().Split('.')[0]))
                                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid QId " + abc[2].Trim());
                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid QId " + abc[2].Trim() + ", Must be started with Alpha");
                            }
                            else
                            {
                                // get the QID
                                //*INCLUDE Q3Dummy [01;03;04;05]
                                if (Regex.Match(abc[1].Trim(), "^[a-zA-Z0-9]+$").Success)
                                {
                                    if (listOfQuestionIdForDupliCheck.Contains(abc[1].Trim()))
                                        myAutoResponse.QId = abc[1].Trim();
                                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid QId " + abc[1].Trim());
                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + abc[1].Trim() + ", Should be [Number;Number;Number]");

                                myAutoResponse.LogicId = "1";

                                // get the condition
                                //*INCLUDE Q3Dummy [01;03;04;05]
                                if (Regex.Match(abc[2].Trim(), @"^\[\d+(;\d+)*\]$").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + abc[2].Trim();
                                }

                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"^\[\d+(\sTO\s\d+)*\]$").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + abc[2].Trim();
                                }
                                //*INCLUDE Q3Dummy ASCRANKOf[Q2]
                                //*INCLUDE Q3Dummy DSCRANKOf[Q2]
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"ASCRANKOF\[[a-zA-Z]+[a-zA-Z0-9]+\]").Success ||
                                         Regex.Match(abc[2].Trim().ToUpper(), @"DSCRANKOF\[[a-zA-Z]+[a-zA-Z0-9]+\]").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + abc[2].Trim();
                                }
                                //else if (abc[2].Trim() == "DSCRANKOf[Q1AllSalse]")
                                //{
                                //    myAutoResponse.ThenValue = IncludeExclude + "["+abc[2].Trim()+"]";
                                //}
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"SPLITOF\[[a-zA-Z0-9]+[,:]+(,\d+)\]").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"RANDOMVALUEOF\[[a-zA-Z]+[a-zA-Z0-9]+(,\d+)\]").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                else if (abc[2].Trim().ToUpper().Contains("RANBETWEENOF"))
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"VALUEINDEXOF\[[a-zA-Z]+[a-zA-Z0-9]+(.\d+)\]").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"SUBSTROF\[[a-zA-Z]+[a-zA-Z0-9]+(.\d+)+(,\d+)+(,\d+)\]").Success ||
                                         Regex.Match(abc[2].Trim().ToUpper(), @"SUBSTROF\[[a-zA-Z]+[a-zA-Z0-9]+(,\d+)+(,\d+)\]").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"TYPEOF\[INTERVIEW]").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"LANGUAGEOF\[INTERVIEW]").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"NUMBEROF\[INTERVIEW]").Success ||
                                        Regex.Match(abc[2].Trim().ToUpper(), @"NUMBEROF\[INTERVIEW,[a-zA-Z]+[a-zA-Z0-9]]").Success ||
                                        Regex.Match(abc[2].Trim().ToUpper(), @"^NUMBEROF\[INTERVIEW,[A-Z][A-Z0-9]*,[A-Z][A-Z0-9]*\]$").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"DATEOF\[TODAY]").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"DAYOF\[TODAY]").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"TIMEOF\[NOW]").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                //*INCLUDE Q3Dummy HourOf[Now]
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"^HOUROF\[NOW\]$").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                //*INCLUDE DIFF TimeDiffOf[Q14.1,Q14.2]  (time from a to b; Qx, Qx.n or Qx.row.column)
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"^TIMEDIFFOF\[.*\]$").Success)
                                {
                                    string timeDiff = abc[2].Trim();
                                    string timeDiffArgs = timeDiff.Substring(timeDiff.IndexOf('[') + 1, timeDiff.LastIndexOf(']') - timeDiff.IndexOf('[') - 1);
                                    if (!CheckLogicalExp.IsValidDateDiffArgs(timeDiffArgs, listOfQuestionIdForDupliCheck))
                                        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid " + timeDiff + ", use TimeDiffOf[a,b] with two references (Qx, Qx.n or Qx.row.column) of questions defined before");
                                    else
                                        myAutoResponse.ThenValue = IncludeExclude + "[" + timeDiff + "]";
                                }
                                //*INCLUDE DIFF DateDiffOf[Q14,Q13]  (days of Q14 minus Q13; Qx, Qx.n or Qx.row.column)
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"^DATEDIFFOF\[.*\]$").Success)
                                {
                                    string dateDiff = abc[2].Trim();
                                    string dateDiffArgs = dateDiff.Substring(dateDiff.IndexOf('[') + 1, dateDiff.LastIndexOf(']') - dateDiff.IndexOf('[') - 1);
                                    if (IncludeExclude != "Include")
                                        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " DateDiffOf can only be used with *INCLUDE");
                                    else if (!CheckLogicalExp.IsValidDateDiffArgs(dateDiffArgs, listOfQuestionIdForDupliCheck))
                                        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid " + dateDiff + ", use DateDiffOf[a,b] with two references (Qx, Qx.n or Qx.row.column) of questions defined before");
                                    else
                                        myAutoResponse.ThenValue = "Include[DateDiffOf[" + dateDiffArgs.Replace(" ", "") + "]]";
                                }
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"VALUEINPOSITIONOF\[[a-zA-Z]+[a-zA-Z0-9]+(,\d+)\]").Success ||
                                        Regex.Match(abc[2].Trim().ToUpper(), @"VALUEINPOSITIONOF\[([-]\d+)+(,\d+)\]").Success ||
                                        Regex.Match(abc[2].Trim().ToUpper(), @"VALUEINPOSITIONOF\[(\d+)+(,\d+)\]").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"TOTALOF\[[a-zA-Z]+[a-zA-Z0-9]+\]").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"SUMOF\[[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?(,\d+)\]").Success ||
                                     Regex.Match(abc[2].Trim().ToUpper(), @"SUMOF\[(([a-zA-Z]+[a-zA-Z0-9]+(.\d+)?(,))+)+[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?\]").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"SUBTRACTOF\[[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?(,\d+)\]").Success ||
                                         Regex.Match(abc[2].Trim().ToUpper(), @"SUBTRACTOF\[[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?(,)+[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?\]").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"MULTIPLYOF\[[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?(,\d+)\]").Success ||
                                         Regex.Match(abc[2].Trim().ToUpper(), @"MULTIPLYOF\[[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?(,)+[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?\]").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"DIVIDEOF\[[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?(,\d+)\]").Success ||
                                         Regex.Match(abc[2].Trim().ToUpper(), @"DIVIDEOF\[[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?(,)+[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?\]").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"PANELINFOOF\[[a-zA-Z]+[a-zA-Z0-9]+(,\d+)\]").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"RESPPANELINFOOF\[NAME]").Success || Regex.Match(abc[2].Trim().ToUpper(), @"RESPPANELINFOOF\[MOBILE]").Success || Regex.Match(abc[2].Trim().ToUpper(), @"RESPPANELINFOOF\[ADDRESS]").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"POSTCODEVALUEOF\[[a-zA-Z]+[a-zA-Z.0-9]+(,\d+)\]").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"DISTANCEFROM\[[a-zA-Z]+[a-zA-Z0-9]+\]").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"DISTANCEBTNOF\[[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?(,\d+)\]").Success ||
                                     Regex.Match(abc[2].Trim().ToUpper(), @"DISTANCEBTNOF\[[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?(,)+[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?\]").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"USERIDOF\[INTERVIEW]").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"STRINGOF\[[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?(,\d+)\]").Success ||
                                     Regex.Match(abc[2].Trim().ToUpper(), @"STRINGOF\[[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?(,)+[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?\]").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"MAXVALUEOF\[[a-zA-Z]+[a-zA-Z0-9]+\]").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                else if (Regex.Match(abc[2].Trim().ToUpper(), @"MAXVALUEINDEXOF\[[a-zA-Z]+[a-zA-Z0-9]+\]").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + abc[2].Trim() + ", Should be [Number to Number]");

                            }
                        }
                        else if (abc.Length == 5)
                        {
                            // get the QID
                            //*INCLUDE Q3Dummy [01 to 05]
                            if (Regex.Match(abc[1].Trim(), "^[a-zA-Z0-9]+$").Success)
                            {
                                if (listOfQuestionIdForDupliCheck.Contains(abc[1].Trim()))
                                    myAutoResponse.QId = abc[1].Trim();
                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid QId " + abc[1].Trim());
                            }

                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + abc[1].Trim() + ", Should be [Number;Number;Number]");

                            myAutoResponse.LogicId = "1";

                            if (abc[2].Trim().Contains("["))
                            {   //*INCLUDE Q3Dummy [01 to 05]
                                string myExp = abc[2] + " " + abc[3] + " " + abc[4];
                                if (Regex.Match(myExp.Trim().ToUpper(), @"^\[\d+(\sTO\s\d+)*\]$").Success)
                                {
                                    myAutoResponse.ThenValue = IncludeExclude + myExp.Trim();
                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + myExp + ", Should be [Number to Number]");

                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + strline + ", Should be [Number to Number]");

                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + pqr[1].Trim() + ", *GOTO/*INCLUDE/*EXCLUDE");


                        listOfAutoResponseTemp.Add(myAutoResponse);

                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + pqr[1].Trim() + ", *GOTO/*INCLUDE/*EXCLUDE");

                }
                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid IF Statement " + strline + ", Format is *IF [Condition] SuccessExpression");


            }
            else if (strline.Trim().Split(' ')[0].ToUpper() == "*IF" && strline.ToUpper().Contains("REGULAREXPOF"))
            {
                //*IF [RegexOf[Q17Mojo.1]!=RegularExpOf[^[1-9]\d*$]] *MSG "Invalid buying price, Must be decimal Number"

                LogicalSyntax myLogicalSyntax;// = new LogicalSyntax();

                string[] pqrTemp = strline.Trim().Split('*');
                string[] pqr = new string[3];
                if (pqrTemp.Length == 3)
                {
                    pqr = pqrTemp;
                }
                else if (pqrTemp.Length == 4)
                {
                    pqr[0] = pqrTemp[0];
                    pqr[1] = pqrTemp[1] + "*" + pqrTemp[2];
                    pqr[2] = pqrTemp[3];

                }
                if (pqr.Length == 3)
                {
                    string[] mno = pqr[1].Split(' ');
                    //string ifCondition = pqr[1].Split(new Char[] { '[', ']' })[1];

                    string ifCondition = pqr[1].Substring(pqr[1].IndexOf('[') + 1);//pqr[1].Split(new Char[] { '[', ']' })[1];
                    ifCondition = ifCondition.Substring(0, ifCondition.LastIndexOf(']'));

                    // Check logical Expression
                    if (!checkLogicalExp.checkIfCondition(ifCondition, listOfQuestionIdForDupliCheck))
                        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + ifCondition);


                    if (pqr[2].Trim().Contains("MSG"))
                    {
                        myLogicalSyntax = new LogicalSyntax();
                        string[] xyz = pqr[2].Split('"');
                        if (xyz.Length != 3)
                        {
                            txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + pqr[2]);
                        }
                        else
                        {
                            //if (listOfQuestionIdForDupliCheck.Contains(xyz[1]))
                            //{
                            //if (Regex.Match(xyz[1].Trim(), "\"[^\"]*\"").Success)
                            //{
                            myLogicalSyntax.ThenValue = xyz[1];
                            myLogicalSyntax.QId = currentQuestion.QId;
                            myLogicalSyntax.LogicTypeId = "2";
                            myLogicalSyntax.IfCondition = ifCondition;

                            //Add in list
                            listOfLogicalSyntaxTemp.Add(myLogicalSyntax);
                            //}
                            //else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Question Id " + xyz[1].Trim() + " Question Id must be followed by a Alpha Char");

                            //}
                            //else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Question Id " + xyz[1]);

                        }
                    }
                }
            }
            return i;
        }

        private int prepareIncludeExclude(List<String> lines, int i, List<string> listOfQuestionIdForDupliCheck, List<AutoResponse> listOfAutoResponseTemp, TextWriter txtWriter, Dictionary<int, int> dicLine)
        {
            String strline = lines[i];
            AutoResponse myAutoResponse = new AutoResponse();

            String IncludeExclude = "";
            if (strline.Trim().Split(' ')[0].Trim().ToUpper() == "*INCLUDE")
                IncludeExclude = "Include";
            else
                IncludeExclude = "Exclude";


            string[] abc = strline.Trim().Split(' ');
            if (abc.Length != 3 && abc.Length != 5)
            {
                txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + strline);
            }
            else if (abc.Length == 3)
            {
                if (!abc[2].Trim().Contains("["))
                {
                    //*INCLUDE Q3Dummy Q1
                    if (Regex.Match(abc[1].Trim(), "^[a-zA-Z0-9]+$").Success)
                    {
                        if (listOfQuestionIdForDupliCheck.Contains(abc[1].Trim()))
                            myAutoResponse.QId = abc[1].Trim();
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid QId " + abc[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid QId " + abc[1].Trim() + ", Must be started with Alpha");

                    myAutoResponse.LogicId = "1";

                    if (Regex.Match(abc[2].Trim(), "^[a-zA-Z0-9.]+$").Success)
                    {
                        if (listOfQuestionIdForDupliCheck.Contains(abc[2].Trim().Split('.')[0]))
                            myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid QId " + abc[2].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid QId " + abc[2].Trim() + ", Must be started with Alpha");
                }
                else
                {
                    // get the QID
                    //*INCLUDE Q3Dummy [01;03;04;05]
                    if (Regex.Match(abc[1].Trim(), "^[a-zA-Z0-9]+$").Success)
                    {
                        if (listOfQuestionIdForDupliCheck.Contains(abc[1].Trim()))
                            myAutoResponse.QId = abc[1].Trim();
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid QId " + abc[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + abc[1].Trim() + ", Should be [Number;Number;Number]");

                    myAutoResponse.LogicId = "1";


                    // get the condition
                    //*INCLUDE Q3Dummy [01;03;04;05]
                    if (Regex.Match(abc[2].Trim(), @"^\[\d+(;\d+)*\]$").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + abc[2].Trim();
                    }
                    //*INCLUDE Q3Dummy [1 TO 5]
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"^\[\d+(\sTO\s\d+)*\]$").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + abc[2].Trim();
                    }
                    //*INCLUDE Q3Dummy ASCRANKOf[Q2]
                    //*INCLUDE Q3Dummy DSCRANKOf[Q2]
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"ASCRANKOF\[[a-zA-Z]+[a-zA-Z0-9]+\]").Success ||
                             Regex.Match(abc[2].Trim().ToUpper(), @"DSCRANKOF\[[a-zA-Z]+[a-zA-Z0-9]+\]").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    //else if (abc[2].Trim() == "DSCRANKOf[Q1AllSalse]")
                    //{
                    //    myAutoResponse.ThenValue = IncludeExclude + "["+abc[2].Trim()+"]";
                    //}
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"SPLITOF\[[a-zA-Z0-9]+[,:]+(,\d+)\]").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"RANDOMVALUEOF\[[a-zA-Z]+[a-zA-Z0-9]+(,\d+)\]").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    else if (abc[2].Trim().ToUpper().Contains("RANBETWEENOF"))
                    {
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"VALUEINDEXOF\[[a-zA-Z]+[a-zA-Z0-9]+(.\d+)\]").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"SUBSTROF\[[a-zA-Z]+[a-zA-Z0-9]+(.\d+)+(,\d+)+(,\d+)\]").Success ||
                             Regex.Match(abc[2].Trim().ToUpper(), @"SUBSTROF\[[a-zA-Z]+[a-zA-Z0-9]+(,\d+)+(,\d+)\]").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"TYPEOF\[INTERVIEW]").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"LANGUAGEOF\[INTERVIEW]").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"NUMBEROF\[INTERVIEW]").Success ||
                        Regex.Match(abc[2].Trim().ToUpper(), @"NUMBEROF\[INTERVIEW,[a-zA-Z]+[a-zA-Z0-9]]").Success ||
                        Regex.Match(abc[2].Trim().ToUpper(), @"^NUMBEROF\[INTERVIEW,[A-Z][A-Z0-9]*,[A-Z][A-Z0-9]*\]$").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"DATEOF\[TODAY]").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"DAYOF\[TODAY]").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"TIMEOF\[NOW]").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    //*INCLUDE Q3Dummy HourOf[Now]
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"^HOUROF\[NOW\]$").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    //*INCLUDE DIFF TimeDiffOf[Q14.1,Q14.2]  (time from a to b; Qx, Qx.n or Qx.row.column)
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"^TIMEDIFFOF\[.*\]$").Success)
                    {
                        string timeDiff = abc[2].Trim();
                        string timeDiffArgs = timeDiff.Substring(timeDiff.IndexOf('[') + 1, timeDiff.LastIndexOf(']') - timeDiff.IndexOf('[') - 1);
                        if (!CheckLogicalExp.IsValidDateDiffArgs(timeDiffArgs, listOfQuestionIdForDupliCheck))
                            txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid " + timeDiff + ", use TimeDiffOf[a,b] with two references (Qx, Qx.n or Qx.row.column) of questions defined before");
                        else
                            myAutoResponse.ThenValue = IncludeExclude + "[" + timeDiff + "]";
                    }
                    //*INCLUDE DIFF DateDiffOf[Q14,Q13]  (days of Q14 minus Q13; Qx, Qx.n or Qx.row.column)
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"^DATEDIFFOF\[.*\]$").Success)
                    {
                        string dateDiff = abc[2].Trim();
                        string dateDiffArgs = dateDiff.Substring(dateDiff.IndexOf('[') + 1, dateDiff.LastIndexOf(']') - dateDiff.IndexOf('[') - 1);
                        if (IncludeExclude != "Include")
                            txtWriter.WriteLine("Line : " + dicLine[i + 1] + " DateDiffOf can only be used with *INCLUDE");
                        else if (!CheckLogicalExp.IsValidDateDiffArgs(dateDiffArgs, listOfQuestionIdForDupliCheck))
                            txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid " + dateDiff + ", use DateDiffOf[a,b] with two references (Qx, Qx.n or Qx.row.column) of questions defined before");
                        else
                            myAutoResponse.ThenValue = "Include[DateDiffOf[" + dateDiffArgs.Replace(" ", "") + "]]";
                    }
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"VALUEINPOSITIONOF\[[a-zA-Z]+[a-zA-Z0-9]+(,\d+)\]").Success ||
                                        Regex.Match(abc[2].Trim().ToUpper(), @"VALUEINPOSITIONOF\[([-]\d+)+(,\d+)\]").Success ||
                                        Regex.Match(abc[2].Trim().ToUpper(), @"VALUEINPOSITIONOF\[(\d+)+(,\d+)\]").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"TOTALOF\[[a-zA-Z]+[a-zA-Z0-9]+\]").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"SUMOF\[[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?(,\d+)\]").Success ||
                         Regex.Match(abc[2].Trim().ToUpper(), @"SUMOF\[(([a-zA-Z]+[a-zA-Z0-9]+(.\d+)?(,))+)+[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?\]").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"SUBTRACTOF\[[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?(,\d+)\]").Success ||
                             Regex.Match(abc[2].Trim().ToUpper(), @"SUBTRACTOF\[[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?(,)+[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?\]").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"MULTIPLYOF\[[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?(,\d+)\]").Success ||
                             Regex.Match(abc[2].Trim().ToUpper(), @"MULTIPLYOF\[[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?(,)+[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?\]").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"DIVIDEOF\[[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?(,\d+)\]").Success ||
                             Regex.Match(abc[2].Trim().ToUpper(), @"DIVIDEOF\[[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?(,)+[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?\]").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"PANELINFOOF\[[a-zA-Z]+[a-zA-Z0-9]+(,\d+)\]").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"RESPPANELINFOOF\[NAME]").Success || Regex.Match(abc[2].Trim().ToUpper(), @"RESPPANELINFOOF\[MOBILE]").Success || Regex.Match(abc[2].Trim().ToUpper(), @"RESPPANELINFOOF\[ADDRESS]").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"POSTCODEVALUEOF\[[a-zA-Z]+[a-zA-Z.0-9]+(,\d+)\]").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"DISTANCEFROM\[[a-zA-Z]+[a-zA-Z0-9]+\]").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"DISTANCEBTNOF\[[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?(,\d+)\]").Success ||
                         Regex.Match(abc[2].Trim().ToUpper(), @"DISTANCEBTNOF\[[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?(,)+[a-zA-Z]+[a-zA-Z0-9]+(.\d+)?\]").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"SVRDATAOF\[\d+,[a-zA-Z0-9_.]+,[a-zA-Z0-9_.]+,[a-zA-Z0-9_.]+\]").Success)
                    {
                        //*INCLUDE VarName SvrDataOf[project_code,qid,fltQid,fltValue]
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"LCLDATAOF\[\d+,[a-zA-Z0-9_.]+,[a-zA-Z0-9_.]+,[a-zA-Z0-9_.]+\]").Success ||
                             Regex.Match(abc[2].Trim().ToUpper(), @"LCLDATAOF\[\d+,[a-zA-Z0-9_.]+\]").Success)
                    {
                        //*INCLUDE VarName LclDataOf[project_code,qid,fltQid,fltValue] or LclDataOf[project_code,qid]
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"MAXVALUEOF\[[a-zA-Z]+[a-zA-Z0-9]+\]").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    else if (Regex.Match(abc[2].Trim().ToUpper(), @"MAXVALUEINDEXOF\[[a-zA-Z]+[a-zA-Z0-9]+\]").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + "[" + abc[2].Trim() + "]";
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + abc[2].Trim() + ", Should be [Number to Number]");

                }
            }
            else if (abc.Length == 5)
            {
                //*INCLUDE Q3Dummy Q1
                if (Regex.Match(abc[1].Trim(), "^[a-zA-Z0-9]+$").Success)
                {
                    if (listOfQuestionIdForDupliCheck.Contains(abc[1].Trim()))
                        myAutoResponse.QId = abc[1].Trim();
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid QId " + abc[1].Trim());
                }
                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid QId " + abc[1].Trim() + ", Must be started with Alpha");

                myAutoResponse.LogicId = "1";

                if (abc[2].Trim().Contains("["))
                {   //*INCLUDE Q3Dummy [01 to 05]
                    string myExp = abc[2] + " " + abc[3] + " " + abc[4];
                    if (Regex.Match(myExp.Trim().ToUpper(), @"^\[\d+(\sTO\s\d+)*\]$").Success)
                    {
                        myAutoResponse.ThenValue = IncludeExclude + myExp.Trim();
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + myExp + ", Should be [Number to Number]");

                }
                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + strline + ", Should be [Number to Number]");

            }
            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + strline.Trim() + ", *GOTO/*INCLUDE/*EXCLUDE");

            listOfAutoResponseTemp.Add(myAutoResponse);

            return i;
        }

        private int prepareQuestion(List<String> lines, int i, List<string> listOfQuestionIdForDupliCheck, List<string> listOfGridListForDupliCheck, List<LogicalSyntax> listOfLogicalSyntaxTemp, List<Question> listOfQuestionTemp, Question currentQuestionTemp, Dictionary<String, List<AttributeMain>> dicQidVsAttributeListTemp, List<AttributeFilter> listOfAttributeFilterTemp, TextWriter txtWriter, Dictionary<int, int> dicLine)
        {
            bool isPanelList = false;        // *USELIST "Panel.<field>..." on this question
            bool hasPanelInclude = false;    // *INCLUDE [Panel,Field,Value] on the question line
            string panelFilterValue = "";    // compiled conditions, e.g. 5:U,3:Q:QArea
            int panelIncludeLine = 0;

            AttributeMain attributeMain1 = new AttributeMain();
            AttributeMain attributeMain2 = new AttributeMain();

            AttributeMain attributeMainFIName = new AttributeMain();
            AttributeMain attributeMainFICode = new AttributeMain();
            AttributeMain attributeMainFSName = new AttributeMain();
            AttributeMain attributeMainFSCode = new AttributeMain();
            AttributeMain attributeSingleDropDown = new AttributeMain();

            String strline = lines[i];

            bool hasDKCS = false;
            bool hasFIFS = false;
            bool hasSingleDropdown = false;

            Question myQuestion = new Question();
            AttributeFilter myAttributeFilter = new AttributeFilter();
            string[] word = strline.Split('*');
            int QTypeCounter = 0;
            List<string> listOfQuestionProperties = new List<string>();
            String currentGridListName = "";
            bool hasOptional = false;   // *OPTIONAL on the question line (QType 11 / 16)
            string maxVideoMinutes = null;   // *MAXTIME n on the question line (QType 11)
            String GridFilterQId = "";
            String GridFilterType = "";
            int qTypeForGridQid = 0;
            String qIdForGridQid = "";

            #region Question Properties
            for (int n = 1; n < word.Length; n++)
            {
                if (!listOfKeyWords.Contains(word[n].ToUpper().Trim().Split(' ')[0].Trim()))
                    txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid Token : " + word[n].ToUpper().Trim().Split(' ')[0].Trim());

                string myText = "*" + word[n];

                if (myText.ToUpper().Trim().Contains("*QUESTION"))
                {
                    qTypeForGridQid = 0;
                    //QID
                    string[] xyz = myText.Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        if (Regex.IsMatch(xyz[1].Trim(), "^[a-zA-Z0-9]+$"))
                        {
                            if (!listOfQuestionIdForDupliCheck.Contains(xyz[1].Trim()))
                            {
                                if (!listOfQuestionIdForReject.Contains(xyz[1].Trim().ToUpper()))
                                {
                                    qIdForGridQid = xyz[1].Trim();
                                    myQuestion.QId = xyz[1].Trim();
                                    listOfQuestionIdForDupliCheck.Add(xyz[1].Trim());
                                    _globalQIds.Add(xyz[1].Trim());

                                    //if (myQuestion.QId == "SQ21")
                                    //    MessageBox.Show("");
                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + xyz[1].Trim() + " should not be used as QId");
                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Duplicate QId " + xyz[1].Trim() + ", QId must be unique");
                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid QId " + xyz[1].Trim() + ", Must be started with Alpha");
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid QId syntax" + xyz[0].Trim() + ", Only Qid exist after *QUESTION");

                }
                //Question Type
                else if (myText.ToUpper().Trim().Contains("*IMGLIST"))
                {
                    // Image list (display only): attribute list like *SR/*MR, each attribute's image from *PICT "file"
                    myQuestion.QType = "21"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                }
                else if (myText.ToUpper().Trim().Contains("*SR") && !myText.ToUpper().Trim().Contains("*GRIDSR"))
                { myQuestion.QType = "1"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*MR") && !myText.ToUpper().Trim().Contains("*GRIDMR"))
                { myQuestion.QType = "2"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*OPEN") && !myText.ToUpper().Trim().Contains("*ALPHALIST"))
                { myQuestion.QType = "3"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*NUMBER") && !myText.ToUpper().Trim().Contains("*NUMBEROFRESPONSE"))
                { myQuestion.QType = "4"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*RANK"))
                { myQuestion.QType = "5"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*IMAGE") && !myText.ToUpper().Trim().Contains("*CAPTUREIMAGE"))
                {
                    myQuestion.QType = "6"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());

                    //string[] xy = word[n].Trim().Split(' ');
                    //if (xy.Length == 2)
                    //{
                    //    string[] xyz = xy[1].Split('"');
                    //    if (xyz.Length != 3)
                    //        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xyz[2]);
                    //    else
                    //        myQuestion.FilePath = xyz[1];

                    //}
                    //else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *IMAGE is invalid ");

                }
                else if (myText.ToUpper().Trim().Contains("*GRIDSR"))
                {
                    myQuestion.QType = "7"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                }
                else if (myText.ToUpper().Trim().Contains("*PSCALE"))
                {
                    myQuestion.QType = "32"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                }
                else if (myText.ToUpper().Trim().Contains("*NPS"))
                {
                    myQuestion.QType = "61"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                }
                else if (myText.ToUpper().Trim().Contains("*GRIDMR"))
                {
                    myQuestion.QType = "8"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                    qTypeForGridQid = 8;
                }
                else if (myText.ToUpper().Trim().Contains("*MEDIA"))
                { myQuestion.QType = "9"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*RECORDING"))
                { myQuestion.QType = "10"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*CAPTUREVIDEO"))
                { myQuestion.QType = "11"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*ALPHALIST"))
                { myQuestion.QType = "12"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*NUMLIST") && !myText.ToUpper().Trim().Contains("*NUMLISTTOTAL"))
                { myQuestion.QType = "13"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*DATE"))
                { myQuestion.QType = "14"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*TIMER"))
                {
                    // Countdown that locks Next; seconds from *DELAY n. Must come before *TIME, which also matches "*TIMER".
                    myQuestion.QType = "34"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                }
                else if (myText.ToUpper().Trim().Contains("*TIME"))
                { myQuestion.QType = "15"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*CAPTUREIMAGE"))
                { myQuestion.QType = "16"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*NUMLISTTOTAL"))
                { myQuestion.QType = "17"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*AUTOCOMPLETE") && !myText.ToUpper().Trim().Contains("*AUTOCOMPLETELIST") && !myText.ToUpper().Trim().Contains("*AUTOCOMPLETEANS"))
                {
                    myQuestion.QType = "22"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                    hasSingleDropdown = true;
                }
                else if (myText.ToUpper().Trim().Contains("*AUTOCOMPLETELIST"))
                {
                    myQuestion.QType = "22"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                    hasSingleDropdown = false;
                }
                else if (myText.ToUpper().Trim().Contains("*AUTOCOMPLETEANS"))
                { myQuestion.QType = "23"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*DROPDOWN") && !myText.ToUpper().Trim().Contains("*DROPDOWNLIST"))
                {
                    myQuestion.QType = "24"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                    hasSingleDropdown = true;
                }
                else if (myText.ToUpper().Trim().Contains("*DROPDOWNLIST"))
                { myQuestion.QType = "24"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*DRAGDROP"))
                { myQuestion.QType = "26"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*GRIDHYBRID"))
                {
                    // Grid with a number or text cell per column (column type from *NUMBER / *ALPHA on the grid list)
                    myQuestion.QType = "29"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                    qTypeForGridQid = 8;
                }
                else if (myText.ToUpper().Trim().Contains("*GRIDNUM"))
                {
                    myQuestion.QType = "27"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                    qTypeForGridQid = 8;
                }
                else if (myText.ToUpper().Trim().Contains("*GRIDALPHA"))
                {
                    myQuestion.QType = "28"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                    qTypeForGridQid = 8;
                }
                else if (myText.ToUpper().Trim().Contains("*MAXDIFF"))
                { myQuestion.QType = "40"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*GPS"))
                { myQuestion.QType = "41"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*FORM") && !myText.ToUpper().Trim().Contains("*SHOWASFORM"))
                {
                    myQuestion.QType = "48";
                    QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                }
                else if (myText.ToUpper().Trim().Contains("*INFO"))
                { myQuestion.QType = "49"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*END") && !myText.ToUpper().Trim().Contains("*ENDREC"))
                { myQuestion.QType = "50"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); hasEnd = true; }
                else if (myText.ToUpper().Trim().Contains("*TERMINATE"))
                { myQuestion.QType = "51"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); hasTerminate = true; }
                else if (myText.ToUpper().Trim().Contains("*FIFS"))
                {
                    myQuestion.QType = "60"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());

                    attributeMainFIName = new AttributeMain();
                    attributeMainFIName.QId = myQuestion.QId;
                    attributeMainFIName.AttributeEnglish = "FI Name";
                    attributeMainFIName.AttributeValue = "1";
                    attributeMainFIName.AttributeOrder = "1";
                    attributeMainFIName.LinkId1 = "3";
                    attributeMainFIName.ForceAndMsgOpt = "11";

                    attributeMainFICode = new AttributeMain();
                    attributeMainFICode.QId = myQuestion.QId;
                    attributeMainFICode.AttributeEnglish = "FI Code";
                    attributeMainFICode.AttributeValue = "2";
                    attributeMainFICode.AttributeOrder = "2";
                    attributeMainFICode.LinkId1 = "3";
                    attributeMainFICode.ForceAndMsgOpt = "11";

                    attributeMainFSName = new AttributeMain();
                    attributeMainFSName.QId = myQuestion.QId;
                    attributeMainFSName.AttributeEnglish = "FS Name";
                    //attributeMainFSName.AttributeEnglish = "FI Mobile No";
                    attributeMainFSName.AttributeValue = "3";
                    attributeMainFSName.AttributeOrder = "3";
                    attributeMainFSName.LinkId1 = "3";
                    attributeMainFSName.ForceAndMsgOpt = "11";

                    attributeMainFSCode = new AttributeMain();
                    attributeMainFSCode.QId = myQuestion.QId;
                    attributeMainFSCode.AttributeEnglish = "FS Code";
                    //attributeMainFSCode.AttributeEnglish = "FI Designation";
                    attributeMainFSCode.AttributeValue = "4";
                    attributeMainFSCode.AttributeOrder = "4";
                    attributeMainFSCode.LinkId1 = "3";
                    attributeMainFSCode.ForceAndMsgOpt = "11";

                    hasFIFS = true;
                }


                //else if (word[n].ToUpper().Trim().Contains(""))
                //    myQuestion.QType = "7";
                //else if (word[n].ToUpper().Trim().Contains(""))
                //    myQuestion.QType = "7";
                else if (myText.ToUpper().Trim().Contains("*RANDOM"))
                { myQuestion.HasRandomAttrib = "2"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*ROT") && !myText.ToUpper().Trim().Contains("*QROT") && !myText.ToUpper().Trim().Contains("*GROUPROT") && !myText.ToUpper().Trim().Contains("*OTPGROUPROT") && !myText.ToUpper().Trim().Contains("*OTPROTGROUP") && !myText.ToUpper().Trim().Contains("*OTPROTGROUPROT"))
                { myQuestion.HasRandomAttrib = "1"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                //Group Rot Not Option
                else if (myText.ToUpper().Trim().Contains("*OTPGROUPROT"))
                { myQuestion.HasRandomAttrib = "10"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                //Optioin Rot Not Group
                else if (myText.ToUpper().Trim().Contains("*OTPROTGROUP"))
                { myQuestion.HasRandomAttrib = "01"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                //Group Rot Option Rot
                else if (myText.ToUpper().Trim().Contains("*OTPROTGROUPROT"))
                { myQuestion.HasRandomAttrib = "11"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*FROT"))
                { myQuestion.HasRandomAttrib = "5"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }

                else if (myText.ToUpper().Trim().Contains("*QROT"))
                { myQuestion.HasRandomQntr = "1"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*GROUPROT") && !myText.ToUpper().Trim().Contains("*OTPGROUPROT") && !myText.ToUpper().Trim().Contains("*OTPROTGROUPROT"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success)
                            myQuestion.HasMessageLogic = xyz[1].Trim();
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *GROUPROT is invalid ");

                }
                else if (myText.ToUpper().Trim().Contains("*FONTSIZE"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success)
                            myQuestion.WrittenOEInPaper = xyz[1].Trim();
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *FONTSIZE is invalid ");

                }
                else if (myText.ToUpper().Trim() == "*OPTIONAL")
                {
                    // Capture image / video may be skipped: the app treats NoOfResponseMin = 0 as optional
                    listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                    if (!string.IsNullOrEmpty(myQuestion.NoOfResponseMin) && myQuestion.NoOfResponseMin != "0")
                        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " *OPTIONAL cannot be combined with *MIN " + myQuestion.NoOfResponseMin);
                    myQuestion.NoOfResponseMin = "0";
                    hasOptional = true;
                }
                else if (myText.ToUpper().Trim().Contains("*MIN"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success || Regex.Match(xyz[1].Trim(), @"^\d.+$").Success)
                            myQuestion.NoOfResponseMin = xyz[1].Trim();
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *MIN is invalid ");

                }
                else if (myText.ToUpper().Trim().StartsWith("*MAXTIME"))
                {
                    // Maximum video length in minutes for *CAPTUREVIDEO (e.g. 2 or 2.5), stored in
                    // NumberOfColumn. Must come before *MAX, which would also match "*MAXTIME".
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        decimal minutes;
                        if (Regex.IsMatch(xyz[1].Trim(), @"^\d+(\.\d+)?$")
                            && decimal.TryParse(xyz[1].Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out minutes)
                            && minutes > 0)
                            maxVideoMinutes = xyz[1].Trim();
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " *MAXTIME must be a positive number of minutes (e.g. 2 or 2.5) " + xyz[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *MAXTIME is invalid, use *MAXTIME 2 ");
                }
                else if (myText.ToUpper().Trim().Contains("*MAX") && !myText.ToUpper().Trim().Contains("*MAXDIFF"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success || Regex.Match(xyz[1].Trim(), @"^\d.+$").Success)
                            myQuestion.NoOfResponseMax = xyz[1].Trim();
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *MAX is invalid ");
                }
                else if (myText.ToUpper().Trim().Contains("*COLUMN"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success)
                            myQuestion.NumberOfColumn = xyz[1].Trim();
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *COLUMN is invalid ");
                }
                else if (myText.ToUpper().Trim().Contains("*IMGADJBY"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success)
                            myQuestion.HasMediaPath = xyz[1].Trim();
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *IMGADJ is invalid ");
                }
                else if (myText.ToUpper().Trim().Contains("*JUMPFOR"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success)
                            myQuestion.ResumeQntrJump = xyz[1].Trim();
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *JUMPFOR is invalid ");
                }
                else if (myText.ToUpper().Trim().Contains("*BLOCK"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success)
                            myQuestion.ResumeQntrJump = xyz[1].Trim();
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *BLOCK is invalid ");
                }
                else if (myText.ToUpper().Trim().Contains("*HORIZONTAL"))
                { myQuestion.NumberOfColumn = "2"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*TAKEONLYONE"))
                { myQuestion.NumberOfColumn = "4"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*DUMMY1"))
                { myQuestion.HasAutoResponse = "1"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*DUMMY2"))
                { myQuestion.HasAutoResponse = "2"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*DELAY"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success)
                        {
                            myQuestion.ShowInReport = xyz[1].Trim();
                            //listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());
                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *DELAY is invalid ");


                }
                else if (myText.ToUpper().Trim().Contains("*NOBACKBTN"))
                { myQuestion.DisplayBackButton = "1"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*NONEXTBTN"))
                { myQuestion.DisplayNextButton = "1"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*GROT"))
                { myQuestion.ForceToTakeOE = "1"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*GRANDOM"))
                { myQuestion.ForceToTakeOE = "2"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*ADDRESS1"))
                { myQuestion.DisplayJumpButton = "1"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*ADDRESS2"))
                { myQuestion.DisplayJumpButton = "2"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*ADDRESS3"))
                { myQuestion.DisplayJumpButton = "3"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*ADDRESS4"))
                { myQuestion.DisplayJumpButton = "4"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*TBC"))
                { myQuestion.DisplayJumpButton = "TBC"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*SHOWASFORM"))
                {
                    myQuestion.NumberOfColumn = "3"; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                }
                else if (myText.ToUpper().Trim().Contains("*SHOWASCARD"))
                {
                    myQuestion.NumberOfColumn = "4"; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                }
                else if (myText.ToUpper().Trim().Contains("*ADDSEARCH"))
                {
                    myQuestion.NumberOfColumn = "99"; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                }
                else if (myText.ToUpper().Trim().Contains("*DIRIMAGE"))
                {
                    myQuestion.WrittenOEInPaper = "1"; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                }
                else if (myText.ToUpper().Trim().Contains("*SHOWASNUMTEXT"))
                {
                    myQuestion.WrittenOEInPaper = "1"; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                }
                else if (myText.ToUpper().Trim().Contains("*INRLD"))
                {
                    myQuestion.ForceToTakeOE = "1"; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                }
                else if (myText.ToUpper().Trim().Contains("*PICT"))
                {
                    //myQuestion.QType = "6"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());

                    string[] xy = word[n].Trim().Split(' ');
                    if (xy.Length == 2)
                    {
                        string[] xyz = xy[1].Split('"');
                        if (xyz.Length != 3)
                            txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xyz[2]);
                        else
                            myQuestion.FilePath = xyz[1];

                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *PICT is invalid ");

                }
                else if (myText.ToUpper().Trim().Contains("*VIDEO"))
                {
                    //myQuestion.QType = "6"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());

                    string[] xy = word[n].Trim().Split(' ');
                    if (xy.Length == 2)
                    {
                        string[] xyz = xy[1].Split('"');
                        if (xyz.Length != 3)
                            txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xyz[2]);
                        else
                            myQuestion.FilePath = xyz[1];

                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *VIDEO is invalid ");

                }
                else if (myText.ToUpper().Trim().Contains("*QLABEL"))
                {
                    //myQuestion.QType = "6"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());

                    string[] xy = word[n].Trim().Split('"');
                    if (xy.Length == 3)
                    {
                        string[] xyz = xy[1].Split('"');
                        if (xyz.Length != 1)
                            txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax, Double Quatetion should not be here " + xyz[1]);
                        else
                            myQuestion.Comments = xyz[0];

                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *QLABEL is invalid, Double Quatetion should not be here ");

                }

                //************************************* Attribute Filter ***********************************************
                else if (myText.ToUpper().Replace(" ", "").Contains("*INCLUDE[PANEL,"))
                {
                    // *INCLUDE [Panel,Field,Value] or [Panel,F1,V1;F2,V2] : filter of a panel list.
                    // Kept until the *USELIST "Panel.<field>" line is read (it comes after the question text).
                    hasPanelInclude = true;
                    panelIncludeLine = dicLine[i + 1];
                    listOfQuestionProperties.Add("INCLUDE[PANEL");
                    panelFilterValue = this.preparePanelFilter(word[n].Trim(), myQuestion.QId, listOfQuestionIdForDupliCheck, panelIncludeLine, txtWriter);
                }
                else if (myText.ToUpper().Trim().Contains("*INCLUDE") && !myText.ToUpper().Trim().Contains("*INCLUDEGRIDLIST") && !myText.ToUpper().Trim().Contains("*INCLUDEBYORDER"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        string[] abc = xyz[1].Trim().Split(new Char[] { '[', ']' });
                        if (Regex.Match(abc[1].Trim(), "^[a-zA-Z0-9]+$").Success)
                        {
                            if (listOfQuestionIdForDupliCheck.Contains(abc[1].Trim()))
                            {
                                myAttributeFilter.ProjectId = projectInfoScript.ProjectCode;
                                myAttributeFilter.QId = myQuestion.QId;
                                myAttributeFilter.InheritedQId = abc[1].Trim();
                                myAttributeFilter.FilterType = "1";
                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid QId : " + abc[1].Trim());
                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " QId must be followed by Alpha Charecter " + abc[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *EXCLUDE is invalid ");
                }
                else if (myText.ToUpper().Trim().Contains("*INCLUDEBYORDER"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        string[] abc = xyz[1].Trim().Split(new Char[] { '[', ']' });
                        if (Regex.Match(abc[1].Trim(), "^[a-zA-Z0-9]+$").Success)
                        {
                            if (listOfQuestionIdForDupliCheck.Contains(abc[1].Trim()))
                            {
                                myAttributeFilter.ProjectId = projectInfoScript.ProjectCode;
                                myAttributeFilter.QId = myQuestion.QId;
                                myAttributeFilter.InheritedQId = abc[1].Trim();
                                myAttributeFilter.FilterType = "5";
                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid QId : " + abc[1].Trim());
                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " QId must be followed by Alpha Charecter " + abc[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *EXCLUDE is invalid ");
                }
                else if (myText.ToUpper().Trim().Contains("*EXCLUDE"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        string[] abc = xyz[1].Trim().Split(new Char[] { '[', ']' });
                        if (Regex.Match(abc[1].Trim(), "^[a-zA-Z0-9]+$").Success)
                        {
                            if (listOfQuestionIdForDupliCheck.Contains(abc[1].Trim()))
                            {
                                myAttributeFilter.ProjectId = projectInfoScript.ProjectCode;
                                myAttributeFilter.QId = myQuestion.QId;
                                myAttributeFilter.InheritedQId = abc[1].Trim();
                                myAttributeFilter.FilterType = "2";
                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid QId : " + abc[1].Trim());
                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " QId must be followed by Alpha Charecter " + abc[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *EXCLUDE is invalid ");
                }
                else if (myText.ToUpper().Trim().Contains("*USEGRIDLIST"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        string[] abc = xyz[1].Trim().Split(new Char[] { '\"' });

                        currentGridListName = abc[1].Trim();

                        if (Regex.Match(abc[1].Trim(), "^[a-zA-Z0-9]+$").Success)
                        {
                            if (listOfGridListForDupliCheck.Contains(abc[1].Trim()))
                            {
                                if (hasSingleDropdown == true)
                                {
                                    attributeSingleDropDown = new AttributeMain();
                                    attributeSingleDropDown.QId = myQuestion.QId;
                                    attributeSingleDropDown.AttributeEnglish = "";
                                    attributeSingleDropDown.AttributeValue = "1";
                                    attributeSingleDropDown.AttributeOrder = "1";
                                    attributeSingleDropDown.LinkId1 = "1";
                                    attributeSingleDropDown.LinkId2 = currentGridListName;
                                    attributeSingleDropDown.ForceAndMsgOpt = "11";
                                }
                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid GridListName : " + abc[1].Trim());
                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " GridList Name must be followed by Alpha Charecter " + abc[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *USEGRIDLIST is invalid ");
                }
                else if (myText.ToUpper().Trim().Contains("*INCLUDEGRIDLIST"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        string[] abc = xyz[1].Trim().Split(new Char[] { '[', ']' });
                        if (Regex.Match(abc[1].Trim(), "^[a-zA-Z0-9]+$").Success)
                        {
                            if (listOfQuestionIdForDupliCheck.Contains(abc[1].Trim()))
                            {
                                GridFilterQId = abc[1].Trim();
                                GridFilterType = "1";
                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid QId : " + abc[1].Trim());
                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " QId must be followed by Alpha Charecter " + abc[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *EXCLUDE is invalid ");

                }
                else if (myText.ToUpper().Trim().Contains("*DKCS"))
                {
                    string[] xyz = word[n].Trim().Split(new Char[] { '\"' });
                    if (xyz.Length == 5)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        //string[] abc = xyz[1].Trim().Split(new Char[] { '\"' });
                        if (xyz[1].Trim() != "")
                        {
                            if (Regex.Match(xyz[3].Trim(), @"^\d+$").Success)
                            {
                                hasDKCS = true;

                                attributeMain1 = new AttributeMain();
                                //attributeMain1.QId = currentQuestion.QId;
                                attributeMain1.QId = myQuestion.QId;
                                attributeMain1.AttributeEnglish = "";
                                attributeMain1.AttributeValue = "1";
                                attributeMain1.AttributeOrder = "1";
                                attributeMain1.MinValue = "5";

                                attributeMain2 = new AttributeMain();
                                //attributeMain2.QId = currentQuestion.QId;
                                attributeMain2.QId = myQuestion.QId;
                                attributeMain2.AttributeEnglish = xyz[1].Trim();
                                attributeMain2.AttributeValue = xyz[3].Trim();
                                attributeMain2.AttributeOrder = "2";
                                attributeMain2.IsExclusive = "1";



                                //Add the attribute list 
                                //dicQidVsAttributeList.Add(myQuestion.QId, listOfAttributeMain1);
                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Attribute code must be Number " + xyz[3].Trim());
                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Attribute Label missing " + xyz[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *DKCS is invalid ");
                }
                else if (myText.ToUpper().Trim().Contains("IF"))
                {
                    LogicalSyntax myLogicalSyntax = new LogicalSyntax();

                    //string ifCondition = word[n].Split(new Char[] { '[', ']' })[1];

                    string ifCondition = word[n].Substring(word[n].IndexOf('[') + 1);
                    ifCondition = ifCondition.Substring(0, ifCondition.LastIndexOf(']'));

                    // Check logical Expression
                    if (!checkLogicalExp.checkIfCondition(ifCondition, listOfQuestionIdForDupliCheck))
                        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + ifCondition);

                    myLogicalSyntax.ThenValue = myQuestion.QId;
                    myLogicalSyntax.QId = myQuestion.QId;
                    myLogicalSyntax.LogicTypeId = "4";
                    myLogicalSyntax.IfCondition = ifCondition;

                    //Add in list
                    listOfLogicalSyntaxTemp.Add(myLogicalSyntax);
                }
                //************************************* End of Attribute Filter ****************************************

            }
            #endregion

            //Check Question properties is duplicate or not

            var query = listOfQuestionProperties.GroupBy(x => x)
                  .Where(g => g.Count() > 1)
                  .Select(y => y.Key)
                  .ToList();

            if (query.Count > 0)
                txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Duplicate Token ");

            if (myQuestion.QType == null)
                txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Question Type must be exist ");

            string questionText = "";
            strline = lines[++i];
            bool getquestionText = false;
            while (!isAttribute(strline) && !strline.Substring(0, 1).Contains("*"))
            {
                int curlyLineNum; dicLine.TryGetValue(i + 1, out curlyLineNum);
                CheckCurlyReferences(strline, curlyLineNum, txtWriter);
                questionText = questionText + strline + "<br>";
                strline = lines[++i];
                getquestionText = true;
            }

            if (questionText == "")
                txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid Question Text : should not exist");
            myQuestion.QuestionEnglish = questionText;
            myQuestion.SilentRecording = silentRecording;

            //add question object to list
            listOfQuestionTemp.Add(myQuestion);
            currentQuestionTemp = myQuestion;


            //****************************************************this portion is for question attribute ********************************

            if (getquestionText == true && strline.Substring(0, 1).Contains("*"))
            {
                if (i < lines.Count - 1)
                    i--;
            }

            List<AttributeMain> listOfAttributeMain = new List<AttributeMain>();
            int index = 1;

            List<String> listOfAttributeValueForDupliCheck = new List<string>();
            List<String> listOfAttributeLabelForDupliCheck = new List<string>();

            if (hasDKCS == true)
            {
                listOfAttributeMain.Add(attributeMain1);
                listOfAttributeMain.Add(attributeMain2);
                hasDKCS = false;
            }

            if (hasFIFS == true)
            {
                listOfAttributeMain.Add(attributeMainFIName);
                listOfAttributeMain.Add(attributeMainFICode);
                listOfAttributeMain.Add(attributeMainFSName);
                listOfAttributeMain.Add(attributeMainFSCode);

                hasFIFS = false;
            }

            if (hasSingleDropdown == true)
            {
                listOfAttributeMain.Add(attributeSingleDropDown);
                hasSingleDropdown = false;
            }

            #region USEGRIDLIST
            //This is for single Dropdown

            #endregion

            #region USELIST



            if (strline.Split(' ')[0].ToUpper().Contains("*USELIST"))
            {
                string[] word1 = strline.Split(' ');
                if (word1.Length == 2)
                {
                    if (word1[1].Split('"').Length == 3)
                    {
                        if (isPanelListName(word1[1].Split('"')[1].Trim()))
                        {
                            // *USELIST "Panel.<field>[.<field>...]" : the app builds the options at runtime
                            // from T_PanelData. No option rows; one T_OptAttrbFilter marker row (FilterType 6).
                            isPanelList = true;
                            int panelLine = dicLine[((getquestionText && i < lines.Count - 1) ? i + 1 : i) + 1];
                            string[] panelFields = word1[1].Split('"')[1].Trim().Split('.');
                            List<string> panelFieldNos = new List<string>();

                            if (myQuestion.QType != "1")
                                txtWriter.WriteLine("Line : " + panelLine + " Panel list can only be used with a *SR question");
                            if (listOfAttributeMain.Count > 0)
                                txtWriter.WriteLine("Line : " + panelLine + " Panel list cannot be combined with *DKCS");
                            if (listOfQuestionProperties.Contains("INCLUDE") || listOfQuestionProperties.Contains("EXCLUDE") || listOfQuestionProperties.Contains("INCLUDEBYORDER"))
                                txtWriter.WriteLine("Line : " + panelLine + " Panel list cannot be combined with *INCLUDE / *EXCLUDE / *INCLUDEBYORDER [QId], use *INCLUDE [Panel,Field,Value]");

                            if (panelFields.Length < 2)
                                txtWriter.WriteLine("Line : " + panelLine + " Panel list needs at least one field, e.g. *USELIST \"Panel.OutletName\"");

                            for (int x = 1; x < panelFields.Length; x++)
                            {
                                int pdataNo;
                                if (panelFields[x].Trim() == "")
                                    txtWriter.WriteLine("Line : " + panelLine + " Panel list field name missing in " + word1[1]);
                                else if (!_panelDataLoaded)
                                    continue;   // no panel sheet: already reported once by PreparePanelData
                                else if (_panelFieldMap.TryGetValue(panelFields[x].Trim(), out pdataNo))
                                    panelFieldNos.Add(pdataNo.ToString());
                                else
                                    txtWriter.WriteLine("Line : " + panelLine + " Unknown panel field : " + panelFields[x].Trim());
                            }

                            myAttributeFilter.ProjectId = projectInfoScript.ProjectCode;
                            myAttributeFilter.QId = myQuestion.QId;
                            myAttributeFilter.InheritedQId = "PANEL";
                            myAttributeFilter.FilterType = "6";
                            myAttributeFilter.LabelTakenFrom = string.Join(".", panelFieldNos.ToArray());
                            myAttributeFilter.ExceptionalValue = hasPanelInclude ? panelFilterValue : "";

                            if (myQuestion.QId != null)
                                _panelQIds.Add(myQuestion.QId);

                            if (!hasPanelInclude)
                                _buildWarnings.Add("Warning : Line " + panelLine + " Question " + myQuestion.QId + " : panel list has no *INCLUDE [Panel,Field,Value] filter, every panel row becomes an option");
                            // Shell database column widths (the server table may cut longer values)
                            if (myAttributeFilter.LabelTakenFrom.Length > 20)
                                _buildWarnings.Add("Warning : Line " + panelLine + " Question " + myQuestion.QId + " : panel label fields \"" + myAttributeFilter.LabelTakenFrom + "\" are longer than 20 characters (LabelTakenFrom column width)");
                            if (myAttributeFilter.ExceptionalValue.Length > 50)
                                _buildWarnings.Add("Warning : Line " + panelLine + " Question " + myQuestion.QId + " : panel filter \"" + myAttributeFilter.ExceptionalValue + "\" is longer than 50 characters (ExceptionalValue column width)");
                        }
                        else if (dicListNameVsList.ContainsKey(word1[1].Split('"')[1].Trim()))
                        {
                            if (dicListNameVsList.ContainsKey(word1[1].Split('"')[1].Trim()))
                            {
                                List<AttributeMain> listOfAttributeTemp = new List<AttributeMain>(dicListNameVsList[word1[1].Split('"')[1].Trim()]);

                                if (myQuestion.QType == "7" || myQuestion.QType == "26" || myQuestion.QType == "32" || myQuestion.QType == "40" || myQuestion.QType == "61")
                                {
                                    if (currentGridListName != "")
                                    {
                                        for (int x = 0; x < listOfAttributeTemp.Count; x++)
                                        {


                                            AttributeMain myAttributeMain = new AttributeMain();
                                            //myAttributeMain = listOfAttributeTemp[x];
                                            myAttributeMain.ProjectId = listOfAttributeTemp[x].ProjectId;
                                            myAttributeMain.QId = listOfAttributeTemp[x].QId;
                                            myAttributeMain.AttributeEnglish = listOfAttributeTemp[x].AttributeEnglish;
                                            myAttributeMain.AttributeBengali = listOfAttributeTemp[x].AttributeBengali;
                                            myAttributeMain.AttributeValue = listOfAttributeTemp[x].AttributeValue;
                                            myAttributeMain.AttributeOrder = listOfAttributeTemp[x].AttributeOrder;
                                            myAttributeMain.TakeOpenended = listOfAttributeTemp[x].TakeOpenended;
                                            myAttributeMain.IsExclusive = listOfAttributeTemp[x].IsExclusive;
                                            myAttributeMain.LinkId1 = listOfAttributeTemp[x].LinkId1;
                                            myAttributeMain.LinkId2 = listOfAttributeTemp[x].LinkId2;
                                            myAttributeMain.MinValue = listOfAttributeTemp[x].MinValue;
                                            myAttributeMain.MaxValue = listOfAttributeTemp[x].MaxValue;
                                            myAttributeMain.ForceAndMsgOpt = listOfAttributeTemp[x].ForceAndMsgOpt;
                                            myAttributeMain.GroupName = listOfAttributeTemp[x].GroupName;
                                            myAttributeMain.FilterQid = listOfAttributeTemp[x].FilterQid;
                                            myAttributeMain.FilterType = listOfAttributeTemp[x].FilterType;
                                            myAttributeMain.ExcepValue = listOfAttributeTemp[x].ExcepValue;
                                            myAttributeMain.Comments = listOfAttributeTemp[x].Comments;
                                            myAttributeMain.AttributeLang3 = listOfAttributeTemp[x].AttributeLang3;
                                            myAttributeMain.AttributeLang4 = listOfAttributeTemp[x].AttributeLang4;
                                            myAttributeMain.AttributeLang5 = listOfAttributeTemp[x].AttributeLang5;
                                            myAttributeMain.AttributeLang6 = listOfAttributeTemp[x].AttributeLang6;
                                            myAttributeMain.AttributeLang7 = listOfAttributeTemp[x].AttributeLang7;
                                            myAttributeMain.AttributeLang8 = listOfAttributeTemp[x].AttributeLang8;
                                            myAttributeMain.AttributeLang9 = listOfAttributeTemp[x].AttributeLang9;
                                            myAttributeMain.AttributeLang10 = listOfAttributeTemp[x].AttributeLang10;


                                            listOfAttributeMain.Add(myAttributeMain);
                                            listOfAttributeMain[x].LinkId1 = "1";
                                            listOfAttributeMain[x].LinkId2 = currentGridListName;

                                            listOfAttributeMain[x].FilterQid = GridFilterQId;
                                            listOfAttributeMain[x].FilterType = GridFilterType;

                                            index++;

                                        }
                                    }
                                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " List unavailable");

                                }
                                else if (myQuestion.QType == "8")
                                {
                                    if (currentGridListName != "")
                                    {
                                        for (int x = 0; x < listOfAttributeTemp.Count; x++)
                                        {
                                            AttributeMain myAttributeMain = new AttributeMain();
                                            //myAttributeMain = listOfAttributeTemp[x];
                                            myAttributeMain.ProjectId = listOfAttributeTemp[x].ProjectId;
                                            myAttributeMain.QId = listOfAttributeTemp[x].QId;
                                            myAttributeMain.AttributeEnglish = listOfAttributeTemp[x].AttributeEnglish;
                                            myAttributeMain.AttributeBengali = listOfAttributeTemp[x].AttributeBengali;
                                            myAttributeMain.AttributeValue = listOfAttributeTemp[x].AttributeValue;
                                            myAttributeMain.AttributeOrder = listOfAttributeTemp[x].AttributeOrder;
                                            myAttributeMain.TakeOpenended = listOfAttributeTemp[x].TakeOpenended;
                                            myAttributeMain.IsExclusive = listOfAttributeTemp[x].IsExclusive;
                                            myAttributeMain.LinkId1 = listOfAttributeTemp[x].LinkId1;
                                            myAttributeMain.LinkId2 = listOfAttributeTemp[x].LinkId2;
                                            myAttributeMain.MinValue = listOfAttributeTemp[x].MinValue;
                                            myAttributeMain.MaxValue = listOfAttributeTemp[x].MaxValue;
                                            myAttributeMain.ForceAndMsgOpt = listOfAttributeTemp[x].ForceAndMsgOpt;
                                            myAttributeMain.GroupName = listOfAttributeTemp[x].GroupName;
                                            myAttributeMain.FilterQid = listOfAttributeTemp[x].FilterQid;
                                            myAttributeMain.FilterType = listOfAttributeTemp[x].FilterType;
                                            myAttributeMain.ExcepValue = listOfAttributeTemp[x].ExcepValue;
                                            myAttributeMain.Comments = listOfAttributeTemp[x].Comments;
                                            myAttributeMain.AttributeLang3 = listOfAttributeTemp[x].AttributeLang3;
                                            myAttributeMain.AttributeLang4 = listOfAttributeTemp[x].AttributeLang4;
                                            myAttributeMain.AttributeLang5 = listOfAttributeTemp[x].AttributeLang5;
                                            myAttributeMain.AttributeLang6 = listOfAttributeTemp[x].AttributeLang6;
                                            myAttributeMain.AttributeLang7 = listOfAttributeTemp[x].AttributeLang7;
                                            myAttributeMain.AttributeLang8 = listOfAttributeTemp[x].AttributeLang8;
                                            myAttributeMain.AttributeLang9 = listOfAttributeTemp[x].AttributeLang9;
                                            myAttributeMain.AttributeLang10 = listOfAttributeTemp[x].AttributeLang10;

                                            listOfAttributeMain.Add(myAttributeMain);
                                            listOfAttributeMain[x].LinkId1 = "2";
                                            listOfAttributeMain[x].LinkId2 = currentGridListName;

                                            listOfAttributeMain[x].FilterQid = GridFilterQId;
                                            listOfAttributeMain[x].FilterType = GridFilterType;

                                            index++;
                                        }
                                    }
                                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " List unavailable");


                                }
                                else if (myQuestion.QType == "22")
                                {
                                    if (currentGridListName != "")
                                    {
                                        for (int x = 0; x < listOfAttributeTemp.Count; x++)
                                        {
                                            AttributeMain myAttributeMain = new AttributeMain();
                                            //myAttributeMain = listOfAttributeTemp[x];
                                            myAttributeMain.ProjectId = listOfAttributeTemp[x].ProjectId;
                                            myAttributeMain.QId = listOfAttributeTemp[x].QId;
                                            myAttributeMain.AttributeEnglish = listOfAttributeTemp[x].AttributeEnglish;
                                            myAttributeMain.AttributeBengali = listOfAttributeTemp[x].AttributeBengali;
                                            myAttributeMain.AttributeValue = listOfAttributeTemp[x].AttributeValue;
                                            myAttributeMain.AttributeOrder = listOfAttributeTemp[x].AttributeOrder;
                                            myAttributeMain.TakeOpenended = listOfAttributeTemp[x].TakeOpenended;
                                            myAttributeMain.IsExclusive = listOfAttributeTemp[x].IsExclusive;
                                            myAttributeMain.LinkId1 = listOfAttributeTemp[x].LinkId1;
                                            myAttributeMain.LinkId2 = listOfAttributeTemp[x].LinkId2;
                                            myAttributeMain.MinValue = listOfAttributeTemp[x].MinValue;
                                            myAttributeMain.MaxValue = listOfAttributeTemp[x].MaxValue;
                                            myAttributeMain.ForceAndMsgOpt = listOfAttributeTemp[x].ForceAndMsgOpt;
                                            myAttributeMain.GroupName = listOfAttributeTemp[x].GroupName;
                                            myAttributeMain.FilterQid = listOfAttributeTemp[x].FilterQid;
                                            myAttributeMain.FilterType = listOfAttributeTemp[x].FilterType;
                                            myAttributeMain.ExcepValue = listOfAttributeTemp[x].ExcepValue;
                                            myAttributeMain.Comments = listOfAttributeTemp[x].Comments;
                                            myAttributeMain.AttributeLang3 = listOfAttributeTemp[x].AttributeLang3;
                                            myAttributeMain.AttributeLang4 = listOfAttributeTemp[x].AttributeLang4;
                                            myAttributeMain.AttributeLang5 = listOfAttributeTemp[x].AttributeLang5;
                                            myAttributeMain.AttributeLang6 = listOfAttributeTemp[x].AttributeLang6;
                                            myAttributeMain.AttributeLang7 = listOfAttributeTemp[x].AttributeLang7;
                                            myAttributeMain.AttributeLang8 = listOfAttributeTemp[x].AttributeLang8;
                                            myAttributeMain.AttributeLang9 = listOfAttributeTemp[x].AttributeLang9;
                                            myAttributeMain.AttributeLang10 = listOfAttributeTemp[x].AttributeLang10;

                                            listOfAttributeMain.Add(myAttributeMain);
                                            listOfAttributeMain[x].LinkId1 = "22";
                                            listOfAttributeMain[x].LinkId2 = currentGridListName;

                                            listOfAttributeMain[x].FilterQid = GridFilterQId;
                                            listOfAttributeMain[x].FilterType = GridFilterType;

                                            index++;
                                        }
                                    }
                                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " List unavailable");
                                }
                                else if (myQuestion.QType == "27" || myQuestion.QType == "28" || myQuestion.QType == "29")
                                {
                                    if (currentGridListName != "")
                                    {
                                        for (int x = 0; x < listOfAttributeTemp.Count; x++)
                                        {
                                            AttributeMain myAttributeMain = new AttributeMain();
                                            //myAttributeMain = listOfAttributeTemp[x];
                                            myAttributeMain.ProjectId = listOfAttributeTemp[x].ProjectId;
                                            myAttributeMain.QId = listOfAttributeTemp[x].QId;
                                            myAttributeMain.AttributeEnglish = listOfAttributeTemp[x].AttributeEnglish;
                                            myAttributeMain.AttributeBengali = listOfAttributeTemp[x].AttributeBengali;
                                            myAttributeMain.AttributeValue = listOfAttributeTemp[x].AttributeValue;
                                            myAttributeMain.AttributeOrder = listOfAttributeTemp[x].AttributeOrder;
                                            myAttributeMain.TakeOpenended = listOfAttributeTemp[x].TakeOpenended;
                                            myAttributeMain.IsExclusive = listOfAttributeTemp[x].IsExclusive;
                                            myAttributeMain.LinkId1 = listOfAttributeTemp[x].LinkId1;
                                            myAttributeMain.LinkId2 = listOfAttributeTemp[x].LinkId2;
                                            myAttributeMain.MinValue = listOfAttributeTemp[x].MinValue;
                                            myAttributeMain.MaxValue = listOfAttributeTemp[x].MaxValue;
                                            myAttributeMain.ForceAndMsgOpt = listOfAttributeTemp[x].ForceAndMsgOpt;
                                            myAttributeMain.GroupName = listOfAttributeTemp[x].GroupName;
                                            myAttributeMain.FilterQid = listOfAttributeTemp[x].FilterQid;
                                            myAttributeMain.FilterType = listOfAttributeTemp[x].FilterType;
                                            myAttributeMain.ExcepValue = listOfAttributeTemp[x].ExcepValue;
                                            myAttributeMain.Comments = listOfAttributeTemp[x].Comments;
                                            myAttributeMain.AttributeLang3 = listOfAttributeTemp[x].AttributeLang3;
                                            myAttributeMain.AttributeLang4 = listOfAttributeTemp[x].AttributeLang4;
                                            myAttributeMain.AttributeLang5 = listOfAttributeTemp[x].AttributeLang5;
                                            myAttributeMain.AttributeLang6 = listOfAttributeTemp[x].AttributeLang6;
                                            myAttributeMain.AttributeLang7 = listOfAttributeTemp[x].AttributeLang7;
                                            myAttributeMain.AttributeLang8 = listOfAttributeTemp[x].AttributeLang8;
                                            myAttributeMain.AttributeLang9 = listOfAttributeTemp[x].AttributeLang9;
                                            myAttributeMain.AttributeLang10 = listOfAttributeTemp[x].AttributeLang10;

                                            // Grid number/text rows: the app reads the row image from Comments,
                                            // ForceAndMsgOpt only means mandatory (11)
                                            if (!string.IsNullOrEmpty(myAttributeMain.ForceAndMsgOpt) && myAttributeMain.ForceAndMsgOpt != "11")
                                            {
                                                myAttributeMain.Comments = myAttributeMain.ForceAndMsgOpt;
                                                myAttributeMain.ForceAndMsgOpt = "";
                                            }

                                            listOfAttributeMain.Add(myAttributeMain);
                                            listOfAttributeMain[x].LinkId1 = myQuestion.QType;
                                            listOfAttributeMain[x].LinkId2 = currentGridListName;

                                            listOfAttributeMain[x].FilterQid = GridFilterQId;
                                            listOfAttributeMain[x].FilterType = GridFilterType;

                                            index++;
                                        }
                                    }
                                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " List unavailable");
                                }
                                else
                                {
                                    //Start pronab added
                                    for (int x = 0; x < listOfAttributeTemp.Count; x++)
                                    {
                                        if (listOfAttributeTemp[x].AttributeEnglish != null)
                                        {
                                            if (!listOfAttributeTemp[x].AttributeEnglish.Contains("*"))
                                            {
                                                listOfAttributeMain.Add(listOfAttributeTemp[x]);
                                                index++;
                                            }
                                            else
                                            {
                                                AttributeMain attributeMain = new AttributeMain();
                                                //*********** If grid attribute has property ********************

                                                #region Attribute Properties
                                                string[] myKey = listOfAttributeTemp[x].AttributeEnglish.Split('*');

                                                attributeMain.AttributeEnglish = myKey[0].Trim();
                                                attributeMain.AttributeValue = listOfAttributeTemp[x].AttributeValue;
                                                attributeMain.AttributeOrder = listOfAttributeTemp[x].AttributeOrder;

                                                for (int n = 1; n < myKey.Length; n++)
                                                {
                                                    if (("*" + myKey[n]).ToUpper().Trim().Contains("*MIN") || ("*" + myKey[n]).ToUpper().Trim().Contains("*MAX") || myKey[n].ToUpper().Trim().Contains("USEGRIDLIST"))
                                                    {
                                                        if (!listOfKeyWords.Contains(myKey[n].ToUpper().Trim().Split(' ')[0]))
                                                            txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid token " + myKey[n].ToUpper().Trim());

                                                        if (("*" + myKey[n]).ToUpper().Trim().Contains("*MIN"))
                                                        {
                                                            string[] xyz = myKey[n].Split(' ');
                                                            if (xyz.Length >= 2)
                                                            {
                                                                if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success || Regex.Match(xyz[1].Trim(), @"^\d.+$").Success)
                                                                    attributeMain.MinValue = xyz[1].Trim();
                                                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                                                            }
                                                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *MIN is invalid ");
                                                        }
                                                        else if (("*" + myKey[n]).ToUpper().Trim().Contains("*MAX"))
                                                        {
                                                            string[] xyz = myKey[n].Split(' ');
                                                            if (xyz.Length >= 2)
                                                            {
                                                                if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success || Regex.Match(xyz[1].Trim(), @"^\d.+$").Success)
                                                                    attributeMain.MaxValue = xyz[1].Trim();
                                                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                                                            }
                                                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *Max is invalid ");
                                                        }
                                                    }
                                                    else if (myKey[n].ToUpper().Trim().Contains("PICT"))
                                                    {
                                                        string[] xy = myKey[n].Trim().Split(' ');
                                                        if (xy.Length == 2)
                                                        {
                                                            listOfQuestionProperties.Add(xy[0].ToUpper().Trim());

                                                            string[] xyz = xy[1].Split('"');
                                                            if (xyz.Length != 3)
                                                                txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xy[2]);
                                                            else
                                                            {
                                                                if (myQuestion.QType == "17" || myQuestion.QType == "12" || myQuestion.QType == "13" || myQuestion.QType == "27" || myQuestion.QType == "28" || myQuestion.QType == "29")
                                                                    attributeMain.Comments = xyz[1].Trim();
                                                                else
                                                                    attributeMain.ForceAndMsgOpt = xyz[1].Trim();
                                                            }
                                                        }
                                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *PICT is invalid ");

                                                    }
                                                    else if (myKey[n].ToUpper().Trim().Contains("VIDEO"))
                                                    {
                                                        string[] xy = myKey[n].Trim().Split(' ');
                                                        if (xy.Length == 2)
                                                        {
                                                            listOfQuestionProperties.Add(xy[0].ToUpper().Trim());

                                                            string[] xyz = xy[1].Split('"');
                                                            if (xyz.Length != 3)
                                                                txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xy[2]);
                                                            else
                                                                attributeMain.ForceAndMsgOpt = xyz[1].Trim();
                                                        }
                                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *VIDEO is invalid ");

                                                    }
                                                    else
                                                    {
                                                        if (!listOfKeyWords.Contains(myKey[n].ToUpper().Trim()))
                                                            txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid token " + myKey[n].ToUpper().Trim());

                                                        if (myKey[n].ToUpper().Trim().Contains("OPEN"))
                                                        {
                                                            attributeMain.TakeOpenended = "1";
                                                            if (myQuestion.QType == "48") txtWriter.WriteLine("Line : " + dicLine[i + 1] + " OPEN Should not be exist for Form attribute");
                                                        }
                                                        else if (myKey[n].ToUpper().Trim().Contains("NMUL"))
                                                        {
                                                            attributeMain.IsExclusive = "1";
                                                            if (myQuestion.QType == "48") txtWriter.WriteLine("Line : " + dicLine[i + 1] + " NMUL Should not be exist for Form attribute");

                                                        }
                                                        else if (myKey[n].ToUpper().Trim().Contains("MANDATORY"))
                                                            attributeMain.ForceAndMsgOpt = "11";
                                                        else if (myKey[n].ToUpper().Trim().Contains("NOCON"))
                                                        {
                                                            if (attributeMain.IsExclusive == "" || attributeMain.IsExclusive == null)
                                                                attributeMain.IsExclusive = "2";

                                                            if (myAttributeFilter.ExceptionalValue == null)
                                                                myAttributeFilter.ExceptionalValue = "";

                                                            myAttributeFilter.ExceptionalValue = myAttributeFilter.ExceptionalValue + attributeMain.AttributeValue + ",";

                                                            if (myQuestion.QType == "48") txtWriter.WriteLine("Line : " + dicLine[i + 1] + " NOCON Should not be exist for Form attribute");
                                                        }
                                                        else if (myKey[n].ToUpper().Trim().Contains("SR"))
                                                            attributeMain.LinkId1 = "1";
                                                        else if (myKey[n].ToUpper().Trim().Contains("MR"))
                                                            attributeMain.LinkId1 = "2";
                                                        else if (myKey[n].ToUpper().Trim().Contains("ALPHA"))
                                                            attributeMain.LinkId1 = "3";
                                                        else if (myKey[n].ToUpper().Trim().Contains("NUMBER"))
                                                            attributeMain.LinkId1 = "4";
                                                        else if (myKey[n].ToUpper().Trim().Contains("DATE"))
                                                            attributeMain.LinkId1 = "14";
                                                        else if (myKey[n].ToUpper().Trim().Contains("TIMER"))
                                                            txtWriter.WriteLine("Line : " + dicLine[i + 1] + " *TIMER is a question type, it cannot be used on an attribute");
                                                        else if (myKey[n].ToUpper().Trim().Contains("TIME"))
                                                            attributeMain.LinkId1 = "15";
                                                        else if (myKey[n].ToUpper().Trim().Contains("AUTOCOMPLETE"))
                                                            attributeMain.LinkId1 = "22";
                                                        else if (myKey[n].ToUpper().Trim().Contains("DROPDOWN"))
                                                            attributeMain.LinkId1 = "24";

                                                    }
                                                }
                                                #endregion

                                                listOfAttributeMain.Add(attributeMain);


                                                index++;

                                            }
                                        }
                                        //End pronab added
                                    }
                                }


                                //listOfAttributeMain = dicQidVsAttributeList[word1[1].Split('"')[1].Trim()];
                                //index = listOfAttributeMain.Count + 1;
                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Duplicate Attribute list name/Qid" + word1[1].Split('"')[1].Trim());

                            for (int x = 0; x < listOfAttributeMain.Count; x++)
                            {
                                listOfAttributeValueForDupliCheck.Add(listOfAttributeMain[x].AttributeValue);
                                listOfAttributeLabelForDupliCheck.Add(listOfAttributeMain[x].AttributeEnglish);
                            }

                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid use list name" + word1[1].Split('"')[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for use list is wrong" + word1[1].Split('"')[1].Trim());
                }
                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for use list is wrong" + word1[1].Split('"')[1].Trim());

                if (getquestionText) i++;
                if (i + 1 < lines.Count)
                {
                    strline = lines[++i];

                    // A panel list is the only attribute line of its question
                    if (isPanelList && (isAttribute(strline) || strline.Split(' ')[0].ToUpper().Contains("*USELIST")))
                        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " No attribute line is allowed after *USELIST \"Panel...\" : " + strline);
                }

            }
            #endregion

            #region Attribute with :
            if (isAttribute(strline))
            {
                while (!strline.Trim().Substring(0, 1).Contains("*"))
                {

                    //if (strline.Contains(":") && strline.Split(':').Length == 2)
                    if (strline.Contains(":"))
                    {
                        AttributeMain attributeMain = new AttributeMain();
                        String[] myWord = strline.Split(':');

                        if (Regex.Match(myWord[0].Trim(), @"^\d+$").Success)
                        {
                            if (!listOfAttributeValueForDupliCheck.Contains(myWord[0].Trim()))
                            {
                                attributeMain.AttributeValue = myWord[0].Trim();
                                attributeMain.AttributeOrder = myWord[0].Trim(); //index.ToString();
                                index++;

                                //Add value in list
                                listOfAttributeValueForDupliCheck.Add(myWord[0].Trim());
                                //ismile
                                //Add qid with value label for grid attribute condition
                                if (qTypeForGridQid == 8)
                                    listOfQuestionIdForDupliCheck.Add(qIdForGridQid + "_" + myWord[0].Trim());


                            }//else {Error Message}

                        }//else {Error Message}
                        string mylabel = strline.Substring(strline.IndexOf(":", 0) + 1);

                        if (myQuestion.QType == "48")
                        {
                            if (mylabel.Contains("*SR") & !mylabel.Contains("*USEGRIDLIST")) txtWriter.WriteLine("Line : " + dicLine[i + 1] + " USEGRIDLIST must be exist for Form attribute");
                            if (mylabel.Contains("*MR") & !mylabel.Contains("*USEGRIDLIST")) txtWriter.WriteLine("Line : " + dicLine[i + 1] + " USEGRIDLIST must be exist for Form attribute");
                            if (mylabel.Contains("*DROPDOWN") & !mylabel.Contains("*USEGRIDLIST")) txtWriter.WriteLine("Line : " + dicLine[i + 1] + " USEGRIDLIST must be exist for Form attribute");
                            if (mylabel.Contains("*AUTOCOMPLETE") & !mylabel.Contains("*USEGRIDLIST")) txtWriter.WriteLine("Line : " + dicLine[i + 1] + " USEGRIDLIST must be exist for Form attribute");
                            if (mylabel.ToUpper().Contains("*DELAY")) txtWriter.WriteLine("Line : " + dicLine[i + 1] + " *DELAY cannot be used on a Form attribute, put it on the *QUESTION line");
                            //if (mylabel.Contains("*NUMBER") & !mylabel.Contains("*MIN")) txtWriter.WriteLine("Line : " + dicLine[i + 1] + " MIN must be exist for Form attribute");
                            //if (mylabel.Contains("*NUMBER") & !mylabel.Contains("*MAX")) txtWriter.WriteLine("Line : " + dicLine[i + 1] + " MAX must be exist for Form attribute");
                        }

                        if (myQuestion.QType == "32")
                        {
                            if (!mylabel.Contains("*SR")) txtWriter.WriteLine("Line : " + dicLine[i + 1] + " SR must be exist for PSCALE attribute");
                            if (!mylabel.Contains("*USEGRIDLIST")) txtWriter.WriteLine("Line : " + dicLine[i + 1] + " USEGRIDLIST must be exist for PSCALE attribute");
                        }


                        if (!mylabel.Contains("*"))
                        {
                            //if (!listOfAttributeLabelForDupliCheck.Contains(myWord[1].Trim().ToUpper()))
                            //{

                            if (myQuestion.QType == "48")
                            {
                                txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Form attribute must have a type");
                            }


                            attributeMain.AttributeEnglish = mylabel.Trim();

                            if (myQuestion.QType == "7" || myQuestion.QType == "22" || myQuestion.QType == "24" || myQuestion.QType == "26" || myQuestion.QType == "40" || myQuestion.QType == "61")
                            {
                                if (currentGridListName != "")
                                {

                                    attributeMain.LinkId1 = "1";
                                    attributeMain.LinkId2 = currentGridListName;

                                    attributeMain.FilterQid = GridFilterQId;
                                    attributeMain.FilterType = GridFilterType;

                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + "List unavailable");
                            }
                            else if (myQuestion.QType == "8")
                            {
                                if (currentGridListName != "")
                                {

                                    attributeMain.LinkId1 = "2";
                                    attributeMain.LinkId2 = currentGridListName;

                                    attributeMain.FilterQid = GridFilterQId;
                                    attributeMain.FilterType = GridFilterType;
                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " List unavailable");
                            }
                            else if (myQuestion.QType == "27" || myQuestion.QType == "28" || myQuestion.QType == "29")
                            {
                                if (currentGridListName != "")
                                {

                                    attributeMain.LinkId1 = myQuestion.QType;
                                    attributeMain.LinkId2 = currentGridListName;

                                    attributeMain.FilterQid = GridFilterQId;
                                    attributeMain.FilterType = GridFilterType;
                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " List unavailable");
                            }
                            //else if (myQuestion.QType == "22")
                            //{
                            //    if (currentGridListName != "")
                            //    {

                            //        attributeMain.LinkId1 = "22";
                            //        attributeMain.LinkId2 = currentGridListName;

                            //        attributeMain.FilterQid = GridFilterQId;
                            //        attributeMain.FilterType = GridFilterType;
                            //    }
                            //    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Grid list unavailable");
                            //}

                            //Add value in list
                            listOfAttributeLabelForDupliCheck.Add(mylabel.Trim().ToUpper());
                            //}//else {Error Message}
                        }
                        else
                        {
                            // *********** If grid attribute has property ********************
                            if (myQuestion.QType == "7" || myQuestion.QType == "22" || myQuestion.QType == "24" || myQuestion.QType == "26")
                            {
                                if (currentGridListName != "")
                                {
                                    attributeMain.LinkId1 = "1";
                                    attributeMain.LinkId2 = currentGridListName;

                                    attributeMain.FilterQid = GridFilterQId;
                                    attributeMain.FilterType = GridFilterType;
                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " List unavailable");
                            }
                            else if (myQuestion.QType == "8")
                            {
                                if (currentGridListName != "")
                                {
                                    attributeMain.LinkId1 = "2";
                                    attributeMain.LinkId2 = currentGridListName;

                                    attributeMain.FilterQid = GridFilterQId;
                                    attributeMain.FilterType = GridFilterType;
                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " list unavailable");
                            }
                            else if (myQuestion.QType == "27" || myQuestion.QType == "28" || myQuestion.QType == "29")
                            {
                                if (currentGridListName != "")
                                {
                                    attributeMain.LinkId1 = myQuestion.QType;
                                    attributeMain.LinkId2 = currentGridListName;

                                    attributeMain.FilterQid = GridFilterQId;
                                    attributeMain.FilterType = GridFilterType;
                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " list unavailable");
                            }
                            else if (myQuestion.QType == "22")
                            {
                                if (currentGridListName != "")
                                {

                                    attributeMain.LinkId1 = "22";
                                    attributeMain.LinkId2 = currentGridListName;

                                    attributeMain.FilterQid = GridFilterQId;
                                    attributeMain.FilterType = GridFilterType;
                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " list unavailable");
                            }

                            //*****************************************************


                            //If attribute have properties
                            #region Attribute Properties
                            string[] myKey = mylabel.Split('*');

                            //if (!listOfAttributeLabelForDupliCheck.Contains(myWord[0].Trim().ToUpper()))
                            //{

                            attributeMain.AttributeEnglish = myKey[0].Trim();
                            //}


                            for (int n = 1; n < myKey.Length; n++)
                            {
                                if (("*" + myKey[n]).ToUpper().Trim().Contains("*MIN") || ("*" + myKey[n]).ToUpper().Trim().Contains("*MAX") || myKey[n].ToUpper().Trim().Contains("USEGRIDLIST"))
                                {
                                    if (!listOfKeyWords.Contains(myKey[n].ToUpper().Trim().Split(' ')[0]))
                                        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid token " + myKey[n].ToUpper().Trim());

                                    if (("*" + myKey[n]).ToUpper().Trim().Contains("*MIN"))
                                    {
                                        string[] xyz = myKey[n].Split(' ');
                                        if (xyz.Length >= 2)
                                        {
                                            if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success || Regex.Match(xyz[1].Trim(), @"^\d.+$").Success)
                                                attributeMain.MinValue = xyz[1].Trim();
                                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                                        }
                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *MIN is invalid ");
                                    }
                                    else if (("*" + myKey[n]).ToUpper().Trim().Contains("*MAX"))
                                    {
                                        string[] xyz = myKey[n].Split(' ');
                                        if (xyz.Length >= 2)
                                        {
                                            if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success || Regex.Match(xyz[1].Trim(), @"^\d.+$").Success)
                                                attributeMain.MaxValue = xyz[1].Trim();
                                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                                        }
                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *Max is invalid ");
                                    }
                                    else if (myKey[n].ToUpper().Trim().Contains("USEGRIDLIST"))
                                    {
                                        string[] xyz = myKey[n].Trim().Split(' ');
                                        if (xyz.Length == 2)
                                        {
                                            listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                                            string[] abc = xyz[1].Trim().Split(new Char[] { '\"' });
                                            if (Regex.Match(abc[1].Trim(), "^[a-zA-Z0-9]+$").Success)
                                            {
                                                if (listOfGridListForDupliCheck.Contains(abc[1].Trim()))
                                                {
                                                    currentGridListName = abc[1].Trim();
                                                    attributeMain.LinkId2 = currentGridListName;
                                                }
                                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid GridListName : " + abc[1].Trim());
                                            }
                                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " GridList Name must be followed by Alpha Charecter " + abc[1].Trim());
                                        }
                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *USEGRIDLIST is invalid ");
                                    }
                                }
                                else if (("*" + myKey[n]).ToUpper().Trim().Contains("*LAT") || ("*" + myKey[n]).ToUpper().Trim().Contains("*LON") || myKey[n].ToUpper().Trim().Contains("COMPVAL"))
                                {
                                    if (!listOfKeyWords.Contains(myKey[n].ToUpper().Trim().Split(' ')[0]))
                                        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid token " + myKey[n].ToUpper().Trim());

                                    if (("*" + myKey[n]).ToUpper().Trim().Contains("*LAT"))
                                    {
                                        string[] xyz = myKey[n].Split(' ');
                                        if (xyz.Length >= 2)
                                        {
                                            if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success || Regex.Match(xyz[1].Trim(), @"^\d.+$").Success)
                                                attributeMain.MinValue = xyz[1].Trim();
                                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                                        }
                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *MIN is invalid ");
                                    }
                                    else if (("*" + myKey[n]).ToUpper().Trim().Contains("*LON"))
                                    {
                                        string[] xyz = myKey[n].Split(' ');
                                        if (xyz.Length >= 2)
                                        {
                                            if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success || Regex.Match(xyz[1].Trim(), @"^\d.+$").Success)
                                                attributeMain.MaxValue = xyz[1].Trim();
                                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                                        }
                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *Max is invalid ");
                                    }
                                    else if (myKey[n].ToUpper().Trim().Contains("COMPVAL"))
                                    {
                                        string[] xyz = myKey[n].Trim().Split(' ');
                                        if (xyz.Length == 2)
                                        {
                                            if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success || Regex.Match(xyz[1].Trim(), @"^\d.+$").Success)
                                            {
                                                attributeMain.ExcepValue = xyz[1].Trim();
                                            }
                                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                                        }
                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *COMPVAL is invalid ");
                                    }
                                }
                                else if (myKey[n].ToUpper().Trim().Contains("INCLUDE"))
                                {
                                    string[] xyz = myKey[n].Trim().Split(' ');
                                    if (xyz.Length == 2)
                                    {
                                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                                        string[] abc = xyz[1].Trim().Split(new Char[] { '[', ']' });
                                        if (Regex.Match(abc[1].Trim(), "^[a-zA-Z0-9.]+$").Success)
                                        {
                                            if (listOfQuestionIdForDupliCheck.Contains(abc[1].Split('.')[0].Trim()))
                                            {
                                                if (qTypeForGridQid == 8)
                                                    attributeMain.FilterQid = abc[1].Trim() + "_" + attributeMain.AttributeValue;    //filter QID
                                                else
                                                    attributeMain.FilterQid = abc[1].Trim();

                                                attributeMain.FilterType = "1";
                                            }
                                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid QId : " + abc[1].Trim());
                                        }
                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " QId must be followed by Alpha Charecter " + abc[1].Trim());
                                    }
                                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *INCLUDE is invalid ");
                                }
                                else if (myKey[n].ToUpper().Trim().Contains("EXCLUDE"))
                                {
                                    string[] xyz = myKey[n].Trim().Split(' ');
                                    if (xyz.Length == 2)
                                    {
                                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                                        string[] abc = xyz[1].Trim().Split(new Char[] { '[', ']' });
                                        if (Regex.Match(abc[1].Trim(), "^[a-zA-Z0-9.]+$").Success)
                                        {
                                            if (listOfQuestionIdForDupliCheck.Contains(abc[1].Split('.')[0].Trim()))
                                            {
                                                if (qTypeForGridQid == 8)
                                                    attributeMain.FilterQid = abc[1].Trim() + "_" + attributeMain.AttributeValue;    //filter QID
                                                else
                                                    attributeMain.FilterQid = abc[1].Trim();

                                                attributeMain.FilterType = "2";
                                            }
                                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid QId : " + abc[1].Trim());
                                        }
                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " QId must be followed by Alpha Charecter " + abc[1].Trim());
                                    }
                                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *EXCLUDE is invalid ");
                                }
                                else if (myKey[n].ToUpper().Trim().Contains("EXCEPT"))
                                {
                                    string[] xyz = myKey[n].Trim().Split(' ');
                                    if (xyz.Length == 2)
                                    {
                                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                                        string[] abc = xyz[1].Trim().Split(new Char[] { '[', ']' });
                                        if (Regex.Match(abc[1].Trim(), "^[0-9]+$").Success)
                                        {
                                            attributeMain.ExcepValue = abc[1].Trim();
                                        }
                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " QId must be followed by Alpha Charecter " + abc[1].Trim());
                                    }
                                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *INCLUDE is invalid ");
                                }
                                else if (myKey[n].ToUpper().Trim().Contains("PICT"))
                                {
                                    string[] xy = myKey[n].Trim().Split(' ');
                                    if (xy.Length == 2)
                                    {
                                        listOfQuestionProperties.Add(xy[0].ToUpper().Trim());

                                        string[] xyz = xy[1].Split('"');
                                        if (xyz.Length != 3)
                                            txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xy[2]);
                                        else
                                        {
                                            if (myQuestion.QType == "17" || myQuestion.QType == "12" || myQuestion.QType == "13" || myQuestion.QType == "27" || myQuestion.QType == "28" || myQuestion.QType == "29")
                                                attributeMain.Comments = xyz[1].Trim();
                                            else
                                                attributeMain.ForceAndMsgOpt = xyz[1].Trim();
                                        }
                                    }
                                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *PICT is invalid ");


                                    //string[] xy = myKey[n].Trim().Split(' ');
                                    //if (xy.Length == 2)
                                    //{
                                    //    string[] xyz = xy[1].Split('"');
                                    //    if (xyz.Length != 3)
                                    //        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xyz[2]);
                                    //    else
                                    //        myQuestion.FilePath = xyz[1];

                                    //}
                                    //else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *PICT is invalid ");
                                }
                                else if (myKey[n].ToUpper().Trim().Contains("VIDEO"))
                                {
                                    string[] xy = myKey[n].Trim().Split(' ');
                                    if (xy.Length == 2)
                                    {
                                        listOfQuestionProperties.Add(xy[0].ToUpper().Trim());

                                        string[] xyz = xy[1].Split('"');
                                        if (xyz.Length != 3)
                                            txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xy[2]);
                                        else
                                            attributeMain.ForceAndMsgOpt = xyz[1].Trim();
                                    }
                                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *VIDEO is invalid ");


                                    //string[] xy = myKey[n].Trim().Split(' ');
                                    //if (xy.Length == 2)
                                    //{
                                    //    string[] xyz = xy[1].Split('"');
                                    //    if (xyz.Length != 3)
                                    //        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xyz[2]);
                                    //    else
                                    //        myQuestion.FilePath = xyz[1];

                                    //}
                                    //else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *PICT is invalid ");
                                }
                                else if (myKey[n].ToUpper().Trim().Contains("GROUPNAME"))
                                {
                                    string[] xy = myKey[n].Trim().Split(' ');
                                    if (xy.Length == 2)
                                    {
                                        listOfQuestionProperties.Add(xy[0].ToUpper().Trim());

                                        string[] xyz = xy[1].Split('"');
                                        if (xyz.Length != 3)
                                            txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xy[2]);
                                        else
                                            attributeMain.GroupName = xyz[1].Trim();
                                    }
                                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *VIDEO is invalid ");


                                    //string[] xy = myKey[n].Trim().Split(' ');
                                    //if (xy.Length == 2)
                                    //{
                                    //    string[] xyz = xy[1].Split('"');
                                    //    if (xyz.Length != 3)
                                    //        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xyz[2]);
                                    //    else
                                    //        myQuestion.FilePath = xyz[1];

                                    //}
                                    //else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *PICT is invalid ");
                                }
                                else if (myKey[n].ToUpper().Trim().Contains("GROUPHEAD"))
                                {
                                    attributeMain.Comments = "GroupHead";

                                    //string[] xy = myKey[n].Trim().Split(' ');
                                    //if (xy.Length == 2)
                                    //{
                                    //    listOfQuestionProperties.Add(xy[0].ToUpper().Trim());

                                    //    string[] xyz = xy[1].Split('"');
                                    //    if (xyz.Length != 3)
                                    //        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xy[2]);
                                    //    else
                                    //        attributeMain.GroupName = xyz[1].Trim();
                                    //}
                                    //else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *VIDEO is invalid ");


                                    //string[] xy = myKey[n].Trim().Split(' ');
                                    //if (xy.Length == 2)
                                    //{
                                    //    string[] xyz = xy[1].Split('"');
                                    //    if (xyz.Length != 3)
                                    //        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xyz[2]);
                                    //    else
                                    //        myQuestion.FilePath = xyz[1];

                                    //}
                                    //else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *PICT is invalid ");
                                }
                                else
                                {
                                    if (!listOfKeyWords.Contains(myKey[n].ToUpper().Trim()))
                                        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid token " + myKey[n].ToUpper().Trim());

                                    if (myKey[n].ToUpper().Trim().Contains("OPEN"))
                                    {
                                        attributeMain.TakeOpenended = "1";
                                        if (myQuestion.QType == "48") txtWriter.WriteLine("Line : " + dicLine[i + 1] + " OPEN Should not be exist for Form attribute");
                                    }
                                    else if (myKey[n].ToUpper().Trim().Contains("NMUL"))
                                    {
                                        attributeMain.IsExclusive = "1";
                                        if (myQuestion.QType == "48") txtWriter.WriteLine("Line : " + dicLine[i + 1] + " NMUL Should not be exist for Form attribute");

                                    }
                                    else if (myKey[n].ToUpper().Trim().Contains("MANDATORY"))
                                        attributeMain.ForceAndMsgOpt = "11";
                                    else if (myKey[n].ToUpper().Trim().Contains("NOCON"))
                                    {
                                        if (attributeMain.IsExclusive == "" || attributeMain.IsExclusive == null)
                                            attributeMain.IsExclusive = "2";

                                        if (myAttributeFilter.ExceptionalValue == null)
                                            myAttributeFilter.ExceptionalValue = "";

                                        myAttributeFilter.ExceptionalValue = myAttributeFilter.ExceptionalValue + attributeMain.AttributeValue + ",";

                                        if (myQuestion.QType == "48") txtWriter.WriteLine("Line : " + dicLine[i + 1] + " NOCON Should not be exist for Form attribute");
                                    }
                                    else if (myKey[n].ToUpper().Trim().Contains("SR"))
                                        attributeMain.LinkId1 = "1";
                                    else if (myKey[n].ToUpper().Trim().Contains("MR"))
                                        attributeMain.LinkId1 = "2";
                                    else if (myKey[n].ToUpper().Trim().Contains("ALPHA"))
                                        attributeMain.LinkId1 = "3";
                                    else if (myKey[n].ToUpper().Trim().Contains("NUMBER"))
                                        attributeMain.LinkId1 = "4";
                                    else if (myKey[n].ToUpper().Trim().Contains("DATE"))
                                        attributeMain.LinkId1 = "14";
                                    else if (myKey[n].ToUpper().Trim().Contains("TIMER"))
                                        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " *TIMER is a question type, it cannot be used on an attribute");
                                    else if (myKey[n].ToUpper().Trim().Contains("TIME"))
                                        attributeMain.LinkId1 = "15";
                                    else if (myKey[n].ToUpper().Trim().Contains("AUTOCOMPLETE"))
                                        attributeMain.LinkId1 = "22";
                                    else if (myKey[n].ToUpper().Trim().Contains("DROPDOWN"))
                                        attributeMain.LinkId1 = "24";


                                }
                            }
                            #endregion

                        }

                        //Add the attribute in 
                        listOfAttributeMain.Add(attributeMain);

                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid syntax x");

                    if (i < lines.Count - 1)
                    {
                        strline = lines[++i];
                    }
                }

                if (i < lines.Count - 1)
                    i--;
            }
            else
            {
                if (i < lines.Count - 1)
                    i--;
            }

            #endregion

            if (myQuestion.QType == "32" && listOfAttributeMain.Count > 0)
            {
                int expectedCount = -1;
                string expectedListName = null;
                foreach (AttributeMain attr in listOfAttributeMain)
                {
                    if (string.IsNullOrEmpty(attr.LinkId2)) continue;
                    if (dicGridListNameVsList.ContainsKey(attr.LinkId2))
                    {
                        int count = dicGridListNameVsList[attr.LinkId2].Count;
                        if (expectedCount == -1)
                        {
                            expectedCount = count;
                            expectedListName = attr.LinkId2;
                        }
                        else if (count != expectedCount)
                        {
                            txtWriter.WriteLine("Question : " + myQuestion.QId + "  PSCALE grid list \"" + attr.LinkId2 + "\" has " + count + " attributes but expected " + expectedCount + " (same as \"" + expectedListName + "\")");
                        }
                    }
                }
            }

            checkOptionalMedia(myQuestion, hasOptional, txtWriter);
            checkMaxVideoTime(myQuestion, maxVideoMinutes, txtWriter);
            checkTimer(myQuestion, word, listOfAttributeMain, txtWriter);
            checkFormDelay(myQuestion, word, txtWriter);
            checkGridColumnTypes(myQuestion, listOfAttributeMain, txtWriter);

            if (myQuestion.QId != null)
                dicQidVsAttributeListTemp.Add(myQuestion.QId, listOfAttributeMain);
            else
                txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Question Id missing");

            if (hasPanelInclude && !isPanelList)
                txtWriter.WriteLine("Line : " + panelIncludeLine + " *INCLUDE [Panel,...] needs a *USELIST \"Panel.<field>\" line on the same question");

            if (myAttributeFilter.QId != null)
                listOfAttributeFilterTemp.Add(myAttributeFilter);


            return i;

        }


        /// <summary>
        /// *GRIDHYBRID (QType 29): every column of its grid list must be typed with *NUMBER
        /// (T_GridInfo.TakeOpenended = 4) or *ALPHA (TakeOpenended = 3). Grid lists that carry those
        /// types are reserved for *GRIDHYBRID, so other grid questions never see TakeOpenended 3/4.
        /// </summary>
        /// <summary>
        /// *OPTIONAL makes a capture image (QType 16) or capture video (QType 11) question optional
        /// (T_Question.NoOfResponseMin = 0). Checked once the whole question line is read, because
        /// the type token may come after *OPTIONAL.
        /// </summary>
        private void checkOptionalMedia(Question myQuestion, bool hasOptional, TextWriter txtWriter)
        {
            if (!hasOptional) return;
            if (myQuestion.QType != "11" && myQuestion.QType != "16")
                txtWriter.WriteLine("Question : " + myQuestion.QId + "  *OPTIONAL can only be used with *CAPTUREIMAGE or *CAPTUREVIDEO");
            else if (myQuestion.NoOfResponseMin != "0")
                txtWriter.WriteLine("Question : " + myQuestion.QId + "  *OPTIONAL cannot be combined with *MIN " + myQuestion.NoOfResponseMin);
        }

        /// <summary>
        /// *MAXTIME n sets the maximum video length (minutes) of a capture video question (QType 11);
        /// the app reads it from T_Question.NumberOfColumn. Applied once the whole question line is
        /// read, because the type token may come after *MAXTIME and other tokens (*COLUMN,
        /// *HORIZONTAL, ...) also write NumberOfColumn.
        /// </summary>
        private void checkMaxVideoTime(Question myQuestion, string maxVideoMinutes, TextWriter txtWriter)
        {
            if (maxVideoMinutes == null) return;
            if (myQuestion.QType != "11")
                txtWriter.WriteLine("Question : " + myQuestion.QId + "  *MAXTIME can only be used with *CAPTUREVIDEO");
            else if (!string.IsNullOrEmpty(myQuestion.NumberOfColumn))
                txtWriter.WriteLine("Question : " + myQuestion.QId + "  *MAXTIME cannot be combined with *COLUMN (or another layout keyword), both use NumberOfColumn");
            else
                myQuestion.NumberOfColumn = maxVideoMinutes;
        }

        /// <summary>
        /// *TIMER (QType 34) shows the question with a countdown and locks Next until it ends. The app
        /// reads the seconds from T_Question.ShowInReport (*DELAY n); blank means 30 seconds.
        /// </summary>
        private void checkTimer(Question myQuestion, string[] questionTokens, List<AttributeMain> listOfAttributeMain, TextWriter txtWriter)
        {
            if (myQuestion.QType != "34") return;

            bool hasDelay = false;
            foreach (string token in questionTokens)
            {
                string key = token.ToUpper().Trim().Split(' ')[0];
                if (key == "DELAY") hasDelay = true;
                else if (key == "VIDEO")
                    txtWriter.WriteLine("Question : " + myQuestion.QId + "  *VIDEO cannot be used with *TIMER, only *PICT");
                else if (key == "NONEXTBTN")
                    txtWriter.WriteLine("Question : " + myQuestion.QId + "  *NONEXTBTN cannot be used with *TIMER, Next is needed after the countdown");
            }

            int seconds;
            if (!hasDelay)
                _buildWarnings.Add("Warning : Question " + myQuestion.QId + " : *TIMER has no *DELAY n (seconds), the app uses 30 seconds");
            else if (!string.IsNullOrEmpty(myQuestion.ShowInReport)
                && (!int.TryParse(myQuestion.ShowInReport, out seconds) || seconds <= 0))
                txtWriter.WriteLine("Question : " + myQuestion.QId + "  *DELAY for *TIMER must be a positive number of seconds " + myQuestion.ShowInReport);

            if (listOfAttributeMain.Count > 0)
                txtWriter.WriteLine("Question : " + myQuestion.QId + "  *TIMER question should not have attributes");
        }

        /// <summary>
        /// *FORM *DELAY n (QType 48) shows a countdown of n seconds above the fields and locks Next until
        /// it ends. The app reads T_Question.ShowInReport and shows no countdown for 0 or a number too
        /// large for an int, so both are refused. Without *DELAY the form has no countdown.
        /// </summary>
        private void checkFormDelay(Question myQuestion, string[] questionTokens, TextWriter txtWriter)
        {
            if (myQuestion.QType != "48") return;

            bool hasDelay = false, hasNoNextBtn = false;
            foreach (string token in questionTokens)
            {
                string key = token.ToUpper().Trim().Split(' ')[0];
                if (key == "DELAY") hasDelay = true;
                else if (key == "NONEXTBTN") hasNoNextBtn = true;
            }
            if (!hasDelay) return;

            int seconds;
            if (!string.IsNullOrEmpty(myQuestion.ShowInReport)
                && (!int.TryParse(myQuestion.ShowInReport, out seconds) || seconds <= 0))
                txtWriter.WriteLine("Question : " + myQuestion.QId + "  *DELAY for *FORM must be a positive number of seconds " + myQuestion.ShowInReport);

            if (hasNoNextBtn)
                txtWriter.WriteLine("Question : " + myQuestion.QId + "  *NONEXTBTN cannot be used with *FORM *DELAY, Next is needed after the countdown");
        }

        private void checkGridColumnTypes(Question myQuestion, List<AttributeMain> listOfAttributeMain, TextWriter txtWriter)
        {
            if (myQuestion.QType == "29")
            {
                if (listOfAttributeMain.Count == 0)
                    txtWriter.WriteLine("Question : " + myQuestion.QId + "  GRIDHYBRID question has no rows");
                if (myQuestion.NumberOfColumn == "4")
                    txtWriter.WriteLine("Question : " + myQuestion.QId + "  *SHOWASCARD (or *COLUMN 4) is not supported for *GRIDHYBRID");
            }

            var checkedLists = new HashSet<string>();
            foreach (AttributeMain attr in listOfAttributeMain)
            {
                if (string.IsNullOrEmpty(attr.LinkId2) || !checkedLists.Add(attr.LinkId2)) continue;
                List<GridInfo> columns;
                if (!dicGridListNameVsList.TryGetValue(attr.LinkId2, out columns)) continue;

                foreach (GridInfo col in columns)
                {
                    bool typed = col.TakeOpenended == "3" || col.TakeOpenended == "4" || col.TakeOpenended == "5";
                    if (myQuestion.QType == "29" && !typed)
                        txtWriter.WriteLine("Question : " + myQuestion.QId + "  GRIDHYBRID grid list \"" + attr.LinkId2 + "\" attribute "
                                            + col.AttributeValue + " (" + col.AttributeEnglish + ") must have *NUMBER, *ALPHA or *SR");
                    else if (myQuestion.QType == "29" && col.TakeOpenended == "5")
                    {
                        List<GridInfo> options;
                        if (!dicGridListNameVsList.TryGetValue(col.IsExclusive ?? "", out options))
                            txtWriter.WriteLine("Question : " + myQuestion.QId + "  grid list \"" + attr.LinkId2 + "\" attribute " + col.AttributeValue
                                                + " : *SR option list \"" + col.IsExclusive + "\" does not exist (define it before the question)");
                        else if (options.Count == 0)
                            txtWriter.WriteLine("Question : " + myQuestion.QId + "  grid list \"" + attr.LinkId2 + "\" attribute " + col.AttributeValue
                                                + " : *SR option list \"" + col.IsExclusive + "\" has no items");
                    }
                    else if (myQuestion.QType != "29" && typed)
                    {
                        txtWriter.WriteLine("Question : " + myQuestion.QId + "  grid list \"" + attr.LinkId2
                                            + "\" has *NUMBER/*ALPHA/*SR attributes, which can only be used by *GRIDHYBRID questions");
                        break;
                    }
                }
            }
        }

        private int prepareQuestionForLanguage(List<String> linesLanguageX, int i, TextWriter txtWriter, Dictionary<int, int> dicLine, int ln1, int languageNo)
        {
            // Inline *QUESTION *REPEAT [QId] mechanism (Pronab) — never implemented for language
            // sections and superseded by block-level *REPEAT [source] ... *ENDREPEAT. Commented out
            // for consistency with the English pass; see ExpandRepeatBlockLanguage for the canonical approach.
            //
            //List<AttributeMain> listOfAttributeTempLanX = new List<AttributeMain>();
            //Dictionary<string, List<AttributeMain>> dicQidVsAttributeListLanX =
            //    languageNo == 1 ? dicQidVsAttributeListLan1 : ... : dicQidVsAttributeListLan9;
            //bool hasRepeat = false;
            //for (int n = 1; n < word.Length; n++)
            //{
            //    if (myText.ToUpper().Trim().Contains("*REPEAT"))
            //    {
            //        ... hasRepeat detection — implementation was never written for any language ...
            //        hasRepeat = true;
            //    }
            //}
            //if (hasRepeat) { /* implementation was never written */ }
            //else  ← removed; block below is now the only path

            List<string> listOfQuestionIdForDupliCheckLanX = new List<string>();
            List<string> listOfGridListForDupliCheckLanX = new List<string>();

            String strline = linesLanguageX[i];
            string[] word = strline.Split('*');
            {
                AttributeMain attributeMain1 = new AttributeMain();
                AttributeMain attributeMain2 = new AttributeMain();

                AttributeMain attributeMainFIName = new AttributeMain();
                AttributeMain attributeMainFICode = new AttributeMain();
                AttributeMain attributeMainFSName = new AttributeMain();
                AttributeMain attributeMainFSCode = new AttributeMain();

                Boolean hasDKCS = false;

                Question currentQuestionLanX = new Question();
                Question myQuestionLanX = new Question();
                AttributeFilter myAttributeFilterX = new AttributeFilter();

                int QTypeCounter = 0;
                List<string> listOfQuestionPropertiesX = new List<string>();
                String currentGridListNameLanX = "";


                #region Question Properties
                for (int n = 1; n < word.Length; n++)
                {
                    if (!listOfKeyWords.Contains(word[n].ToUpper().Trim().Split(' ')[0].Trim()))
                        txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invalid Token : " + word[n].ToUpper().Trim().Split(' ')[0].Trim());

                    string myText = "*" + word[n];


                    if (myText.ToUpper().Trim().Contains("*QUESTION"))
                    {

                        //QID
                        string[] xyz = word[n].Trim().Split(' ');
                        if (xyz.Length == 2)
                        {
                            if (Regex.IsMatch(xyz[1].Trim(), "^[a-zA-Z0-9]+$"))
                            {
                                if (!listOfQuestionIdForDupliCheckLanX.Contains(xyz[1].Trim()))
                                {
                                    myQuestionLanX.QId = xyz[1].Trim();
                                    listOfQuestionIdForDupliCheckLanX.Add(xyz[1].Trim());

                                    //if (myQuestion.QId == "SQ21")
                                    //    MessageBox.Show("");
                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Duplicate QId " + xyz[1].Trim() + ", QId must be unique");
                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid QId " + xyz[1].Trim() + ", Must be started with Alpha");
                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid QId syntax" + xyz[0].Trim() + ", Only Qid exist after *QUESTION");

                    }
                    //Question Type
                    else if (myText.ToUpper().Trim().Contains("*IMGLIST"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*SR") && !myText.ToUpper().Trim().Contains("*GRIDSR"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*MR") && !myText.ToUpper().Trim().Contains("*GRIDMR"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*OPEN") && !myText.ToUpper().Trim().Contains("*ALPHALIST"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*NUMBER"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*RANK"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*IMAGE"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*GRIDSR"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*GRIDMR"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*MEDIA"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*RECORDING"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*ALPHALIST"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*NUMLIST") && !myText.ToUpper().Trim().Contains("NUMLISTTOTAL"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*DATE"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*TIME"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*CAPTUREIMAGE"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*CAPTUREVIDEO"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*NUMLISTTOTAL"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*AUTOCOMPLETE") && !myText.ToUpper().Trim().Contains("AUTOCOMPLETEANS"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*AUTOCOMPLETEANS"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*DROPDOWN") && !myText.ToUpper().Trim().Contains("DROPDOWNLIST"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*DROPDOWNLIST"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*FORM"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*INFO"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*END") && !myText.ToUpper().Trim().Contains("*ENDREC"))
                    { hasEnd = true; }
                    else if (myText.ToUpper().Trim().Contains("*TERMINATE"))
                    { hasTerminate = true; }
                    else if (myText.ToUpper().Trim().Contains("*FIFS"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, *FIFS Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*RANDOM"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*ROT"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*MIN"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*MAX") && !myText.ToUpper().Trim().Contains("*MAXDIFF"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*COLUMN"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*BLOCK"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*DUMMY1"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*DUMMY2"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*DELAY"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*NOBACKBTN"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*NONEXTBTN"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    //************************************* Attribute Filter ***********************************************
                    else if (myText.ToUpper().Trim().Contains("*INCLUDE"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*EXCLUDE"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*USEGRIDLIST"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    else if (myText.ToUpper().Trim().Contains("*DKCS"))
                    {
                        string[] xyz = word[n].Trim().Split(new Char[] { '\"' });
                        if (xyz.Length == 5)
                        {
                            listOfQuestionPropertiesX.Add(xyz[0].ToUpper().Trim());

                            //string[] abc = xyz[1].Trim().Split(new Char[] { '\"' });
                            if (xyz[1].Trim() != "")
                            {
                                if (Regex.Match(xyz[3].Trim(), @"^\d+$").Success)
                                {
                                    hasDKCS = true;

                                    attributeMain1 = new AttributeMain();
                                    attributeMain1.QId = currentQuestion.QId;
                                    attributeMain1.AttributeEnglish = "";
                                    attributeMain1.AttributeValue = "1";
                                    attributeMain1.AttributeOrder = "1";

                                    attributeMain2 = new AttributeMain();
                                    attributeMain2.QId = currentQuestion.QId;
                                    attributeMain2.AttributeEnglish = xyz[1].Trim();
                                    attributeMain2.AttributeValue = xyz[3].Trim();
                                    attributeMain2.AttributeOrder = "2";
                                    attributeMain2.IsExclusive = "1";



                                    //Add the attribute list 
                                    //dicQidVsAttributeList.Add(myQuestion.QId, listOfAttributeMain1);
                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Attribute code must be Number " + xyz[3].Trim());
                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Attribute Label missing " + xyz[1].Trim());
                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Syntax for *DKCS is invalid ");
                    }
                    else if (myText.ToUpper().Trim().Contains("IF"))
                    { txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, " + word[n].Trim() + " Should not exist"); }
                    //************************************* End of Attribute Filter ****************************************

                }
                #endregion

                string questionText = "";
                strline = linesLanguageX[++i];
                bool getquestionText = false;
                while (!isAttribute(strline) && !strline.Substring(0, 1).Contains("*"))
                {
                    int curlyLineNum; dicLine.TryGetValue(i + ln1 + 1, out curlyLineNum);
                    CheckCurlyReferences(strline, curlyLineNum, txtWriter);
                    questionText = questionText + strline + "<br>";
                    getquestionText = true;
                    if (i + 1 < linesLanguageX.Count)
                        strline = linesLanguageX[++i];
                    else
                        break;
                }

                if (questionText == "")
                    txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invalid Question Text : should not exist");
                else
                    myQuestionLanX.QuestionEnglish = questionText.Substring(0, questionText.Length - 4);

                //add question object to list
                if (languageNo == 1) listOfQuestionLan1.Add(myQuestionLanX);
                else if (languageNo == 2) listOfQuestionLan2.Add(myQuestionLanX);
                else if (languageNo == 3) listOfQuestionLan3.Add(myQuestionLanX);
                else if (languageNo == 4) listOfQuestionLan4.Add(myQuestionLanX);
                else if (languageNo == 5) listOfQuestionLan5.Add(myQuestionLanX);
                else if (languageNo == 6) listOfQuestionLan6.Add(myQuestionLanX);
                else if (languageNo == 7) listOfQuestionLan7.Add(myQuestionLanX);
                else if (languageNo == 8) listOfQuestionLan8.Add(myQuestionLanX);
                else if (languageNo == 9) listOfQuestionLan9.Add(myQuestionLanX);

                currentQuestionLanX = myQuestionLanX;

                //this portion is for question attribute

                if (getquestionText == true && strline.Substring(0, 1).Contains("*"))
                {
                    if (i < linesLanguageX.Count - 1)
                        i--;
                }

                List<AttributeMain> listOfAttributeMainLanX = new List<AttributeMain>();
                int index = 1;

                List<String> listOfAttributeValueForDupliCheckLanX = new List<string>();
                List<String> listOfAttributeLabelForDupliCheckLanX = new List<string>();

                if (hasDKCS == true)
                {
                    listOfAttributeMainLanX.Add(attributeMain1);
                    listOfAttributeMainLanX.Add(attributeMain2);
                    hasDKCS = false;
                }

                #region USELIST

                Dictionary<string, List<AttributeMain>> dicQidVsAttributeListLanX = new Dictionary<string, List<AttributeMain>>();
                if (languageNo == 1) dicQidVsAttributeListLanX = dicQidVsAttributeListLan1;
                else if (languageNo == 2) dicQidVsAttributeListLanX = dicQidVsAttributeListLan2;
                else if (languageNo == 3) dicQidVsAttributeListLanX = dicQidVsAttributeListLan3;
                else if (languageNo == 4) dicQidVsAttributeListLanX = dicQidVsAttributeListLan4;
                else if (languageNo == 5) dicQidVsAttributeListLanX = dicQidVsAttributeListLan5;
                else if (languageNo == 6) dicQidVsAttributeListLanX = dicQidVsAttributeListLan6;
                else if (languageNo == 7) dicQidVsAttributeListLanX = dicQidVsAttributeListLan7;
                else if (languageNo == 8) dicQidVsAttributeListLanX = dicQidVsAttributeListLan8;
                else if (languageNo == 9) dicQidVsAttributeListLanX = dicQidVsAttributeListLan9;


                if (strline.Split(' ')[0].ToUpper().Contains("*USELIST"))
                {
                    //Pronab made changes in this block
                    string[] word1 = strline.Split(' ');
                    if (word1.Length == 2)
                    {
                        if (word1[1].Split('"').Length == 3)
                        {
                            if (isPanelListName(word1[1].Split('"')[1].Trim()))
                            {
                                // Panel list: the options come from T_PanelData at runtime, nothing to translate
                            }
                            else if (dicQidVsAttributeListLanX.ContainsKey(word1[1].Split('"')[1].Trim()))
                            {
                                if (dicQidVsAttributeListLanX.ContainsKey(word1[1].Split('"')[1].Trim()))
                                {
                                    List<AttributeMain> listOfAttributeTemp = dicQidVsAttributeListLanX[word1[1].Split('"')[1].Trim()];

                                    for (int x = 0; x < listOfAttributeTemp.Count; x++)
                                    {
                                        if (listOfAttributeTemp[x].AttributeEnglish == null)
                                        {
                                            txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " *USELIST \"" + word1[1].Split('"')[1].Trim() + "\" — attribute at index " + (x + 1) + " has no label (AttributeEnglish is missing in Language " + languageNo + ")");
                                            continue;
                                        }
                                        if (!listOfAttributeTemp[x].AttributeEnglish.Contains("*"))
                                        {
                                            listOfAttributeMainLanX.Add(listOfAttributeTemp[x]);
                                            index++;
                                        }
                                        else
                                        {
                                            //If attribute have properties
                                            #region Attribute Properties
                                            string[] myKey = listOfAttributeTemp[x].AttributeEnglish.Split('*');

                                            AttributeMain attributeMainLanX = new AttributeMain();
                                            //if (!listOfAttributeLabelForDupliCheck.Contains(myWord[0].Trim().ToUpper()))
                                            //{

                                            attributeMainLanX.AttributeEnglish = myKey[0].Trim();
                                            //}



                                            //Add the attribute in 
                                            listOfAttributeMainLanX.Add(attributeMainLanX);
                                            #endregion
                                        }

                                    }

                                    //listOfAttributeMain = dicQidVsAttributeList[word1[1].Split('"')[1].Trim()];
                                    //index = listOfAttributeMain.Count + 1;
                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Duplicate Attribute list name/Qid" + word1[1].Split('"')[1].Trim());

                                for (int x = 0; x < listOfAttributeMainLanX.Count; x++)
                                {
                                    listOfAttributeValueForDupliCheckLanX.Add(listOfAttributeMainLanX[x].AttributeValue);
                                    listOfAttributeLabelForDupliCheckLanX.Add(listOfAttributeMainLanX[x].AttributeEnglish);
                                }

                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid use list name" + word1[1].Split('"')[1].Trim());
                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Syntax for use list is wrong" + word1[1].Split('"')[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Syntax for use list is wrong" + word1[1].Split('"')[1].Trim());

                    if (getquestionText) i++;
                    if (i + 1 < linesLanguageX.Count)
                        strline = linesLanguageX[++i];
                    //Pronab end
                }
                #endregion

                #region Attribute with :
                if (isAttribute(strline))
                {
                    while (!strline.Trim().Substring(0, 1).Contains("*"))
                    {

                        //if (strline.Contains(":") && strline.Split(':').Length == 2)
                        if (strline.Contains(":"))
                        {
                            AttributeMain attributeMainLanX = new AttributeMain();
                            String[] myWord = strline.Split(':');

                            if (Regex.Match(myWord[0].Trim(), @"^\d+$").Success)
                            {
                                if (!listOfAttributeValueForDupliCheckLanX.Contains(myWord[0].Trim()))
                                {
                                    attributeMainLanX.AttributeValue = myWord[0].Trim();
                                    attributeMainLanX.AttributeOrder = myWord[0].Trim(); //index.ToString();
                                    index++;

                                    //Add value in list
                                    listOfAttributeValueForDupliCheckLanX.Add(myWord[0].Trim());

                                }//else {Error Message}

                            }//else {Error Message}
                            string mylabel = strline.Substring(strline.IndexOf(":", 0) + 1);
                            if (!mylabel.Contains("*"))
                            {
                                //if (!listOfAttributeLabelForDupliCheck.Contains(myWord[1].Trim().ToUpper()))
                                //{

                                attributeMainLanX.AttributeEnglish = mylabel.Trim();

                                //Add value in list
                                listOfAttributeLabelForDupliCheckLanX.Add(mylabel.Trim().ToUpper());
                                //}//else {Error Message}
                            }
                            else
                            {

                                //If attribute have properties
                                #region Attribute Properties
                                string[] myKey = mylabel.Split('*');

                                //if (!listOfAttributeLabelForDupliCheck.Contains(myWord[0].Trim().ToUpper()))
                                //{

                                attributeMainLanX.AttributeEnglish = myKey[0].Trim();
                                //}

                                for (int n = 0; n < listOfKeyWords.Count; n++)
                                {
                                    if (mylabel.Contains("*" + listOfKeyWords[n])) txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invlaid Syntax, *" + listOfKeyWords[n] + " Should not exist");
                                }

                                #endregion

                            }

                            //Add the attribute in 
                            listOfAttributeMainLanX.Add(attributeMainLanX);

                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Invalid syntax, Attribute code missing");

                        if (i < linesLanguageX.Count - 1)
                        {
                            strline = linesLanguageX[++i];
                        }
                    }

                    if (i < linesLanguageX.Count - 1)
                        i--;
                }
                else
                {
                    if (i < linesLanguageX.Count - 1)
                        i--;
                }

                #endregion

                if (myQuestionLanX.QId != null)
                {
                    if (languageNo == 1)
                    {
                        if (!dicQidVsAttributeListLan1.ContainsKey(myQuestionLanX.QId))
                            dicQidVsAttributeListLan1.Add(myQuestionLanX.QId, listOfAttributeMainLanX);
                        else
                            txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Duplicate QId " + myQuestionLanX.QId + " in Language 1, QId must be unique");
                    }
                    else if (languageNo == 2)
                    {
                        if (!dicQidVsAttributeListLan2.ContainsKey(myQuestionLanX.QId))
                            dicQidVsAttributeListLan2.Add(myQuestionLanX.QId, listOfAttributeMainLanX);
                        else
                            txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Duplicate QId " + myQuestionLanX.QId + " in Language 2, QId must be unique");
                    }
                    else if (languageNo == 3)
                    {
                        if (!dicQidVsAttributeListLan3.ContainsKey(myQuestionLanX.QId))
                            dicQidVsAttributeListLan3.Add(myQuestionLanX.QId, listOfAttributeMainLanX);
                        else
                            txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Duplicate QId " + myQuestionLanX.QId + " in Language 3, QId must be unique");
                    }
                    else if (languageNo == 4)
                    {
                        if (!dicQidVsAttributeListLan4.ContainsKey(myQuestionLanX.QId))
                            dicQidVsAttributeListLan4.Add(myQuestionLanX.QId, listOfAttributeMainLanX);
                        else
                            txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Duplicate QId " + myQuestionLanX.QId + " in Language 4, QId must be unique");
                    }
                    else if (languageNo == 5)
                    {
                        if (!dicQidVsAttributeListLan5.ContainsKey(myQuestionLanX.QId))
                            dicQidVsAttributeListLan5.Add(myQuestionLanX.QId, listOfAttributeMainLanX);
                        else
                            txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Duplicate QId " + myQuestionLanX.QId + " in Language 5, QId must be unique");
                    }
                    else if (languageNo == 6)
                    {
                        if (!dicQidVsAttributeListLan6.ContainsKey(myQuestionLanX.QId))
                            dicQidVsAttributeListLan6.Add(myQuestionLanX.QId, listOfAttributeMainLanX);
                        else
                            txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Duplicate QId " + myQuestionLanX.QId + " in Language 6, QId must be unique");
                    }
                    else if (languageNo == 7)
                    {
                        if (!dicQidVsAttributeListLan7.ContainsKey(myQuestionLanX.QId))
                            dicQidVsAttributeListLan7.Add(myQuestionLanX.QId, listOfAttributeMainLanX);
                        else
                            txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Duplicate QId " + myQuestionLanX.QId + " in Language 7, QId must be unique");
                    }
                    else if (languageNo == 8)
                    {
                        if (!dicQidVsAttributeListLan8.ContainsKey(myQuestionLanX.QId))
                            dicQidVsAttributeListLan8.Add(myQuestionLanX.QId, listOfAttributeMainLanX);
                        else
                            txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Duplicate QId " + myQuestionLanX.QId + " in Language 8, QId must be unique");
                    }
                    else if (languageNo == 9)
                    {
                        if (!dicQidVsAttributeListLan9.ContainsKey(myQuestionLanX.QId))
                            dicQidVsAttributeListLan9.Add(myQuestionLanX.QId, listOfAttributeMainLanX);
                        else
                            txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Duplicate QId " + myQuestionLanX.QId + " in Language 9, QId must be unique");
                    }
                }
                else
                    txtWriter.WriteLine("Line : " + dicLine[i + ln1 + 1] + " Question Id missing");

                //if (myAttributeFilter.QId != null)
                //    listOfAttributeFilter.Add(myAttributeFilter);
            }

            return i;
        }








        //Pronab added this overload method for repeat questions
        private int prepareQuestion(List<String> lines, int i, List<string> listOfQuestionIdForDupliCheck, List<string> listOfGridListForDupliCheck, List<LogicalSyntax> listOfLogicalSyntaxTemp, List<Question> listOfQuestionTemp, Question currentQuestionTemp, Dictionary<String, List<AttributeMain>> dicQidVsAttributeListTemp, List<AttributeFilter> listOfAttributeFilterTemp, TextWriter txtWriter, Dictionary<int, int> dicLine, AttributeMain attributeR)
        {
            AttributeMain attributeMain1 = new AttributeMain();
            AttributeMain attributeMain2 = new AttributeMain();

            AttributeMain attributeMainFIName = new AttributeMain();
            AttributeMain attributeMainFICode = new AttributeMain();
            AttributeMain attributeMainFSName = new AttributeMain();
            AttributeMain attributeMainFSCode = new AttributeMain();
            AttributeMain attributeSingleDropDown = new AttributeMain();

            String strline = lines[i];

            bool hasDKCS = false;
            bool hasFIFS = false;
            bool hasSingleDropdown = false;

            Question myQuestion = new Question();
            AttributeFilter myAttributeFilter = new AttributeFilter();
            string[] word = strline.Split('*');
            int QTypeCounter = 0;
            List<string> listOfQuestionProperties = new List<string>();
            String currentGridListName = "";
            bool hasOptional = false;   // *OPTIONAL on the question line (QType 11 / 16)
            string maxVideoMinutes = null;   // *MAXTIME n on the question line (QType 11)
            String GridFilterQId = "";
            String GridFilterType = "";
            int qTypeForGridQid = 0;
            String qIdForGridQid = "";

            #region Question Properties
            for (int n = 1; n < word.Length; n++)
            {
                if (!listOfKeyWords.Contains(word[n].ToUpper().Trim().Split(' ')[0].Trim()))
                    txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid Token : " + word[n].ToUpper().Trim().Split(' ')[0].Trim());

                string myText = "*" + word[n];

                if (myText.ToUpper().Trim().Contains("*QUESTION"))
                {
                    qTypeForGridQid = 0;
                    //QID
                    string[] xyz = myText.Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        if (Regex.IsMatch(xyz[1].Trim(), "^[a-zA-Z0-9]+$"))
                        {
                            if (!listOfQuestionIdForDupliCheck.Contains(xyz[1].Trim().Replace("?R", attributeR.AttributeValue)))
                            {
                                qIdForGridQid = xyz[1].Trim().Replace("?R", attributeR.AttributeValue);
                                myQuestion.QId = xyz[1].Trim().Replace("?R", attributeR.AttributeValue);
                                listOfQuestionIdForDupliCheck.Add(xyz[1].Trim().Replace("?R", attributeR.AttributeValue));
                                _globalQIds.Add(xyz[1].Trim().Replace("?R", attributeR.AttributeValue));

                                //if (myQuestion.QId == "SQ21")
                                //    MessageBox.Show("");
                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Duplicate QId " + xyz[1].Trim().Replace("?R", attributeR.AttributeValue) + ", QId must be unique");
                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid QId " + xyz[1].Trim().Replace("?R", attributeR.AttributeValue) + ", Must be started with Alpha");
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid QId syntax" + xyz[0].Trim() + ", Only Qid exist after *QUESTION");

                }
                //Question Type
                else if (myText.ToUpper().Trim().Contains("*IMGLIST"))
                {
                    // Image list (display only): attribute list like *SR/*MR, each attribute's image from *PICT "file"
                    myQuestion.QType = "21"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                }
                else if (myText.ToUpper().Trim().Contains("*SR") && !myText.ToUpper().Trim().Contains("*GRIDSR"))
                { myQuestion.QType = "1"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*MR") && !myText.ToUpper().Trim().Contains("*GRIDMR"))
                { myQuestion.QType = "2"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*OPEN") && !myText.ToUpper().Trim().Contains("*ALPHALIST"))
                { myQuestion.QType = "3"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*NUMBER") && !myText.ToUpper().Trim().Contains("*NUMBEROFRESPONSE"))
                { myQuestion.QType = "4"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*RANK"))
                { myQuestion.QType = "5"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*IMAGE") && !myText.ToUpper().Trim().Contains("*CAPTUREIMAGE"))
                {
                    myQuestion.QType = "6"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());

                    //string[] xy = word[n].Trim().Split(' ');
                    //if (xy.Length == 2)
                    //{
                    //    string[] xyz = xy[1].Split('"');
                    //    if (xyz.Length != 3)
                    //        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xyz[2]);
                    //    else
                    //        myQuestion.FilePath = xyz[1];

                    //}
                    //else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *IMAGE is invalid ");

                }
                else if (myText.ToUpper().Trim().Contains("*GRIDSR"))
                {
                    myQuestion.QType = "7"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                }
                else if (myText.ToUpper().Trim().Contains("*PSCALE"))
                {
                    myQuestion.QType = "32"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                }
                else if (myText.ToUpper().Trim().Contains("*NPS"))
                {
                    myQuestion.QType = "61"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                }
                else if (myText.ToUpper().Trim().Contains("*GRIDMR"))
                {
                    myQuestion.QType = "8"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                    qTypeForGridQid = 8;
                }
                else if (myText.ToUpper().Trim().Contains("*MEDIA"))
                { myQuestion.QType = "9"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*RECORDING"))
                { myQuestion.QType = "10"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*CAPTUREVIDEO"))
                { myQuestion.QType = "11"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*ALPHALIST"))
                { myQuestion.QType = "12"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*NUMLIST") && !myText.ToUpper().Trim().Contains("*NUMLISTTOTAL"))
                { myQuestion.QType = "13"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*DATE"))
                { myQuestion.QType = "14"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*TIMER"))
                {
                    // Countdown that locks Next; seconds from *DELAY n. Must come before *TIME, which also matches "*TIMER".
                    myQuestion.QType = "34"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                }
                else if (myText.ToUpper().Trim().Contains("*TIME"))
                { myQuestion.QType = "15"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*CAPTUREIMAGE"))
                { myQuestion.QType = "16"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*NUMLISTTOTAL"))
                { myQuestion.QType = "17"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*AUTOCOMPLETE") && !myText.ToUpper().Trim().Contains("*AUTOCOMPLETELIST") && !myText.ToUpper().Trim().Contains("*AUTOCOMPLETEANS"))
                {
                    myQuestion.QType = "22"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                    hasSingleDropdown = true;
                }
                else if (myText.ToUpper().Trim().Contains("*AUTOCOMPLETELIST"))
                {
                    myQuestion.QType = "22"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                    hasSingleDropdown = false;
                }
                else if (myText.ToUpper().Trim().Contains("*AUTOCOMPLETEANS"))
                { myQuestion.QType = "23"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*DROPDOWN") && !myText.ToUpper().Trim().Contains("*DROPDOWNLIST"))
                {
                    myQuestion.QType = "24"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                    hasSingleDropdown = true;
                }
                else if (myText.ToUpper().Trim().Contains("*DROPDOWNLIST"))
                { myQuestion.QType = "24"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*DRAGDROP"))
                { myQuestion.QType = "26"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*GRIDHYBRID"))
                {
                    // Grid with a number or text cell per column (column type from *NUMBER / *ALPHA on the grid list)
                    myQuestion.QType = "29"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                    qTypeForGridQid = 8;
                }
                else if (myText.ToUpper().Trim().Contains("*GRIDNUM"))
                {
                    myQuestion.QType = "27"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                    qTypeForGridQid = 8;
                }
                else if (myText.ToUpper().Trim().Contains("*GRIDALPHA"))
                {
                    myQuestion.QType = "28"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                    qTypeForGridQid = 8;
                }
                else if (myText.ToUpper().Trim().Contains("*MAXDIFF"))
                { myQuestion.QType = "40"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*GPS"))
                { myQuestion.QType = "41"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*FORM") && !myText.ToUpper().Trim().Contains("*SHOWASFORM"))
                {
                    myQuestion.QType = "48";
                    QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                }
                else if (myText.ToUpper().Trim().Contains("*INFO"))
                { myQuestion.QType = "49"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*END") && !myText.ToUpper().Trim().Contains("*ENDREC"))
                { myQuestion.QType = "50"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); hasEnd = true; }
                else if (myText.ToUpper().Trim().Contains("*TERMINATE"))
                { myQuestion.QType = "51"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); hasTerminate = true; }
                else if (myText.ToUpper().Trim().Contains("*FIFS"))
                {
                    myQuestion.QType = "60"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());

                    attributeMainFIName = new AttributeMain();
                    attributeMainFIName.QId = myQuestion.QId;
                    attributeMainFIName.AttributeEnglish = "FI Name";
                    attributeMainFIName.AttributeValue = "1";
                    attributeMainFIName.AttributeOrder = "1";
                    attributeMainFIName.LinkId1 = "3";
                    attributeMainFIName.ForceAndMsgOpt = "11";

                    attributeMainFICode = new AttributeMain();
                    attributeMainFICode.QId = myQuestion.QId;
                    attributeMainFICode.AttributeEnglish = "FI Code";
                    attributeMainFICode.AttributeValue = "2";
                    attributeMainFICode.AttributeOrder = "2";
                    attributeMainFICode.LinkId1 = "3";
                    attributeMainFICode.ForceAndMsgOpt = "11";

                    attributeMainFSName = new AttributeMain();
                    attributeMainFSName.QId = myQuestion.QId;
                    attributeMainFSName.AttributeEnglish = "FS Name";
                    //attributeMainFSName.AttributeEnglish = "FI Mobile No";
                    attributeMainFSName.AttributeValue = "3";
                    attributeMainFSName.AttributeOrder = "3";
                    attributeMainFSName.LinkId1 = "3";
                    attributeMainFSName.ForceAndMsgOpt = "11";

                    attributeMainFSCode = new AttributeMain();
                    attributeMainFSCode.QId = myQuestion.QId;
                    attributeMainFSCode.AttributeEnglish = "FS Code";
                    //attributeMainFSCode.AttributeEnglish = "FI Designation";
                    attributeMainFSCode.AttributeValue = "4";
                    attributeMainFSCode.AttributeOrder = "4";
                    attributeMainFSCode.LinkId1 = "3";
                    attributeMainFSCode.ForceAndMsgOpt = "11";

                    hasFIFS = true;
                }


                //else if (word[n].ToUpper().Trim().Contains(""))
                //    myQuestion.QType = "7";
                //else if (word[n].ToUpper().Trim().Contains(""))
                //    myQuestion.QType = "7";
                else if (myText.ToUpper().Trim().Contains("*RANDOM"))
                { myQuestion.HasRandomAttrib = "2"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*ROT") && !myText.ToUpper().Trim().Contains("*QROT") && !myText.ToUpper().Trim().Contains("*GROUPROT") && !myText.ToUpper().Trim().Contains("*OTPGROUPROT") && !myText.ToUpper().Trim().Contains("*OTPROTGROUP") && !myText.ToUpper().Trim().Contains("*OTPROTGROUPROT"))
                { myQuestion.HasRandomAttrib = "1"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                //Group Rot Not Option
                else if (myText.ToUpper().Trim().Contains("*OTPGROUPROT"))
                { myQuestion.HasRandomAttrib = "10"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                //Optioin Rot Not Group
                else if (myText.ToUpper().Trim().Contains("*OTPROTGROUP"))
                { myQuestion.HasRandomAttrib = "01"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                //Group Rot Option Rot
                else if (myText.ToUpper().Trim().Contains("*OTPROTGROUPROT"))
                { myQuestion.HasRandomAttrib = "11"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*FROT"))
                { myQuestion.HasRandomAttrib = "11"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }


                else if (myText.ToUpper().Trim().Contains("*QROT"))
                { myQuestion.HasRandomQntr = "1"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*GROUPROT") && !myText.ToUpper().Trim().Contains("*OTPGROUPROT") && !myText.ToUpper().Trim().Contains("*OTPROTGROUPROT"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success)
                            myQuestion.HasMessageLogic = xyz[1].Trim();
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *GROUPROT is invalid ");

                }
                else if (myText.ToUpper().Trim().Contains("*FONTSIZE"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success)
                            myQuestion.WrittenOEInPaper = xyz[1].Trim();
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *FONTSIZE is invalid ");

                }
                else if (myText.ToUpper().Trim() == "*OPTIONAL")
                {
                    // Capture image / video may be skipped: the app treats NoOfResponseMin = 0 as optional
                    listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                    if (!string.IsNullOrEmpty(myQuestion.NoOfResponseMin) && myQuestion.NoOfResponseMin != "0")
                        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " *OPTIONAL cannot be combined with *MIN " + myQuestion.NoOfResponseMin);
                    myQuestion.NoOfResponseMin = "0";
                    hasOptional = true;
                }
                else if (myText.ToUpper().Trim().Contains("*MIN"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success || Regex.Match(xyz[1].Trim(), @"^\d.+$").Success)
                            myQuestion.NoOfResponseMin = xyz[1].Trim();
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *MIN is invalid ");

                }
                else if (myText.ToUpper().Trim().StartsWith("*MAXTIME"))
                {
                    // Maximum video length in minutes for *CAPTUREVIDEO (e.g. 2 or 2.5), stored in
                    // NumberOfColumn. Must come before *MAX, which would also match "*MAXTIME".
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        decimal minutes;
                        if (Regex.IsMatch(xyz[1].Trim(), @"^\d+(\.\d+)?$")
                            && decimal.TryParse(xyz[1].Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out minutes)
                            && minutes > 0)
                            maxVideoMinutes = xyz[1].Trim();
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " *MAXTIME must be a positive number of minutes (e.g. 2 or 2.5) " + xyz[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *MAXTIME is invalid, use *MAXTIME 2 ");
                }
                else if (myText.ToUpper().Trim().Contains("*MAX") && !myText.ToUpper().Trim().Contains("*MAXDIFF"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success || Regex.Match(xyz[1].Trim(), @"^\d.+$").Success)
                            myQuestion.NoOfResponseMax = xyz[1].Trim();
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *MAX is invalid ");
                }
                else if (myText.ToUpper().Trim().Contains("*COLUMN"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success)
                            myQuestion.NumberOfColumn = xyz[1].Trim();
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *COLUMN is invalid ");
                }
                else if (myText.ToUpper().Trim().Contains("*IMGADJBY"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success)
                            myQuestion.HasMediaPath = xyz[1].Trim();
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *IMGADJ is invalid ");
                }
                else if (myText.ToUpper().Trim().Contains("*IMGSIZE"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success)
                            myQuestion.HasMediaPath = xyz[1].Trim();
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *IMGADJ is invalid ");
                }
                else if (myText.ToUpper().Trim().Contains("*JUMPFOR"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success)
                            myQuestion.ResumeQntrJump = xyz[1].Trim();
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *JUMPFOR is invalid ");
                }
                else if (myText.ToUpper().Trim().Contains("*BLOCK"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success)
                            myQuestion.ResumeQntrJump = xyz[1].Trim();
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *BLOCK is invalid ");
                }
                else if (myText.ToUpper().Trim().Contains("*HORIZONTAL"))
                { myQuestion.NumberOfColumn = "2"; }
                else if (myText.ToUpper().Trim().Contains("*DUMMY1"))
                { myQuestion.HasAutoResponse = "1"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*DUMMY2"))
                { myQuestion.HasAutoResponse = "2"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*DELAY"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success)
                        {
                            myQuestion.ShowInReport = xyz[1].Trim();
                            //listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());
                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *DELAY is invalid ");

                }
                else if (myText.ToUpper().Trim().Contains("*NOBACKBTN"))
                { myQuestion.DisplayBackButton = "1"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*NONEXTBTN"))
                { myQuestion.DisplayNextButton = "1"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*GEOTAG"))
                { myQuestion.ForceToTakeOE = "1"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*ADDRESS1"))
                { myQuestion.DisplayJumpButton = "1"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*ADDRESS2"))
                { myQuestion.DisplayJumpButton = "2"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*ADDRESS3"))
                { myQuestion.DisplayJumpButton = "3"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*ADDRESS4"))
                { myQuestion.DisplayJumpButton = "4"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*TBC"))
                { myQuestion.DisplayJumpButton = "TBC"; listOfQuestionProperties.Add(word[n].ToUpper().Trim()); }
                else if (myText.ToUpper().Trim().Contains("*SHOWASFORM"))
                {
                    myQuestion.NumberOfColumn = "3"; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                }
                else if (myText.ToUpper().Trim().Contains("*SHOWASCARD"))
                {
                    myQuestion.NumberOfColumn = "4"; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                }
                else if (myText.ToUpper().Trim().Contains("*ADDSEARCH"))
                {
                    myQuestion.NumberOfColumn = "99"; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                }
                else if (myText.ToUpper().Trim().Contains("*DIRIMAGE"))
                {
                    myQuestion.WrittenOEInPaper = "1"; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                }
                else if (myText.ToUpper().Trim().Contains("*SHOWASNUMTEXT"))
                {
                    myQuestion.WrittenOEInPaper = "1"; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                }
                else if (myText.ToUpper().Trim().Contains("*INRLD"))
                {
                    myQuestion.ForceToTakeOE = "1"; listOfQuestionProperties.Add(word[n].ToUpper().Trim());
                }
                else if (myText.ToUpper().Trim().Contains("*PICT"))
                {
                    //myQuestion.QType = "6"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());

                    string[] xy = word[n].Trim().Split(' ');
                    if (xy.Length == 2)
                    {
                        string[] xyz = xy[1].Split('"');
                        if (xyz.Length != 3)
                            txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xyz[2]);
                        else
                            myQuestion.FilePath = xyz[1];

                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *PICT is invalid ");

                }
                else if (myText.ToUpper().Trim().Contains("*VIDEO"))
                {
                    //myQuestion.QType = "6"; QTypeCounter++; listOfQuestionProperties.Add(word[n].ToUpper().Trim());

                    string[] xy = word[n].Trim().Split(' ');
                    if (xy.Length == 2)
                    {
                        string[] xyz = xy[1].Split('"');
                        if (xyz.Length != 3)
                            txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xyz[2]);
                        else
                            myQuestion.FilePath = xyz[1];

                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *VIDEO is invalid ");

                }

                //************************************* Attribute Filter ***********************************************
                else if (myText.ToUpper().Trim().Contains("*INCLUDE") && !myText.ToUpper().Trim().Contains("*INCLUDEGRIDLIST"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        string[] abc = xyz[1].Trim().Split(new Char[] { '[', ']' });
                        if (Regex.Match(abc[1].Trim(), "^[a-zA-Z0-9]+$").Success)
                        {
                            if (listOfQuestionIdForDupliCheck.Contains(abc[1].Trim()))
                            {
                                myAttributeFilter.ProjectId = projectInfoScript.ProjectCode;
                                myAttributeFilter.QId = myQuestion.QId;
                                myAttributeFilter.InheritedQId = abc[1].Trim();
                                myAttributeFilter.FilterType = "1";
                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid QId : " + abc[1].Trim());
                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " QId must be followed by Alpha Charecter " + abc[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *EXCLUDE is invalid ");
                }
                else if (myText.ToUpper().Trim().Contains("*EXCLUDE"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        string[] abc = xyz[1].Trim().Split(new Char[] { '[', ']' });
                        if (Regex.Match(abc[1].Trim(), "^[a-zA-Z0-9]+$").Success)
                        {
                            if (listOfQuestionIdForDupliCheck.Contains(abc[1].Trim()))
                            {
                                myAttributeFilter.ProjectId = projectInfoScript.ProjectCode;
                                myAttributeFilter.QId = myQuestion.QId;
                                myAttributeFilter.InheritedQId = abc[1].Trim();
                                myAttributeFilter.FilterType = "2";
                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid QId : " + abc[1].Trim());
                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " QId must be followed by Alpha Charecter " + abc[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *EXCLUDE is invalid ");
                }
                else if (myText.ToUpper().Trim().Contains("*USEGRIDLIST"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        string[] abc = xyz[1].Trim().Split(new Char[] { '\"' });
                        if (Regex.Match(abc[1].Trim(), "^[a-zA-Z0-9]+$").Success)
                        {
                            if (listOfGridListForDupliCheck.Contains(abc[1].Trim()))
                            {
                                currentGridListName = abc[1].Trim();

                                if (hasSingleDropdown == true)
                                {
                                    attributeSingleDropDown = new AttributeMain();
                                    attributeSingleDropDown.QId = myQuestion.QId;
                                    attributeSingleDropDown.AttributeEnglish = "";
                                    attributeSingleDropDown.AttributeValue = "1";
                                    attributeSingleDropDown.AttributeOrder = "1";
                                    attributeSingleDropDown.LinkId1 = "1";
                                    attributeSingleDropDown.LinkId2 = currentGridListName;
                                    attributeSingleDropDown.ForceAndMsgOpt = "11";
                                }
                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid GridListName : " + abc[1].Trim());
                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " GridList Name must be followed by Alpha Charecter " + abc[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *USEGRIDLIST is invalid ");
                }
                else if (myText.ToUpper().Trim().Contains("*INCLUDEGRIDLIST"))
                {
                    string[] xyz = word[n].Trim().Split(' ');
                    if (xyz.Length == 2)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        string[] abc = xyz[1].Trim().Split(new Char[] { '[', ']' });
                        if (Regex.Match(abc[1].Trim(), "^[a-zA-Z0-9]+$").Success)
                        {
                            if (listOfQuestionIdForDupliCheck.Contains(abc[1].Trim()))
                            {
                                GridFilterQId = abc[1].Trim();
                                GridFilterType = "1";
                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid QId : " + abc[1].Trim());
                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " QId must be followed by Alpha Charecter " + abc[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *EXCLUDE is invalid ");

                }
                else if (myText.ToUpper().Trim().Contains("*DKCS"))
                {
                    string[] xyz = word[n].Trim().Split(new Char[] { '\"' });
                    if (xyz.Length == 5)
                    {
                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                        //string[] abc = xyz[1].Trim().Split(new Char[] { '\"' });
                        if (xyz[1].Trim() != "")
                        {
                            if (Regex.Match(xyz[3].Trim(), @"^\d+$").Success)
                            {
                                hasDKCS = true;

                                attributeMain1 = new AttributeMain();
                                //attributeMain1.QId = currentQuestion.QId;
                                attributeMain1.QId = myQuestion.QId;
                                attributeMain1.AttributeEnglish = "";
                                attributeMain1.AttributeValue = "1";
                                attributeMain1.AttributeOrder = "1";
                                attributeMain1.MinValue = "5";

                                attributeMain2 = new AttributeMain();
                                //attributeMain2.QId = currentQuestion.QId;
                                attributeMain2.QId = myQuestion.QId;
                                attributeMain2.AttributeEnglish = xyz[1].Trim();
                                attributeMain2.AttributeValue = xyz[3].Trim();
                                attributeMain2.AttributeOrder = "2";
                                attributeMain2.IsExclusive = "1";



                                //Add the attribute list 
                                //dicQidVsAttributeList.Add(myQuestion.QId, listOfAttributeMain1);
                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Attribute code must be Number " + xyz[3].Trim());
                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Attribute Label missing " + xyz[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *DKCS is invalid ");
                }
                else if (myText.ToUpper().Trim().Contains("IF"))
                {
                    LogicalSyntax myLogicalSyntax = new LogicalSyntax();

                    //string ifCondition = word[n].Split(new Char[] { '[', ']' })[1];

                    string ifCondition = word[n].Substring(word[n].IndexOf('[') + 1);
                    ifCondition = ifCondition.Substring(0, ifCondition.LastIndexOf(']')).Replace("?R", attributeR.AttributeValue);

                    // Check logical Expression
                    if (!checkLogicalExp.checkIfCondition(ifCondition, listOfQuestionIdForDupliCheck))
                        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + ifCondition);

                    myLogicalSyntax.ThenValue = myQuestion.QId;
                    myLogicalSyntax.QId = myQuestion.QId;
                    myLogicalSyntax.LogicTypeId = "4";
                    myLogicalSyntax.IfCondition = ifCondition;

                    //Add in list
                    listOfLogicalSyntaxTemp.Add(myLogicalSyntax);
                }
                //************************************* End of Attribute Filter ****************************************

            }
            #endregion

            //Check Question properties is duplicate or not

            var query = listOfQuestionProperties.GroupBy(x => x)
                  .Where(g => g.Count() > 1)
                  .Select(y => y.Key)
                  .ToList();

            if (query.Count > 0)
                txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Duplicate Token ");

            if (myQuestion.QType == null)
                txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Question Type must be exist ");

            string questionText = "";
            strline = lines[++i];
            bool getquestionText = false;
            while (!isAttribute(strline) && !strline.Substring(0, 1).Contains("*"))
            {
                int curlyLineNum; dicLine.TryGetValue(i + 1, out curlyLineNum);
                CheckCurlyReferences(strline, curlyLineNum, txtWriter);
                questionText = questionText + strline + "<br>";
                strline = lines[++i];
                getquestionText = true;
            }

            if (questionText == "")
                txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid Question Text : should not exist");
            myQuestion.QuestionEnglish = questionText.Replace("?R", attributeR.AttributeValue).Replace("xyz", attributeR.AttributeEnglish);
            myQuestion.SilentRecording = silentRecording;

            //add question object to list
            listOfQuestionTemp.Add(myQuestion);
            currentQuestionTemp = myQuestion;



            //****************************************************this portion is for question attribute ********************************

            if (getquestionText == true && strline.Substring(0, 1).Contains("*"))
            {
                if (i < lines.Count - 1)
                    i--;
            }

            List<AttributeMain> listOfAttributeMain = new List<AttributeMain>();
            int index = 1;

            List<String> listOfAttributeValueForDupliCheck = new List<string>();
            List<String> listOfAttributeLabelForDupliCheck = new List<string>();

            if (hasDKCS == true)
            {
                listOfAttributeMain.Add(attributeMain1);
                listOfAttributeMain.Add(attributeMain2);
                hasDKCS = false;
            }

            if (hasFIFS == true)
            {
                listOfAttributeMain.Add(attributeMainFIName);
                listOfAttributeMain.Add(attributeMainFICode);
                listOfAttributeMain.Add(attributeMainFSName);
                listOfAttributeMain.Add(attributeMainFSCode);

                hasFIFS = false;
            }

            if (hasSingleDropdown == true)
            {
                listOfAttributeMain.Add(attributeSingleDropDown);
                hasSingleDropdown = false;
            }

            #region USEGRIDLIST
            //This is for single Dropdown

            #endregion


            #region USELIST



            if (strline.Split(' ')[0].ToUpper().Contains("*USELIST"))
            {
                string[] word1 = strline.Split(' ');
                if (word1.Length == 2)
                {
                    if (word1[1].Split('"').Length == 3)
                    {
                        if (dicListNameVsList.ContainsKey(word1[1].Split('"')[1].Trim()))
                        {
                            if (dicListNameVsList.ContainsKey(word1[1].Split('"')[1].Trim()))
                            {
                                List<AttributeMain> listOfAttributeTemp = new List<AttributeMain>(dicListNameVsList[word1[1].Split('"')[1].Trim()]);

                                if (myQuestion.QType == "7" || myQuestion.QType == "26" || myQuestion.QType == "40" || myQuestion.QType == "61")
                                {
                                    if (currentGridListName != "")
                                    {
                                        for (int x = 0; x < listOfAttributeTemp.Count; x++)
                                        {


                                            AttributeMain myAttributeMain = new AttributeMain();
                                            //myAttributeMain = listOfAttributeTemp[x];
                                            myAttributeMain.ProjectId = listOfAttributeTemp[x].ProjectId;
                                            myAttributeMain.QId = listOfAttributeTemp[x].QId;
                                            myAttributeMain.AttributeEnglish = listOfAttributeTemp[x].AttributeEnglish;
                                            myAttributeMain.AttributeBengali = listOfAttributeTemp[x].AttributeBengali;
                                            myAttributeMain.AttributeValue = listOfAttributeTemp[x].AttributeValue;
                                            myAttributeMain.AttributeOrder = listOfAttributeTemp[x].AttributeOrder;
                                            myAttributeMain.TakeOpenended = listOfAttributeTemp[x].TakeOpenended;
                                            myAttributeMain.IsExclusive = listOfAttributeTemp[x].IsExclusive;
                                            myAttributeMain.LinkId1 = listOfAttributeTemp[x].LinkId1;
                                            myAttributeMain.LinkId2 = listOfAttributeTemp[x].LinkId2;
                                            myAttributeMain.MinValue = listOfAttributeTemp[x].MinValue;
                                            myAttributeMain.MaxValue = listOfAttributeTemp[x].MaxValue;
                                            myAttributeMain.ForceAndMsgOpt = listOfAttributeTemp[x].ForceAndMsgOpt;
                                            myAttributeMain.GroupName = listOfAttributeTemp[x].GroupName;
                                            myAttributeMain.FilterQid = listOfAttributeTemp[x].FilterQid;
                                            myAttributeMain.FilterType = listOfAttributeTemp[x].FilterType;
                                            myAttributeMain.ExcepValue = listOfAttributeTemp[x].ExcepValue;
                                            myAttributeMain.Comments = listOfAttributeTemp[x].Comments;
                                            myAttributeMain.AttributeLang3 = listOfAttributeTemp[x].AttributeLang3;
                                            myAttributeMain.AttributeLang4 = listOfAttributeTemp[x].AttributeLang4;
                                            myAttributeMain.AttributeLang5 = listOfAttributeTemp[x].AttributeLang5;
                                            myAttributeMain.AttributeLang6 = listOfAttributeTemp[x].AttributeLang6;
                                            myAttributeMain.AttributeLang7 = listOfAttributeTemp[x].AttributeLang7;
                                            myAttributeMain.AttributeLang8 = listOfAttributeTemp[x].AttributeLang8;
                                            myAttributeMain.AttributeLang9 = listOfAttributeTemp[x].AttributeLang9;
                                            myAttributeMain.AttributeLang10 = listOfAttributeTemp[x].AttributeLang10;


                                            listOfAttributeMain.Add(myAttributeMain);
                                            listOfAttributeMain[x].LinkId1 = "1";
                                            listOfAttributeMain[x].LinkId2 = currentGridListName;

                                            listOfAttributeMain[x].FilterQid = GridFilterQId;
                                            listOfAttributeMain[x].FilterType = GridFilterType;

                                            index++;

                                        }
                                    }
                                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " List unavailable");

                                }
                                else if (myQuestion.QType == "8")
                                {
                                    if (currentGridListName != "")
                                    {
                                        for (int x = 0; x < listOfAttributeTemp.Count; x++)
                                        {
                                            AttributeMain myAttributeMain = new AttributeMain();
                                            //myAttributeMain = listOfAttributeTemp[x];
                                            myAttributeMain.ProjectId = listOfAttributeTemp[x].ProjectId;
                                            myAttributeMain.QId = listOfAttributeTemp[x].QId;
                                            myAttributeMain.AttributeEnglish = listOfAttributeTemp[x].AttributeEnglish;
                                            myAttributeMain.AttributeBengali = listOfAttributeTemp[x].AttributeBengali;
                                            myAttributeMain.AttributeValue = listOfAttributeTemp[x].AttributeValue;
                                            myAttributeMain.AttributeOrder = listOfAttributeTemp[x].AttributeOrder;
                                            myAttributeMain.TakeOpenended = listOfAttributeTemp[x].TakeOpenended;
                                            myAttributeMain.IsExclusive = listOfAttributeTemp[x].IsExclusive;
                                            myAttributeMain.LinkId1 = listOfAttributeTemp[x].LinkId1;
                                            myAttributeMain.LinkId2 = listOfAttributeTemp[x].LinkId2;
                                            myAttributeMain.MinValue = listOfAttributeTemp[x].MinValue;
                                            myAttributeMain.MaxValue = listOfAttributeTemp[x].MaxValue;
                                            myAttributeMain.ForceAndMsgOpt = listOfAttributeTemp[x].ForceAndMsgOpt;
                                            myAttributeMain.GroupName = listOfAttributeTemp[x].GroupName;
                                            myAttributeMain.FilterQid = listOfAttributeTemp[x].FilterQid;
                                            myAttributeMain.FilterType = listOfAttributeTemp[x].FilterType;
                                            myAttributeMain.ExcepValue = listOfAttributeTemp[x].ExcepValue;
                                            myAttributeMain.Comments = listOfAttributeTemp[x].Comments;
                                            myAttributeMain.AttributeLang3 = listOfAttributeTemp[x].AttributeLang3;
                                            myAttributeMain.AttributeLang4 = listOfAttributeTemp[x].AttributeLang4;
                                            myAttributeMain.AttributeLang5 = listOfAttributeTemp[x].AttributeLang5;
                                            myAttributeMain.AttributeLang6 = listOfAttributeTemp[x].AttributeLang6;
                                            myAttributeMain.AttributeLang7 = listOfAttributeTemp[x].AttributeLang7;
                                            myAttributeMain.AttributeLang8 = listOfAttributeTemp[x].AttributeLang8;
                                            myAttributeMain.AttributeLang9 = listOfAttributeTemp[x].AttributeLang9;
                                            myAttributeMain.AttributeLang10 = listOfAttributeTemp[x].AttributeLang10;

                                            listOfAttributeMain.Add(myAttributeMain);
                                            listOfAttributeMain[x].LinkId1 = "2";
                                            listOfAttributeMain[x].LinkId2 = currentGridListName;

                                            listOfAttributeMain[x].FilterQid = GridFilterQId;
                                            listOfAttributeMain[x].FilterType = GridFilterType;

                                            index++;
                                        }
                                    }
                                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " List unavailable");


                                }
                                else if (myQuestion.QType == "22")
                                {
                                    if (currentGridListName != "")
                                    {
                                        for (int x = 0; x < listOfAttributeTemp.Count; x++)
                                        {
                                            AttributeMain myAttributeMain = new AttributeMain();
                                            //myAttributeMain = listOfAttributeTemp[x];
                                            myAttributeMain.ProjectId = listOfAttributeTemp[x].ProjectId;
                                            myAttributeMain.QId = listOfAttributeTemp[x].QId;
                                            myAttributeMain.AttributeEnglish = listOfAttributeTemp[x].AttributeEnglish;
                                            myAttributeMain.AttributeBengali = listOfAttributeTemp[x].AttributeBengali;
                                            myAttributeMain.AttributeValue = listOfAttributeTemp[x].AttributeValue;
                                            myAttributeMain.AttributeOrder = listOfAttributeTemp[x].AttributeOrder;
                                            myAttributeMain.TakeOpenended = listOfAttributeTemp[x].TakeOpenended;
                                            myAttributeMain.IsExclusive = listOfAttributeTemp[x].IsExclusive;
                                            myAttributeMain.LinkId1 = listOfAttributeTemp[x].LinkId1;
                                            myAttributeMain.LinkId2 = listOfAttributeTemp[x].LinkId2;
                                            myAttributeMain.MinValue = listOfAttributeTemp[x].MinValue;
                                            myAttributeMain.MaxValue = listOfAttributeTemp[x].MaxValue;
                                            myAttributeMain.ForceAndMsgOpt = listOfAttributeTemp[x].ForceAndMsgOpt;
                                            myAttributeMain.GroupName = listOfAttributeTemp[x].GroupName;
                                            myAttributeMain.FilterQid = listOfAttributeTemp[x].FilterQid;
                                            myAttributeMain.FilterType = listOfAttributeTemp[x].FilterType;
                                            myAttributeMain.ExcepValue = listOfAttributeTemp[x].ExcepValue;
                                            myAttributeMain.Comments = listOfAttributeTemp[x].Comments;
                                            myAttributeMain.AttributeLang3 = listOfAttributeTemp[x].AttributeLang3;
                                            myAttributeMain.AttributeLang4 = listOfAttributeTemp[x].AttributeLang4;
                                            myAttributeMain.AttributeLang5 = listOfAttributeTemp[x].AttributeLang5;
                                            myAttributeMain.AttributeLang6 = listOfAttributeTemp[x].AttributeLang6;
                                            myAttributeMain.AttributeLang7 = listOfAttributeTemp[x].AttributeLang7;
                                            myAttributeMain.AttributeLang8 = listOfAttributeTemp[x].AttributeLang8;
                                            myAttributeMain.AttributeLang9 = listOfAttributeTemp[x].AttributeLang9;
                                            myAttributeMain.AttributeLang10 = listOfAttributeTemp[x].AttributeLang10;

                                            listOfAttributeMain.Add(myAttributeMain);
                                            listOfAttributeMain[x].LinkId1 = "22";
                                            listOfAttributeMain[x].LinkId2 = currentGridListName;

                                            listOfAttributeMain[x].FilterQid = GridFilterQId;
                                            listOfAttributeMain[x].FilterType = GridFilterType;

                                            index++;
                                        }
                                    }
                                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " List unavailable");
                                }
                                else if (myQuestion.QType == "27" || myQuestion.QType == "28" || myQuestion.QType == "29")
                                {
                                    if (currentGridListName != "")
                                    {
                                        for (int x = 0; x < listOfAttributeTemp.Count; x++)
                                        {
                                            AttributeMain myAttributeMain = new AttributeMain();
                                            //myAttributeMain = listOfAttributeTemp[x];
                                            myAttributeMain.ProjectId = listOfAttributeTemp[x].ProjectId;
                                            myAttributeMain.QId = listOfAttributeTemp[x].QId;
                                            myAttributeMain.AttributeEnglish = listOfAttributeTemp[x].AttributeEnglish;
                                            myAttributeMain.AttributeBengali = listOfAttributeTemp[x].AttributeBengali;
                                            myAttributeMain.AttributeValue = listOfAttributeTemp[x].AttributeValue;
                                            myAttributeMain.AttributeOrder = listOfAttributeTemp[x].AttributeOrder;
                                            myAttributeMain.TakeOpenended = listOfAttributeTemp[x].TakeOpenended;
                                            myAttributeMain.IsExclusive = listOfAttributeTemp[x].IsExclusive;
                                            myAttributeMain.LinkId1 = listOfAttributeTemp[x].LinkId1;
                                            myAttributeMain.LinkId2 = listOfAttributeTemp[x].LinkId2;
                                            myAttributeMain.MinValue = listOfAttributeTemp[x].MinValue;
                                            myAttributeMain.MaxValue = listOfAttributeTemp[x].MaxValue;
                                            myAttributeMain.ForceAndMsgOpt = listOfAttributeTemp[x].ForceAndMsgOpt;
                                            myAttributeMain.GroupName = listOfAttributeTemp[x].GroupName;
                                            myAttributeMain.FilterQid = listOfAttributeTemp[x].FilterQid;
                                            myAttributeMain.FilterType = listOfAttributeTemp[x].FilterType;
                                            myAttributeMain.ExcepValue = listOfAttributeTemp[x].ExcepValue;
                                            myAttributeMain.Comments = listOfAttributeTemp[x].Comments;
                                            myAttributeMain.AttributeLang3 = listOfAttributeTemp[x].AttributeLang3;
                                            myAttributeMain.AttributeLang4 = listOfAttributeTemp[x].AttributeLang4;
                                            myAttributeMain.AttributeLang5 = listOfAttributeTemp[x].AttributeLang5;
                                            myAttributeMain.AttributeLang6 = listOfAttributeTemp[x].AttributeLang6;
                                            myAttributeMain.AttributeLang7 = listOfAttributeTemp[x].AttributeLang7;
                                            myAttributeMain.AttributeLang8 = listOfAttributeTemp[x].AttributeLang8;
                                            myAttributeMain.AttributeLang9 = listOfAttributeTemp[x].AttributeLang9;
                                            myAttributeMain.AttributeLang10 = listOfAttributeTemp[x].AttributeLang10;

                                            // Grid number/text rows: the app reads the row image from Comments,
                                            // ForceAndMsgOpt only means mandatory (11)
                                            if (!string.IsNullOrEmpty(myAttributeMain.ForceAndMsgOpt) && myAttributeMain.ForceAndMsgOpt != "11")
                                            {
                                                myAttributeMain.Comments = myAttributeMain.ForceAndMsgOpt;
                                                myAttributeMain.ForceAndMsgOpt = "";
                                            }

                                            listOfAttributeMain.Add(myAttributeMain);
                                            listOfAttributeMain[x].LinkId1 = myQuestion.QType;
                                            listOfAttributeMain[x].LinkId2 = currentGridListName;

                                            listOfAttributeMain[x].FilterQid = GridFilterQId;
                                            listOfAttributeMain[x].FilterType = GridFilterType;

                                            index++;
                                        }
                                    }
                                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " List unavailable");
                                }
                                else
                                {
                                    //Start pronab added
                                    for (int x = 0; x < listOfAttributeTemp.Count; x++)
                                    {
                                        if (!listOfAttributeTemp[x].AttributeEnglish.Contains("*"))
                                        {
                                            listOfAttributeMain.Add(listOfAttributeTemp[x]);
                                            index++;
                                        }
                                        else
                                        {
                                            AttributeMain attributeMain = new AttributeMain();
                                            //*********** If grid attribute has property ********************

                                            #region Attribute Properties
                                            string[] myKey = listOfAttributeTemp[x].AttributeEnglish.Split('*');

                                            attributeMain.AttributeEnglish = myKey[0].Trim();
                                            attributeMain.AttributeValue = listOfAttributeTemp[x].AttributeValue;
                                            attributeMain.AttributeOrder = listOfAttributeTemp[x].AttributeOrder;

                                            for (int n = 1; n < myKey.Length; n++)
                                            {
                                                if (("*" + myKey[n]).ToUpper().Trim().Contains("*MIN") || ("*" + myKey[n]).ToUpper().Trim().Contains("*MAX") || myKey[n].ToUpper().Trim().Contains("USEGRIDLIST"))
                                                {
                                                    if (!listOfKeyWords.Contains(myKey[n].ToUpper().Trim().Split(' ')[0]))
                                                        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid token " + myKey[n].ToUpper().Trim());

                                                    if (("*" + myKey[n]).ToUpper().Trim().Contains("*MIN"))
                                                    {
                                                        string[] xyz = myKey[n].Split(' ');
                                                        if (xyz.Length >= 2)
                                                        {
                                                            if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success || Regex.Match(xyz[1].Trim(), @"^\d.+$").Success)
                                                                attributeMain.MinValue = xyz[1].Trim();
                                                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                                                        }
                                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *MIN is invalid ");
                                                    }
                                                    else if (("*" + myKey[n]).ToUpper().Trim().Contains("*MAX"))
                                                    {
                                                        string[] xyz = myKey[n].Split(' ');
                                                        if (xyz.Length >= 2)
                                                        {
                                                            if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success || Regex.Match(xyz[1].Trim(), @"^\d.+$").Success)
                                                                attributeMain.MaxValue = xyz[1].Trim();
                                                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                                                        }
                                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *Max is invalid ");
                                                    }
                                                }
                                                else if (myKey[n].ToUpper().Trim().Contains("PICT"))
                                                {
                                                    string[] xy = myKey[n].Trim().Split(' ');
                                                    if (xy.Length == 2)
                                                    {
                                                        listOfQuestionProperties.Add(xy[0].ToUpper().Trim());

                                                        string[] xyz = xy[1].Split('"');
                                                        if (xyz.Length != 3)
                                                            txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xy[2]);
                                                        else
                                                        {
                                                            if (myQuestion.QType == "17" || myQuestion.QType == "12" || myQuestion.QType == "13" || myQuestion.QType == "27" || myQuestion.QType == "28" || myQuestion.QType == "29")
                                                                attributeMain.Comments = xyz[1].Trim();
                                                            else
                                                                attributeMain.ForceAndMsgOpt = xyz[1].Trim();
                                                        }
                                                    }
                                                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *PICT is invalid ");

                                                }
                                                else if (myKey[n].ToUpper().Trim().Contains("VIDEO"))
                                                {
                                                    string[] xy = myKey[n].Trim().Split(' ');
                                                    if (xy.Length == 2)
                                                    {
                                                        listOfQuestionProperties.Add(xy[0].ToUpper().Trim());

                                                        string[] xyz = xy[1].Split('"');
                                                        if (xyz.Length != 3)
                                                            txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xy[2]);
                                                        else
                                                            attributeMain.ForceAndMsgOpt = xyz[1].Trim();
                                                    }
                                                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *VIDEO is invalid ");

                                                }
                                                else
                                                {
                                                    if (!listOfKeyWords.Contains(myKey[n].ToUpper().Trim()))
                                                        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid token " + myKey[n].ToUpper().Trim());

                                                    if (myKey[n].ToUpper().Trim().Contains("OPEN"))
                                                    {
                                                        attributeMain.TakeOpenended = "1";
                                                        if (myQuestion.QType == "48") txtWriter.WriteLine("Line : " + dicLine[i + 1] + " OPEN Should not be exist for Form attribute");
                                                    }
                                                    else if (myKey[n].ToUpper().Trim().Contains("NMUL"))
                                                    {
                                                        attributeMain.IsExclusive = "1";
                                                        if (myQuestion.QType == "48") txtWriter.WriteLine("Line : " + dicLine[i + 1] + " NMUL Should not be exist for Form attribute");

                                                    }
                                                    else if (myKey[n].ToUpper().Trim().Contains("MANDATORY"))
                                                        attributeMain.ForceAndMsgOpt = "11";
                                                    else if (myKey[n].ToUpper().Trim().Contains("NOCON"))
                                                    {
                                                        if (attributeMain.IsExclusive == "" || attributeMain.IsExclusive == null)
                                                            attributeMain.IsExclusive = "2";

                                                        if (myAttributeFilter.ExceptionalValue == null)
                                                            myAttributeFilter.ExceptionalValue = "";

                                                        myAttributeFilter.ExceptionalValue = myAttributeFilter.ExceptionalValue + attributeMain.AttributeValue + ",";

                                                        if (myQuestion.QType == "48") txtWriter.WriteLine("Line : " + dicLine[i + 1] + " NOCON Should not be exist for Form attribute");
                                                    }
                                                    else if (myKey[n].ToUpper().Trim().Contains("SR"))
                                                        attributeMain.LinkId1 = "1";
                                                    else if (myKey[n].ToUpper().Trim().Contains("MR"))
                                                        attributeMain.LinkId1 = "2";
                                                    else if (myKey[n].ToUpper().Trim().Contains("ALPHA"))
                                                        attributeMain.LinkId1 = "3";
                                                    else if (myKey[n].ToUpper().Trim().Contains("NUMBER"))
                                                        attributeMain.LinkId1 = "4";
                                                    else if (myKey[n].ToUpper().Trim().Contains("DATE"))
                                                        attributeMain.LinkId1 = "14";
                                                    else if (myKey[n].ToUpper().Trim().Contains("TIMER"))
                                                        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " *TIMER is a question type, it cannot be used on an attribute");
                                                    else if (myKey[n].ToUpper().Trim().Contains("TIME"))
                                                        attributeMain.LinkId1 = "15";
                                                    else if (myKey[n].ToUpper().Trim().Contains("AUTOCOMPLETE"))
                                                        attributeMain.LinkId1 = "22";
                                                    else if (myKey[n].ToUpper().Trim().Contains("DROPDOWN"))
                                                        attributeMain.LinkId1 = "24";

                                                }
                                            }
                                            #endregion

                                            listOfAttributeMain.Add(attributeMain);


                                            index++;

                                        }
                                        //End pronab added
                                    }
                                }


                                //listOfAttributeMain = dicQidVsAttributeList[word1[1].Split('"')[1].Trim()];
                                //index = listOfAttributeMain.Count + 1;
                            }
                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Duplicate Attribute list name/Qid" + word1[1].Split('"')[1].Trim());

                            for (int x = 0; x < listOfAttributeMain.Count; x++)
                            {
                                listOfAttributeValueForDupliCheck.Add(listOfAttributeMain[x].AttributeValue);
                                listOfAttributeLabelForDupliCheck.Add(listOfAttributeMain[x].AttributeEnglish);
                            }

                        }
                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid use list name" + word1[1].Split('"')[1].Trim());
                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for use list is wrong" + word1[1].Split('"')[1].Trim());
                }
                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for use list is wrong" + word1[1].Split('"')[1].Trim());

                if (getquestionText) i++;
                if (i + 1 < lines.Count)
                    strline = lines[++i];

            }
            #endregion

            #region Attribute with :
            if (isAttribute(strline))
            {
                while (!strline.Trim().Substring(0, 1).Contains("*"))
                {

                    //if (strline.Contains(":") && strline.Split(':').Length == 2)
                    if (strline.Contains(":"))
                    {
                        AttributeMain attributeMain = new AttributeMain();
                        String[] myWord = strline.Split(':');

                        if (Regex.Match(myWord[0].Trim(), @"^\d+$").Success)
                        {
                            if (!listOfAttributeValueForDupliCheck.Contains(myWord[0].Trim()))
                            {
                                attributeMain.AttributeValue = myWord[0].Trim();
                                attributeMain.AttributeOrder = myWord[0].Trim(); //index.ToString();
                                index++;

                                //Add value in list
                                listOfAttributeValueForDupliCheck.Add(myWord[0].Trim());
                                //ismile
                                //Add qid with value label for grid attribute condition
                                if (qTypeForGridQid == 8)
                                    listOfQuestionIdForDupliCheck.Add(qIdForGridQid + "_" + myWord[0].Trim());


                            }//else {Error Message}

                        }//else {Error Message}
                        string mylabel = strline.Substring(strline.IndexOf(":", 0) + 1);

                        if (myQuestion.QType == "48")
                        {
                            if (mylabel.Contains("*SR") & !mylabel.Contains("*USEGRIDLIST")) txtWriter.WriteLine("Line : " + dicLine[i + 1] + " USEGRIDLIST must be exist for Form attribute");
                            if (mylabel.Contains("*MR") & !mylabel.Contains("*USEGRIDLIST")) txtWriter.WriteLine("Line : " + dicLine[i + 1] + " USEGRIDLIST must be exist for Form attribute");
                            if (mylabel.Contains("*DROPDOWN") & !mylabel.Contains("*USEGRIDLIST")) txtWriter.WriteLine("Line : " + dicLine[i + 1] + " USEGRIDLIST must be exist for Form attribute");
                            if (mylabel.Contains("*AUTOCOMPLETE") & !mylabel.Contains("*USEGRIDLIST")) txtWriter.WriteLine("Line : " + dicLine[i + 1] + " USEGRIDLIST must be exist for Form attribute");
                            if (mylabel.ToUpper().Contains("*DELAY")) txtWriter.WriteLine("Line : " + dicLine[i + 1] + " *DELAY cannot be used on a Form attribute, put it on the *QUESTION line");
                            //if (mylabel.Contains("*NUMBER") & !mylabel.Contains("*MIN")) txtWriter.WriteLine("Line : " + dicLine[i + 1] + " MIN must be exist for Form attribute");
                            //if (mylabel.Contains("*NUMBER") & !mylabel.Contains("*MAX")) txtWriter.WriteLine("Line : " + dicLine[i + 1] + " MAX must be exist for Form attribute");
                        }

                        if (myQuestion.QType == "32")
                        {
                            if (!mylabel.Contains("*SR")) txtWriter.WriteLine("Line : " + dicLine[i + 1] + " SR must be exist for PSCALE attribute");
                            if (!mylabel.Contains("*USEGRIDLIST")) txtWriter.WriteLine("Line : " + dicLine[i + 1] + " USEGRIDLIST must be exist for PSCALE attribute");
                        }


                        if (!mylabel.Contains("*"))
                        {
                            //if (!listOfAttributeLabelForDupliCheck.Contains(myWord[1].Trim().ToUpper()))
                            //{

                            if (myQuestion.QType == "48")
                            {
                                txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Form attribute must have a type");
                            }


                            attributeMain.AttributeEnglish = mylabel.Trim();

                            if (myQuestion.QType == "7" || myQuestion.QType == "22" || myQuestion.QType == "24" || myQuestion.QType == "26" || myQuestion.QType == "40" || myQuestion.QType == "61")
                            {
                                if (currentGridListName != "")
                                {

                                    attributeMain.LinkId1 = "1";
                                    attributeMain.LinkId2 = currentGridListName;

                                    attributeMain.FilterQid = GridFilterQId;
                                    attributeMain.FilterType = GridFilterType;

                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Grid list unavailable");
                            }
                            else if (myQuestion.QType == "8")
                            {
                                if (currentGridListName != "")
                                {

                                    attributeMain.LinkId1 = "2";
                                    attributeMain.LinkId2 = currentGridListName;

                                    attributeMain.FilterQid = GridFilterQId;
                                    attributeMain.FilterType = GridFilterType;
                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Grid list unavailable");
                            }
                            else if (myQuestion.QType == "27" || myQuestion.QType == "28" || myQuestion.QType == "29")
                            {
                                if (currentGridListName != "")
                                {

                                    attributeMain.LinkId1 = myQuestion.QType;
                                    attributeMain.LinkId2 = currentGridListName;

                                    attributeMain.FilterQid = GridFilterQId;
                                    attributeMain.FilterType = GridFilterType;
                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Grid list unavailable");
                            }
                            //else if (myQuestion.QType == "22")
                            //{
                            //    if (currentGridListName != "")
                            //    {

                            //        attributeMain.LinkId1 = "22";
                            //        attributeMain.LinkId2 = currentGridListName;

                            //        attributeMain.FilterQid = GridFilterQId;
                            //        attributeMain.FilterType = GridFilterType;
                            //    }
                            //    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Grid list unavailable");
                            //}

                            //Add value in list
                            listOfAttributeLabelForDupliCheck.Add(mylabel.Trim().ToUpper());
                            //}//else {Error Message}
                        }
                        else
                        {
                            // *********** If grid attribute has property ********************
                            if (myQuestion.QType == "7" || myQuestion.QType == "22" || myQuestion.QType == "24" || myQuestion.QType == "26")
                            {
                                if (currentGridListName != "")
                                {
                                    attributeMain.LinkId1 = "1";
                                    attributeMain.LinkId2 = currentGridListName;

                                    attributeMain.FilterQid = GridFilterQId;
                                    attributeMain.FilterType = GridFilterType;
                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Grid list unavailable");
                            }
                            else if (myQuestion.QType == "8")
                            {
                                if (currentGridListName != "")
                                {
                                    attributeMain.LinkId1 = "2";
                                    attributeMain.LinkId2 = currentGridListName;

                                    attributeMain.FilterQid = GridFilterQId;
                                    attributeMain.FilterType = GridFilterType;
                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Grid list unavailable");
                            }
                            else if (myQuestion.QType == "27" || myQuestion.QType == "28" || myQuestion.QType == "29")
                            {
                                if (currentGridListName != "")
                                {
                                    attributeMain.LinkId1 = myQuestion.QType;
                                    attributeMain.LinkId2 = currentGridListName;

                                    attributeMain.FilterQid = GridFilterQId;
                                    attributeMain.FilterType = GridFilterType;
                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Grid list unavailable");
                            }
                            else if (myQuestion.QType == "22")
                            {
                                if (currentGridListName != "")
                                {

                                    attributeMain.LinkId1 = "22";
                                    attributeMain.LinkId2 = currentGridListName;

                                    attributeMain.FilterQid = GridFilterQId;
                                    attributeMain.FilterType = GridFilterType;
                                }
                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Grid list unavailable");
                            }

                            //*****************************************************


                            //If attribute have properties
                            #region Attribute Properties
                            string[] myKey = mylabel.Split('*');

                            //if (!listOfAttributeLabelForDupliCheck.Contains(myWord[0].Trim().ToUpper()))
                            //{

                            attributeMain.AttributeEnglish = myKey[0].Trim();
                            //}


                            for (int n = 1; n < myKey.Length; n++)
                            {
                                if (("*" + myKey[n]).ToUpper().Trim().Contains("*MIN") || ("*" + myKey[n]).ToUpper().Trim().Contains("*MAX") || myKey[n].ToUpper().Trim().Contains("USEGRIDLIST"))
                                {
                                    if (!listOfKeyWords.Contains(myKey[n].ToUpper().Trim().Split(' ')[0]))
                                        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid token " + myKey[n].ToUpper().Trim());

                                    if (("*" + myKey[n]).ToUpper().Trim().Contains("*MIN"))
                                    {
                                        string[] xyz = myKey[n].Split(' ');
                                        if (xyz.Length >= 2)
                                        {
                                            if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success || Regex.Match(xyz[1].Trim(), @"^\d.+$").Success)
                                                attributeMain.MinValue = xyz[1].Trim();
                                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                                        }
                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *MIN is invalid ");
                                    }
                                    else if (("*" + myKey[n]).ToUpper().Trim().Contains("*MAX"))
                                    {
                                        string[] xyz = myKey[n].Split(' ');
                                        if (xyz.Length >= 2)
                                        {
                                            if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success || Regex.Match(xyz[1].Trim(), @"^\d.+$").Success)
                                                attributeMain.MaxValue = xyz[1].Trim();
                                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                                        }
                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *Max is invalid ");
                                    }
                                    else if (myKey[n].ToUpper().Trim().Contains("USEGRIDLIST"))
                                    {
                                        string[] xyz = myKey[n].Trim().Split(' ');
                                        if (xyz.Length == 2)
                                        {
                                            listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                                            string[] abc = xyz[1].Trim().Split(new Char[] { '\"' });
                                            if (Regex.Match(abc[1].Trim(), "^[a-zA-Z0-9]+$").Success)
                                            {
                                                if (listOfGridListForDupliCheck.Contains(abc[1].Trim()))
                                                {
                                                    currentGridListName = abc[1].Trim();
                                                    attributeMain.LinkId2 = currentGridListName;
                                                }
                                                else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid GridListName : " + abc[1].Trim());
                                            }
                                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " GridList Name must be followed by Alpha Charecter " + abc[1].Trim());
                                        }
                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *USEGRIDLIST is invalid ");
                                    }
                                }
                                else if (("*" + myKey[n]).ToUpper().Trim().Contains("*LAT") || ("*" + myKey[n]).ToUpper().Trim().Contains("*LON") || myKey[n].ToUpper().Trim().Contains("COMPVAL"))
                                {
                                    if (!listOfKeyWords.Contains(myKey[n].ToUpper().Trim().Split(' ')[0]))
                                        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid token " + myKey[n].ToUpper().Trim());

                                    if (("*" + myKey[n]).ToUpper().Trim().Contains("*LAT"))
                                    {
                                        string[] xyz = myKey[n].Split(' ');
                                        if (xyz.Length >= 2)
                                        {
                                            if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success || Regex.Match(xyz[1].Trim(), @"^\d.+$").Success)
                                                attributeMain.MinValue = xyz[1].Trim();
                                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                                        }
                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *MIN is invalid ");
                                    }
                                    else if (("*" + myKey[n]).ToUpper().Trim().Contains("*LON"))
                                    {
                                        string[] xyz = myKey[n].Split(' ');
                                        if (xyz.Length >= 2)
                                        {
                                            if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success || Regex.Match(xyz[1].Trim(), @"^\d.+$").Success)
                                                attributeMain.MaxValue = xyz[1].Trim();
                                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                                        }
                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *Max is invalid ");
                                    }
                                    else if (myKey[n].ToUpper().Trim().Contains("COMPVAL"))
                                    {
                                        string[] xyz = myKey[n].Trim().Split(' ');
                                        if (xyz.Length == 2)
                                        {
                                            if (Regex.Match(xyz[1].Trim(), @"^\d+$").Success || Regex.Match(xyz[1].Trim(), @"^\d.+$").Success)
                                            {
                                                attributeMain.ExcepValue = xyz[1].Trim();
                                            }
                                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Must be non negetive integer " + xyz[1].Trim());
                                        }
                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *COMPVAL is invalid ");
                                    }
                                }
                                else if (myKey[n].ToUpper().Trim().Contains("INCLUDE"))
                                {
                                    string[] xyz = myKey[n].Trim().Split(' ');
                                    if (xyz.Length == 2)
                                    {
                                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                                        string[] abc = xyz[1].Trim().Split(new Char[] { '[', ']' });
                                        if (Regex.Match(abc[1].Trim(), "^[a-zA-Z0-9.]+$").Success)
                                        {
                                            if (listOfQuestionIdForDupliCheck.Contains(abc[1].Split('.')[0].Trim()))
                                            {
                                                if (qTypeForGridQid == 8)
                                                    attributeMain.FilterQid = abc[1].Trim() + "_" + attributeMain.AttributeValue;    //filter QID
                                                else
                                                    attributeMain.FilterQid = abc[1].Trim();

                                                attributeMain.FilterType = "1";
                                            }
                                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid QId : " + abc[1].Trim());
                                        }
                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " QId must be followed by Alpha Charecter " + abc[1].Trim());
                                    }
                                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *INCLUDE is invalid ");
                                }
                                else if (myKey[n].ToUpper().Trim().Contains("EXCLUDE"))
                                {
                                    string[] xyz = myKey[n].Trim().Split(' ');
                                    if (xyz.Length == 2)
                                    {
                                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                                        string[] abc = xyz[1].Trim().Split(new Char[] { '[', ']' });
                                        if (Regex.Match(abc[1].Trim(), "^[a-zA-Z0-9.]+$").Success)
                                        {
                                            if (listOfQuestionIdForDupliCheck.Contains(abc[1].Split('.')[0].Trim()))
                                            {
                                                if (qTypeForGridQid == 8)
                                                    attributeMain.FilterQid = abc[1].Trim() + "_" + attributeMain.AttributeValue;    //filter QID
                                                else
                                                    attributeMain.FilterQid = abc[1].Trim();

                                                attributeMain.FilterType = "2";
                                            }
                                            else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid QId : " + abc[1].Trim());
                                        }
                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " QId must be followed by Alpha Charecter " + abc[1].Trim());
                                    }
                                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *EXCLUDE is invalid ");
                                }
                                else if (myKey[n].ToUpper().Trim().Contains("EXCEPT"))
                                {
                                    string[] xyz = myKey[n].Trim().Split(' ');
                                    if (xyz.Length == 2)
                                    {
                                        listOfQuestionProperties.Add(xyz[0].ToUpper().Trim());

                                        string[] abc = xyz[1].Trim().Split(new Char[] { '[', ']' });
                                        if (Regex.Match(abc[1].Trim(), "^[0-9]+$").Success)
                                        {
                                            attributeMain.ExcepValue = abc[1].Trim();
                                        }
                                        else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " QId must be followed by Alpha Charecter " + abc[1].Trim());
                                    }
                                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *INCLUDE is invalid ");
                                }
                                else if (myKey[n].ToUpper().Trim().Contains("PICT"))
                                {
                                    string[] xy = myKey[n].Trim().Split(' ');
                                    if (xy.Length == 2)
                                    {
                                        listOfQuestionProperties.Add(xy[0].ToUpper().Trim());

                                        string[] xyz = xy[1].Split('"');
                                        if (xyz.Length != 3)
                                            txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xy[2]);
                                        else
                                        {
                                            if (myQuestion.QType == "17" || myQuestion.QType == "12" || myQuestion.QType == "13" || myQuestion.QType == "27" || myQuestion.QType == "28" || myQuestion.QType == "29")
                                                attributeMain.Comments = xyz[1].Trim();
                                            else
                                                attributeMain.ForceAndMsgOpt = xyz[1].Trim();
                                        }
                                    }
                                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *PICT is invalid ");


                                    //string[] xy = myKey[n].Trim().Split(' ');
                                    //if (xy.Length == 2)
                                    //{
                                    //    string[] xyz = xy[1].Split('"');
                                    //    if (xyz.Length != 3)
                                    //        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xyz[2]);
                                    //    else
                                    //        myQuestion.FilePath = xyz[1];

                                    //}
                                    //else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *PICT is invalid ");
                                }
                                else if (myKey[n].ToUpper().Trim().Contains("VIDEO"))
                                {
                                    string[] xy = myKey[n].Trim().Split(' ');
                                    if (xy.Length == 2)
                                    {
                                        listOfQuestionProperties.Add(xy[0].ToUpper().Trim());

                                        string[] xyz = xy[1].Split('"');
                                        if (xyz.Length != 3)
                                            txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xy[2]);
                                        else
                                            attributeMain.ForceAndMsgOpt = xyz[1].Trim();
                                    }
                                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *VIDEO is invalid ");


                                    //string[] xy = myKey[n].Trim().Split(' ');
                                    //if (xy.Length == 2)
                                    //{
                                    //    string[] xyz = xy[1].Split('"');
                                    //    if (xyz.Length != 3)
                                    //        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xyz[2]);
                                    //    else
                                    //        myQuestion.FilePath = xyz[1];

                                    //}
                                    //else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *PICT is invalid ");
                                }
                                else if (myKey[n].ToUpper().Trim().Contains("GROUPNAME"))
                                {
                                    string[] xy = myKey[n].Trim().Split(' ');
                                    if (xy.Length == 2)
                                    {
                                        listOfQuestionProperties.Add(xy[0].ToUpper().Trim());

                                        string[] xyz = xy[1].Split('"');
                                        if (xyz.Length != 3)
                                            txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xy[2]);
                                        else
                                            attributeMain.GroupName = xyz[1].Trim();
                                    }
                                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *VIDEO is invalid ");


                                    //string[] xy = myKey[n].Trim().Split(' ');
                                    //if (xy.Length == 2)
                                    //{
                                    //    string[] xyz = xy[1].Split('"');
                                    //    if (xyz.Length != 3)
                                    //        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xyz[2]);
                                    //    else
                                    //        myQuestion.FilePath = xyz[1];

                                    //}
                                    //else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *PICT is invalid ");
                                }
                                else if (myKey[n].ToUpper().Trim().Contains("GROUPHEAD"))
                                {
                                    attributeMain.Comments = "GroupHead";

                                    //string[] xy = myKey[n].Trim().Split(' ');
                                    //if (xy.Length == 2)
                                    //{
                                    //    listOfQuestionProperties.Add(xy[0].ToUpper().Trim());

                                    //    string[] xyz = xy[1].Split('"');
                                    //    if (xyz.Length != 3)
                                    //        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xy[2]);
                                    //    else
                                    //        attributeMain.GroupName = xyz[1].Trim();
                                    //}
                                    //else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *VIDEO is invalid ");


                                    //string[] xy = myKey[n].Trim().Split(' ');
                                    //if (xy.Length == 2)
                                    //{
                                    //    string[] xyz = xy[1].Split('"');
                                    //    if (xyz.Length != 3)
                                    //        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invlaid Syntax " + xyz[2]);
                                    //    else
                                    //        myQuestion.FilePath = xyz[1];

                                    //}
                                    //else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Syntax for *PICT is invalid ");
                                }
                                else
                                {
                                    if (!listOfKeyWords.Contains(myKey[n].ToUpper().Trim()))
                                        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid token " + myKey[n].ToUpper().Trim());

                                    if (myKey[n].ToUpper().Trim().Contains("OPEN"))
                                    {
                                        attributeMain.TakeOpenended = "1";
                                        if (myQuestion.QType == "48") txtWriter.WriteLine("Line : " + dicLine[i + 1] + " OPEN Should not be exist for Form attribute");
                                    }
                                    else if (myKey[n].ToUpper().Trim().Contains("NMUL"))
                                    {
                                        attributeMain.IsExclusive = "1";
                                        if (myQuestion.QType == "48") txtWriter.WriteLine("Line : " + dicLine[i + 1] + " NMUL Should not be exist for Form attribute");

                                    }
                                    else if (myKey[n].ToUpper().Trim().Contains("MANDATORY"))
                                        attributeMain.ForceAndMsgOpt = "11";
                                    else if (myKey[n].ToUpper().Trim().Contains("NOCON"))
                                    {
                                        if (attributeMain.IsExclusive == "" || attributeMain.IsExclusive == null)
                                            attributeMain.IsExclusive = "2";

                                        if (myAttributeFilter.ExceptionalValue == null)
                                            myAttributeFilter.ExceptionalValue = "";

                                        myAttributeFilter.ExceptionalValue = myAttributeFilter.ExceptionalValue + attributeMain.AttributeValue + ",";

                                        if (myQuestion.QType == "48") txtWriter.WriteLine("Line : " + dicLine[i + 1] + " NOCON Should not be exist for Form attribute");
                                    }
                                    else if (myKey[n].ToUpper().Trim().Contains("SR"))
                                        attributeMain.LinkId1 = "1";
                                    else if (myKey[n].ToUpper().Trim().Contains("MR"))
                                        attributeMain.LinkId1 = "2";
                                    else if (myKey[n].ToUpper().Trim().Contains("ALPHA"))
                                        attributeMain.LinkId1 = "3";
                                    else if (myKey[n].ToUpper().Trim().Contains("NUMBER"))
                                        attributeMain.LinkId1 = "4";
                                    else if (myKey[n].ToUpper().Trim().Contains("DATE"))
                                        attributeMain.LinkId1 = "14";
                                    else if (myKey[n].ToUpper().Trim().Contains("TIMER"))
                                        txtWriter.WriteLine("Line : " + dicLine[i + 1] + " *TIMER is a question type, it cannot be used on an attribute");
                                    else if (myKey[n].ToUpper().Trim().Contains("TIME"))
                                        attributeMain.LinkId1 = "15";
                                    else if (myKey[n].ToUpper().Trim().Contains("AUTOCOMPLETE"))
                                        attributeMain.LinkId1 = "22";
                                    else if (myKey[n].ToUpper().Trim().Contains("DROPDOWN"))
                                        attributeMain.LinkId1 = "24";


                                }
                            }
                            #endregion

                        }

                        //Add the attribute in 
                        listOfAttributeMain.Add(attributeMain);

                    }
                    else txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Invalid syntax y");

                    if (i < lines.Count - 1)
                    {
                        strline = lines[++i];
                    }
                }

                if (i < lines.Count - 1)
                    i--;
            }
            else
            {
                if (i < lines.Count - 1)
                    i--;
            }

            #endregion

            if (myQuestion.QType == "32" && listOfAttributeMain.Count > 0)
            {
                int expectedCount = -1;
                string expectedListName = null;
                foreach (AttributeMain attr in listOfAttributeMain)
                {
                    if (string.IsNullOrEmpty(attr.LinkId2)) continue;
                    if (dicGridListNameVsList.ContainsKey(attr.LinkId2))
                    {
                        int count = dicGridListNameVsList[attr.LinkId2].Count;
                        if (expectedCount == -1)
                        {
                            expectedCount = count;
                            expectedListName = attr.LinkId2;
                        }
                        else if (count != expectedCount)
                        {
                            txtWriter.WriteLine("Question : " + myQuestion.QId + "  PSCALE grid list \"" + attr.LinkId2 + "\" has " + count + " attributes but expected " + expectedCount + " (same as \"" + expectedListName + "\")");
                        }
                    }
                }
            }

            checkOptionalMedia(myQuestion, hasOptional, txtWriter);
            checkMaxVideoTime(myQuestion, maxVideoMinutes, txtWriter);
            checkTimer(myQuestion, word, listOfAttributeMain, txtWriter);
            checkFormDelay(myQuestion, word, txtWriter);
            checkGridColumnTypes(myQuestion, listOfAttributeMain, txtWriter);

            if (myQuestion.QId != null)
                dicQidVsAttributeListTemp.Add(myQuestion.QId, listOfAttributeMain);
            else
                txtWriter.WriteLine("Line : " + dicLine[i + 1] + " Question Id missing");

            if (myAttributeFilter.QId != null)
                listOfAttributeFilterTemp.Add(myAttributeFilter);


            return i;

        }

        private bool isAttribute(string strline)
        {
            if (strline != "")
            {
                string[] word = strline.Split(':');
                if (Regex.Match(word[0].Trim(), @"^\d+$").Success)
                    return true;
                else
                    return false;
            }

            return false;
        }

        private void prepareScriptDB()
        {
            try
            {
                if (File.Exists(myPath + "\\" + projectInfoScript.DatabaseName + ".db"))
                    File.Delete(myPath + "\\" + projectInfoScript.DatabaseName + ".db");


                //String sTemp = "C:\\Temp\\ShellDB";
                //string databasePath = System.AppDomain.CurrentDomain.BaseDirectory + "ShellDB\\SYSHELDB.db";
                //string databasePath = System.AppDomain.CurrentDomain.BaseDirectory + "ShellDB\\" + comShellDBType.Text;
                string databasePath = "C:\\Temp\\ShellDB\\" + comShellDBType.Text;
                File.Copy(databasePath, myPath + "\\" + projectInfoScript.DatabaseName + ".db");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            ConnectionDB connectionDB = new ConnectionDB();

            if (connectionDB.connect(myPath + "\\" + projectInfoScript.DatabaseName + ".db"))
            {

                #region insert Project Info
                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();
                SQLiteTransaction transaction = connectionDB.sqlite_conn.BeginTransaction();

                SQLiteCommand sqlite_cmd0;
                sqlite_cmd0 = connectionDB.sqlite_conn.CreateCommand();

                sqlite_cmd0.CommandText = "INSERT INTO T_ProjectInfo ("
                                            + " ProjectId,"
                                            + " ProjectName,"
                                            + " JobNo,"
                                            + " Version,"
                                            + " Status,"
                                            + " WebServerAddress) VALUES("
                                            + projectInfoScript.ProjectCode + ","
                                            + "'" + replaceNull(projectInfoScript.ProjectName) + "',"
                                            + "'',"
                                            + "'" + replaceNull(projectInfoScript.ScriptVersion) + "',"
                                            + "'2',"
                                            + "'" + serverAddress + "');";


                sqlite_cmd0.ExecuteNonQuery();
                sqlite_cmd0.Dispose();

                #endregion

                #region update T_QType from QType.ini

                string qtypeIniPath = System.AppDomain.CurrentDomain.BaseDirectory + "QType.ini";
                if (File.Exists(qtypeIniPath))
                {
                    SQLiteCommand sqlite_cmdQ = connectionDB.sqlite_conn.CreateCommand();
                    sqlite_cmdQ.CommandText = "DELETE FROM T_QType";
                    sqlite_cmdQ.ExecuteNonQuery();

                    string[] qtypeLines = File.ReadAllLines(qtypeIniPath);
                    foreach (string qtypeLine in qtypeLines)
                    {
                        if (string.IsNullOrWhiteSpace(qtypeLine)) continue;
                        string[] cols = qtypeLine.Split('\t');
                        if (cols.Length < 6) continue;

                        sqlite_cmdQ.CommandText = "INSERT INTO T_QType (ID, ControlType, Status, ShowInReport, ForQuesLink, ResponseType, Description) VALUES ("
                            + cols[0].Trim() + ","
                            + "'" + cols[1].Trim().Replace("'", "''") + "',"
                            + "'" + cols[2].Trim() + "',"
                            + "'" + cols[3].Trim() + "',"
                            + "'" + cols[4].Trim() + "',"
                            + "'" + cols[5].Trim() + "',"
                            + "'');";
                        sqlite_cmdQ.ExecuteNonQuery();
                    }
                    sqlite_cmdQ.Dispose();
                }
                else
                {
                    MessageBox.Show("Warning: QType.ini not found at " + qtypeIniPath + ". T_QType not updated.");
                }

                #endregion

                #region insert Question DB

                SQLiteCommand sqlite_cmd1;
                sqlite_cmd1 = connectionDB.sqlite_conn.CreateCommand();

                for (int i = 0; i < listOfQuestion.Count; i++)
                {
                    Question myQuestion = listOfQuestion[i];
                    if (i == 0) myQuestion.DisplayBackButton = "1";

                    String qText = replaceNull(myQuestion.QuestionEnglish);
                    sqlite_cmd1.CommandText = "INSERT INTO T_Question ("
                                            + " ProjectId,"
                                            + " QId,"
                                            + " QuestionEnglish,"
                                            + " QuestionBengali,"
                                            + " AttributeId,"
                                            + " Comments,"
                                            + " QType,"
                                            + " NoOfResponseMin,"
                                            + " NoOfResponseMax,"
                                            + " HasAutoResponse,"
                                            + " HasRandomAttrib,"
                                            + " NumberOfColumn,"
                                            + " ShowInReport,"
                                            + " HasRandomQntr,"
                                            + " HasMessageLogic,"
                                            + " WrittenOEInPaper,"
                                            + " ForceToTakeOE,"
                                            + " HasMediaPath,"
                                            + " DisplayBackButton,"
                                            + " DisplayNextButton,"
                                            + " DisplayJumpButton,"
                                            + " ResumeQntrJump,"
                                            + " SilentRecording,"
                                            + " FilePath,"
                                            + " OrderTag,"
                                            + " OrderTag1,"
                                            + " OrderTag2,"
                                            + " OrderTag3,"
                                            + " OrderTag4,"
                                            + " OrderTag5,"
                                            + " QuestionLang3,"
                                            + " QuestionLang4,"
                                            + " QuestionLang5,"
                                            + " QuestionLang6,"
                                            + " QuestionLang7,"
                                            + " QuestionLang8,"
                                            + " QuestionLang9,"
                                            + " QuestionLang10) VALUES("
                                            + projectInfoScript.ProjectCode + ","
                                            + "'" + replaceNull(myQuestion.QId) + "',"
                                            + "'" + replaceNull(myQuestion.QuestionEnglish).Substring(0, qText.Length - 4) + "',"
                                            + "'" + replaceNull(myQuestion.QuestionBengali) + "',"
                                            + "'" + replaceNull(myQuestion.AttributeId) + "',"
                                            + "'" + (myQuestion.Comments == null ? replaceNull(myQuestion.QuestionEnglish).Substring(0, qText.Length - 4) : replaceNull(myQuestion.Comments)) + "',"
                                            + "'" + replaceNull(myQuestion.QType) + "',"
                                            + "'" + replaceNull(myQuestion.NoOfResponseMin) + "',"
                                            + "'" + replaceNull(myQuestion.NoOfResponseMax) + "',"
                                            + "'" + replaceNull(myQuestion.HasAutoResponse) + "',"
                                            + "'" + replaceNull(myQuestion.HasRandomAttrib) + "',"
                                            + "'" + replaceNull(myQuestion.NumberOfColumn) + "',"
                                            + "'" + replaceNull(myQuestion.ShowInReport) + "',"
                                            + "'" + replaceNull(myQuestion.HasRandomQntr) + "',"
                                            + "'" + replaceNull(myQuestion.HasMessageLogic) + "',"
                                            + "'" + replaceNull(myQuestion.WrittenOEInPaper) + "',"
                                            + "'" + replaceNull(myQuestion.ForceToTakeOE) + "',"
                                            + "'" + replaceNull(myQuestion.HasMediaPath) + "',"
                                            + "'" + replaceNull(myQuestion.DisplayBackButton) + "',"
                                            + "'" + replaceNull(myQuestion.DisplayNextButton) + "',"
                                            + "'" + replaceNull(myQuestion.DisplayJumpButton) + "',"
                                            + "'" + replaceNull(myQuestion.ResumeQntrJump) + "',"
                                            + "'" + replaceNull(myQuestion.SilentRecording) + "',"
                                            + "'" + replaceNull(myQuestion.FilePath) + "',"
                                            + "'" + (i + 1).ToString() + "',"
                                            + "'" + (i + 1).ToString() + "',"
                                            + "'" + (i + 1).ToString() + "',"
                                            + "'" + (i + 1).ToString() + "',"
                                            + "'" + (i + 1).ToString() + "',"
                                            + "'" + (i + 1).ToString() + "',"
                                            + "'',"
                                            + "'',"
                                            + "'',"
                                            + "'',"
                                            + "'',"
                                            + "'',"
                                            + "'',"
                                            + "'');";


                    //VALUES();

                    sqlite_cmd1.ExecuteNonQuery();
                }

                sqlite_cmd1.Dispose();

                #endregion

                #region insert Attribute DB

                //*********************************************************************************************

                SQLiteCommand sqlite_cmd2;
                sqlite_cmd2 = connectionDB.sqlite_conn.CreateCommand();

                try
                {
                    foreach (KeyValuePair<string, List<AttributeMain>> pair in dicQidVsAttributeList)
                    {
                        List<AttributeMain> listOfAttribute = pair.Value;

                        for (int i = 0; i < listOfAttribute.Count; i++)
                        {
                            AttributeMain myAttribute = listOfAttribute[i];

                            sqlite_cmd2.CommandText = "INSERT INTO T_OptAttribute ("
                                                    + " ProjectId,"
                                                    + " QId,"
                                                    + " AttributeEnglish,"
                                                    + " AttributeBengali,"
                                                    + " AttributeValue,"
                                                    + " AttributeOrder,"
                                                    + " TakeOpenended,"
                                                    + " IsExclusive,"
                                                    + " LinkId1,"
                                                    + " LinkId2,"
                                                    + " MinValue,"
                                                    + " MaxValue,"
                                                    + " ForceAndMsgOpt,"
                                                    + " GroupName,"
                                                    + " FilterQid,"
                                                    + " FilterType,"
                                                    + " ExcepValue,"
                                                    + " Comments,"
                                                    + " AttributeLang3,"
                                                    + " AttributeLang4,"
                                                    + " AttributeLang5,"
                                                    + " AttributeLang6,"
                                                    + " AttributeLang7,"
                                                    + " AttributeLang8,"
                                                    + " AttributeLang9,"
                                                    + " AttributeLang10) VALUES("
                                                    + projectInfoScript.ProjectCode + ","
                                                    + "'" + pair.Key + "',"
                                                    + "'" + replaceNull(myAttribute.AttributeEnglish) + "',"
                                                    + "'" + replaceNull(myAttribute.AttributeBengali) + "',"
                                                    + "'" + replaceNull(myAttribute.AttributeValue) + "',"
                                                    + "" + replaceNull(myAttribute.AttributeOrder) + ","
                                                    + "'" + replaceNull(myAttribute.TakeOpenended) + "',"
                                                    + "'" + replaceNull(myAttribute.IsExclusive) + "',"
                                                    + "'" + replaceNull(myAttribute.LinkId1) + "',"
                                                    + "'" + replaceNull(myAttribute.LinkId2) + "',"
                                                    + "'" + replaceNull(myAttribute.MinValue) + "',"
                                                    + "'" + replaceNull(myAttribute.MaxValue) + "',"
                                                    + "'" + replaceNull(myAttribute.ForceAndMsgOpt) + "',"
                                                    + "'" + replaceNull(myAttribute.GroupName) + "',"
                                                    + "'" + replaceNull(myAttribute.FilterQid) + "',"
                                                    + "'" + replaceNull(myAttribute.FilterType) + "',"
                                                    + "'" + replaceNull(myAttribute.ExcepValue) + "',"
                                                    + "'" + replaceNull(myAttribute.Comments) + "',"
                                                    + "'',"
                                                    + "'',"
                                                    + "'',"
                                                    + "'',"
                                                    + "'',"
                                                    + "'',"
                                                    + "'',"
                                                    + "'');";


                            //VALUES();

                            sqlite_cmd2.ExecuteNonQuery();
                        }

                        sqlite_cmd2.CommandText = "INSERT INTO T_OptAttribute ("
                                                    + " ProjectId,"
                                                    + " QId,"
                                                    + " AttributeEnglish,"
                                                    + " AttributeBengali,"
                                                    + " AttributeValue,"
                                                    + " AttributeOrder,"
                                                    + " TakeOpenended,"
                                                    + " IsExclusive,"
                                                    + " LinkId1,"
                                                    + " LinkId2,"
                                                    + " MinValue,"
                                                    + " MaxValue,"
                                                    + " ForceAndMsgOpt,"
                                                    + " GroupName,"
                                                    + " FilterQid,"
                                                    + " FilterType,"
                                                    + " ExcepValue,"
                                                    + " Comments,"
                                                    + " AttributeLang3,"
                                                    + " AttributeLang4,"
                                                    + " AttributeLang5,"
                                                    + " AttributeLang6,"
                                                    + " AttributeLang7,"
                                                    + " AttributeLang8,"
                                                    + " AttributeLang9,"
                                                    + " AttributeLang10) VALUES("
                                                    + projectInfoScript.ProjectCode + ","
                                                    + "'',"
                                                    + "'',"
                                                    + "'',"
                                                    + "'',"
                                                    + "0,"
                                                    + "'',"
                                                    + "'',"
                                                    + "'',"
                                                    + "'',"
                                                    + "'',"
                                                    + "'',"
                                                    + "'',"
                                                    + "'',"
                                                    + "'',"
                                                    + "'',"
                                                    + "'',"
                                                    + "'',"
                                                    + "'',"
                                                    + "'',"
                                                    + "'',"
                                                    + "'',"
                                                    + "'',"
                                                    + "'',"
                                                    + "'',"
                                                    + "'');";


                        //VALUES();

                        sqlite_cmd2.ExecuteNonQuery();
                        sqlite_cmd2.ExecuteNonQuery();
                        sqlite_cmd2.ExecuteNonQuery();
                        sqlite_cmd2.ExecuteNonQuery();
                        sqlite_cmd2.ExecuteNonQuery();

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\nT_OptAttribute\n" + sqlite_cmd2.CommandText);
                }


                sqlite_cmd2.Dispose();

                #endregion

                #region insert GridInfo DB

                //*********************************************************************************************

                SQLiteCommand sqlite_cmd3;
                sqlite_cmd3 = connectionDB.sqlite_conn.CreateCommand();

                foreach (KeyValuePair<string, List<GridInfo>> pair in dicGridListNameVsList)
                {
                    List<GridInfo> listOfGridInfo = pair.Value;

                    for (int i = 0; i < listOfGridInfo.Count; i++)
                    {
                        GridInfo myGridInfo = listOfGridInfo[i];

                        sqlite_cmd3.CommandText = "INSERT INTO T_GridInfo ("
                                                + " ProjectId,"
                                                + " QId,"
                                                + " AttributeEnglish,"
                                                + " AttributeBengali,"
                                                + " AttributeValue,"
                                                + " AttributeOrder,"
                                                + " TakeOpenended,"
                                                + " IsExclusive,"
                                                + " MinValue,"
                                                + " MaxValue,"
                                                + " ForceAndMsgOpt,"
                                                + " Comments,"
                                                + " AttributeLang3,"
                                                + " AttributeLang4,"
                                                + " AttributeLang5,"
                                                + " AttributeLang6,"
                                                + " AttributeLang7,"
                                                + " AttributeLang8,"
                                                + " AttributeLang9,"
                                                + " AttributeLang10) VALUES("
                                                + projectInfoScript.ProjectCode + ","
                                                + "'" + pair.Key + "',"
                                                + "'" + replaceNull(myGridInfo.AttributeEnglish) + "',"
                                                + "'" + replaceNull(myGridInfo.AttributeBengali) + "',"
                                                + "'" + replaceNull(myGridInfo.AttributeValue) + "',"
                                                + "" + replaceNull(myGridInfo.AttributeOrder) + ","
                                                + "'" + replaceNull(myGridInfo.TakeOpenended) + "',"
                                                + "'" + replaceNull(myGridInfo.IsExclusive) + "',"
                                                + "'" + replaceNull(myGridInfo.MinValue) + "',"
                                                + "'" + replaceNull(myGridInfo.MaxValue) + "',"
                                                + "'" + replaceNull(myGridInfo.ForceAndMsgOpt) + "',"
                                                + "'" + replaceNull(myGridInfo.Comments) + "',"
                                                + "'',"
                                                + "'',"
                                                + "'',"
                                                + "'',"
                                                + "'',"
                                                + "'',"
                                                + "'',"
                                                + "'');";


                        //VALUES();

                        sqlite_cmd3.ExecuteNonQuery();
                    }

                    sqlite_cmd3.CommandText = "INSERT INTO T_GridInfo ("
                                                + " ProjectId,"
                                                + " QId,"
                                                + " AttributeEnglish,"
                                                + " AttributeBengali,"
                                                + " AttributeValue,"
                                                + " AttributeOrder,"
                                                + " TakeOpenended,"
                                                + " IsExclusive,"
                                                + " MinValue,"
                                                + " MaxValue,"
                                                + " ForceAndMsgOpt,"
                                                + " Comments,"
                                                + " AttributeLang3,"
                                                + " AttributeLang4,"
                                                + " AttributeLang5,"
                                                + " AttributeLang6,"
                                                + " AttributeLang7,"
                                                + " AttributeLang8,"
                                                + " AttributeLang9,"
                                                + " AttributeLang10) VALUES("
                                                + projectInfoScript.ProjectCode + ","
                                                + "'',"
                                                + "'',"
                                                + "'',"
                                                + "'',"
                                                + "0,"
                                                + "'',"
                                                + "'',"
                                                + "'',"
                                                + "'',"
                                                + "'',"
                                                + "'',"
                                                + "'',"
                                                + "'',"
                                                + "'',"
                                                + "'',"
                                                + "'',"
                                                + "'',"
                                                + "'',"
                                                + "'');";


                    //VALUES();

                    sqlite_cmd3.ExecuteNonQuery();

                }


                sqlite_cmd3.Dispose();

                #endregion

                #region insert LogicTable DB

                //*********************************************************************************************

                SQLiteCommand sqlite_cmd4;
                sqlite_cmd4 = connectionDB.sqlite_conn.CreateCommand();

                //foreach (KeyValuePair<string, List<GridInfo>> pair in dicGridListNameVsList)
                //{
                //    List<GridInfo> listOfGridInfo = pair.Value;

                int j = 1;
                for (int i = 0; i < listOfLogicalSyntax.Count; i++)
                {
                    LogicalSyntax myLogicalSyntax = listOfLogicalSyntax[i];

                    sqlite_cmd4.CommandText = "INSERT INTO T_LogicTable ("
                                            + " ProjectId,"
                                            + " LogicId,"
                                            + " QId,"
                                            + " LogicTypeId,"
                                            + " IfCondition,"
                                            + " [Then],"
                                            + " [Else]) VALUES("
                                            + projectInfoScript.ProjectCode + ","
                                            + "" + j.ToString() + ","
                                            + "'" + replaceNull(myLogicalSyntax.QId) + "',"
                                            + "'" + replaceNull(myLogicalSyntax.LogicTypeId) + "',"
                                            + "'" + replaceNull(myLogicalSyntax.IfCondition) + "',"
                                            + "'" + replaceNull(myLogicalSyntax.ThenValue) + "',"
                                            + "'" + replaceNull(myLogicalSyntax.ElseValue) + "');";


                    //VALUES();

                    sqlite_cmd4.ExecuteNonQuery();

                    j++;

                    sqlite_cmd4.CommandText = "INSERT INTO T_LogicTable ("
                                            + " ProjectId,"
                                            + " LogicId,"
                                            + " QId,"
                                            + " LogicTypeId,"
                                            + " IfCondition,"
                                            + " [Then],"
                                            + " [Else]) VALUES("
                                            + projectInfoScript.ProjectCode + ","
                                            + j.ToString() + ","
                                            + "'',"
                                            + "'',"
                                            + "'',"
                                            + "'',"
                                            + "'');";


                    //VALUES();

                    sqlite_cmd4.ExecuteNonQuery();

                    j++;
                }



                //}

                sqlite_cmd4.Dispose();


                #endregion

                #region insert LogicTableAuto DB

                //*********************************************************************************************

                SQLiteCommand sqlite_cmd5;
                sqlite_cmd5 = connectionDB.sqlite_conn.CreateCommand();

                //foreach (KeyValuePair<string, List<GridInfo>> pair in dicGridListNameVsList)
                //{
                //    List<GridInfo> listOfGridInfo = pair.Value;
                j = 1;
                for (int i = 0; i < listOfAutoResponse.Count; i++)
                {
                    AutoResponse myAutoResponse = listOfAutoResponse[i];

                    sqlite_cmd5.CommandText = "INSERT INTO T_LogicAuto ("
                                            + " ProjectId,"
                                            + " LogicId,"
                                            + " QId,"
                                            + " LogicTypeId,"
                                            + " IfCondition,"
                                            + " [Then],"
                                            + " [Else]) VALUES("
                                            + projectInfoScript.ProjectCode + ","
                                            + "" + j.ToString() + ","
                                            + "'" + replaceNull(myAutoResponse.QId) + "',"
                                            + "'" + replaceNull(myAutoResponse.LogicTypeId) + "',"
                                            + "'" + replaceNull(myAutoResponse.IfCondition) + "',"
                                            + "'" + replaceNull(myAutoResponse.ThenValue) + "',"
                                            + "'" + replaceNull(myAutoResponse.ElseValue) + "');";


                    //VALUES();

                    sqlite_cmd5.ExecuteNonQuery();

                    j++;

                    sqlite_cmd5.CommandText = "INSERT INTO T_LogicAuto ("
                                            + " ProjectId,"
                                            + " LogicId,"
                                            + " QId,"
                                            + " LogicTypeId,"
                                            + " IfCondition,"
                                            + " [Then],"
                                            + " [Else]) VALUES("
                                            + projectInfoScript.ProjectCode + ","
                                            + j.ToString() + ","
                                            + "'',"
                                            + "'',"
                                            + "'',"
                                            + "'',"
                                            + "'');";

                    j++;

                    //VALUES();

                    sqlite_cmd5.ExecuteNonQuery();
                }



                //}

                sqlite_cmd5.Dispose();


                #endregion

                #region insert AttributeFilter DB

                //*********************************************************************************************

                SQLiteCommand sqlite_cmd6;
                sqlite_cmd6 = connectionDB.sqlite_conn.CreateCommand();

                //foreach (KeyValuePair<string, List<GridInfo>> pair in dicGridListNameVsList)
                //{
                //    List<GridInfo> listOfGridInfo = pair.Value;
                j = 1;
                for (int i = 0; i < listOfAttributeFilter.Count; i++)
                {
                    AttributeFilter myAttributeFilter = listOfAttributeFilter[i];

                    sqlite_cmd6.CommandText = "INSERT INTO T_OptAttrbFilter ("
                                            + " ProjectId,"
                                            + " AttribFilterId,"
                                            + " QId,"
                                            + " InheritedQId,"
                                            + " FilterType,"
                                            + " ExceptionalValue,"
                                            + " LabelTakenFrom) VALUES("
                                            + projectInfoScript.ProjectCode + ","
                                            + "" + j.ToString() + ","
                                            + "'" + replaceNull(myAttributeFilter.QId) + "',"
                                            + "'" + replaceNull(myAttributeFilter.InheritedQId) + "',"
                                            + "'" + replaceNull(myAttributeFilter.FilterType) + "',"
                                            + "'" + replaceNull(myAttributeFilter.ExceptionalValue) + "',"
                                            + "'" + replaceNull(myAttributeFilter.LabelTakenFrom) + "');";


                    //VALUES();

                    sqlite_cmd6.ExecuteNonQuery();

                    j++;

                    sqlite_cmd6.CommandText = "INSERT INTO T_OptAttrbFilter ("
                                            + " ProjectId,"
                                            + " AttribFilterId,"
                                            + " QId,"
                                            + " InheritedQId,"
                                            + " FilterType,"
                                            + " ExceptionalValue,"
                                            + " LabelTakenFrom) VALUES("
                                            + projectInfoScript.ProjectCode + ","
                                            + j.ToString() + ","
                                            + "'',"
                                            + "'',"
                                            + "'',"
                                            + "'',"
                                            + "'');";

                    j++;

                    //VALUES();

                    sqlite_cmd6.ExecuteNonQuery();
                }



                //}


                sqlite_cmd6.Dispose();

                #endregion

                #region update language status
                SQLiteCommand sqlite_cmd7;
                sqlite_cmd7 = connectionDB.sqlite_conn.CreateCommand();

                sqlite_cmd7.CommandText = "UPDATE T_LanguageMaster SET ProjectId=" + projectInfoScript.ProjectCode + ", Status='1' WHERE DisplayOrder=1";

                sqlite_cmd7.ExecuteNonQuery();

                sqlite_cmd7.Dispose();


                SQLiteCommand sqlite_cmd71;
                sqlite_cmd71 = connectionDB.sqlite_conn.CreateCommand();

                sqlite_cmd71.CommandText = "UPDATE T_LanguageMaster SET ProjectId=" + projectInfoScript.ProjectCode + ", Status='2' WHERE DisplayOrder>1";

                sqlite_cmd71.ExecuteNonQuery();

                sqlite_cmd71.Dispose();
                #endregion

                //MessageBox.Show("");
                transaction.Commit();
                connectionDB.sqlite_conn.Close();
                connectionDB.sqlite_conn.Dispose();
                connectionDB = null;

                GC.Collect();
                GC.WaitForPendingFinalizers();

                scriptFilePath = myPath + "\\" + projectInfoScript.DatabaseName + ".db";
            }

        }

        private void updateBengaliTranslation()
        {
            ConnectionDB connectionDB = new ConnectionDB();

            if (connectionDB.connect(myPath + "\\" + projectInfoScript.DatabaseName + ".db"))
            {

                #region update Question DB

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();

                SQLiteCommand command1 = new SQLiteCommand(connectionDB.sqlite_conn);
                for (int x = 0; x < listOfQuestionLan1.Count; x++)
                {
                    command1.CommandText = ("UPDATE T_Question SET QuestionBengali='" + listOfQuestionLan1[x].QuestionEnglish.Replace("'", "''") + "' WHERE QId='" + listOfQuestionLan1[x].QId + "'");
                    command1.ExecuteNonQuery();
                }

                command1.Dispose();


                SQLiteCommand command2 = new SQLiteCommand(connectionDB.sqlite_conn);
                foreach (KeyValuePair<string, List<AttributeMain>> pair in dicQidVsAttributeListLan1)
                {
                    List<AttributeMain> listOfAttributeLan1 = pair.Value;

                    for (int i = 0; i < listOfAttributeLan1.Count; i++)
                    {
                        AttributeMain myAttribute = listOfAttributeLan1[i];


                        command2.CommandText = ("UPDATE T_OptAttribute SET AttributeBengali='" + myAttribute.AttributeEnglish.Replace("'", "''") + "' WHERE QId='" + pair.Key + "' AND AttributeValue='" + myAttribute.AttributeValue + "'");
                        command2.ExecuteNonQuery();
                    }
                }

                command2.Dispose();

                //for (int x = 0; x < listOfTranslatedAttribText.Count; x++)
                //{
                //    SQLiteCommand command = new SQLiteCommand(connDB.sqlite_conn);
                //    command.CommandText = ("UPDATE T_OptAttribute SET AttributeBengali='" + listOfTranslatedAttribText[x].AttribText.Replace("'", "''") + "' WHERE QId='" + listOfTranslatedAttribText[x].Qid + "' AND AttributeValue='" + listOfTranslatedAttribText[x].AttribValue + "'");
                //    command.ExecuteNonQuery();
                //}

                SQLiteCommand command3 = new SQLiteCommand(connectionDB.sqlite_conn);

                foreach (KeyValuePair<string, List<GridInfo>> pair in dicGridListNameVsListLan1)
                {
                    List<GridInfo> listOfGridInfoLan1 = pair.Value;

                    for (int i = 0; i < listOfGridInfoLan1.Count; i++)
                    {
                        GridInfo myGridInfo = listOfGridInfoLan1[i];


                        command3.CommandText = ("UPDATE T_GridInfo SET AttributeBengali='" + myGridInfo.AttributeEnglish.Replace("'", "''") + "' WHERE QId='" + pair.Key + "' AND AttributeValue='" + myGridInfo.AttributeValue + "'");
                        command3.ExecuteNonQuery();
                    }
                }

                command3.Dispose();

                //for (int x = 0; x < listOfTranslatedAttribText.Count; x++)
                //{
                //    SQLiteCommand command = new SQLiteCommand(connDB.sqlite_conn);
                //    command.CommandText = ("UPDATE T_GridInfo SET AttributeBengali='" + listOfTranslatedAttribText[x].AttribText.Replace("'", "''") + "' WHERE QId='" + listOfTranslatedAttribText[x].Qid + "' AND AttributeValue='" + listOfTranslatedAttribText[x].AttribValue + "'");
                //    command.ExecuteNonQuery();
                //}

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();

                #endregion

                #region insert Attribute DB

                ////*********************************************************************************************

                //if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                //    connectionDB.sqlite_conn.Open();

                //SQLiteCommand sqlite_cmd2;
                //sqlite_cmd2 = connectionDB.sqlite_conn.CreateCommand();

                //foreach (KeyValuePair<string, List<AttributeMain>> pair in dicQidVsAttributeList)
                //{
                //    List<AttributeMain> listOfAttribute = pair.Value;

                //    for (int i = 0; i < listOfAttribute.Count; i++)
                //    {
                //        AttributeMain myAttribute = listOfAttribute[i];

                //        sqlite_cmd2.CommandText = "INSERT INTO T_OptAttribute ("
                //                                + " ProjectId,"
                //                                + " QId,"
                //                                + " AttributeEnglish,"
                //                                + " AttributeBengali,"
                //                                + " AttributeValue,"
                //                                + " AttributeOrder,"
                //                                + " TakeOpenended,"
                //                                + " IsExclusive,"
                //                                + " LinkId1,"
                //                                + " LinkId2,"
                //                                + " MinValue,"
                //                                + " MaxValue,"
                //                                + " ForceAndMsgOpt,"
                //                                + " GroupName,"
                //                                + " FilterQid,"
                //                                + " FilterType,"
                //                                + " ExcepValue,"
                //                                + " Comments,"
                //                                + " AttributeLang3,"
                //                                + " AttributeLang4,"
                //                                + " AttributeLang5,"
                //                                + " AttributeLang6,"
                //                                + " AttributeLang7,"
                //                                + " AttributeLang8,"
                //                                + " AttributeLang9,"
                //                                + " AttributeLang10) VALUES("
                //                                + projectInfoScript.ProjectCode + ","
                //                                + "'" + pair.Key + "',"
                //                                + "'" + replaceNull(myAttribute.AttributeEnglish) + "',"
                //                                + "'" + replaceNull(myAttribute.AttributeBengali) + "',"
                //                                + "'" + replaceNull(myAttribute.AttributeValue) + "',"
                //                                + "" + replaceNull(myAttribute.AttributeOrder) + ","
                //                                + "'" + replaceNull(myAttribute.TakeOpenended) + "',"
                //                                + "'" + replaceNull(myAttribute.IsExclusive) + "',"
                //                                + "'" + replaceNull(myAttribute.LinkId1) + "',"
                //                                + "'" + replaceNull(myAttribute.LinkId2) + "',"
                //                                + "'" + replaceNull(myAttribute.MinValue) + "',"
                //                                + "'" + replaceNull(myAttribute.MaxValue) + "',"
                //                                + "'" + replaceNull(myAttribute.ForceAndMsgOpt) + "',"
                //                                + "'" + replaceNull(myAttribute.GroupName) + "',"
                //                                + "'" + replaceNull(myAttribute.FilterQid) + "',"
                //                                + "'" + replaceNull(myAttribute.FilterType) + "',"
                //                                + "'" + replaceNull(myAttribute.ExcepValue) + "',"
                //                                + "'" + replaceNull(myAttribute.Comments) + "',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'');";


                //        //VALUES();

                //        sqlite_cmd2.ExecuteNonQuery();
                //    }

                //    sqlite_cmd2.CommandText = "INSERT INTO T_OptAttribute ("
                //                                + " ProjectId,"
                //                                + " QId,"
                //                                + " AttributeEnglish,"
                //                                + " AttributeBengali,"
                //                                + " AttributeValue,"
                //                                + " AttributeOrder,"
                //                                + " TakeOpenended,"
                //                                + " IsExclusive,"
                //                                + " LinkId1,"
                //                                + " LinkId2,"
                //                                + " MinValue,"
                //                                + " MaxValue,"
                //                                + " ForceAndMsgOpt,"
                //                                + " GroupName,"
                //                                + " FilterQid,"
                //                                + " FilterType,"
                //                                + " ExcepValue,"
                //                                + " Comments,"
                //                                + " AttributeLang3,"
                //                                + " AttributeLang4,"
                //                                + " AttributeLang5,"
                //                                + " AttributeLang6,"
                //                                + " AttributeLang7,"
                //                                + " AttributeLang8,"
                //                                + " AttributeLang9,"
                //                                + " AttributeLang10) VALUES("
                //                                + projectInfoScript.ProjectCode + ","
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "0,"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'');";


                //    //VALUES();

                //    sqlite_cmd2.ExecuteNonQuery();
                //    sqlite_cmd2.ExecuteNonQuery();
                //    sqlite_cmd2.ExecuteNonQuery();
                //    sqlite_cmd2.ExecuteNonQuery();
                //    sqlite_cmd2.ExecuteNonQuery();

                //}


                //sqlite_cmd2.Dispose();

                //if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                //    connectionDB.sqlite_conn.Close();

                #endregion

                #region insert GridInfo DB

                //*********************************************************************************************

                //if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                //    connectionDB.sqlite_conn.Open();

                //SQLiteCommand sqlite_cmd3;
                //sqlite_cmd3 = connectionDB.sqlite_conn.CreateCommand();

                //foreach (KeyValuePair<string, List<GridInfo>> pair in dicGridListNameVsList)
                //{
                //    List<GridInfo> listOfGridInfo = pair.Value;

                //    for (int i = 0; i < listOfGridInfo.Count; i++)
                //    {
                //        GridInfo myGridInfo = listOfGridInfo[i];

                //        sqlite_cmd3.CommandText = "INSERT INTO T_GridInfo ("
                //                                + " ProjectId,"
                //                                + " QId,"
                //                                + " AttributeEnglish,"
                //                                + " AttributeBengali,"
                //                                + " AttributeValue,"
                //                                + " AttributeOrder,"
                //                                + " TakeOpenended,"
                //                                + " IsExclusive,"
                //                                + " MinValue,"
                //                                + " MaxValue,"
                //                                + " ForceAndMsgOpt,"
                //                                + " Comments,"
                //                                + " AttributeLang3,"
                //                                + " AttributeLang4,"
                //                                + " AttributeLang5,"
                //                                + " AttributeLang6,"
                //                                + " AttributeLang7,"
                //                                + " AttributeLang8,"
                //                                + " AttributeLang9,"
                //                                + " AttributeLang10) VALUES("
                //                                + projectInfoScript.ProjectCode + ","
                //                                + "'" + pair.Key + "',"
                //                                + "'" + replaceNull(myGridInfo.AttributeEnglish) + "',"
                //                                + "'" + replaceNull(myGridInfo.AttributeBengali) + "',"
                //                                + "'" + replaceNull(myGridInfo.AttributeValue) + "',"
                //                                + "" + replaceNull(myGridInfo.AttributeOrder) + ","
                //                                + "'" + replaceNull(myGridInfo.TakeOpenended) + "',"
                //                                + "'" + replaceNull(myGridInfo.IsExclusive) + "',"
                //                                + "'" + replaceNull(myGridInfo.MinValue) + "',"
                //                                + "'" + replaceNull(myGridInfo.MaxValue) + "',"
                //                                + "'" + replaceNull(myGridInfo.ForceAndMsgOpt) + "',"
                //                                + "'" + replaceNull(myGridInfo.Comments) + "',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'');";


                //        //VALUES();

                //        sqlite_cmd3.ExecuteNonQuery();
                //    }

                //    sqlite_cmd3.CommandText = "INSERT INTO T_GridInfo ("
                //                                + " ProjectId,"
                //                                + " QId,"
                //                                + " AttributeEnglish,"
                //                                + " AttributeBengali,"
                //                                + " AttributeValue,"
                //                                + " AttributeOrder,"
                //                                + " TakeOpenended,"
                //                                + " IsExclusive,"
                //                                + " MinValue,"
                //                                + " MaxValue,"
                //                                + " ForceAndMsgOpt,"
                //                                + " Comments,"
                //                                + " AttributeLang3,"
                //                                + " AttributeLang4,"
                //                                + " AttributeLang5,"
                //                                + " AttributeLang6,"
                //                                + " AttributeLang7,"
                //                                + " AttributeLang8,"
                //                                + " AttributeLang9,"
                //                                + " AttributeLang10) VALUES("
                //                                + projectInfoScript.ProjectCode + ","
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "0,"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'',"
                //                                + "'');";


                //    //VALUES();

                //    sqlite_cmd3.ExecuteNonQuery();

                //}


                //sqlite_cmd3.Dispose();

                //if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                //    connectionDB.sqlite_conn.Close();

                #endregion

                #region update language status

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();

                SQLiteCommand sqlite_cmd7;
                sqlite_cmd7 = connectionDB.sqlite_conn.CreateCommand();

                sqlite_cmd7.CommandText = "UPDATE T_LanguageMaster SET ProjectId=" + projectInfoScript.ProjectCode + ", LanguageName='" + listOfLanguage[0] + "', Status='1' WHERE DisplayOrder=2";

                sqlite_cmd7.ExecuteNonQuery();

                sqlite_cmd7.Dispose();

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();

                #endregion


                #region check missing language

                Dictionary<string, string> dicQidvsEnglishLabelQuestion = new Dictionary<string, string>();
                Dictionary<string, string> dicQidvsEnglishLabelAttribute = new Dictionary<string, string>();
                Dictionary<string, string> dicQidvsEnglishLabelGridAttribute = new Dictionary<string, string>();

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();
                // Question Table
                SQLiteDataAdapter da = new SQLiteDataAdapter("SELECT QId, QuestionEnglish, QuestionBengali FROM T_Question WHERE QuestionEnglish<>'' AND QuestionBengali='' ", connectionDB.sqlite_conn);

                //Using Data Table
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelQuestion.Add(row["QId"].ToString(), row["QuestionEnglish"].ToString());
                }

                //Attribute Table
                da = new SQLiteDataAdapter("SELECT QId, AttributeEnglish, AttributeBengali, AttributeOrder FROM T_OptAttribute WHERE AttributeEnglish<>'' AND AttributeBengali='' ", connectionDB.sqlite_conn);

                //Using Data Table
                dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelAttribute.Add(row["QId"].ToString() + "*" + row["AttributeOrder"].ToString(), row["AttributeEnglish"].ToString());
                }

                //GridAttribute Table
                da = new SQLiteDataAdapter("SELECT QId, AttributeEnglish, AttributeBengali, AttributeOrder FROM T_GridInfo WHERE AttributeEnglish<>'' AND AttributeBengali='' ", connectionDB.sqlite_conn);

                //Using Data Table
                dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelGridAttribute.Add(row["QId"].ToString() + "*" + row["AttributeOrder"].ToString(), row["AttributeEnglish"].ToString());
                }

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();

                //******************************************************************************************************************

                if (dicQidvsEnglishLabelQuestion.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd8 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelQuestion)
                    {
                        sqlite_cmd8.CommandText = "UPDATE T_Question SET QuestionBengali='" + pair.Value.Replace("'", "''") + "' WHERE QId='" + pair.Key + "'";
                        sqlite_cmd8.ExecuteNonQuery();
                    }

                    sqlite_cmd8.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }
                //Attribute Table
                if (dicQidvsEnglishLabelAttribute.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd9 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelAttribute)
                    {
                        sqlite_cmd9.CommandText = "UPDATE T_OptAttribute SET AttributeBengali='" + pair.Value.Replace("'", "''") + "' WHERE QId='" + pair.Key.Split('*')[0] + "' AND AttributeOrder=" + pair.Key.Split('*')[1];
                        sqlite_cmd9.ExecuteNonQuery();
                    }

                    sqlite_cmd9.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }

                //GridAttribute Table
                if (dicQidvsEnglishLabelGridAttribute.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd10 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelGridAttribute)
                    {
                        sqlite_cmd10.CommandText = "UPDATE T_GridInfo SET AttributeBengali='" + pair.Value.Replace("'", "''") + "' WHERE QId='" + pair.Key.Split('*')[0] + "' AND AttributeOrder=" + pair.Key.Split('*')[1];
                        sqlite_cmd10.ExecuteNonQuery();
                    }

                    sqlite_cmd10.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }


                #endregion

                //MessageBox.Show("");
                connectionDB = null;

                scriptFilePath = myPath + "\\" + projectInfoScript.DatabaseName + ".db";
            }



        }

        private void update3rdTranslation()
        {
            ConnectionDB connectionDB = new ConnectionDB();

            if (connectionDB.connect(myPath + "\\" + projectInfoScript.DatabaseName + ".db"))
            {

                #region update Question DB

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();

                SQLiteCommand command1 = new SQLiteCommand(connectionDB.sqlite_conn);
                for (int x = 0; x < listOfQuestionLan2.Count; x++)
                {
                    command1.CommandText = ("UPDATE T_Question SET QuestionLang3='" + listOfQuestionLan2[x].QuestionEnglish.Replace("'", "''") + "' WHERE QId='" + listOfQuestionLan2[x].QId + "'");
                    command1.ExecuteNonQuery();
                }

                command1.Dispose();

                #endregion

                #region update Attribute DB

                SQLiteCommand command2 = new SQLiteCommand(connectionDB.sqlite_conn);
                foreach (KeyValuePair<string, List<AttributeMain>> pair in dicQidVsAttributeListLan2)
                {
                    List<AttributeMain> listOfAttributeLan2 = pair.Value;

                    for (int i = 0; i < listOfAttributeLan2.Count; i++)
                    {
                        AttributeMain myAttribute = listOfAttributeLan2[i];


                        command2.CommandText = ("UPDATE T_OptAttribute SET AttributeLang3='" + myAttribute.AttributeEnglish.Replace("'", "''") + "' WHERE QId='" + pair.Key + "' AND AttributeValue='" + myAttribute.AttributeValue + "'");
                        command2.ExecuteNonQuery();
                    }
                }

                command2.Dispose();

                //for (int x = 0; x < listOfTranslatedAttribText.Count; x++)
                //{
                //    SQLiteCommand command = new SQLiteCommand(connDB.sqlite_conn);
                //    command.CommandText = ("UPDATE T_OptAttribute SET AttributeBengali='" + listOfTranslatedAttribText[x].AttribText.Replace("'", "''") + "' WHERE QId='" + listOfTranslatedAttribText[x].Qid + "' AND AttributeValue='" + listOfTranslatedAttribText[x].AttribValue + "'");
                //    command.ExecuteNonQuery();
                //}

                #endregion

                #region update GridInfo DB

                SQLiteCommand command3 = new SQLiteCommand(connectionDB.sqlite_conn);

                foreach (KeyValuePair<string, List<GridInfo>> pair in dicGridListNameVsListLan2)
                {
                    List<GridInfo> listOfGridInfoLan2 = pair.Value;

                    for (int i = 0; i < listOfGridInfoLan2.Count; i++)
                    {
                        GridInfo myGridInfo = listOfGridInfoLan2[i];


                        command3.CommandText = ("UPDATE T_GridInfo SET AttributeLang3='" + myGridInfo.AttributeEnglish.Replace("'", "''") + "' WHERE QId='" + pair.Key + "' AND AttributeValue='" + myGridInfo.AttributeValue + "'");
                        command3.ExecuteNonQuery();
                    }
                }

                command3.Dispose();

                //for (int x = 0; x < listOfTranslatedAttribText.Count; x++)
                //{
                //    SQLiteCommand command = new SQLiteCommand(connDB.sqlite_conn);
                //    command.CommandText = ("UPDATE T_GridInfo SET AttributeBengali='" + listOfTranslatedAttribText[x].AttribText.Replace("'", "''") + "' WHERE QId='" + listOfTranslatedAttribText[x].Qid + "' AND AttributeValue='" + listOfTranslatedAttribText[x].AttribValue + "'");
                //    command.ExecuteNonQuery();
                //}

                #endregion

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();


                #region update language status

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();

                SQLiteCommand sqlite_cmd7;
                sqlite_cmd7 = connectionDB.sqlite_conn.CreateCommand();

                sqlite_cmd7.CommandText = "UPDATE T_LanguageMaster SET ProjectId=" + projectInfoScript.ProjectCode + ", LanguageName='" + listOfLanguage[1] + "', Status='1' WHERE DisplayOrder=3";

                sqlite_cmd7.ExecuteNonQuery();

                sqlite_cmd7.Dispose();

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();

                #endregion


                #region check missing language

                Dictionary<string, string> dicQidvsEnglishLabelQuestion = new Dictionary<string, string>();
                Dictionary<string, string> dicQidvsEnglishLabelAttribute = new Dictionary<string, string>();
                Dictionary<string, string> dicQidvsEnglishLabelGridAttribute = new Dictionary<string, string>();

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();
                // Question Table
                SQLiteDataAdapter da = new SQLiteDataAdapter("SELECT QId, QuestionEnglish, QuestionLang3 FROM T_Question WHERE QuestionEnglish<>'' AND QuestionLang3='' ", connectionDB.sqlite_conn);

                //Using Data Table
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelQuestion.Add(row["QId"].ToString(), row["QuestionEnglish"].ToString());
                }

                //Attribute Table
                da = new SQLiteDataAdapter("SELECT QId, AttributeEnglish, AttributeLang3, AttributeOrder FROM T_OptAttribute WHERE AttributeEnglish<>'' AND AttributeLang3='' ", connectionDB.sqlite_conn);

                //Using Data Table
                dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelAttribute.Add(row["QId"].ToString() + "*" + row["AttributeOrder"].ToString(), row["AttributeEnglish"].ToString());
                }

                //GridAttribute Table
                da = new SQLiteDataAdapter("SELECT QId, AttributeEnglish, AttributeLang3, AttributeOrder FROM T_GridInfo WHERE AttributeEnglish<>'' AND AttributeLang3='' ", connectionDB.sqlite_conn);

                //Using Data Table
                dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelGridAttribute.Add(row["QId"].ToString() + "*" + row["AttributeOrder"].ToString(), row["AttributeEnglish"].ToString());
                }

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();

                //******************************************************************************************************************

                if (dicQidvsEnglishLabelQuestion.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd8 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelQuestion)
                    {
                        sqlite_cmd8.CommandText = "UPDATE T_Question SET QuestionLang3='" + pair.Value + "' WHERE QId='" + pair.Key + "'";
                        sqlite_cmd8.ExecuteNonQuery();
                    }

                    sqlite_cmd8.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }
                //Attribute Table
                if (dicQidvsEnglishLabelAttribute.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd9 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelAttribute)
                    {
                        sqlite_cmd9.CommandText = "UPDATE T_OptAttribute SET AttributeLang3='" + pair.Value.Replace("'", "''") + "' WHERE QId='" + pair.Key.Split('*')[0] + "' AND AttributeOrder=" + pair.Key.Split('*')[1];
                        sqlite_cmd9.ExecuteNonQuery();
                    }

                    sqlite_cmd9.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }

                //GridAttribute Table
                if (dicQidvsEnglishLabelGridAttribute.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd10 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelGridAttribute)
                    {
                        sqlite_cmd10.CommandText = "UPDATE T_GridInfo SET AttributeLang3='" + pair.Value + "' WHERE QId='" + pair.Key.Split('*')[0] + "' AND AttributeOrder=" + pair.Key.Split('*')[1];
                        sqlite_cmd10.ExecuteNonQuery();
                    }

                    sqlite_cmd10.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }


                #endregion

                //MessageBox.Show("");
                connectionDB = null;

                scriptFilePath = myPath + "\\" + projectInfoScript.DatabaseName + ".db";
            }

        }

        private void update4thTranslation()
        {
            ConnectionDB connectionDB = new ConnectionDB();

            if (connectionDB.connect(myPath + "\\" + projectInfoScript.DatabaseName + ".db"))
            {

                #region update Question DB

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();

                SQLiteCommand command1 = new SQLiteCommand(connectionDB.sqlite_conn);
                for (int x = 0; x < listOfQuestionLan3.Count; x++)
                {
                    command1.CommandText = ("UPDATE T_Question SET QuestionLang4='" + listOfQuestionLan3[x].QuestionEnglish.Replace("'", "''") + "' WHERE QId='" + listOfQuestionLan3[x].QId + "'");
                    command1.ExecuteNonQuery();
                }

                command1.Dispose();

                #endregion

                #region update Attribute DB

                SQLiteCommand command2 = new SQLiteCommand(connectionDB.sqlite_conn);
                foreach (KeyValuePair<string, List<AttributeMain>> pair in dicQidVsAttributeListLan3)
                {
                    List<AttributeMain> listOfAttributeLan3 = pair.Value;

                    for (int i = 0; i < listOfAttributeLan3.Count; i++)
                    {
                        AttributeMain myAttribute = listOfAttributeLan3[i];


                        command2.CommandText = ("UPDATE T_OptAttribute SET AttributeLang4='" + myAttribute.AttributeEnglish.Replace("'", "''") + "' WHERE QId='" + pair.Key + "' AND AttributeValue='" + myAttribute.AttributeValue + "'");
                        command2.ExecuteNonQuery();
                    }
                }

                command2.Dispose();

                //for (int x = 0; x < listOfTranslatedAttribText.Count; x++)
                //{
                //    SQLiteCommand command = new SQLiteCommand(connDB.sqlite_conn);
                //    command.CommandText = ("UPDATE T_OptAttribute SET AttributeBengali='" + listOfTranslatedAttribText[x].AttribText.Replace("'", "''") + "' WHERE QId='" + listOfTranslatedAttribText[x].Qid + "' AND AttributeValue='" + listOfTranslatedAttribText[x].AttribValue + "'");
                //    command.ExecuteNonQuery();
                //}

                #endregion

                #region update GridInfo DB

                SQLiteCommand command3 = new SQLiteCommand(connectionDB.sqlite_conn);

                foreach (KeyValuePair<string, List<GridInfo>> pair in dicGridListNameVsListLan3)
                {
                    List<GridInfo> listOfGridInfoLan3 = pair.Value;

                    for (int i = 0; i < listOfGridInfoLan3.Count; i++)
                    {
                        GridInfo myGridInfo = listOfGridInfoLan3[i];


                        command3.CommandText = ("UPDATE T_GridInfo SET AttributeLang4='" + myGridInfo.AttributeEnglish.Replace("'", "''") + "' WHERE QId='" + pair.Key + "' AND AttributeValue='" + myGridInfo.AttributeValue + "'");
                        command3.ExecuteNonQuery();
                    }
                }

                command3.Dispose();

                //for (int x = 0; x < listOfTranslatedAttribText.Count; x++)
                //{
                //    SQLiteCommand command = new SQLiteCommand(connDB.sqlite_conn);
                //    command.CommandText = ("UPDATE T_GridInfo SET AttributeBengali='" + listOfTranslatedAttribText[x].AttribText.Replace("'", "''") + "' WHERE QId='" + listOfTranslatedAttribText[x].Qid + "' AND AttributeValue='" + listOfTranslatedAttribText[x].AttribValue + "'");
                //    command.ExecuteNonQuery();
                //}

                #endregion

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();


                #region update language status

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();

                SQLiteCommand sqlite_cmd7;
                sqlite_cmd7 = connectionDB.sqlite_conn.CreateCommand();

                sqlite_cmd7.CommandText = "UPDATE T_LanguageMaster SET ProjectId=" + projectInfoScript.ProjectCode + ", LanguageName='" + listOfLanguage[2] + "', Status='1' WHERE DisplayOrder=4";

                sqlite_cmd7.ExecuteNonQuery();

                sqlite_cmd7.Dispose();

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();

                #endregion


                #region check missing language

                Dictionary<string, string> dicQidvsEnglishLabelQuestion = new Dictionary<string, string>();
                Dictionary<string, string> dicQidvsEnglishLabelAttribute = new Dictionary<string, string>();
                Dictionary<string, string> dicQidvsEnglishLabelGridAttribute = new Dictionary<string, string>();

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();
                // Question Table
                SQLiteDataAdapter da = new SQLiteDataAdapter("SELECT QId, QuestionEnglish, QuestionLang4 FROM T_Question WHERE QuestionEnglish<>'' AND QuestionLang4='' ", connectionDB.sqlite_conn);

                //Using Data Table
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelQuestion.Add(row["QId"].ToString(), row["QuestionEnglish"].ToString());
                }

                //Attribute Table
                da = new SQLiteDataAdapter("SELECT QId, AttributeEnglish, AttributeLang4, AttributeOrder FROM T_OptAttribute WHERE AttributeEnglish<>'' AND AttributeLang4='' ", connectionDB.sqlite_conn);

                //Using Data Table
                dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelAttribute.Add(row["QId"].ToString() + "*" + row["AttributeOrder"].ToString(), row["AttributeEnglish"].ToString());
                }

                //GridAttribute Table
                da = new SQLiteDataAdapter("SELECT QId, AttributeEnglish, AttributeLang4, AttributeOrder FROM T_GridInfo WHERE AttributeEnglish<>'' AND AttributeLang4='' ", connectionDB.sqlite_conn);

                //Using Data Table
                dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelGridAttribute.Add(row["QId"].ToString() + "*" + row["AttributeOrder"].ToString(), row["AttributeEnglish"].ToString());
                }

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();

                //******************************************************************************************************************

                if (dicQidvsEnglishLabelQuestion.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd8 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelQuestion)
                    {
                        sqlite_cmd8.CommandText = "UPDATE T_Question SET QuestionLang4='" + pair.Value + "' WHERE QId='" + pair.Key + "'";
                        sqlite_cmd8.ExecuteNonQuery();
                    }

                    sqlite_cmd8.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }
                //Attribute Table
                if (dicQidvsEnglishLabelAttribute.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd9 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelAttribute)
                    {
                        sqlite_cmd9.CommandText = "UPDATE T_OptAttribute SET AttributeLang4='" + pair.Value.Replace("'", "''") + "' WHERE QId='" + pair.Key.Split('*')[0] + "' AND AttributeOrder=" + pair.Key.Split('*')[1];
                        sqlite_cmd9.ExecuteNonQuery();
                    }

                    sqlite_cmd9.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }

                //GridAttribute Table
                if (dicQidvsEnglishLabelGridAttribute.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd10 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelGridAttribute)
                    {
                        sqlite_cmd10.CommandText = "UPDATE T_GridInfo SET AttributeLang4='" + pair.Value + "' WHERE QId='" + pair.Key.Split('*')[0] + "' AND AttributeOrder=" + pair.Key.Split('*')[1];
                        sqlite_cmd10.ExecuteNonQuery();
                    }

                    sqlite_cmd10.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }


                #endregion

                //MessageBox.Show("");
                connectionDB = null;

                scriptFilePath = myPath + "\\" + projectInfoScript.DatabaseName + ".db";
            }

        }

        private void update5thTranslation()
        {
            ConnectionDB connectionDB = new ConnectionDB();

            if (connectionDB.connect(myPath + "\\" + projectInfoScript.DatabaseName + ".db"))
            {

                #region update Question DB

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();

                SQLiteCommand command1 = new SQLiteCommand(connectionDB.sqlite_conn);
                for (int x = 0; x < listOfQuestionLan4.Count; x++)
                {
                    command1.CommandText = ("UPDATE T_Question SET QuestionLang5='" + listOfQuestionLan4[x].QuestionEnglish.Replace("'", "''") + "' WHERE QId='" + listOfQuestionLan4[x].QId + "'");
                    command1.ExecuteNonQuery();
                }

                command1.Dispose();

                #endregion

                #region update Attribute DB

                SQLiteCommand command2 = new SQLiteCommand(connectionDB.sqlite_conn);
                foreach (KeyValuePair<string, List<AttributeMain>> pair in dicQidVsAttributeListLan4)
                {
                    List<AttributeMain> listOfAttributeLan4 = pair.Value;

                    for (int i = 0; i < listOfAttributeLan4.Count; i++)
                    {
                        AttributeMain myAttribute = listOfAttributeLan4[i];


                        command2.CommandText = ("UPDATE T_OptAttribute SET AttributeLang5='" + myAttribute.AttributeEnglish.Replace("'", "''") + "' WHERE QId='" + pair.Key + "' AND AttributeValue='" + myAttribute.AttributeValue + "'");
                        command2.ExecuteNonQuery();
                    }
                }

                command2.Dispose();

                //for (int x = 0; x < listOfTranslatedAttribText.Count; x++)
                //{
                //    SQLiteCommand command = new SQLiteCommand(connDB.sqlite_conn);
                //    command.CommandText = ("UPDATE T_OptAttribute SET AttributeBengali='" + listOfTranslatedAttribText[x].AttribText.Replace("'", "''") + "' WHERE QId='" + listOfTranslatedAttribText[x].Qid + "' AND AttributeValue='" + listOfTranslatedAttribText[x].AttribValue + "'");
                //    command.ExecuteNonQuery();
                //}

                #endregion

                #region update GridInfo DB

                SQLiteCommand command3 = new SQLiteCommand(connectionDB.sqlite_conn);

                foreach (KeyValuePair<string, List<GridInfo>> pair in dicGridListNameVsListLan4)
                {
                    List<GridInfo> listOfGridInfoLan4 = pair.Value;

                    for (int i = 0; i < listOfGridInfoLan4.Count; i++)
                    {
                        GridInfo myGridInfo = listOfGridInfoLan4[i];


                        command3.CommandText = ("UPDATE T_GridInfo SET AttributeLang5='" + myGridInfo.AttributeEnglish.Replace("'", "''") + "' WHERE QId='" + pair.Key + "' AND AttributeValue='" + myGridInfo.AttributeValue + "'");
                        command3.ExecuteNonQuery();
                    }
                }

                command3.Dispose();

                //for (int x = 0; x < listOfTranslatedAttribText.Count; x++)
                //{
                //    SQLiteCommand command = new SQLiteCommand(connDB.sqlite_conn);
                //    command.CommandText = ("UPDATE T_GridInfo SET AttributeBengali='" + listOfTranslatedAttribText[x].AttribText.Replace("'", "''") + "' WHERE QId='" + listOfTranslatedAttribText[x].Qid + "' AND AttributeValue='" + listOfTranslatedAttribText[x].AttribValue + "'");
                //    command.ExecuteNonQuery();
                //}

                #endregion

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();


                #region update language status

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();

                SQLiteCommand sqlite_cmd7;
                sqlite_cmd7 = connectionDB.sqlite_conn.CreateCommand();

                sqlite_cmd7.CommandText = "UPDATE T_LanguageMaster SET ProjectId=" + projectInfoScript.ProjectCode + ", LanguageName='" + listOfLanguage[3] + "', Status='1' WHERE DisplayOrder=5";

                sqlite_cmd7.ExecuteNonQuery();

                sqlite_cmd7.Dispose();

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();

                #endregion


                #region check missing language

                Dictionary<string, string> dicQidvsEnglishLabelQuestion = new Dictionary<string, string>();
                Dictionary<string, string> dicQidvsEnglishLabelAttribute = new Dictionary<string, string>();
                Dictionary<string, string> dicQidvsEnglishLabelGridAttribute = new Dictionary<string, string>();

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();
                // Question Table
                SQLiteDataAdapter da = new SQLiteDataAdapter("SELECT QId, QuestionEnglish, QuestionLang5 FROM T_Question WHERE QuestionEnglish<>'' AND QuestionLang5='' ", connectionDB.sqlite_conn);

                //Using Data Table
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelQuestion.Add(row["QId"].ToString(), row["QuestionEnglish"].ToString());
                }

                //Attribute Table
                da = new SQLiteDataAdapter("SELECT QId, AttributeEnglish, AttributeLang5, AttributeOrder FROM T_OptAttribute WHERE AttributeEnglish<>'' AND AttributeLang5='' ", connectionDB.sqlite_conn);

                //Using Data Table
                dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelAttribute.Add(row["QId"].ToString() + "*" + row["AttributeOrder"].ToString(), row["AttributeEnglish"].ToString());
                }

                //GridAttribute Table
                da = new SQLiteDataAdapter("SELECT QId, AttributeEnglish, AttributeLang5, AttributeOrder FROM T_GridInfo WHERE AttributeEnglish<>'' AND AttributeLang5='' ", connectionDB.sqlite_conn);

                //Using Data Table
                dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelGridAttribute.Add(row["QId"].ToString() + "*" + row["AttributeOrder"].ToString(), row["AttributeEnglish"].ToString());
                }

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();

                //******************************************************************************************************************

                if (dicQidvsEnglishLabelQuestion.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd8 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelQuestion)
                    {
                        sqlite_cmd8.CommandText = "UPDATE T_Question SET QuestionLang5='" + pair.Value + "' WHERE QId='" + pair.Key + "'";
                        sqlite_cmd8.ExecuteNonQuery();
                    }

                    sqlite_cmd8.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }
                //Attribute Table
                if (dicQidvsEnglishLabelAttribute.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd9 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelAttribute)
                    {
                        sqlite_cmd9.CommandText = "UPDATE T_OptAttribute SET AttributeLang5='" + pair.Value.Replace("'", "''") + "' WHERE QId='" + pair.Key.Split('*')[0] + "' AND AttributeOrder=" + pair.Key.Split('*')[1];
                        sqlite_cmd9.ExecuteNonQuery();
                    }

                    sqlite_cmd9.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }

                //GridAttribute Table
                if (dicQidvsEnglishLabelGridAttribute.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd10 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelGridAttribute)
                    {
                        sqlite_cmd10.CommandText = "UPDATE T_GridInfo SET AttributeLang5='" + pair.Value + "' WHERE QId='" + pair.Key.Split('*')[0] + "' AND AttributeOrder=" + pair.Key.Split('*')[1];
                        sqlite_cmd10.ExecuteNonQuery();
                    }

                    sqlite_cmd10.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }


                #endregion

                //MessageBox.Show("");
                connectionDB = null;

                scriptFilePath = myPath + "\\" + projectInfoScript.DatabaseName + ".db";
            }

        }

        private void update6thTranslation()
        {
            ConnectionDB connectionDB = new ConnectionDB();

            if (connectionDB.connect(myPath + "\\" + projectInfoScript.DatabaseName + ".db"))
            {

                #region update Question DB

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();

                SQLiteCommand command1 = new SQLiteCommand(connectionDB.sqlite_conn);
                for (int x = 0; x < listOfQuestionLan5.Count; x++)
                {
                    command1.CommandText = ("UPDATE T_Question SET QuestionLang6='" + listOfQuestionLan5[x].QuestionEnglish.Replace("'", "''") + "' WHERE QId='" + listOfQuestionLan5[x].QId + "'");
                    command1.ExecuteNonQuery();
                }

                command1.Dispose();

                #endregion

                #region update Attribute DB

                SQLiteCommand command2 = new SQLiteCommand(connectionDB.sqlite_conn);
                foreach (KeyValuePair<string, List<AttributeMain>> pair in dicQidVsAttributeListLan5)
                {
                    List<AttributeMain> listOfAttributeLan5 = pair.Value;

                    for (int i = 0; i < listOfAttributeLan5.Count; i++)
                    {
                        AttributeMain myAttribute = listOfAttributeLan5[i];


                        command2.CommandText = ("UPDATE T_OptAttribute SET AttributeLang6='" + myAttribute.AttributeEnglish.Replace("'", "''") + "' WHERE QId='" + pair.Key + "' AND AttributeValue='" + myAttribute.AttributeValue + "'");
                        command2.ExecuteNonQuery();
                    }
                }

                command2.Dispose();

                //for (int x = 0; x < listOfTranslatedAttribText.Count; x++)
                //{
                //    SQLiteCommand command = new SQLiteCommand(connDB.sqlite_conn);
                //    command.CommandText = ("UPDATE T_OptAttribute SET AttributeBengali='" + listOfTranslatedAttribText[x].AttribText.Replace("'", "''") + "' WHERE QId='" + listOfTranslatedAttribText[x].Qid + "' AND AttributeValue='" + listOfTranslatedAttribText[x].AttribValue + "'");
                //    command.ExecuteNonQuery();
                //}

                #endregion

                #region update GridInfo DB

                SQLiteCommand command3 = new SQLiteCommand(connectionDB.sqlite_conn);

                foreach (KeyValuePair<string, List<GridInfo>> pair in dicGridListNameVsListLan5)
                {
                    List<GridInfo> listOfGridInfoLan5 = pair.Value;

                    for (int i = 0; i < listOfGridInfoLan5.Count; i++)
                    {
                        GridInfo myGridInfo = listOfGridInfoLan5[i];


                        command3.CommandText = ("UPDATE T_GridInfo SET AttributeLang6='" + myGridInfo.AttributeEnglish.Replace("'", "''") + "' WHERE QId='" + pair.Key + "' AND AttributeValue='" + myGridInfo.AttributeValue + "'");
                        command3.ExecuteNonQuery();
                    }
                }

                command3.Dispose();

                //for (int x = 0; x < listOfTranslatedAttribText.Count; x++)
                //{
                //    SQLiteCommand command = new SQLiteCommand(connDB.sqlite_conn);
                //    command.CommandText = ("UPDATE T_GridInfo SET AttributeBengali='" + listOfTranslatedAttribText[x].AttribText.Replace("'", "''") + "' WHERE QId='" + listOfTranslatedAttribText[x].Qid + "' AND AttributeValue='" + listOfTranslatedAttribText[x].AttribValue + "'");
                //    command.ExecuteNonQuery();
                //}

                #endregion

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();


                #region update language status

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();

                SQLiteCommand sqlite_cmd7;
                sqlite_cmd7 = connectionDB.sqlite_conn.CreateCommand();

                sqlite_cmd7.CommandText = "UPDATE T_LanguageMaster SET ProjectId=" + projectInfoScript.ProjectCode + ", LanguageName='" + listOfLanguage[4] + "', Status='1' WHERE DisplayOrder=6";

                sqlite_cmd7.ExecuteNonQuery();

                sqlite_cmd7.Dispose();

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();

                #endregion


                #region check missing language

                Dictionary<string, string> dicQidvsEnglishLabelQuestion = new Dictionary<string, string>();
                Dictionary<string, string> dicQidvsEnglishLabelAttribute = new Dictionary<string, string>();
                Dictionary<string, string> dicQidvsEnglishLabelGridAttribute = new Dictionary<string, string>();

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();
                // Question Table
                SQLiteDataAdapter da = new SQLiteDataAdapter("SELECT QId, QuestionEnglish, QuestionLang6 FROM T_Question WHERE QuestionEnglish<>'' AND QuestionLang6='' ", connectionDB.sqlite_conn);

                //Using Data Table
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelQuestion.Add(row["QId"].ToString(), row["QuestionEnglish"].ToString());
                }

                //Attribute Table
                da = new SQLiteDataAdapter("SELECT QId, AttributeEnglish, AttributeLang6, AttributeOrder FROM T_OptAttribute WHERE AttributeEnglish<>'' AND AttributeLang6='' ", connectionDB.sqlite_conn);

                //Using Data Table
                dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelAttribute.Add(row["QId"].ToString() + "*" + row["AttributeOrder"].ToString(), row["AttributeEnglish"].ToString());
                }

                //GridAttribute Table
                da = new SQLiteDataAdapter("SELECT QId, AttributeEnglish, AttributeLang6, AttributeOrder FROM T_GridInfo WHERE AttributeEnglish<>'' AND AttributeLang6='' ", connectionDB.sqlite_conn);

                //Using Data Table
                dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelGridAttribute.Add(row["QId"].ToString() + "*" + row["AttributeOrder"].ToString(), row["AttributeEnglish"].ToString());
                }

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();

                //******************************************************************************************************************

                if (dicQidvsEnglishLabelQuestion.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd8 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelQuestion)
                    {
                        sqlite_cmd8.CommandText = "UPDATE T_Question SET QuestionLang6='" + pair.Value + "' WHERE QId='" + pair.Key + "'";
                        sqlite_cmd8.ExecuteNonQuery();
                    }

                    sqlite_cmd8.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }
                //Attribute Table
                if (dicQidvsEnglishLabelAttribute.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd9 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelAttribute)
                    {
                        sqlite_cmd9.CommandText = "UPDATE T_OptAttribute SET AttributeLang6='" + pair.Value.Replace("'", "''") + "' WHERE QId='" + pair.Key.Split('*')[0] + "' AND AttributeOrder=" + pair.Key.Split('*')[1];
                        sqlite_cmd9.ExecuteNonQuery();
                    }

                    sqlite_cmd9.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }

                //GridAttribute Table
                if (dicQidvsEnglishLabelGridAttribute.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd10 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelGridAttribute)
                    {
                        sqlite_cmd10.CommandText = "UPDATE T_GridInfo SET AttributeLang6='" + pair.Value + "' WHERE QId='" + pair.Key.Split('*')[0] + "' AND AttributeOrder=" + pair.Key.Split('*')[1];
                        sqlite_cmd10.ExecuteNonQuery();
                    }

                    sqlite_cmd10.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }


                #endregion

                //MessageBox.Show("");
                connectionDB = null;

                scriptFilePath = myPath + "\\" + projectInfoScript.DatabaseName + ".db";
            }

        }

        private void update7thTranslation()
        {
            ConnectionDB connectionDB = new ConnectionDB();

            if (connectionDB.connect(myPath + "\\" + projectInfoScript.DatabaseName + ".db"))
            {

                #region update Question DB

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();

                SQLiteCommand command1 = new SQLiteCommand(connectionDB.sqlite_conn);
                for (int x = 0; x < listOfQuestionLan6.Count; x++)
                {
                    command1.CommandText = ("UPDATE T_Question SET QuestionLang7='" + listOfQuestionLan6[x].QuestionEnglish.Replace("'", "''") + "' WHERE QId='" + listOfQuestionLan6[x].QId + "'");
                    command1.ExecuteNonQuery();
                }

                command1.Dispose();

                #endregion

                #region update Attribute DB

                SQLiteCommand command2 = new SQLiteCommand(connectionDB.sqlite_conn);
                foreach (KeyValuePair<string, List<AttributeMain>> pair in dicQidVsAttributeListLan6)
                {
                    List<AttributeMain> listOfAttributeLan6 = pair.Value;

                    for (int i = 0; i < listOfAttributeLan6.Count; i++)
                    {
                        AttributeMain myAttribute = listOfAttributeLan6[i];


                        command2.CommandText = ("UPDATE T_OptAttribute SET AttributeLang7='" + myAttribute.AttributeEnglish.Replace("'", "''") + "' WHERE QId='" + pair.Key + "' AND AttributeValue='" + myAttribute.AttributeValue + "'");
                        command2.ExecuteNonQuery();
                    }
                }

                command2.Dispose();

                //for (int x = 0; x < listOfTranslatedAttribText.Count; x++)
                //{
                //    SQLiteCommand command = new SQLiteCommand(connDB.sqlite_conn);
                //    command.CommandText = ("UPDATE T_OptAttribute SET AttributeBengali='" + listOfTranslatedAttribText[x].AttribText.Replace("'", "''") + "' WHERE QId='" + listOfTranslatedAttribText[x].Qid + "' AND AttributeValue='" + listOfTranslatedAttribText[x].AttribValue + "'");
                //    command.ExecuteNonQuery();
                //}

                #endregion

                #region update GridInfo DB

                SQLiteCommand command3 = new SQLiteCommand(connectionDB.sqlite_conn);

                foreach (KeyValuePair<string, List<GridInfo>> pair in dicGridListNameVsListLan6)
                {
                    List<GridInfo> listOfGridInfoLan6 = pair.Value;

                    for (int i = 0; i < listOfGridInfoLan6.Count; i++)
                    {
                        GridInfo myGridInfo = listOfGridInfoLan6[i];


                        command3.CommandText = ("UPDATE T_GridInfo SET AttributeLang7='" + myGridInfo.AttributeEnglish.Replace("'", "''") + "' WHERE QId='" + pair.Key + "' AND AttributeValue='" + myGridInfo.AttributeValue + "'");
                        command3.ExecuteNonQuery();
                    }
                }

                command3.Dispose();

                //for (int x = 0; x < listOfTranslatedAttribText.Count; x++)
                //{
                //    SQLiteCommand command = new SQLiteCommand(connDB.sqlite_conn);
                //    command.CommandText = ("UPDATE T_GridInfo SET AttributeBengali='" + listOfTranslatedAttribText[x].AttribText.Replace("'", "''") + "' WHERE QId='" + listOfTranslatedAttribText[x].Qid + "' AND AttributeValue='" + listOfTranslatedAttribText[x].AttribValue + "'");
                //    command.ExecuteNonQuery();
                //}

                #endregion

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();


                #region update language status

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();

                SQLiteCommand sqlite_cmd7;
                sqlite_cmd7 = connectionDB.sqlite_conn.CreateCommand();

                sqlite_cmd7.CommandText = "UPDATE T_LanguageMaster SET ProjectId=" + projectInfoScript.ProjectCode + ", LanguageName='" + listOfLanguage[5] + "', Status='1' WHERE DisplayOrder=7";

                sqlite_cmd7.ExecuteNonQuery();

                sqlite_cmd7.Dispose();

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();

                #endregion


                #region check missing language

                Dictionary<string, string> dicQidvsEnglishLabelQuestion = new Dictionary<string, string>();
                Dictionary<string, string> dicQidvsEnglishLabelAttribute = new Dictionary<string, string>();
                Dictionary<string, string> dicQidvsEnglishLabelGridAttribute = new Dictionary<string, string>();

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();
                // Question Table
                SQLiteDataAdapter da = new SQLiteDataAdapter("SELECT QId, QuestionEnglish, QuestionLang7 FROM T_Question WHERE QuestionEnglish<>'' AND QuestionLang7='' ", connectionDB.sqlite_conn);

                //Using Data Table
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelQuestion.Add(row["QId"].ToString(), row["QuestionEnglish"].ToString());
                }

                //Attribute Table
                da = new SQLiteDataAdapter("SELECT QId, AttributeEnglish, AttributeLang7, AttributeOrder FROM T_OptAttribute WHERE AttributeEnglish<>'' AND AttributeLang7='' ", connectionDB.sqlite_conn);

                //Using Data Table
                dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelAttribute.Add(row["QId"].ToString() + "*" + row["AttributeOrder"].ToString(), row["AttributeEnglish"].ToString());
                }

                //GridAttribute Table
                da = new SQLiteDataAdapter("SELECT QId, AttributeEnglish, AttributeLang7, AttributeOrder FROM T_GridInfo WHERE AttributeEnglish<>'' AND AttributeLang7='' ", connectionDB.sqlite_conn);

                //Using Data Table
                dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelGridAttribute.Add(row["QId"].ToString() + "*" + row["AttributeOrder"].ToString(), row["AttributeEnglish"].ToString());
                }

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();

                //******************************************************************************************************************

                if (dicQidvsEnglishLabelQuestion.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd8 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelQuestion)
                    {
                        sqlite_cmd8.CommandText = "UPDATE T_Question SET QuestionLang7='" + pair.Value + "' WHERE QId='" + pair.Key + "'";
                        sqlite_cmd8.ExecuteNonQuery();
                    }

                    sqlite_cmd8.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }
                //Attribute Table
                if (dicQidvsEnglishLabelAttribute.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd9 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelAttribute)
                    {
                        sqlite_cmd9.CommandText = "UPDATE T_OptAttribute SET AttributeLang7='" + pair.Value.Replace("'", "''") + "' WHERE QId='" + pair.Key.Split('*')[0] + "' AND AttributeOrder=" + pair.Key.Split('*')[1];
                        sqlite_cmd9.ExecuteNonQuery();
                    }

                    sqlite_cmd9.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }

                //GridAttribute Table
                if (dicQidvsEnglishLabelGridAttribute.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd10 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelGridAttribute)
                    {
                        sqlite_cmd10.CommandText = "UPDATE T_GridInfo SET AttributeLang7='" + pair.Value + "' WHERE QId='" + pair.Key.Split('*')[0] + "' AND AttributeOrder=" + pair.Key.Split('*')[1];
                        sqlite_cmd10.ExecuteNonQuery();
                    }

                    sqlite_cmd10.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }


                #endregion

                //MessageBox.Show("");
                connectionDB = null;

                scriptFilePath = myPath + "\\" + projectInfoScript.DatabaseName + ".db";
            }

        }

        private void update8thTranslation()
        {
            ConnectionDB connectionDB = new ConnectionDB();

            if (connectionDB.connect(myPath + "\\" + projectInfoScript.DatabaseName + ".db"))
            {

                #region update Question DB

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();

                SQLiteCommand command1 = new SQLiteCommand(connectionDB.sqlite_conn);
                for (int x = 0; x < listOfQuestionLan7.Count; x++)
                {
                    command1.CommandText = ("UPDATE T_Question SET QuestionLang8='" + listOfQuestionLan7[x].QuestionEnglish.Replace("'", "''") + "' WHERE QId='" + listOfQuestionLan7[x].QId + "'");
                    command1.ExecuteNonQuery();
                }

                command1.Dispose();

                #endregion

                #region update Attribute DB

                SQLiteCommand command2 = new SQLiteCommand(connectionDB.sqlite_conn);
                foreach (KeyValuePair<string, List<AttributeMain>> pair in dicQidVsAttributeListLan7)
                {
                    List<AttributeMain> listOfAttributeLan7 = pair.Value;

                    for (int i = 0; i < listOfAttributeLan7.Count; i++)
                    {
                        AttributeMain myAttribute = listOfAttributeLan7[i];


                        command2.CommandText = ("UPDATE T_OptAttribute SET AttributeLang8='" + myAttribute.AttributeEnglish.Replace("'", "''") + "' WHERE QId='" + pair.Key + "' AND AttributeValue='" + myAttribute.AttributeValue + "'");
                        command2.ExecuteNonQuery();
                    }
                }

                command2.Dispose();

                //for (int x = 0; x < listOfTranslatedAttribText.Count; x++)
                //{
                //    SQLiteCommand command = new SQLiteCommand(connDB.sqlite_conn);
                //    command.CommandText = ("UPDATE T_OptAttribute SET AttributeBengali='" + listOfTranslatedAttribText[x].AttribText.Replace("'", "''") + "' WHERE QId='" + listOfTranslatedAttribText[x].Qid + "' AND AttributeValue='" + listOfTranslatedAttribText[x].AttribValue + "'");
                //    command.ExecuteNonQuery();
                //}

                #endregion

                #region update GridInfo DB

                SQLiteCommand command3 = new SQLiteCommand(connectionDB.sqlite_conn);

                foreach (KeyValuePair<string, List<GridInfo>> pair in dicGridListNameVsListLan7)
                {
                    List<GridInfo> listOfGridInfoLan7 = pair.Value;

                    for (int i = 0; i < listOfGridInfoLan7.Count; i++)
                    {
                        GridInfo myGridInfo = listOfGridInfoLan7[i];


                        command3.CommandText = ("UPDATE T_GridInfo SET AttributeLang8='" + myGridInfo.AttributeEnglish.Replace("'", "''") + "' WHERE QId='" + pair.Key + "' AND AttributeValue='" + myGridInfo.AttributeValue + "'");
                        command3.ExecuteNonQuery();
                    }
                }

                command3.Dispose();

                //for (int x = 0; x < listOfTranslatedAttribText.Count; x++)
                //{
                //    SQLiteCommand command = new SQLiteCommand(connDB.sqlite_conn);
                //    command.CommandText = ("UPDATE T_GridInfo SET AttributeBengali='" + listOfTranslatedAttribText[x].AttribText.Replace("'", "''") + "' WHERE QId='" + listOfTranslatedAttribText[x].Qid + "' AND AttributeValue='" + listOfTranslatedAttribText[x].AttribValue + "'");
                //    command.ExecuteNonQuery();
                //}

                #endregion

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();


                #region update language status

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();

                SQLiteCommand sqlite_cmd7;
                sqlite_cmd7 = connectionDB.sqlite_conn.CreateCommand();

                sqlite_cmd7.CommandText = "UPDATE T_LanguageMaster SET ProjectId=" + projectInfoScript.ProjectCode + ", LanguageName='" + listOfLanguage[6] + "', Status='1' WHERE DisplayOrder=8";

                sqlite_cmd7.ExecuteNonQuery();

                sqlite_cmd7.Dispose();

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();

                #endregion


                #region check missing language

                Dictionary<string, string> dicQidvsEnglishLabelQuestion = new Dictionary<string, string>();
                Dictionary<string, string> dicQidvsEnglishLabelAttribute = new Dictionary<string, string>();
                Dictionary<string, string> dicQidvsEnglishLabelGridAttribute = new Dictionary<string, string>();

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();
                // Question Table
                SQLiteDataAdapter da = new SQLiteDataAdapter("SELECT QId, QuestionEnglish, QuestionLang8 FROM T_Question WHERE QuestionEnglish<>'' AND QuestionLang8='' ", connectionDB.sqlite_conn);

                //Using Data Table
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelQuestion.Add(row["QId"].ToString(), row["QuestionEnglish"].ToString());
                }

                //Attribute Table
                da = new SQLiteDataAdapter("SELECT QId, AttributeEnglish, AttributeLang8, AttributeOrder FROM T_OptAttribute WHERE AttributeEnglish<>'' AND AttributeLang8='' ", connectionDB.sqlite_conn);

                //Using Data Table
                dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelAttribute.Add(row["QId"].ToString() + "*" + row["AttributeOrder"].ToString(), row["AttributeEnglish"].ToString());
                }

                //GridAttribute Table
                da = new SQLiteDataAdapter("SELECT QId, AttributeEnglish, AttributeLang8, AttributeOrder FROM T_GridInfo WHERE AttributeEnglish<>'' AND AttributeLang8='' ", connectionDB.sqlite_conn);

                //Using Data Table
                dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelGridAttribute.Add(row["QId"].ToString() + "*" + row["AttributeOrder"].ToString(), row["AttributeEnglish"].ToString());
                }

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();

                //******************************************************************************************************************

                if (dicQidvsEnglishLabelQuestion.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd8 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelQuestion)
                    {
                        sqlite_cmd8.CommandText = "UPDATE T_Question SET QuestionLang8='" + pair.Value + "' WHERE QId='" + pair.Key + "'";
                        sqlite_cmd8.ExecuteNonQuery();
                    }

                    sqlite_cmd8.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }
                //Attribute Table
                if (dicQidvsEnglishLabelAttribute.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd9 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelAttribute)
                    {
                        sqlite_cmd9.CommandText = "UPDATE T_OptAttribute SET AttributeLang8='" + pair.Value.Replace("'", "''") + "' WHERE QId='" + pair.Key.Split('*')[0] + "' AND AttributeOrder=" + pair.Key.Split('*')[1];
                        sqlite_cmd9.ExecuteNonQuery();
                    }

                    sqlite_cmd9.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }

                //GridAttribute Table
                if (dicQidvsEnglishLabelGridAttribute.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd10 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelGridAttribute)
                    {
                        sqlite_cmd10.CommandText = "UPDATE T_GridInfo SET AttributeLang8='" + pair.Value + "' WHERE QId='" + pair.Key.Split('*')[0] + "' AND AttributeOrder=" + pair.Key.Split('*')[1];
                        sqlite_cmd10.ExecuteNonQuery();
                    }

                    sqlite_cmd10.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }


                #endregion

                //MessageBox.Show("");
                connectionDB = null;

                scriptFilePath = myPath + "\\" + projectInfoScript.DatabaseName + ".db";
            }

        }

        private void update9thTranslation()
        {
            ConnectionDB connectionDB = new ConnectionDB();

            if (connectionDB.connect(myPath + "\\" + projectInfoScript.DatabaseName + ".db"))
            {

                #region update Question DB

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();

                SQLiteCommand command1 = new SQLiteCommand(connectionDB.sqlite_conn);
                for (int x = 0; x < listOfQuestionLan8.Count; x++)
                {
                    command1.CommandText = ("UPDATE T_Question SET QuestionLang9='" + listOfQuestionLan8[x].QuestionEnglish.Replace("'", "''") + "' WHERE QId='" + listOfQuestionLan8[x].QId + "'");
                    command1.ExecuteNonQuery();
                }

                command1.Dispose();

                #endregion

                #region update Attribute DB

                SQLiteCommand command2 = new SQLiteCommand(connectionDB.sqlite_conn);
                foreach (KeyValuePair<string, List<AttributeMain>> pair in dicQidVsAttributeListLan8)
                {
                    List<AttributeMain> listOfAttributeLan8 = pair.Value;

                    for (int i = 0; i < listOfAttributeLan8.Count; i++)
                    {
                        AttributeMain myAttribute = listOfAttributeLan8[i];


                        command2.CommandText = ("UPDATE T_OptAttribute SET AttributeLang9='" + myAttribute.AttributeEnglish.Replace("'", "''") + "' WHERE QId='" + pair.Key + "' AND AttributeValue='" + myAttribute.AttributeValue + "'");
                        command2.ExecuteNonQuery();
                    }
                }

                command2.Dispose();

                //for (int x = 0; x < listOfTranslatedAttribText.Count; x++)
                //{
                //    SQLiteCommand command = new SQLiteCommand(connDB.sqlite_conn);
                //    command.CommandText = ("UPDATE T_OptAttribute SET AttributeBengali='" + listOfTranslatedAttribText[x].AttribText.Replace("'", "''") + "' WHERE QId='" + listOfTranslatedAttribText[x].Qid + "' AND AttributeValue='" + listOfTranslatedAttribText[x].AttribValue + "'");
                //    command.ExecuteNonQuery();
                //}

                #endregion

                #region update GridInfo DB

                SQLiteCommand command3 = new SQLiteCommand(connectionDB.sqlite_conn);

                foreach (KeyValuePair<string, List<GridInfo>> pair in dicGridListNameVsListLan8)
                {
                    List<GridInfo> listOfGridInfoLan8 = pair.Value;

                    for (int i = 0; i < listOfGridInfoLan8.Count; i++)
                    {
                        GridInfo myGridInfo = listOfGridInfoLan8[i];


                        command3.CommandText = ("UPDATE T_GridInfo SET AttributeLang9='" + myGridInfo.AttributeEnglish.Replace("'", "''") + "' WHERE QId='" + pair.Key + "' AND AttributeValue='" + myGridInfo.AttributeValue + "'");
                        command3.ExecuteNonQuery();
                    }
                }

                command3.Dispose();

                //for (int x = 0; x < listOfTranslatedAttribText.Count; x++)
                //{
                //    SQLiteCommand command = new SQLiteCommand(connDB.sqlite_conn);
                //    command.CommandText = ("UPDATE T_GridInfo SET AttributeBengali='" + listOfTranslatedAttribText[x].AttribText.Replace("'", "''") + "' WHERE QId='" + listOfTranslatedAttribText[x].Qid + "' AND AttributeValue='" + listOfTranslatedAttribText[x].AttribValue + "'");
                //    command.ExecuteNonQuery();
                //}

                #endregion

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();


                #region update language status

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();

                SQLiteCommand sqlite_cmd7;
                sqlite_cmd7 = connectionDB.sqlite_conn.CreateCommand();

                sqlite_cmd7.CommandText = "UPDATE T_LanguageMaster SET ProjectId=" + projectInfoScript.ProjectCode + ", LanguageName='" + listOfLanguage[7] + "', Status='1' WHERE DisplayOrder=9";

                sqlite_cmd7.ExecuteNonQuery();

                sqlite_cmd7.Dispose();

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();

                #endregion


                #region check missing language

                Dictionary<string, string> dicQidvsEnglishLabelQuestion = new Dictionary<string, string>();
                Dictionary<string, string> dicQidvsEnglishLabelAttribute = new Dictionary<string, string>();
                Dictionary<string, string> dicQidvsEnglishLabelGridAttribute = new Dictionary<string, string>();

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();
                // Question Table
                SQLiteDataAdapter da = new SQLiteDataAdapter("SELECT QId, QuestionEnglish, QuestionLang9 FROM T_Question WHERE QuestionEnglish<>'' AND QuestionLang9='' ", connectionDB.sqlite_conn);

                //Using Data Table
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelQuestion.Add(row["QId"].ToString(), row["QuestionEnglish"].ToString());
                }

                //Attribute Table
                da = new SQLiteDataAdapter("SELECT QId, AttributeEnglish, AttributeLang9, AttributeOrder FROM T_OptAttribute WHERE AttributeEnglish<>'' AND AttributeLang9='' ", connectionDB.sqlite_conn);

                //Using Data Table
                dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelAttribute.Add(row["QId"].ToString() + "*" + row["AttributeOrder"].ToString(), row["AttributeEnglish"].ToString());
                }

                //GridAttribute Table
                da = new SQLiteDataAdapter("SELECT QId, AttributeEnglish, AttributeLang9, AttributeOrder FROM T_GridInfo WHERE AttributeEnglish<>'' AND AttributeLang9='' ", connectionDB.sqlite_conn);

                //Using Data Table
                dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelGridAttribute.Add(row["QId"].ToString() + "*" + row["AttributeOrder"].ToString(), row["AttributeEnglish"].ToString());
                }

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();

                //******************************************************************************************************************

                if (dicQidvsEnglishLabelQuestion.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd8 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelQuestion)
                    {
                        sqlite_cmd8.CommandText = "UPDATE T_Question SET QuestionLang9='" + pair.Value + "' WHERE QId='" + pair.Key + "'";
                        sqlite_cmd8.ExecuteNonQuery();
                    }

                    sqlite_cmd8.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }
                //Attribute Table
                if (dicQidvsEnglishLabelAttribute.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd9 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelAttribute)
                    {
                        sqlite_cmd9.CommandText = "UPDATE T_OptAttribute SET AttributeLang9='" + pair.Value.Replace("'", "''") + "' WHERE QId='" + pair.Key.Split('*')[0] + "' AND AttributeOrder=" + pair.Key.Split('*')[1];
                        sqlite_cmd9.ExecuteNonQuery();
                    }

                    sqlite_cmd9.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }

                //GridAttribute Table
                if (dicQidvsEnglishLabelGridAttribute.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd10 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelGridAttribute)
                    {
                        sqlite_cmd10.CommandText = "UPDATE T_GridInfo SET AttributeLang9='" + pair.Value + "' WHERE QId='" + pair.Key.Split('*')[0] + "' AND AttributeOrder=" + pair.Key.Split('*')[1];
                        sqlite_cmd10.ExecuteNonQuery();
                    }

                    sqlite_cmd10.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }


                #endregion

                //MessageBox.Show("");
                connectionDB = null;

                scriptFilePath = myPath + "\\" + projectInfoScript.DatabaseName + ".db";
            }

        }

        private void update10thTranslation()
        {
            ConnectionDB connectionDB = new ConnectionDB();

            if (connectionDB.connect(myPath + "\\" + projectInfoScript.DatabaseName + ".db"))
            {

                #region update Question DB

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();

                SQLiteCommand command1 = new SQLiteCommand(connectionDB.sqlite_conn);
                for (int x = 0; x < listOfQuestionLan9.Count; x++)
                {
                    command1.CommandText = ("UPDATE T_Question SET QuestionLang10='" + listOfQuestionLan9[x].QuestionEnglish.Replace("'", "''") + "' WHERE QId='" + listOfQuestionLan9[x].QId + "'");
                    command1.ExecuteNonQuery();
                }

                command1.Dispose();

                #endregion

                #region update Attribute DB

                SQLiteCommand command2 = new SQLiteCommand(connectionDB.sqlite_conn);
                foreach (KeyValuePair<string, List<AttributeMain>> pair in dicQidVsAttributeListLan9)
                {
                    List<AttributeMain> listOfAttributeLan9 = pair.Value;

                    for (int i = 0; i < listOfAttributeLan9.Count; i++)
                    {
                        AttributeMain myAttribute = listOfAttributeLan9[i];


                        command2.CommandText = ("UPDATE T_OptAttribute SET AttributeLang10='" + myAttribute.AttributeEnglish.Replace("'", "''") + "' WHERE QId='" + pair.Key + "' AND AttributeValue='" + myAttribute.AttributeValue + "'");
                        command2.ExecuteNonQuery();
                    }
                }

                command2.Dispose();

                //for (int x = 0; x < listOfTranslatedAttribText.Count; x++)
                //{
                //    SQLiteCommand command = new SQLiteCommand(connDB.sqlite_conn);
                //    command.CommandText = ("UPDATE T_OptAttribute SET AttributeBengali='" + listOfTranslatedAttribText[x].AttribText.Replace("'", "''") + "' WHERE QId='" + listOfTranslatedAttribText[x].Qid + "' AND AttributeValue='" + listOfTranslatedAttribText[x].AttribValue + "'");
                //    command.ExecuteNonQuery();
                //}

                #endregion

                #region update GridInfo DB

                SQLiteCommand command3 = new SQLiteCommand(connectionDB.sqlite_conn);

                foreach (KeyValuePair<string, List<GridInfo>> pair in dicGridListNameVsListLan9)
                {
                    List<GridInfo> listOfGridInfoLan9 = pair.Value;

                    for (int i = 0; i < listOfGridInfoLan9.Count; i++)
                    {
                        GridInfo myGridInfo = listOfGridInfoLan9[i];


                        command3.CommandText = ("UPDATE T_GridInfo SET AttributeLang10='" + myGridInfo.AttributeEnglish.Replace("'", "''") + "' WHERE QId='" + pair.Key + "' AND AttributeValue='" + myGridInfo.AttributeValue + "'");
                        command3.ExecuteNonQuery();
                    }
                }

                command3.Dispose();

                //for (int x = 0; x < listOfTranslatedAttribText.Count; x++)
                //{
                //    SQLiteCommand command = new SQLiteCommand(connDB.sqlite_conn);
                //    command.CommandText = ("UPDATE T_GridInfo SET AttributeBengali='" + listOfTranslatedAttribText[x].AttribText.Replace("'", "''") + "' WHERE QId='" + listOfTranslatedAttribText[x].Qid + "' AND AttributeValue='" + listOfTranslatedAttribText[x].AttribValue + "'");
                //    command.ExecuteNonQuery();
                //}

                #endregion

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();


                #region update language status

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();

                SQLiteCommand sqlite_cmd7;
                sqlite_cmd7 = connectionDB.sqlite_conn.CreateCommand();

                sqlite_cmd7.CommandText = "UPDATE T_LanguageMaster SET ProjectId=" + projectInfoScript.ProjectCode + ", LanguageName='" + listOfLanguage[8] + "', Status='1' WHERE DisplayOrder=10";

                sqlite_cmd7.ExecuteNonQuery();

                sqlite_cmd7.Dispose();

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();

                #endregion


                #region check missing language

                Dictionary<string, string> dicQidvsEnglishLabelQuestion = new Dictionary<string, string>();
                Dictionary<string, string> dicQidvsEnglishLabelAttribute = new Dictionary<string, string>();
                Dictionary<string, string> dicQidvsEnglishLabelGridAttribute = new Dictionary<string, string>();

                if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                    connectionDB.sqlite_conn.Open();
                // Question Table
                SQLiteDataAdapter da = new SQLiteDataAdapter("SELECT QId, QuestionEnglish, QuestionLang10 FROM T_Question WHERE QuestionEnglish<>'' AND QuestionLang10='' ", connectionDB.sqlite_conn);

                //Using Data Table
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelQuestion.Add(row["QId"].ToString(), row["QuestionEnglish"].ToString());
                }

                //Attribute Table
                da = new SQLiteDataAdapter("SELECT QId, AttributeEnglish, AttributeLang10, AttributeOrder FROM T_OptAttribute WHERE AttributeEnglish<>'' AND AttributeLang10='' ", connectionDB.sqlite_conn);

                //Using Data Table
                dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelAttribute.Add(row["QId"].ToString() + "*" + row["AttributeOrder"].ToString(), row["AttributeEnglish"].ToString());
                }

                //GridAttribute Table
                da = new SQLiteDataAdapter("SELECT QId, AttributeEnglish, AttributeLang10, AttributeOrder FROM T_GridInfo WHERE AttributeEnglish<>'' AND AttributeLang10='' ", connectionDB.sqlite_conn);

                //Using Data Table
                dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dicQidvsEnglishLabelGridAttribute.Add(row["QId"].ToString() + "*" + row["AttributeOrder"].ToString(), row["AttributeEnglish"].ToString());
                }

                if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                    connectionDB.sqlite_conn.Close();

                //******************************************************************************************************************

                if (dicQidvsEnglishLabelQuestion.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd8 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelQuestion)
                    {
                        sqlite_cmd8.CommandText = "UPDATE T_Question SET QuestionLang10='" + pair.Value + "' WHERE QId='" + pair.Key + "'";
                        sqlite_cmd8.ExecuteNonQuery();
                    }

                    sqlite_cmd8.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }
                //Attribute Table
                if (dicQidvsEnglishLabelAttribute.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd9 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelAttribute)
                    {
                        sqlite_cmd9.CommandText = "UPDATE T_OptAttribute SET AttributeLang10='" + pair.Value.Replace("'", "''") + "' WHERE QId='" + pair.Key.Split('*')[0] + "' AND AttributeOrder=" + pair.Key.Split('*')[1];
                        sqlite_cmd9.ExecuteNonQuery();
                    }

                    sqlite_cmd9.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }

                //GridAttribute Table
                if (dicQidvsEnglishLabelGridAttribute.Count > 0)
                {
                    if (connectionDB.sqlite_conn.State == ConnectionState.Closed)
                        connectionDB.sqlite_conn.Open();

                    SQLiteCommand sqlite_cmd10 = new SQLiteCommand(connectionDB.sqlite_conn);
                    foreach (KeyValuePair<string, string> pair in dicQidvsEnglishLabelGridAttribute)
                    {
                        sqlite_cmd10.CommandText = "UPDATE T_GridInfo SET AttributeLang10='" + pair.Value + "' WHERE QId='" + pair.Key.Split('*')[0] + "' AND AttributeOrder=" + pair.Key.Split('*')[1];
                        sqlite_cmd10.ExecuteNonQuery();
                    }

                    sqlite_cmd10.Dispose();

                    if (connectionDB.sqlite_conn.State == ConnectionState.Open)
                        connectionDB.sqlite_conn.Close();

                }


                #endregion

                //MessageBox.Show("");
                connectionDB = null;

                scriptFilePath = myPath + "\\" + projectInfoScript.DatabaseName + ".db";
            }

        }

        private void checkEnglishBengaliScript(TextWriter txtWriter, List<Question> listOfQuestionLan, Dictionary<String, List<AttributeMain>> dicQidVsAttributeListLan, Dictionary<String, List<GridInfo>> dicGridListNameVsListLan, int LanguageNo)
        {
            for (int i = 0; i < listOfQuestion.Count; i++)
            {
                string QidEnglish = listOfQuestion[i].QId;
                string QidLan1 = "";
                if (listOfQuestion[i].HasAutoResponse != "1" && listOfQuestion[i].HasAutoResponse != "2")
                {
                    bool hasQid = false;

                    for (int j = 0; j < listOfQuestionLan.Count; j++)
                    {
                        QidLan1 = listOfQuestionLan[j].QId;

                        if (QidEnglish == QidLan1)
                        {
                            hasQid = true;
                            break;
                        }
                    }

                    if (hasQid == false)
                    {
                        //txtWriter.WriteLine(QidEnglish + " " + QidLan1 + " not exit in Language " + LanguageNo.ToString());
                        if (QidEnglish != null)
                            txtWriter.WriteLine(QidEnglish + " not exit in Language " + LanguageNo.ToString());
                    }
                }

            }

            foreach (KeyValuePair<string, List<AttributeMain>> pair in dicQidVsAttributeList)
            {
                List<AttributeMain> listOfAttribute = pair.Value;

                if (dicQidVsAttributeListLan.ContainsKey(pair.Key))
                {
                    List<AttributeMain> listOfAttributeLan1 = dicQidVsAttributeListLan[pair.Key];

                    if (listOfAttribute.Count != listOfAttributeLan1.Count)
                        txtWriter.WriteLine(pair.Key + " Number of attributes are not same " + LanguageNo.ToString());

                    for (int i = 0; i < listOfAttribute.Count; i++)
                    {
                        string attributeValue = listOfAttribute[i].AttributeValue;
                        bool hasQid = false;
                        for (int j = 0; j < listOfAttributeLan1.Count; j++)
                        {
                            string attributeValueLan1 = listOfAttributeLan1[j].AttributeValue;

                            if (attributeValue == attributeValueLan1)
                            {
                                hasQid = true;
                                break;
                            }
                        }

                        if (hasQid == false)
                        {
                            txtWriter.WriteLine(pair.Key + " : Attribute value [" + attributeValue + "] not matched in Language " + LanguageNo.ToString());
                        }
                    }
                }
            }

            foreach (KeyValuePair<string, List<GridInfo>> pair in dicGridListNameVsList)
            {
                List<GridInfo> listOfGridAttribute = pair.Value;

                if (dicGridListNameVsListLan.ContainsKey(pair.Key))
                {
                    List<GridInfo> listOfGridAttributeLan = dicGridListNameVsListLan[pair.Key];

                    if (listOfGridAttribute.Count != listOfGridAttributeLan.Count)
                        txtWriter.WriteLine(pair.Key + " Number of attributes are not same " + LanguageNo.ToString());

                    for (int i = 0; i < listOfGridAttribute.Count; i++)
                    {
                        string attributeValue = listOfGridAttribute[i].AttributeValue;
                        bool hasQid = false;
                        for (int j = 0; j < listOfGridAttributeLan.Count; j++)
                        {
                            string attributeValueLan = listOfGridAttributeLan[j].AttributeValue;
                            if (attributeValue == attributeValueLan)
                            {
                                hasQid = true;
                                break;
                            }
                        }

                        if (hasQid == false)
                        {
                            txtWriter.WriteLine(pair.Key + " : GridList attribute value [" + attributeValue + "] not matched in Language " + LanguageNo.ToString());
                        }
                    }
                }
            }
        }

        private string[] splitedBy(string myString, string splitedby)
        {
            string[] splitArray = new string[] { };
            string[] splitValue = splitedby.Split(',');
            List<string> list = splitValue.ToList();

            int index = 0;
            string temp = "";
            for (int i = 0; i < myString.Length; i++)
            {
                if (!list.Contains(myString.Substring(i, 1)))
                    temp = temp + myString.Substring(i, 1);
                else
                {
                    splitArray[index] = temp.Trim();
                }
            }

            return splitArray;
        }

        private string replaceNull(object myObj)
        {
            if (myObj == null)
                return "";
            else
                return myObj.ToString().Replace("'", "''");//.Replace("\"", "''");
        }

        private void frmBuildScript_Loaded(object sender, RoutedEventArgs e)
        {
            listOfKeyWords = new List<string>();

            listOfKeyWords.Add("QUESTION");
            listOfKeyWords.Add("SR");
            listOfKeyWords.Add("MR");
            listOfKeyWords.Add("ALPHA");
            listOfKeyWords.Add("NUMBER");
            listOfKeyWords.Add("RANK");
            listOfKeyWords.Add("IMAGE");
            listOfKeyWords.Add("GRIDSR");
            listOfKeyWords.Add("GRIDMR");
            listOfKeyWords.Add("GRIDNUM");
            listOfKeyWords.Add("GRIDALPHA");
            listOfKeyWords.Add("GRIDHYBRID");
            listOfKeyWords.Add("MEDIA");
            listOfKeyWords.Add("ALPHALIST");
            listOfKeyWords.Add("NUMLIST");
            listOfKeyWords.Add("DATE");
            listOfKeyWords.Add("TIME");
            listOfKeyWords.Add("TIMER");
            listOfKeyWords.Add("CAPTUREIMAGE");
            listOfKeyWords.Add("CAPTUREVIDEO");
            listOfKeyWords.Add("NUMLISTTOTAL");
            listOfKeyWords.Add("AUTOCOMPLETE");
            listOfKeyWords.Add("AUTOCOMPLETELIST");
            listOfKeyWords.Add("AUTOCOMPLETEANS");
            listOfKeyWords.Add("DROPDOWN");
            listOfKeyWords.Add("DROPDOWNLIST");
            listOfKeyWords.Add("DRAGDROP");
            listOfKeyWords.Add("FORM");
            listOfKeyWords.Add("IMGLIST");
            listOfKeyWords.Add("INFO");
            listOfKeyWords.Add("MAXDIFF");
            listOfKeyWords.Add("GPS");
            listOfKeyWords.Add("RECORDING");
            listOfKeyWords.Add("NOBACKBTN");
            listOfKeyWords.Add("NONEXTBTN");
            listOfKeyWords.Add("INCLUDEGRIDLIST");
            listOfKeyWords.Add("SHOWASFORM");
            listOfKeyWords.Add("SHOWASCARD");
            listOfKeyWords.Add("DIRIMAGE");
            listOfKeyWords.Add("SHOWASNUMTEXT");
            //listOfKeyWords.Add("KEEPDOWNLOAD");
            listOfKeyWords.Add("INRLD");
            listOfKeyWords.Add("QLABEL");
            listOfKeyWords.Add("USERIDOF");
            listOfKeyWords.Add("TBC");


            listOfKeyWords.Add("IF");
            listOfKeyWords.Add("RANDOM");
            listOfKeyWords.Add("ROT");
            listOfKeyWords.Add("QROT");
            listOfKeyWords.Add("FROT");
            listOfKeyWords.Add("GROUPROT");
            listOfKeyWords.Add("BLOCK");
            listOfKeyWords.Add("GRANDOM");
            listOfKeyWords.Add("GROT");

            listOfKeyWords.Add("OTPGROUPROT");
            listOfKeyWords.Add("OTPROTGROUP");
            listOfKeyWords.Add("OTPROTGROUPROT");


            listOfKeyWords.Add("MIN");
            listOfKeyWords.Add("OPTIONAL");
            listOfKeyWords.Add("MAX");
            listOfKeyWords.Add("MAXTIME");
            listOfKeyWords.Add("MANDATORY");
            listOfKeyWords.Add("COLUMN");
            listOfKeyWords.Add("INCLUDE");
            listOfKeyWords.Add("INCLUDEBYORDER");
            listOfKeyWords.Add("EXCLUDE");
            listOfKeyWords.Add("FILTER");
            listOfKeyWords.Add("GOTO");
            listOfKeyWords.Add("DELAY");
            listOfKeyWords.Add("EXCEPT");
            listOfKeyWords.Add("FONTSIZE");
            listOfKeyWords.Add("IMGADJBY");
            listOfKeyWords.Add("LAT");
            listOfKeyWords.Add("LON");
            listOfKeyWords.Add("COMPVAL");


            listOfKeyWords.Add("LIST");
            listOfKeyWords.Add("USELIST");
            listOfKeyWords.Add("GRIDLIST");
            listOfKeyWords.Add("USEGRIDLIST");
            listOfKeyWords.Add("OPEN");
            listOfKeyWords.Add("NMUL");
            listOfKeyWords.Add("NOCON");
            listOfKeyWords.Add("DKCS");
            listOfKeyWords.Add("FIFS");
            listOfKeyWords.Add("END");
            listOfKeyWords.Add("TERMINATE");
            listOfKeyWords.Add("HORIZONTAL");
            listOfKeyWords.Add("JUMPFOR");
            listOfKeyWords.Add("TAKEONLYONE");



            listOfKeyWords.Add("DUMMY1");
            listOfKeyWords.Add("DUMMY2");

            listOfKeyWords.Add("STARTREC");
            listOfKeyWords.Add("ENDREC");
            listOfKeyWords.Add("GEOTAG");
            listOfKeyWords.Add("PSCALE");
            listOfKeyWords.Add("NPS");

            listOfKeyWords.Add("ADDRESS1");
            listOfKeyWords.Add("ADDRESS2");
            listOfKeyWords.Add("ADDRESS3");
            listOfKeyWords.Add("ADDRESS4");
            listOfKeyWords.Add("PICT");
            listOfKeyWords.Add("VIDEO");

            listOfKeyWords.Add("REPEAT");
            listOfKeyWords.Add("ENDREPEAT");
            listOfKeyWords.Add("ADDSEARCH");


            this.getShellDB();

        }

        private void getShellDB()
        {

            if (!Directory.Exists("C:\\Temp\\ShellDB"))
                Directory.CreateDirectory("C:\\Temp\\ShellDB");

            //String sTemp = System.AppDomain.CurrentDomain.BaseDirectory + "\\ShellDB";
            String sTemp = "C:\\Temp\\ShellDB";
            string[] fileArray = Directory.GetFiles(sTemp, "*.db");

            comShellDBType.Items.Clear();

            for (int i = 0; i < fileArray.Length; i++)
            {
                comShellDBType.Items.Add(fileArray[i].Substring(fileArray[i].LastIndexOf('\\') + 1));
            }

            if (comShellDBType.Items.Contains("SYSHELDB.db"))
                comShellDBType.Text = "SYSHELDB.db";
        }

        private async void btnUpload_Click(object sender, RoutedEventArgs e)
        {
            if (txtScriptPath.Text == "")
            {
                MessageBox.Show("Script must be selected first.");
                return;
            }

            if (!File.Exists(txtScriptPath.Text))
            {
                MessageBox.Show("Selected script file is not valid.");
                return;
            }

            string dbFileName = projectInfoScript.DatabaseName + ".db";
            string dbFilePath = myPath + "\\" + dbFileName;
            string sSelectedQFile = System.IO.Path.GetFileName(txtScriptPath.Text);

            if (!File.Exists(dbFilePath))
            {
                MessageBox.Show("Build output (.db) not found. Please execute the build first.");
                return;
            }

            ClearBuildOutput();
            SetUIState(true);
            txtStatus.Text = "Uploading, please wait...";

            try
            {
                // Copy .db to temp folder
                if (!Directory.Exists(myPath + "\\Temp"))
                    Directory.CreateDirectory(myPath + "\\temp");
                if (!File.Exists(myPath + "\\temp\\" + dbFileName))
                    File.Copy(dbFilePath, myPath + "\\temp\\" + dbFileName);
                else
                {
                    File.Delete(myPath + "\\temp\\" + dbFileName);
                    File.Copy(dbFilePath, myPath + "\\temp\\" + dbFileName);
                }

                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

                // Step 1 - Upload .db file
                txtStatus.Text = "Uploading .db file...";
                AppendResult("Uploading database file (" + dbFileName + ")...", false);

                string uploadMessage;
                using (WebClient client = new WebClient())
                {
                    client.Credentials = CredentialCache.DefaultCredentials;
                    byte[] responseArray = await client.UploadFileTaskAsync(
                        StaticClass.SERVER_URL + "/deskapi/uploaddbfile.php", "POST",
                        myPath + "\\temp\\" + dbFileName);
                    uploadMessage = client.Encoding.GetString(responseArray);
                }

                if (uploadMessage != "Script uploaded successfully..")
                {
                    AppendResult("DB upload failed: " + uploadMessage, true);
                    txtStatus.Text = "Upload failed.";
                    return;
                }
                AppendResult("Database file uploaded successfully.", false);

                // Step 2 - Upload .q file
                txtStatus.Text = "Uploading script file...";
                AppendResult("Uploading script file (" + sSelectedQFile + ")...", false);

                using (WebClient client2 = new WebClient())
                {
                    client2.Credentials = CredentialCache.DefaultCredentials;
                    byte[] responseArray2 = await client2.UploadFileTaskAsync(
                        StaticClass.SERVER_URL + "/deskapi/uploadqfile.php", "POST",
                        txtScriptPath.Text);
                    uploadMessage = client2.Encoding.GetString(responseArray2);
                }

                if (uploadMessage != "Script uploaded successfully..")
                {
                    AppendResult("Script upload failed: " + uploadMessage, true);
                    txtStatus.Text = "Upload failed.";
                    return;
                }
                AppendResult("Script file uploaded successfully.", false);

                // Step 3 - Update script version
                txtStatus.Text = "Updating script version...";
                AppendResult("Updating script version on server...", false);

                MyWebRequest myRequest = new MyWebRequest(
                    StaticClass.SERVER_URL + "/deskapi/updatescriptversion.php",
                    "POST",
                    "projectId=" + projectInfoScript.ProjectCode +
                    "&scriptVersion=" + projectInfoScript.ScriptVersion +
                    "&qFileName=" + sSelectedQFile);

                string versionResponse = myRequest.GetResponse().ToString();

                if (versionResponse == "Record updated successfully\r\n")
                {
                    AppendResult("Script version updated successfully.", false);
                    AppendResult("-------------------------------------------", false);
                    AppendResult("Upload complete.", false);
                    txtStatus.Text = "Upload complete.";
                }
                else
                {
                    AppendResult("Version update failed: " + versionResponse, true);
                    txtStatus.Text = "Upload failed.";
                }
            }
            catch (Exception err)
            {
                AppendResult("Error: " + err.Message, true);
                txtStatus.Text = "Upload failed.";
            }
            finally
            {
                SetUIState(false);
            }
        }

        private List<string> checkScript()
        {
            List<string> listOfErrorMsg = new List<string>();
            for (int i = 0; i < listOfQuestion.Count; i++)
            {
                string qid = listOfQuestion[i].QId;
                string qtype = listOfQuestion[i].QType;
                if (qid == null)
                    listOfErrorMsg.Add("QId Missing");
                else
                {
                    if (qtype == "48")
                    {
                        if (!dicQidVsAttributeList.ContainsKey(qid))
                        {
                            listOfErrorMsg.Add(qid + " - Form Question attributes not found (QId may be undefined or missing *ATTRIBUTE block)");
                            continue;
                        }
                        List<AttributeMain> listOfAttribute = dicQidVsAttributeList[qid];
                        if (listOfAttribute.Count == 0)
                        {
                            listOfErrorMsg.Add(qid + " - Form Question has no attribute");
                        }
                        //else
                        //{
                        //    for (int x = 0; x < listOfAttribute.Count; x++)
                        //    {
                        //        if (listOfAttribute[x].LinkId1 == "" || listOfAttribute[x].LinkId1 == null)
                        //            listOfErrorMsg.Add(qid + " - Invalid attribute properties, Form Question must have qtype");
                        //        else if ((listOfAttribute[x].LinkId1 == "1" || listOfAttribute[x].LinkId1 == "2") && (listOfAttribute[x].LinkId2 == "" || listOfAttribute[x].LinkId2 == null))
                        //            listOfErrorMsg.Add(qid + " - Invalid attribute properties, Form Question must have qtype");

                        //        //if (listOfAttribute[x].LinkId2 == "" || listOfAttribute[x].LinkId2 == null)
                        //        //    listOfErrorMsg.Add( qid + " - Invalid attribute properties, Must have qtype");
                        //    }
                        //}
                    }
                    if (qtype == "60")
                    {
                        if (!dicQidVsAttributeList.ContainsKey(qid))
                        {
                            listOfErrorMsg.Add(qid + " - FIFSInfo Question attributes not found (QId may be undefined or missing *ATTRIBUTE block)");
                            continue;
                        }
                        List<AttributeMain> listOfAttribute = dicQidVsAttributeList[qid];
                        if (listOfAttribute.Count == 0)
                        {
                            listOfErrorMsg.Add(qid + " - FIFSInfo Question has no attribute");
                        }
                        else
                        {
                            for (int x = 0; x < listOfAttribute.Count; x++)
                            {
                                if (listOfAttribute[x].LinkId1 == "" || listOfAttribute[x].LinkId1 == null)
                                    listOfErrorMsg.Add(qid + " - Invalid attribute properties, Form Question must have qtype");
                                else if ((listOfAttribute[x].LinkId1 == "1" || listOfAttribute[x].LinkId1 == "2") && (listOfAttribute[x].LinkId2 == "" || listOfAttribute[x].LinkId2 == null))
                                    listOfErrorMsg.Add(qid + " - Invalid attribute properties, Form Question must have qtype");

                                //if (listOfAttribute[x].LinkId2 == "" || listOfAttribute[x].LinkId2 == null)
                                //    listOfErrorMsg.Add( qid + " - Invalid attribute properties, Must have qtype");
                            }
                        }
                    }
                    else if (qtype == "1" || (qtype == "2") || qtype == "21")
                    {
                        if (!dicQidVsAttributeList.ContainsKey(qid))
                        {
                            listOfErrorMsg.Add(qid + " - Attributes not found (QId may be undefined or missing *ATTRIBUTE block)");
                            continue;
                        }
                        List<AttributeMain> listOfAttribute = dicQidVsAttributeList[qid];
                        if (listOfAttribute.Count == 0)
                        {
                            // a panel list question has no compiled options (built at runtime from T_PanelData)
                            if (!_panelQIds.Contains(qid))
                                listOfErrorMsg.Add(qid + " - Attribute missing");
                        }
                        else
                        {
                            for (int x = 0; x < listOfAttribute.Count; x++)
                            {
                                if (listOfAttribute[x].LinkId1 != "" && listOfAttribute[x].LinkId1 != null)
                                    listOfErrorMsg.Add(qid + " - Attribute properties should not exist");
                                else if (listOfAttribute[x].LinkId2 != "" && listOfAttribute[x].LinkId2 != null)
                                    listOfErrorMsg.Add(qid + " - Attribute properties should not exist");
                                else if (qtype == "21" && string.IsNullOrEmpty(listOfAttribute[x].ForceAndMsgOpt))
                                    _buildWarnings.Add("Warning : Question " + qid + " : image list attribute " + listOfAttribute[x].AttributeValue + " has no *PICT \"file\", the app shows a placeholder image");

                                //if (listOfAttribute[x].LinkId2 == "" || listOfAttribute[x].LinkId2 == null)
                                //    listOfErrorMsg.Add( qid + " - Invalid attribute properties, Must have qtype");
                            }
                        }
                    }
                }

            }

            return listOfErrorMsg;
        }

        private string checkIfCondition(String expression)
        {
            string myExpression = expression.ToUpper();
            if (myExpression.Contains("MOBILENUMBER"))
            {
                char ch = '[';
                int freq = Regex.Matches(myExpression, ch.ToString()).Count;
                if (freq != 1) return "Incorrect expression [ must be exist at least one";
                ch = ']';
                freq = Regex.Matches(myExpression, ch.ToString()).Count;
                if (freq != 1) return "Incorrect expression ] must be exist at least one";
            }

            return "true";
        }

        // ── *REPEAT helpers ──────────────────────────────────────────────────────

        /// <summary>
        /// Builds the iteration value list for a *REPEAT block.
        /// source is either "1 TO 10" (numeric range) or a *QUESTION QId.
        /// Returns null and writes an error if the source is invalid.
        /// <para>
        /// Design note: when source is a QId, iteration values are always taken from the
        /// English attribute dictionary (<c>dicQidVsAttributeList</c>), even when this method
        /// is called from a language section.  This is intentional — the attribute codes
        /// (stored in <c>AttributeValue</c>) are language-neutral numeric or short-code values
        /// that are the same regardless of language, so there is no need for per-language lookup.
        /// </para>
        /// </summary>
        private List<string> BuildRepeatIterationList(string source, TextWriter txtWriter, int lineNo)
        {
            List<string> result = new List<string>();

            // numeric range: "X TO Y"
            Match rangeMatch = Regex.Match(source.Trim(), @"^(\d+)\s+TO\s+(\d+)$", RegexOptions.IgnoreCase);
            if (rangeMatch.Success)
            {
                int start = int.Parse(rangeMatch.Groups[1].Value);
                int end = int.Parse(rangeMatch.Groups[2].Value);
                if (start >= end)
                {
                    txtWriter.WriteLine("Line : " + lineNo + " *REPEAT range invalid: start must be less than end [" + source + "]");
                    return null;
                }
                for (int v = start; v <= end; v++)
                    result.Add(v.ToString());
                return result;
            }

            // QId source — always resolved from the English dictionary.
            // AttributeValue is a language-neutral code (e.g. "1", "2", "BR") so the
            // English dictionary is the correct single source of truth for all languages.
            string qid = source.Trim();
            if (!dicQidVsAttributeList.ContainsKey(qid))
            {
                txtWriter.WriteLine("Line : " + lineNo + " *REPEAT source QId '" + qid + "' not found");
                return null;
            }
            foreach (AttributeMain attr in dicQidVsAttributeList[qid])
            {
                if (attr.AttributeEnglish != null && attr.AttributeEnglish.Contains("None"))
                    break;
                if (!string.IsNullOrEmpty(attr.AttributeValue))
                    result.Add(attr.AttributeValue);
            }
            if (result.Count == 0)
            {
                txtWriter.WriteLine("Line : " + lineNo + " *REPEAT source QId '" + qid + "' has no attributes");
                return null;
            }
            return result;
        }

        /// <summary>
        /// Expands a *REPEAT buffer for the English (main) script section.
        /// Pass 1: pre-registers all QIds that will be generated so cross-references
        ///         inside the block (e.g. *IF [Brand?R=1]) validate correctly.
        /// Pass 2: substitutes ?R with each iteration value and feeds lines through
        ///         the existing parsers unchanged.
        /// <para>
        /// When <paramref name="repeatRot"/> is true (*REPEAT [source] *ROT), each
        /// generated question is automatically assigned:
        ///   • HasMessageLogic = iteration index (1-based) — acts as *GROUPROT, ties
        ///     same-position iterations across multiple *REPEAT *ROT blocks.
        ///   • ResumeQntrJump = <paramref name="blockNo"/> — acts as *BLOCK, uniquely
        ///     identifies this *REPEAT *ROT block among all others in the script.
        /// If a question already carries an explicit *GROUPROT or *BLOCK/*JUMPFOR value
        /// the explicit value is kept and a warning is written to the build log.
        /// </para>
        /// </summary>
        private void ExpandRepeatBlockEnglish(
            List<string> repeatBuffer,
            List<int> repeatLineNums,
            List<string> iterationList,
            List<string> listOfQuestionIdForDupliCheck,
            List<string> listOfGridListForDupliCheck,
            TextWriter txtWriter,
            bool repeatRot = false,
            int blockNo = 0)
        {
            // Pass 1 — pre-register QIds that are genuinely new to this block.
            //
            // Rules:
            //  • If a generated QId is NOT yet in listOfQuestionIdForDupliCheck it is
            //    new: add it to both the duplicate-check list (so cross-iteration *IF
            //    references resolve immediately) and to repeatPreRegistered (so Pass 2
            //    knows to let prepareQuestion re-add it without a false duplicate error).
            //  • If the QId IS already in listOfQuestionIdForDupliCheck it is a real
            //    duplicate (collision with a question outside this block, or with a
            //    previous *REPEAT block, or from a fixed QId repeated across iterations).
            //    Do NOT add it to repeatPreRegistered — prepareQuestion will detect and
            //    report the collision correctly.
            HashSet<string> repeatPreRegistered = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string iterVal in iterationList)
            {
                foreach (string bufLine in repeatBuffer)
                {
                    if (bufLine.Trim().Split(' ')[0].ToUpper() != "*QUESTION") continue;
                    string expandedLine = bufLine.Replace("?R", iterVal);
                    string[] parts = expandedLine.Trim().Split(' ');
                    if (parts.Length >= 2)
                    {
                        string genQId = parts[1].Trim();
                        if (Regex.IsMatch(genQId, "^[a-zA-Z0-9]+$") &&
                            !listOfQuestionIdForDupliCheck.Contains(genQId) &&
                            !repeatPreRegistered.Contains(genQId))
                        {
                            repeatPreRegistered.Add(genQId);
                            listOfQuestionIdForDupliCheck.Add(genQId);
                        }
                    }
                }
            }

            // Pass 2 — expand and parse each iteration
            int iterIdx = 0;
            foreach (string iterVal in iterationList)
            {
                iterIdx++;
                List<string> expandedLines = new List<string>();
                foreach (string bl in repeatBuffer)
                    expandedLines.Add(bl.Replace("?R", iterVal));
                expandedLines.Add("*"); // sentinel — terminates prepareQuestion's lookahead

                // Build dicLineLocal mapping buffer index+1 → actual script file line number.
                // Entries for the sentinel and any out-of-range index fall back to last real line.
                Dictionary<int, int> dicLineLocal = new Dictionary<int, int>();
                int lastRealLine = repeatLineNums.Count > 0 ? repeatLineNums[repeatLineNums.Count - 1] : 1;
                for (int x = 0; x < expandedLines.Count + 5; x++)
                    dicLineLocal[x + 1] = (x < repeatLineNums.Count) ? repeatLineNums[x] : lastRealLine;

                for (int bi = 0; bi < expandedLines.Count; bi++)
                {
                    string bLine = expandedLines[bi];
                    if (string.IsNullOrWhiteSpace(bLine) || bLine[0] != '*') continue;

                    if (bLine.Split(' ')[0].ToUpper() == "*LIST")
                    {
                        bi = prepareList(expandedLines, bi, txtWriter, dicLineLocal);
                        if (bi < expandedLines.Count) bLine = expandedLines[bi];
                    }
                    if (bi < expandedLines.Count && bLine.Split(' ')[0].ToUpper() == "*GRIDLIST")
                    {
                        bi = prepareGridList(expandedLines, bi, listOfGridListForDupliCheck, txtWriter, dicLineLocal);
                        if (bi < expandedLines.Count) bLine = expandedLines[bi];
                    }
                    if (bi < expandedLines.Count && bLine.Trim().Split(' ')[0].ToUpper() == "*IF")
                    {
                        List<AutoResponse> arTemp = new List<AutoResponse>();
                        List<LogicalSyntax> lsTemp = new List<LogicalSyntax>();
                        bi = prepareIf(expandedLines, bi, listOfQuestionIdForDupliCheck, arTemp, lsTemp, txtWriter, dicLineLocal);
                        if (bi < expandedLines.Count) bLine = expandedLines[bi];
                        foreach (AutoResponse ar in arTemp) listOfAutoResponse.Add(ar);
                        foreach (LogicalSyntax ls in lsTemp) listOfLogicalSyntax.Add(ls);
                    }
                    if (bi < expandedLines.Count &&
                        (bLine.Trim().Split(' ')[0].Trim().ToUpper() == "*INCLUDE" ||
                         bLine.Trim().Split(' ')[0].Trim().ToUpper() == "*EXCLUDE"))
                    {
                        List<AutoResponse> arTemp = new List<AutoResponse>();
                        bi = prepareIncludeExclude(expandedLines, bi, listOfQuestionIdForDupliCheck, arTemp, txtWriter, dicLineLocal);
                        if (bi < expandedLines.Count) bLine = expandedLines[bi];
                        foreach (AutoResponse ar in arTemp) listOfAutoResponse.Add(ar);
                    }
                    if (bi < expandedLines.Count && bLine.Trim().Split(' ')[0].ToUpper() == "*STARTREC")
                    {
                        string[] xyz = bLine.Split('"');
                        if (xyz.Length == 3) silentRecording = xyz[1];
                        else txtWriter.WriteLine("*REPEAT block: Invalid *STARTREC syntax");
                    }
                    if (bi < expandedLines.Count && bLine.Trim().Split(' ')[0].ToUpper() == "*ENDREC")
                    {
                        silentRecording = "";
                    }
                    if (bi < expandedLines.Count && bLine.Split(' ')[0].ToUpper() == "*QUESTION")
                    {
                        // Remove the pre-registered QId so prepareQuestion can add it
                        // without triggering a false "Duplicate QId" error.
                        string[] qparts = bLine.Trim().Split(' ');
                        if (qparts.Length >= 2)
                        {
                            string thisQId = qparts[1].Trim();
                            if (repeatPreRegistered.Contains(thisQId))
                                listOfQuestionIdForDupliCheck.Remove(thisQId);
                        }

                        currentQuestion = new Question();
                        List<LogicalSyntax> lsTemp = new List<LogicalSyntax>();
                        List<Question> qTemp = new List<Question>();
                        Question cqTemp = new Question();
                        Dictionary<string, List<AttributeMain>> attrTemp = new Dictionary<string, List<AttributeMain>>();
                        List<AttributeFilter> filterTemp = new List<AttributeFilter>();

                        bi = this.prepareQuestion(expandedLines, bi,
                            listOfQuestionIdForDupliCheck, listOfGridListForDupliCheck,
                            lsTemp, qTemp, cqTemp, attrTemp, filterTemp, txtWriter, dicLineLocal);

                        foreach (LogicalSyntax ls in lsTemp) listOfLogicalSyntax.Add(ls);

                        // *REPEAT *ROT — inject GROUPROT (iterIdx) and BLOCK (blockNo)
                        // into every question produced by this iteration.
                        if (repeatRot)
                        {
                            foreach (Question q in qTemp)
                            {
                                if (string.IsNullOrEmpty(q.HasMessageLogic))
                                    q.HasMessageLogic = iterIdx.ToString();
                                else
                                    txtWriter.WriteLine("*REPEAT *ROT: question '" + q.QId
                                        + "' has explicit *GROUPROT " + q.HasMessageLogic
                                        + " — kept, auto iteration-group " + iterIdx + " not applied");

                                if (string.IsNullOrEmpty(q.ResumeQntrJump))
                                    q.ResumeQntrJump = blockNo.ToString();
                                else
                                    txtWriter.WriteLine("*REPEAT *ROT: question '" + q.QId
                                        + "' has explicit *BLOCK/*JUMPFOR " + q.ResumeQntrJump
                                        + " — kept, auto block " + blockNo + " not applied");
                            }
                        }

                        foreach (Question q in qTemp) listOfQuestion.Add(q);
                        if (qTemp.Count > 0) currentQuestion = qTemp[0];
                        foreach (KeyValuePair<string, List<AttributeMain>> pair in attrTemp)
                            dicQidVsAttributeList[pair.Key] = pair.Value;
                        foreach (AttributeFilter f in filterTemp) listOfAttributeFilter.Add(f);
                    }
                }
            }
        }

        /// <summary>
        /// Collects the *REPEAT buffer for a language section and expands it.
        /// Extracted to eliminate the 9× copy-paste of identical collect+expand logic.
        /// Advances <paramref name="i"/> to the *ENDREPEAT line on success.
        /// </summary>
        private void CollectAndExpandLanguageRepeatBlock(
            List<string> linesLang, ref int i, int ln, int languageNo,
            Dictionary<int, int> dicLine, TextWriter txtWriter)
        {
            string strline = linesLang[i];
            int bStart = strline.IndexOf('[');
            int bEnd = strline.IndexOf(']');
            if (bStart >= 0 && bEnd > bStart)
            {
                string repeatSource = strline.Substring(bStart + 1, bEnd - bStart - 1).Trim();
                List<string> repeatBuffer = new List<string>();
                List<int> repeatLineNums = new List<int>();
                bool foundEnd = false;
                i++;
                while (i < linesLang.Count)
                {
                    if (linesLang[i].Trim().Split(' ')[0].ToUpper() == "*ENDREPEAT")
                    { foundEnd = true; break; }
                    repeatBuffer.Add(linesLang[i]);
                    repeatLineNums.Add(dicLine[i + ln + 1]);
                    i++;
                }
                if (!foundEnd)
                    txtWriter.WriteLine("*REPEAT block in Language " + languageNo + " not closed with *ENDREPEAT");
                else
                {
                    List<string> iterList = BuildRepeatIterationList(repeatSource, txtWriter, ln);
                    if (iterList != null && iterList.Count > 0)
                        ExpandRepeatBlockLanguage(repeatBuffer, repeatLineNums, iterList, languageNo, txtWriter);
                }
            }
            else
                txtWriter.WriteLine("*REPEAT syntax invalid in Language " + languageNo + " — missing [source]");
        }

        /// <summary>
        /// Expands a *REPEAT buffer for a language section (Lan1, Lan2).
        /// Substitutes ?R with each iteration value and calls the language-specific parsers.
        /// </summary>
        private void ExpandRepeatBlockLanguage(
            List<string> repeatBuffer,
            List<int> repeatLineNums,
            List<string> iterationList,
            int languageNo,
            TextWriter txtWriter)
        {
            foreach (string iterVal in iterationList)
            {
                List<string> expandedLines = new List<string>();
                foreach (string bl in repeatBuffer)
                    expandedLines.Add(bl.Replace("?R", iterVal));
                expandedLines.Add("*"); // sentinel — terminates prepareQuestionForLanguage's lookahead

                // Build dicLineLocal mapping buffer index+1 → actual script file line number.
                Dictionary<int, int> dicLineLocal = new Dictionary<int, int>();
                int lastRealLine = repeatLineNums.Count > 0 ? repeatLineNums[repeatLineNums.Count - 1] : 1;
                for (int x = 0; x < expandedLines.Count + 5; x++)
                    dicLineLocal[x + 1] = (x < repeatLineNums.Count) ? repeatLineNums[x] : lastRealLine;

                for (int bi = 0; bi < expandedLines.Count; bi++)
                {
                    string bLine = expandedLines[bi];
                    if (string.IsNullOrWhiteSpace(bLine) || bLine[0] != '*') continue;

                    if (bLine.Split(' ')[0].ToUpper() == "*LIST")
                    {
                        bi = prepareListForLanguage(expandedLines, bi, txtWriter, dicLineLocal, 0, languageNo);
                        if (bi < expandedLines.Count) bLine = expandedLines[bi];
                    }
                    if (bi < expandedLines.Count && bLine.Split(' ')[0].ToUpper() == "*GRIDLIST")
                    {
                        bi = prepareGridListForLanguage(expandedLines, bi, txtWriter, dicLineLocal, 0, languageNo);
                        if (bi < expandedLines.Count) bLine = expandedLines[bi];
                    }
                    if (bi < expandedLines.Count && bLine.Split(' ')[0].ToUpper() == "*QUESTION")
                    {
                        bi = prepareQuestionForLanguage(expandedLines, bi, txtWriter, dicLineLocal, 0, languageNo);
                    }
                }
            }
        }

        // ── {QId} / {QId.N} reference validator ──────────────────────────────────
        /// <summary>
        /// Scans one question-text line for {QId} and {QId.N} references and
        /// validates each QId against the set of already-registered questions.
        /// Writes an ERROR if the QId is not found, or a WARNING if it matches
        /// only case-insensitively (case mismatch).
        /// </summary>
        private void CheckCurlyReferences(string textLine, int displayLineNum, TextWriter txtWriter)
        {
            if (!textLine.Contains("{")) return;

            foreach (Match m in _curlyRefRegex.Matches(textLine))
            {
                string content = m.Groups[1].Value.Trim();

                // Extract QId part — everything before the first '.' (if any)
                int dotIdx = content.IndexOf('.');
                string qid = dotIdx >= 0 ? content.Substring(0, dotIdx).Trim() : content;

                if (string.IsNullOrEmpty(qid)) continue;

                // Exact match — OK
                if (_globalQIds.Contains(qid)) continue;

                // Case-insensitive search
                string matched = null;
                foreach (string known in _globalQIds)
                {
                    if (string.Compare(known, qid, StringComparison.OrdinalIgnoreCase) == 0)
                    { matched = known; break; }
                }

                if (matched != null)
                    txtWriter.WriteLine("Line : " + displayLineNum
                        + " {" + content + "} — QId '" + qid
                        + "' case mismatch, defined as '" + matched + "'");
                else
                    txtWriter.WriteLine("Line : " + displayLineNum
                        + " {" + content + "} — QId '" + qid + "' is not defined");
            }
        }

        // ── UI helpers ────────────────────────────────────────────────────────────

        private void ClearBuildOutput()
        {
            txtBuildResult.Document.Blocks.Clear();
        }

        // Fallback used by the catch block — plain coloured line.
        private void AppendResult(string text, bool isError)
        {
            var para = new Paragraph { Margin = new Thickness(0, 1, 0, 1) };
            if (isError)
            {
                para.Inlines.Add(MakeBadgeRun(" ERROR ", errorBadgeFg, errorBadgeBg));
                para.Inlines.Add(new Run("  " + text) { Foreground = errorMsgBrush });
            }
            else
            {
                para.Inlines.Add(new Run(text) { Foreground = successBrush });
            }
            txtBuildResult.Document.Blocks.Add(para);
            txtBuildResult.ScrollToEnd();
        }

        // ── colour constants ──────────────────────────────────────────────────────
        private static readonly Brush errorBadgeFg = Brushes.White;
        private static readonly Brush errorBadgeBg = new SolidColorBrush(Color.FromRgb(180, 0, 0));
        private static readonly Brush errorMsgBrush = new SolidColorBrush(Color.FromRgb(139, 0, 0));
        private static readonly Brush lineNumBrush = new SolidColorBrush(Color.FromRgb(30, 100, 180));
        private static readonly Brush arrowBrush = new SolidColorBrush(Color.FromRgb(120, 120, 120));
        private static readonly Brush infoTextBrush = new SolidColorBrush(Color.FromRgb(80, 80, 80));
        private static readonly Brush successBrush = new SolidColorBrush(Color.FromRgb(0, 128, 0));
        private static readonly Brush successBadgeBg = new SolidColorBrush(Color.FromRgb(0, 140, 0));
        private static readonly Brush headerBg = new SolidColorBrush(Color.FromRgb(240, 244, 250));
        private static readonly Brush separatorBrush = new SolidColorBrush(Color.FromRgb(180, 190, 205));
        private static readonly Brush summaryFailBg = new SolidColorBrush(Color.FromRgb(255, 235, 235));
        private static readonly Brush summaryOkBg = new SolidColorBrush(Color.FromRgb(235, 255, 240));

        private static Run MakeBadgeRun(string text, Brush fg, Brush bg)
        {
            return new Run(text)
            {
                Foreground = fg,
                Background = bg,
                FontWeight = FontWeights.Bold,
                FontSize = 11
            };
        }

        // ── separator line ────────────────────────────────────────────────────────
        private void AppendSeparator()
        {
            var para = new Paragraph(new Run(new string('\u2500', 72)))
            {
                Foreground = separatorBrush,
                Margin = new Thickness(0, 4, 0, 4)
            };
            txtBuildResult.Document.Blocks.Add(para);
        }

        // ── build header block ────────────────────────────────────────────────────
        private void AppendBuildHeader()
        {
            AppendSeparator();

            string scriptFile = System.IO.Path.GetFileName(txtScriptPath.Text);
            string shellDb = comShellDBType.SelectedItem != null
                                ? comShellDBType.SelectedItem.ToString() : "(none)";
            string builtAt = DateTime.Now.ToString("yyyy-MM-dd   HH:mm:ss");

            AppendHeaderRow("Script", scriptFile);
            AppendHeaderRow("Shell DB", shellDb);
            AppendHeaderRow("Built At", builtAt);

            AppendSeparator();
        }

        private void AppendHeaderRow(string label, string value)
        {
            var p = new Paragraph { Margin = new Thickness(0), Background = headerBg };
            p.Inlines.Add(new Run("  " + label.PadRight(12))
            { Foreground = arrowBrush, FontWeight = FontWeights.Bold });
            p.Inlines.Add(new Run(":  ") { Foreground = arrowBrush });
            p.Inlines.Add(new Run(value)
            { Foreground = new SolidColorBrush(Color.FromRgb(30, 60, 120)), FontWeight = FontWeights.Bold });
            txtBuildResult.Document.Blocks.Add(p);
        }

        // ── single error line ─────────────────────────────────────────────────────
        // Expected format:  "Line : 97 Some error message here"
        private void AppendErrorLine(string rawLine)
        {
            // Strip "Line : " prefix and split into number + message
            string rest = rawLine.Substring("Line :".Length).TrimStart();
            int spaceIdx = rest.IndexOf(' ');
            string lineNum = spaceIdx > 0 ? rest.Substring(0, spaceIdx) : rest;
            string message = spaceIdx > 0 ? rest.Substring(spaceIdx + 1).Trim() : string.Empty;

            int lineNumInt;
            string paddedNum = int.TryParse(lineNum.Trim(), out lineNumInt)
                               ? lineNumInt.ToString().PadLeft(4, '0')
                               : lineNum.Trim().PadLeft(4);

            var para = new Paragraph { Margin = new Thickness(0, 2, 0, 2) };
            para.Inlines.Add(MakeBadgeRun(" ERROR ", errorBadgeFg, errorBadgeBg));
            para.Inlines.Add(new Run("   "));
            para.Inlines.Add(new Run("Line " + paddedNum)
            { Foreground = lineNumBrush, FontWeight = FontWeights.Bold });
            para.Inlines.Add(new Run("   \u00bb   ") { Foreground = arrowBrush });
            para.Inlines.Add(new Run(message) { Foreground = errorMsgBrush });

            txtBuildResult.Document.Blocks.Add(para);
            txtBuildResult.ScrollToEnd();
        }

        // ── info / warning line (non-error, non-success plain messages) ───────────
        private void AppendInfoLine(string rawLine)
        {
            var para = new Paragraph { Margin = new Thickness(0, 1, 0, 1) };
            para.Inlines.Add(MakeBadgeRun(" INFO  ", Brushes.White,
                new SolidColorBrush(Color.FromRgb(80, 120, 180))));
            para.Inlines.Add(new Run("   " + rawLine) { Foreground = infoTextBrush });
            txtBuildResult.Document.Blocks.Add(para);
            txtBuildResult.ScrollToEnd();
        }

        // ── summary footer ────────────────────────────────────────────────────────
        private void AppendSummaryFooter(int errorCount, bool success)
        {
            AppendSeparator();

            var para = new Paragraph { Margin = new Thickness(0) };

            if (success)
            {
                para.Background = summaryOkBg;
                para.Inlines.Add(new Run("  ") { Background = summaryOkBg });
                para.Inlines.Add(MakeBadgeRun(" BUILD SUCCESSFUL \u2713 ", Brushes.White, successBadgeBg));
                para.Inlines.Add(new Run("   Questions compiled without errors.")
                { Foreground = successBrush, FontWeight = FontWeights.SemiBold });
            }
            else
            {
                para.Background = summaryFailBg;
                para.Inlines.Add(new Run("  ") { Background = summaryFailBg });
                para.Inlines.Add(MakeBadgeRun(" BUILD FAILED ", errorBadgeFg, errorBadgeBg));
                para.Inlines.Add(new Run("   Total Errors : ")
                { Foreground = infoTextBrush, FontWeight = FontWeights.SemiBold });
                para.Inlines.Add(new Run(errorCount.ToString())
                { Foreground = errorBadgeBg, FontWeight = FontWeights.Bold, FontSize = 13 });
                para.Inlines.Add(new Run("   — Fix all errors above and rebuild.")
                { Foreground = infoTextBrush });
            }

            txtBuildResult.Document.Blocks.Add(para);
            AppendSeparator();
            txtBuildResult.ScrollToEnd();
        }

        // ── main display entry point ──────────────────────────────────────────────
        private void DisplayBuildResult(string resultFilePath)
        {
            ClearBuildOutput();
            if (!File.Exists(resultFilePath)) return;

            string[] resultLines = File.ReadAllLines(resultFilePath);

            int errorCount = resultLines.Count(l => l.TrimStart().StartsWith("Line :"));
            bool buildSuccess = resultLines.Any(l => l.Contains("Build successful"));

            // Header
            AppendBuildHeader();

            // Body
            foreach (string line in resultLines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                if (line.TrimStart().StartsWith("Line :"))
                    AppendErrorLine(line);
                else if (line.Contains("Build successful"))
                    /* handled in footer */
                    ;
                else
                    AppendInfoLine(line);
            }

            // Footer summary
            AppendSummaryFooter(errorCount, buildSuccess);

            txtStatus.Text = buildSuccess
                                 ? "Build successful."
                                 : "Build completed — " + errorCount + " error(s) found.";
            btnUpload.IsEnabled = preparedScript;
        }

        private void SetUIState(bool running)
        {
            btnExecute.IsEnabled = !running;
            btnBrowse.IsEnabled = !running;
            btnUpload.IsEnabled = !running && preparedScript;
            progressBar.Visibility = running ? Visibility.Visible : Visibility.Collapsed;
            txtStatus.Text = running ? "Building, please wait…" : txtStatus.Text;
        }

        public static void DoEvents()
        {
            Application.Current.Dispatcher.Invoke(DispatcherPriority.Background, new ThreadStart(delegate { }));
        }

        #region Panel Data

        private void btnBrowsePanelExcel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog dlg = new OpenFileDialog();
                dlg.InitialDirectory = Properties.Settings.Default.StartupPath;
                dlg.FileName = "";
                dlg.Filter = "Excel Data (*.xlsx)|*.xlsx|All Files (*.*)|*.*";
                if (dlg.ShowDialog() == true)
                {
                    txtPanelExcel.Text = dlg.FileName;
                    _selectedPanelSheet = "";
                    chkListBoxPanelWorksheet.Items.Clear();
                    LoadPanelWorksheets();
                }
                else
                    txtPanelExcel.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadPanelWorksheets()
        {
            try
            {
                if (!File.Exists(txtPanelExcel.Text)) return;

                Excel.Application xlApp = new Excel.Application();
                Excel.Workbook xlWorkBook = xlApp.Workbooks.Open(
                    txtPanelExcel.Text, 0, true, 5, "", "", true,
                    Excel.XlPlatform.xlWindows, "\t", false, false, 0, true, 1, 0);

                chkListBoxPanelWorksheet.Items.Clear();
                for (int i = 1; i <= xlWorkBook.Worksheets.Count; i++)
                    chkListBoxPanelWorksheet.Items.Add(xlWorkBook.Worksheets[i].Name.ToString());

                ReleaseComObject(xlWorkBook);
                ReleaseComObject(xlApp);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void chkListBoxPanelWorksheet_ItemSelectionChanged(object sender, Xceed.Wpf.Toolkit.Primitives.ItemSelectionChangedEventArgs e)
        {
            _selectedPanelSheet = "";
            if (chkListBoxPanelWorksheet.SelectedItems.Count > 1)
                chkListBoxPanelWorksheet.SelectedItems.Remove(chkListBoxPanelWorksheet.SelectedItems[0].ToString());
            if (chkListBoxPanelWorksheet.SelectedItems.Count > 0)
                _selectedPanelSheet = chkListBoxPanelWorksheet.SelectedItems[0].ToString();
        }

        private void btnKillPanelProcess_Click(object sender, RoutedEventArgs e)
        {
            foreach (System.Diagnostics.Process p in System.Diagnostics.Process.GetProcessesByName("EXCEL"))
                p.Kill();
        }

        // "Panel" and "Panel.<field>..." are reserved list names (matched in any case)
        private bool isPanelListName(string listName)
        {
            string name = listName.Trim().ToUpper();
            return name == "PANEL" || name.StartsWith("PANEL.");
        }

        // Excel column letter of a 0-based sheet column (0 = A, 1 = B, 26 = AA)
        private string panelColumnLetter(int index)
        {
            string letter = "";
            index++;
            while (index > 0)
            {
                letter = (char)('A' + (index - 1) % 26) + letter;
                index = (index - 1) / 26;
            }
            return letter;
        }

        /// <summary>
        /// Panel list (*USELIST "Panel.Field" on a *SR question): reads the selected panel sheet once,
        /// before the English pass, and builds the header name -> pdata number map
        /// (sheet column A = my_key, B = pdata1, C = pdata2, ...).
        /// Only done when the script uses the panel list, so other scripts build exactly as before
        /// (their panel sheet is read by InsertPanelData after the build, without these checks).
        /// </summary>
        private void PreparePanelData(List<String> lines, Dictionary<int, int> dicLine, TextWriter txtWriter)
        {
            _panelFieldMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            _panelHeaders = new string[0];
            _panelDataLoaded = false;
            _panelQIds = new HashSet<string>();
            _buildWarnings = new List<string>();

            // First line that uses the panel list (the sheet errors are reported on that line)
            int useLine = -1;
            for (int x = 0; x < lines.Count; x++)
            {
                string compact = lines[x].ToUpper().Replace(" ", "");
                if (compact.StartsWith("*USELIST\"PANEL.") || compact.StartsWith("*USELIST\"PANEL\"") || compact.Contains("*INCLUDE[PANEL,"))
                {
                    useLine = dicLine[x + 1];
                    break;
                }
            }
            // PanelInfoOf[...] reads T_PanelData on the device, so the build needs the panel sheet.
            // RespPanelInfoOf[...] is a different function and is not checked here.
            if (txtPanelExcel.Text == "" || _selectedPanelSheet == "")
            {
                for (int x = 0; x < lines.Count; x++)
                {
                    if (lines[x].TrimStart().StartsWith("#")) continue;
                    if (Regex.IsMatch(lines[x], @"(?<![A-Za-z])PANELINFOOF\s*\[", RegexOptions.IgnoreCase))
                    {
                        txtWriter.WriteLine("Line : " + dicLine[x + 1] + " PanelInfoOf is used but no panel data Excel sheet is selected. Open Panel Data (Optional), select the Excel file and its worksheet, then build again");
                        break;
                    }
                }
            }

            if (useLine < 0) return;

            if (txtPanelExcel.Text == "" || _selectedPanelSheet == "")
            {
                txtWriter.WriteLine("Line : " + useLine + " Panel list used but no panel data file selected");
                return;
            }

            try
            {
                if (!ExportPanelSheet())
                {
                    txtWriter.WriteLine("Line : " + useLine + " Panel data: worksheet \"" + _selectedPanelSheet + "\" could not be exported from " + txtPanelExcel.Text);
                    return;
                }
                LoadPanelData(_panelTempPath);
            }
            catch (Exception ex)
            {
                txtWriter.WriteLine("Line : " + useLine + " Panel data could not be read: " + ex.Message);
                return;
            }
            _panelDataLoaded = true;

            // Header names: letters, digits and _ only, no duplicates. Blank header cells are skipped
            // (that column cannot be used as a panel field).
            for (int c = 1; c < _panelHeaders.Length; c++)
            {
                string header = _panelHeaders[c].Trim();
                if (header == "") continue;

                if (c > 50)
                    txtWriter.WriteLine("Line : " + useLine + " Panel sheet column " + panelColumnLetter(c) + " (" + header + ") is beyond the 50 data columns (B to AY) that T_PanelData stores");
                else if (!Regex.IsMatch(header, "^[a-zA-Z0-9_]+$"))
                    txtWriter.WriteLine("Line : " + useLine + " Panel sheet header \"" + header + "\" (column " + panelColumnLetter(c) + ") is invalid, use letters, digits and _ only");
                else if (_panelFieldMap.ContainsKey(header))
                    txtWriter.WriteLine("Line : " + useLine + " Panel sheet header \"" + header + "\" (column " + panelColumnLetter(c) + ") is duplicate");
                else
                    _panelFieldMap.Add(header, c);
            }

            // Keys (column A): not empty, digits only, unique. The key is the saved answer.
            HashSet<string> listOfKey = new HashSet<string>();
            int keyErrors = 0;
            for (int x = 0; x < lstOutletId.Count; x++)
            {
                string key = lstOutletId[x];
                string problem = null;

                if (key == "")
                    problem = "key (column A) is empty";
                else if (!Regex.IsMatch(key, "^[0-9]+$"))
                    problem = "key \"" + key + "\" is not numeric (digits only)";
                else if (!listOfKey.Add(key))
                    problem = "key " + key + " is duplicate";

                if (problem != null)
                {
                    keyErrors++;
                    if (keyErrors <= 20)
                        txtWriter.WriteLine("Line : " + useLine + " Panel sheet row " + (x + 2) + " : " + problem);
                }
            }
            if (keyErrors > 20)
                txtWriter.WriteLine("Line : " + useLine + " Panel sheet : " + (keyErrors - 20) + " more key errors not listed");

            if (lstOutletId.Count == 0)
                _buildWarnings.Add("Warning : Line " + useLine + " Panel sheet \"" + _selectedPanelSheet + "\" has no data rows, the panel list will be empty");
        }

        /// <summary>
        /// Compiles the filter of a panel list, written on the question line as
        ///     *INCLUDE [Panel,Field,Value]   or   *INCLUDE [Panel,F1,V1;F2,V2]   (all conditions must match)
        /// into T_OptAttrbFilter.ExceptionalValue: conditions joined with "," , each one
        ///     pdataNo:U         Value USER          (the interviewer id)
        ///     pdataNo:Q:QId     Value = earlier QId (that question's answer)
        ///     pdataNo:V:text    any other value     (fixed text: letters, digits, _ - .)
        /// e.g. 5:U,3:Q:QArea
        /// </summary>
        private string preparePanelFilter(string token, string qId, List<string> listOfQuestionIdForDupliCheck, int lineNo, TextWriter txtWriter)
        {
            // token : INCLUDE [Panel,FRO,USER]
            string[] xyz = token.Split(' ');
            if (xyz.Length != 2 || !xyz[1].StartsWith("[") || !xyz[1].EndsWith("]"))
            {
                txtWriter.WriteLine("Line : " + lineNo + " Syntax for *INCLUDE [Panel,Field,Value] is invalid, no space is allowed inside the brackets");
                return "";
            }

            string body = xyz[1].Substring(1, xyz[1].Length - 2);
            body = body.Substring(body.IndexOf(',') + 1);   // drop "Panel,"

            List<string> listOfCondition = new List<string>();
            string[] conditions = body.Split(';');
            for (int x = 0; x < conditions.Length; x++)
            {
                string[] fv = conditions[x].Split(',');
                if (fv.Length != 2 || fv[0].Trim() == "" || fv[1].Trim() == "")
                {
                    txtWriter.WriteLine("Line : " + lineNo + " Invalid panel condition \"" + conditions[x] + "\", use Field,Value");
                    continue;
                }

                string field = fv[0].Trim();
                string value = fv[1].Trim();

                // Field -> pdata number (skipped when there is no panel sheet: already reported once)
                int pdataNo = 0;
                bool fieldOk = true;
                if (_panelDataLoaded && !_panelFieldMap.TryGetValue(field, out pdataNo))
                {
                    txtWriter.WriteLine("Line : " + lineNo + " Unknown panel field : " + field);
                    fieldOk = false;
                }

                string compiled;
                if (value == "USER")
                    compiled = "U";
                else if (value == qId)
                {
                    txtWriter.WriteLine("Line : " + lineNo + " Panel filter value " + value + " is the question itself, use an earlier QId");
                    continue;
                }
                else if (listOfQuestionIdForDupliCheck.Contains(value))
                    compiled = "Q:" + value;
                else if (value.ToUpper() == "USER")
                    compiled = "U";
                else if (Regex.IsMatch(value, @"^[a-zA-Z0-9_.\-]+$"))
                {
                    compiled = "V:" + value;

                    // Fixed text that differs from a QId only by case is probably a typing mistake
                    for (int y = 0; y < listOfQuestionIdForDupliCheck.Count; y++)
                    {
                        if (string.Compare(listOfQuestionIdForDupliCheck[y], value, StringComparison.OrdinalIgnoreCase) == 0)
                        {
                            _buildWarnings.Add("Warning : Line " + lineNo + " Panel filter value " + value + " is read as fixed text, QId is defined as " + listOfQuestionIdForDupliCheck[y]);
                            break;
                        }
                    }
                }
                else
                {
                    txtWriter.WriteLine("Line : " + lineNo + " Invalid panel filter value \"" + value + "\", use USER, an earlier QId or fixed text (letters, digits, _ - . only)");
                    continue;
                }

                if (fieldOk)
                    listOfCondition.Add(pdataNo.ToString() + ":" + compiled);
            }

            return string.Join(",", listOfCondition.ToArray());
        }

        // Exports the selected worksheet to a temp .ism (tab-delimited) file; path kept in _panelTempPath
        private bool ExportPanelSheet()
        {
            _panelTempPath = "";

            Excel.Application xlApp = new Excel.Application();
            Excel.Workbook xlWorkBook = xlApp.Workbooks.Open(
                txtPanelExcel.Text, 0, true, 5, "", "", true,
                Excel.XlPlatform.xlWindows, "\t", false, false, 0, true, 1, 0);

            string tempDir = myPath + "\\temp";
            if (!Directory.Exists(tempDir))
                Directory.CreateDirectory(tempDir);

            string ismPath = tempDir + "\\" + _selectedPanelSheet + ".ism";
            if (File.Exists(ismPath))
                File.Delete(ismPath);

            foreach (Excel.Worksheet ws in xlApp.Worksheets)
            {
                if (ws.Name == _selectedPanelSheet)
                {
                    ws.Select(true);
                    xlWorkBook.SaveAs(ismPath, Excel.XlFileFormat.xlTextWindows,
                        Type.Missing, Type.Missing, Type.Missing, Type.Missing,
                        Excel.XlSaveAsAccessMode.xlNoChange,
                        Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);
                    _panelTempPath = ismPath;
                    break;
                }
            }

            xlWorkBook.Close(false);
            ReleaseComObject(xlWorkBook);
            ReleaseComObject(xlApp);

            return _panelTempPath != "" && File.Exists(_panelTempPath);
        }

        private void InsertPanelData()
        {
            try
            {
                // Steps 1 and 2 are already done by PreparePanelData when the script uses a panel list
                if (!_panelDataLoaded)
                {
                    // Step 1: Export selected worksheet to a temp .ism (tab-delimited) file
                    if (!ExportPanelSheet())
                    {
                        AppendResult("Panel data: worksheet export failed — sheet not found.", true);
                        return;
                    }

                    // Step 2: Read the temp file into lists
                    LoadPanelData(_panelTempPath);
                }

                // Step 3: Write rows into T_PanelData
                ConnectionDB connDB = new ConnectionDB();
                if (connDB.connect(scriptFilePath))
                {
                    if (connDB.sqlite_conn.State == ConnectionState.Closed)
                        connDB.sqlite_conn.Open();

                    using (SQLiteTransaction tx = connDB.sqlite_conn.BeginTransaction())
                    {
                        new SQLiteCommand("DELETE FROM T_PanelData;", connDB.sqlite_conn).ExecuteNonQuery();

                        for (int x = 0; x < lstOutletId.Count; x++)
                        {
                            SQLiteCommand cmd = new SQLiteCommand(connDB.sqlite_conn);
                            cmd.CommandText =
                                "INSERT INTO T_PanelData (my_key,pdata1,pdata2,pdata3,pdata4,pdata5,pdata6,pdata7,pdata8,pdata9,pdata10," +
                                "pdata11,pdata12,pdata13,pdata14,pdata15,pdata16,pdata17,pdata18,pdata19,pdata20," +
                                "pdata21,pdata22,pdata23,pdata24,pdata25,pdata26,pdata27,pdata28,pdata29,pdata30," +
                                "pdata31,pdata32,pdata33,pdata34,pdata35,pdata36,pdata37,pdata38,pdata39,pdata40," +
                                "pdata41,pdata42,pdata43,pdata44,pdata45,pdata46,pdata47,pdata48,pdata49,pdata50) VALUES (" +
                                "'" + lstOutletId[x] + "','" + lstOutletName[x] + "','" + lstPnlData3[x] + "','" + lstPnlData4[x] + "','" + lstPnlData5[x] + "'," +
                                "'" + lstPnlData6[x] + "','" + lstPnlData7[x] + "','" + lstPnlData8[x] + "','" + lstPnlData9[x] + "','" + lstPnlData10[x] + "'," +
                                "'" + lstPnlData11[x] + "','" + lstPnlData12[x] + "','" + lstPnlData13[x] + "','" + lstPnlData14[x] + "','" + lstPnlData15[x] + "'," +
                                "'" + lstPnlData16[x] + "','" + lstPnlData17[x] + "','" + lstPnlData18[x] + "','" + lstPnlData19[x] + "','" + lstPnlData20[x] + "'," +
                                "'" + lstPnlData21[x] + "','" + lstPnlData22[x] + "','" + lstPnlData23[x] + "','" + lstPnlData24[x] + "','" + lstPnlData25[x] + "'," +
                                "'" + lstPnlData26[x] + "','" + lstPnlData27[x] + "','" + lstPnlData28[x] + "','" + lstPnlData29[x] + "','" + lstPnlData30[x] + "'," +
                                "'" + lstPnlData31[x] + "','" + lstPnlData32[x] + "','" + lstPnlData33[x] + "','" + lstPnlData34[x] + "','" + lstPnlData35[x] + "'," +
                                "'" + lstPnlData36[x] + "','" + lstPnlData37[x] + "','" + lstPnlData38[x] + "','" + lstPnlData39[x] + "','" + lstPnlData40[x] + "'," +
                                "'" + lstPnlData41[x] + "','" + lstPnlData42[x] + "','" + lstPnlData43[x] + "','" + lstPnlData44[x] + "','" + lstPnlData45[x] + "'," +
                                "'" + lstPnlData46[x] + "','" + lstPnlData47[x] + "','" + lstPnlData48[x] + "','" + lstPnlData49[x] + "','" + lstPnlData50[x] + "','" + lstPnlData51[x] + "')";
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }

                    if (connDB.sqlite_conn.State == ConnectionState.Open)
                        connDB.sqlite_conn.Close();
                }

                AppendResult("Panel data inserted: " + lstOutletId.Count + " rows written to T_PanelData.", false);
            }
            catch (Exception ex)
            {
                AppendResult("Panel data error: " + ex.Message, true);
            }
        }

        private string UnwrapTsvField(string field)
        {
            field = field.Trim();
            if (field.Length >= 2 && field.StartsWith("\"") && field.EndsWith("\""))
                field = field.Substring(1, field.Length - 2).Replace("\"\"", "\"");
            return field;
        }

        private void LoadPanelData(string path)
        {
            TextReader txtReader = new StreamReader(path);
            string headerLine = txtReader.ReadLine(); // header row (field names of the panel list)
            _panelHeaders = headerLine == null ? new string[0] : headerLine.Split('\t');
            string strline = txtReader.ReadLine();
            lstPnlData51 = new List<string>();

            lstOutletId = new List<string>();   lstOutletName = new List<string>();
            lstPnlData3 = new List<string>();   lstPnlData4 = new List<string>();
            lstPnlData5 = new List<string>();   lstPnlData6 = new List<string>();
            lstPnlData7 = new List<string>();   lstPnlData8 = new List<string>();
            lstPnlData9 = new List<string>();   lstPnlData10 = new List<string>();
            lstPnlData11 = new List<string>();  lstPnlData12 = new List<string>();
            lstPnlData13 = new List<string>();  lstPnlData14 = new List<string>();
            lstPnlData15 = new List<string>();  lstPnlData16 = new List<string>();
            lstPnlData17 = new List<string>();  lstPnlData18 = new List<string>();
            lstPnlData19 = new List<string>();  lstPnlData20 = new List<string>();
            lstPnlData21 = new List<string>();  lstPnlData22 = new List<string>();
            lstPnlData23 = new List<string>();  lstPnlData24 = new List<string>();
            lstPnlData25 = new List<string>();  lstPnlData26 = new List<string>();
            lstPnlData27 = new List<string>();  lstPnlData28 = new List<string>();
            lstPnlData29 = new List<string>();  lstPnlData30 = new List<string>();
            lstPnlData31 = new List<string>();  lstPnlData32 = new List<string>();
            lstPnlData33 = new List<string>();  lstPnlData34 = new List<string>();
            lstPnlData35 = new List<string>();  lstPnlData36 = new List<string>();
            lstPnlData37 = new List<string>();  lstPnlData38 = new List<string>();
            lstPnlData39 = new List<string>();  lstPnlData40 = new List<string>();
            lstPnlData41 = new List<string>();  lstPnlData42 = new List<string>();
            lstPnlData43 = new List<string>();  lstPnlData44 = new List<string>();
            lstPnlData45 = new List<string>();  lstPnlData46 = new List<string>();
            lstPnlData47 = new List<string>();  lstPnlData48 = new List<string>();
            lstPnlData49 = new List<string>();  lstPnlData50 = new List<string>();

            while (strline != null)
            {
                string[] word = strline.Split('\t');
                lstOutletId.Add(UnwrapTsvField(word[0]).Replace("'", "''"));
                lstOutletName.Add(word.Length > 1 ? UnwrapTsvField(word[1]).Replace("'", "''") : "");

                lstPnlData3.Add(word.Length > 2 ? UnwrapTsvField(word[2]).Replace("'", "''") : "");
                lstPnlData4.Add(word.Length > 3 ? UnwrapTsvField(word[3]).Replace("'", "''") : "");
                lstPnlData5.Add(word.Length > 4 ? UnwrapTsvField(word[4]).Replace("'", "''") : "");
                lstPnlData6.Add(word.Length > 5 ? UnwrapTsvField(word[5]).Replace("'", "''") : "");
                lstPnlData7.Add(word.Length > 6 ? UnwrapTsvField(word[6]).Replace("'", "''") : "");
                lstPnlData8.Add(word.Length > 7 ? UnwrapTsvField(word[7]).Replace("'", "''") : "");
                lstPnlData9.Add(word.Length > 8 ? UnwrapTsvField(word[8]).Replace("'", "''") : "");
                lstPnlData10.Add(word.Length > 9 ? UnwrapTsvField(word[9]).Replace("'", "''") : "");
                lstPnlData11.Add(word.Length > 10 ? UnwrapTsvField(word[10]).Replace("'", "''") : "");
                lstPnlData12.Add(word.Length > 11 ? UnwrapTsvField(word[11]).Replace("'", "''") : "");
                lstPnlData13.Add(word.Length > 12 ? UnwrapTsvField(word[12]).Replace("'", "''") : "");
                lstPnlData14.Add(word.Length > 13 ? UnwrapTsvField(word[13]).Replace("'", "''") : "");
                lstPnlData15.Add(word.Length > 14 ? UnwrapTsvField(word[14]).Replace("'", "''") : "");
                lstPnlData16.Add(word.Length > 15 ? UnwrapTsvField(word[15]).Replace("'", "''") : "");
                lstPnlData17.Add(word.Length > 16 ? UnwrapTsvField(word[16]).Replace("'", "''") : "");
                lstPnlData18.Add(word.Length > 17 ? UnwrapTsvField(word[17]).Replace("'", "''") : "");
                lstPnlData19.Add(word.Length > 18 ? UnwrapTsvField(word[18]).Replace("'", "''") : "");
                lstPnlData20.Add(word.Length > 19 ? UnwrapTsvField(word[19]).Replace("'", "''") : "");
                lstPnlData21.Add(word.Length > 20 ? UnwrapTsvField(word[20]).Replace("'", "''") : "");
                lstPnlData22.Add(word.Length > 21 ? UnwrapTsvField(word[21]).Replace("'", "''") : "");
                lstPnlData23.Add(word.Length > 22 ? UnwrapTsvField(word[22]).Replace("'", "''") : "");
                lstPnlData24.Add(word.Length > 23 ? UnwrapTsvField(word[23]).Replace("'", "''") : "");
                lstPnlData25.Add(word.Length > 24 ? UnwrapTsvField(word[24]).Replace("'", "''") : "");
                lstPnlData26.Add(word.Length > 25 ? UnwrapTsvField(word[25]).Replace("'", "''") : "");
                lstPnlData27.Add(word.Length > 26 ? UnwrapTsvField(word[26]).Replace("'", "''") : "");
                lstPnlData28.Add(word.Length > 27 ? UnwrapTsvField(word[27]).Replace("'", "''") : "");
                lstPnlData29.Add(word.Length > 28 ? UnwrapTsvField(word[28]).Replace("'", "''") : "");
                lstPnlData30.Add(word.Length > 29 ? UnwrapTsvField(word[29]).Replace("'", "''") : "");
                lstPnlData31.Add(word.Length > 30 ? UnwrapTsvField(word[30]).Replace("'", "''") : "");
                lstPnlData32.Add(word.Length > 31 ? UnwrapTsvField(word[31]).Replace("'", "''") : "");
                lstPnlData33.Add(word.Length > 32 ? UnwrapTsvField(word[32]).Replace("'", "''") : "");
                lstPnlData34.Add(word.Length > 33 ? UnwrapTsvField(word[33]).Replace("'", "''") : "");
                lstPnlData35.Add(word.Length > 34 ? UnwrapTsvField(word[34]).Replace("'", "''") : "");
                lstPnlData36.Add(word.Length > 35 ? UnwrapTsvField(word[35]).Replace("'", "''") : "");
                lstPnlData37.Add(word.Length > 36 ? UnwrapTsvField(word[36]).Replace("'", "''") : "");
                lstPnlData38.Add(word.Length > 37 ? UnwrapTsvField(word[37]).Replace("'", "''") : "");
                lstPnlData39.Add(word.Length > 38 ? UnwrapTsvField(word[38]).Replace("'", "''") : "");
                lstPnlData40.Add(word.Length > 39 ? UnwrapTsvField(word[39]).Replace("'", "''") : "");
                lstPnlData41.Add(word.Length > 40 ? UnwrapTsvField(word[40]).Replace("'", "''") : "");
                lstPnlData42.Add(word.Length > 41 ? UnwrapTsvField(word[41]).Replace("'", "''") : "");
                lstPnlData43.Add(word.Length > 42 ? UnwrapTsvField(word[42]).Replace("'", "''") : "");
                lstPnlData44.Add(word.Length > 43 ? UnwrapTsvField(word[43]).Replace("'", "''") : "");
                lstPnlData45.Add(word.Length > 44 ? UnwrapTsvField(word[44]).Replace("'", "''") : "");
                lstPnlData46.Add(word.Length > 45 ? UnwrapTsvField(word[45]).Replace("'", "''") : "");
                lstPnlData47.Add(word.Length > 46 ? UnwrapTsvField(word[46]).Replace("'", "''") : "");
                lstPnlData48.Add(word.Length > 47 ? UnwrapTsvField(word[47]).Replace("'", "''") : "");
                lstPnlData49.Add(word.Length > 48 ? UnwrapTsvField(word[48]).Replace("'", "''") : "");
                lstPnlData50.Add(word.Length > 49 ? UnwrapTsvField(word[49]).Replace("'", "''") : "");
                lstPnlData51.Add(word.Length > 50 ? UnwrapTsvField(word[50]).Replace("'", "''") : "");

                strline = txtReader.ReadLine();
            }

            txtReader.Close();
        }

        private void ReleaseComObject(object obj)
        {
            try
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
                obj = null;
            }
            catch
            {
                obj = null;
            }
            finally
            {
                GC.Collect();
            }
        }

        #endregion
    }

    class TranslatedQtext
    {
        public string Qid { get; set; }
        public string QText { get; set; }
    }

    class TranslatedAttribtext
    {
        public string Qid { get; set; }
        public string AttribText { get; set; }
        public string AttribValue { get; set; }
    }
}
