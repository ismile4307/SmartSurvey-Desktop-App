# SmartSurvey - Claude Session Log

---

## Resume Here (state on 2026-12-17)

A new Claude session has no memory of the earlier chats. Read this section first, then the newest session entry at the bottom of the file.

**Where things stand:**
- Branch `master`, remote `https://github.com/ismile4307/SmartSurvey-Desktop-App.git`. Everything is committed and pushed; `master` is level with `origin/master`. The working tree still shows changes under `DBI Scripting/obj/`, `.vs/` and `.claude/`: these are build output and local files and are never committed
- Newest work (2026-12-24, last): build fails when `PanelInfoOf` is used and no panel Excel sheet is selected. Source, rule files, exe, zip and Publish exe updated: `a6f555c`, pushed. See the third entry of Session 2026-12-24
- Before that (2026-12-24): `TimeDiffOf[a,b]` in Build Script takes `Qx`, `Qx.n`, `Qx.row.column` in `*IF` and `*INCLUDE`. Source, rule files, exe, zip and Publish exe updated: `db95818`, pushed. See the second entry of Session 2026-12-24
- Earlier the same day: `HourOf[Now]` in Build Script, `031a142`, then `8928da1` (left side only in `*IF`, rule files, rebuilt exe, zip and Publish exe). Both pushed. See Session 2026-12-24 at the bottom
- Before it: `41244a6` (CTable Link indexes several Excel files in one run, with rebuilt exe, pdb, zip and Publish exe). See Session 2026-12-17, "Feature: multi-file CTable Link". `d230955`: the same in Table Link. RMS Connect has both windows: `ec34615` in that repository
- Before it: `85626f4` (CTable Link: `Base:` titles, blank row under the base row, re-index of an already formatted sheet; exe `469cd7a`) and `26e47f6` (same change in Table Link, with rebuilt exe, pdb, zip and Publish exe). See Session 2026-12-17. RMS Connect has both: `ee6fcbf` in that repository
- Earlier: `adbf5ac` (`*IMGLIST` question type), `2ad20d9` (rebuilt exe, pdb, zip and Publish exe), `75b5229` (QType 21 row in `QType.ini`). See Session 2026-12-08
- Version is `1.0.1.0` since 2026-12-24 (was `1.0.0.9` from 2026-12-20; 1.0.0.8 was skipped); exe, zip and Publish exe rebuilt with it. It is set in `DBI Scripting/Properties/AssemblyInfo.cs` (2 places) and `DBI Scripting/MainWindow.xaml` (window title and `lblAppVersion`)
- Default server is `https://smartsurveybd.com` (commit `4659bea`)
- The Android app is a separate repository at `E:\MR Tools\SmartSurvey App\SmartSurvey` (branch `office`, remote `https://github.com/ismile4307/SmartSurvey.git`, its own log in `claude/session.md`). QType 21 was added there in `e032620` (`layout/ImageListLayout.java`). Nothing was changed in that repository from this project

**Current task: `*IMGLIST` (QType 21, image list). Code done, testing left.**
The desktop side is finished and published. What is left is a first real run, which needs the desktop app, a device or emulator, and the user:
1. Write a small script with an `*IMGLIST` question (syntax in Session 2026-12-08 and in `Docs/01_Question_Types.md`, Type 21), with `*COLUMN 2`, one attribute without `*PICT`, and a second `*IMGLIST` question that uses `*INCLUDE [QId]` on an earlier `*MR` question
2. Build it in Build Script. Expect `Build successful...` plus one warning line for the attribute without `*PICT`. An `*IMGLIST` question with no attribute lines must fail with `Attribute missing`
3. In the script database check `T_Question.QType = 21`, `NumberOfColumn = 2`, the image file names in `T_OptAttribute.ForceAndMsgOpt`, and the `T_QType` row `21, Image List, ShowInReport 2, ResponseType 0`
4. Upload the script and the images (Upload Media), run it in the Android app: tiles in two columns, labels under the images, placeholder for the missing image, the `*INCLUDE` filter applied, Next and Back work
5. Download the data and confirm the `*IMGLIST` question is not in the output
6. The Android test harness can show QType 21 without a server: `ManualQuestionHarness` with `-e script imagelist [-e cols N] [-e attrfilter 1|2|5]`

**Decisions still open (ask the user):**
- An attribute without `*PICT` is a warning. The user has not said whether it should be an error
- The `QType.ini` row 21 was `Kids Information`. The change assumes no live project uses QType 21 that way; the user has not confirmed it
- RMS Connect does not have `*IMGLIST`. Port it only if the user asks
- `FrmBuildSPSSScript.xaml.cs` ignores QType 21, like QType 49. No change is planned

**Other open items:**
1. The new Settings > Server window compiles but has not been tried in the running app. Check: the list shows, Test Connection works, Use This Server switches without a restart and asks for the login again, and Build Script writes the server in use to `T_ProjectInfo.WebServerAddress`
2. The CTable Link and Table Link base fix compiles but has not been run on a fresh table output that has `Base (valid responses)` rows
3. CTable Link / Table Link change of 2026-12-17 (`85626f4`, `26e47f6`): re-run CTable Link on the Masala Noodles file in the app. Tested only by calling the builders on copies, not through the windows
4. Multi-file CTable Link (`41244a6`): try the window by hand in the app (Add Files, Add Folder, drag and drop, Cancel, backups). Table Link (`d230955`) and RMS Connect (`ec34615`) have the same file list and need the same check by hand

**How the work is done in this project:**
- Solution `DBI Scripting_SS.sln`, project `DBI Scripting/Smart Survey.csproj` (WPF, .NET Framework, namespace `DBI_Scripting`)
- Build: `& "D:\Microsoft Visual Studio\MSBuild\Current\Bin\MSBuild.exe" "E:\MR Tools\SmartSurvey (Desk)\DBI Scripting\Smart Survey.csproj" /p:Configuration=Debug /v:m /nologo`
- Publish: copy `DBI Scripting/bin/Debug/Smart Survey.exe` to `Publish/Smart Survey.exe` and re-zip it as `DBI Scripting/bin/Debug/Smart Survey.zip`
- Commits go straight to `master` and include the source, the `bin/Debug` exe, pdb and zip, and the Publish exe. Leave out `DBI Scripting/obj/`, `.vs/` and `.claude/settings.local.json`
- Source files use CRLF line endings. Do not run `sed -i` on them from Git Bash, it strips the CR
- The sister app RMS Connect is at `E:\MR Tools\RMS Connect (Desk)` (namespace `RMS_Connect`). The two code bases are nearly the same, so a feature can usually be ported by copying the files and renaming the namespace
- If Smart Survey is running, the build compiles but cannot copy the exe to `bin/Debug` (file locked). Ask the user to close the app, then build again
- `QType.ini` exists in two tracked copies, `Publish/` and `DBI Scripting/bin/Debug/`. Change both and keep them identical
- The user asks for commits and pushes one step at a time ("commit", "push"). Do not push without being asked
- After each piece of work, add a session entry at the bottom of this file
- This file is the only hand-over between Claude accounts: the memory of one account is not visible to another. Keep this section current

---

## Session: 2026-11-29

### Fix: Double quotes appearing in panel data fields during build script

**Problem:**
When preparing the panel table in the build script, fields containing commas (e.g., Present_Address like `Holding 333, Sadar Road, Shariatpur`) were getting wrapped in double quotes (`"`).

**Root Cause:**
Excel's `SaveAs` with `xlTextWindows` format automatically wraps any cell value containing a comma in double quotes when exporting to tab-delimited text. The `LoadPanelData()` method in `FrmBuildScript.xaml.cs` was not stripping these quotes, unlike the `frmAddPanelData.xaml.cs` which already had an `UnwrapTsvField()` method for this purpose.

**Fix Applied:**
- Added `UnwrapTsvField()` method to `FrmBuildScript.xaml.cs` (matching the one in `frmAddPanelData.xaml.cs`)
- Applied `UnwrapTsvField()` to all 50 panel data fields in `LoadPanelData()`
- The method strips wrapping `"..."` quotes and unescapes internal `""` back to `"`

**Files Changed:**
- `DBI Scripting/Forms/Scripting/FrmBuildScript.xaml.cs` (lines 10688-10779)

**Commit:** `cb28cd1` - Build script: strip Excel-added double quotes from panel data fields; publish exe

---

## Session: 2026-12-05

### Feature: Editable server list, switch server without a restart

**Request:**
Bring the multiple server address support of the RMS Connect desktop app (`E:\MR Tools\RMS Connect (Desk)`, commit `06ed248`) into SmartSurvey.

**Before:**
Settings > Server was a drop-down of four fixed addresses. Saving wrote the address to the .NET user settings and closed the app for a restart. Build Script always wrote `https://rms.luminariesbd.xyz` to `T_ProjectInfo.WebServerAddress`.

**Change Applied:**
- New `ServerStore` class keeps a named list of servers and the one in use in `%AppData%\Smart Survey\servers.json`, so the list survives a new build of the exe
- Server window rebuilt: list of servers with Name and Address, plus New, Save to List, Remove, Test Connection and Use This Server (double-click also switches)
- Switching tests the address first (`/deskapi/checkcredential.php`), then applies at once: the desk token is cleared and the main window checks the login again
- The server in use cannot be removed or have its address edited
- Build Script writes the server in use to `T_ProjectInfo.WebServerAddress`
- Default list on first run: `https://smartsurveybd.com`, then the four addresses of the old drop-down. The server already saved on a PC stays selected

**Files Changed:**
- `DBI Scripting/Classes/ServerStore.cs` (new)
- `DBI Scripting/Forms/FrmServerAddress.xaml`
- `DBI Scripting/Forms/FrmServerAddress.xaml.cs`
- `DBI Scripting/MainWindow.xaml.cs`
- `DBI Scripting/Forms/Scripting/FrmBuildScript.xaml.cs`
- `DBI Scripting/Smart Survey.csproj`
- `DBI Scripting/bin/Debug/Smart Survey.exe`, `.pdb`, `.zip` and `Publish/Smart Survey.exe` (rebuilt, still version 1.0.0.7)

**Commit:** `77a9c2e` - Server window: editable server list, switch without a restart (pushed to `origin/master`)

**Not Done:**
- The Debug build succeeds, but the new server window has not been tried in the running app

---

## Session: 2026-12-07

### Fix: Blank Base on the Index sheet for mean-only tables (CTable Link)

**Problem:**
In `D:\Others Projects\Coats\Interior Premium\Data Analysis\01.Coats (Interior Premium) - Tables_Final.xlsx`, 10 of the 88 tables had no Base on the Index sheet (Tables 30, 31, 33, 34, 36, 37, 46, 47, 48, 49).

**Root Cause:**
In Standard Format, `CTableLinkBuilder.Build()` in `FrmCTableLink2.xaml.cs` took a table's base only from a column A row labelled exactly `Total` or `Base`. The 10 tables are mean-only tables whose base row is labelled `Base (valid responses)`, so no base was found.

**Fix Applied:**
- New `IsStandardBaseRow()`: accepts `Total` or `Base`, alone or followed by a qualifier in brackets, e.g. `Base (valid responses)`. Answer labels such as `Base coat` are still not a base row
- The "Total" to "Base" rename and the spacing row rules still match the exact label `Total`, so they are unchanged
- The workbook itself was repaired by hand: the 10 blank Base cells on the Index sheet were filled from each table's `Base (valid responses)` row. The tool cannot be re-run on it, because a sheet already processed with Standard Format is refused

**Files Changed:**
- `DBI Scripting/Forms/Analytics/FrmCTableLink2.xaml.cs`
- `DBI Scripting/bin/Debug/Smart Survey.exe`, `.pdb`, `.zip` and `Publish/Smart Survey.exe` (rebuilt, still version 1.0.0.7)

**Commit:** `089c09a` - CTable Link: read the base from "Base (valid responses)" rows (pushed to `origin/master`)

**Not Done:**
- The Debug build succeeds, but the changed CTable Link has not been run on a fresh table output

### Fix: Same base rule in the plain Table Link window

**Request:**
Apply the CTable Link base fix to the Table Link window too, in both apps.

**Fix Applied:**
- `FrmTableLink2.xaml.cs` had the same exact-match rule (`Total` or `Base`) and got the same `IsStandardBaseRow()`
- RMS Connect (`E:\MR Tools\RMS Connect (Desk)`) has both fixes as well: CTable Link in `2bac8db`, Table Link in `1bdfef6`, both pushed

**Files Changed:**
- `DBI Scripting/Forms/Analytics/FrmTableLink2.xaml.cs`
- `DBI Scripting/bin/Debug/Smart Survey.exe`, `.pdb`, `.zip` and `Publish/Smart Survey.exe` (rebuilt, still version 1.0.0.7)

**Commit:** `ab85b5d` - Table Link: read the base from "Base (valid responses)" rows (pushed to `origin/master`)

**Not Done:**
- The Debug build succeeds, but the changed Table Link has not been run on a table output

---

## Session: 2026-12-08

### Feature: `*IMGLIST` question type (QType 21, image list)

**Request:**
The Android app (`E:\MR Tools\SmartSurvey App\SmartSurvey`) got QType 21, a display-only image list (`ImageListLayout.java`). Build Script needed a keyword for it: `*IMGLIST`, with a required attribute list like `*SR` / `*MR`, and `*COLUMN`, `*INCLUDE` and the rest working as for other question types.

**What the app expects:**
- `T_Question.QType = 21`, `NumberOfColumn` for the tile columns, `FilePath` for an optional question image above the list
- One `T_OptAttribute` row per image: the file name in `ForceAndMsgOpt` (the field `*SR` / `*MR` option images use), the label in the attribute text (an empty label shows the image only)
- No answer is collected; the app saves a `Null` response like `*INFO` (QType 49)

**Syntax:**
```
*QUESTION Q5 *IMGLIST *COLUMN 2
Please show these brands to the respondent.
1: Brand Alpha *PICT "alpha.png"
2: Brand Beta *PICT "beta.png"
```

**Changes:**
- `FrmBuildScript.xaml.cs`: `IMGLIST` added to `listOfKeyWords`; `*IMGLIST` sets `QType = "21"` in `prepareQuestion()` and in the `?R` repeat copy of it, placed before the `*SR` test; language sections reject it like the other type keywords
- `checkScript()`: QType 21 goes through the `*SR` / `*MR` attribute check, so a question with no attributes reports `Attribute missing`. An attribute with no `*PICT` adds a build warning (not an error), because the app shows a placeholder image
- `*COLUMN`, `*INCLUDE`, `*EXCLUDE`, `*USELIST`, `*RANDOM`, `*ROT` and attribute `*PICT` needed no change: they are not tied to a question type
- `FrmDummyData.xaml.cs`: QType 21 is skipped like QType 49
- `FrmTransPlaceholder.xaml.cs`: QType 21 attribute labels are exported like `*SR` / `*MR`
- Docs: `Docs/01_Question_Types.md` (new Type 21 section and table row), `Docs/07_Database_Schema.md`, `Claude Rule/Build Script Rule.md`

**Files Changed:**
- `DBI Scripting/Forms/Scripting/FrmBuildScript.xaml.cs`
- `DBI Scripting/Forms/Scripting/FrmDummyData.xaml.cs`
- `DBI Scripting/Forms/Scripting/FrmTransPlaceholder.xaml.cs`
- `Docs/01_Question_Types.md`, `Docs/07_Database_Schema.md`, `Claude Rule/Build Script Rule.md`

**Commit:** `adbf5ac` - Build Script: add *IMGLIST question type (QType 21, image list) (pushed to `origin/master`). Rebuilt exe, pdb, zip and Publish exe: `2ad20d9` (pushed to `origin/master`)

**Not Done:**
- No script with `*IMGLIST` has been built, and the result has not been run in the Android app
- RMS Connect does not have `*IMGLIST`
- `FrmBuildSPSSScript.xaml.cs` was not changed: QType 21 is in none of its type lists, the same as QType 49

### Change: QType 21 row in `QType.ini`

**Why:**
Build Script copies `QType.ini` into `T_QType` of every script database, and the download and report queries select on `T_QType.ShowInReport = '1'`. The QType 21 row was the old `Kids Information` type (ShowInReport 1, ResponseType 2), so an `*IMGLIST` question would be reported although the app saves no answer for it.

**Change:**
- Row 21 is now `Image List`, ShowInReport 2, ResponseType 0, the same flags as QType 49 (`*INFO`)
- Both copies changed and identical: `Publish/QType.ini` and `DBI Scripting/bin/Debug/QType.ini`
- The rest of the Publish folder already matched the Debug build

**Commit:** `75b5229` - QType.ini: QType 21 is Image List, not reported (same as *INFO) (pushed to `origin/master`)

**Not Done:**
- No script has been built and no download run with the new row
- Assumes no live project still uses QType 21 as `Kids Information`; scripts built from now on would drop that data from reports

---

## Session: 2026-12-17

### Fix: CTable Link missed "Base:" titles and the blank row under the base row; re-index of formatted sheets

**Problem:**
`E:\CI Projects\Pj_Masala Noodles\Data Analysis\Final Analysis\01_Tables_Household_Profile_Preference.xlsx` was indexed with Standard Format, but the Index "Filter" column was empty for all 17 tables and no blank row was added under each table's first base row.

**Root Cause (in `CTableLinkBuilder.Build()`, `FrmCTableLink2.xaml.cs`):**
- A base title line was only recognised as `Base :` (space before the colon). This output writes `Base: All recruited households`
- The blank row was only inserted after a row labelled exactly `Total`. This output's first base row is already labelled `Base`
- A sheet already processed with Standard Format (`Project : ` in A1) was refused, so the file could not be re-run

**Fix Applied:**
- New `IsBaseTitle()` (regex `^Base\s*:`) accepts `Base:` and `Base :`; only taken before the table's base row
- `TableInfo.BaseRow` records each table's first base row (`IsStandardBaseRow()`); Standard Format inserts a blank row under it when the next row has content and is not `Home`, also when it is labelled `Base`. `Total` rows keep the old rule
- Re-index mode for a sheet that starts with `Project : `: tables are found by their `Table N` label (title on the next row) or an inline `Table N: ...` line; labels are renumbered, hyperlinks and Home links rebuilt, the Index sheet rebuilt. A base title left inside the table is moved to the empty row under the title. No header block or between-table rows are added, and spacing rows (base, Mean, NPS, Top/Bottom box) are only added where missing, so re-runs change nothing
- Tested by calling the builder through reflection on copies: the Masala Noodles file (17 tables, base titles filled, blank rows added, second run identical), and a small raw output with `Base:` / `Base` rows (first run correct). The user's original file was not touched

**Files Changed:**
- `DBI Scripting/Forms/Analytics/FrmCTableLink2.xaml.cs`

**Commit:** `85626f4` - CTable Link: accept "Base:" titles, space base row, re-index formatted sheets (pushed to `origin/master`)

**Not Done:**
- (Done later the same day) Rebuilt `bin/Debug` exe, pdb, zip and `Publish/Smart Survey.exe`, still version 1.0.0.7: `469cd7a`
- The user still has to re-run CTable Link on the Masala Noodles file in the app
- (Done later the same day) Ported to Table Link and RMS Connect, see the next entry

### Port: same fix in Table Link and in RMS Connect

**Request:**
Apply the CTable Link fix to the Table Link window and to RMS Connect.

**Change:**
- `FrmTableLink2.xaml.cs` got the same patch as `85626f4` (class names `TableLink...`). Its extra steps (delete DUMMY rows, remove a `DummyTotal` column B) do not affect an already formatted sheet
- RMS Connect (`E:\MR Tools\RMS Connect (Desk)`): `FrmCTableLink2.xaml.cs` and `FrmTableLink2.xaml.cs` were identical to the SmartSurvey files before the fix apart from the namespace, so the fixed files were copied with `DBI_Scripting` renamed to `RMS_Connect`
- Tested through reflection on copies, for SmartSurvey Table Link and both RMS Connect windows: the Masala Noodles file re-indexes to the same result as SmartSurvey CTable Link, a second run changes nothing, and a small raw output indexes correctly

**Files Changed:**
- `DBI Scripting/Forms/Analytics/FrmTableLink2.xaml.cs`
- `DBI Scripting/bin/Debug/Smart Survey.exe`, `.pdb`, `.zip` and `Publish/Smart Survey.exe` (rebuilt, still version 1.0.0.7)

**Commit:** `26e47f6` - Table Link: accept "Base:" titles, space base row, re-index formatted sheets. RMS Connect: `ee6fcbf` (source, exe, pdb, Publish exe). Both pushed

**Not Done:**
- Neither window has been run by hand in either app

### Feature: multi-file CTable Link

**Request:**
Index several table Excel files at the same time in CTable Link (Analytics tab).

**Design (agreed with the user):**
- The single "Table Excel File" box is now a file list (`DataGrid` `gridFiles`, rows are `CTableFileItem`): tick box, File, Folder, Table Sheet (editable drop-down of that file's sheets), Status
- Add Files (multi-select), Add Folder (with an "Include subfolders" tick box, off by default) and drag and drop of files or folders. Duplicates, `~$` Excel temp files and files inside an `Originals` folder are skipped
- Each file is checked when added, without Excel (`Inspect()`): sheet names, Table Sheet guess, open in another program (still ticked, checked again at Run), "Already indexed: will be re-indexed" (A1 of the table sheet starts with `Project : `, read by `ReadCellA1()`), and no `Table`/`Sheet1` sheet (added unticked until the user picks the sheet)
- Prepared By, Link Sheet Name, Index Start, Link Format and Table Mode are shared by all files; the project name is still each file's name
- Run: `RunBatch()` on the STA thread; one hidden Excel (`ExcelSession`) indexes the ticked files in turn with `CTableLinkBuilder(opt, progress, excel.App)`. Each file is saved only on success; a failure is shown in its row and the run moves on; if Excel died it is restarted for the next file. Overall progress "File i of n (...)", Cancel stops after the current file, summary message at the end
- "Keep a backup of the originals" (on by default) copies each file into an `Originals` folder beside it before indexing; an existing backup is never overwritten (a timestamped name is used)
- Double-click a row opens the file; Delete / Remove takes rows out of the list

**Fixes found on the way:**
- `ReadSheetNames()` always failed: `Package.Open(path, ..., FileShare.ReadWrite)` throws ("Only FileShare.Read and FileShare.None are supported"), so the old Browse button never really read the sheet names. The package is now opened from a `FileStream` shared for read/write, which also works while Excel has the file open
- Excel stayed running after a batch: it was quit while the per-file loop's frame (and, in Debug builds, its locals) were still alive. The loop is now `RunJobs()` (no inlining) and `ExcelSession.Dispose()` runs after it returns; EXCEL.EXE exits within 2 seconds of the run

**Tested** (through reflection on copies, not through the window by hand):
- The five new table outputs in `E:\CI Projects\Pj_Masala Noodles\Data Analysis\Final Analysis` (re-exported 2026-12-17 10:37, raw `Sheet1`): 5 indexed in about 3 s, 119 tables, every table with base title, base and a blank row under the base row. A second run showed "Already indexed" for all and changed nothing
- A locked file was skipped, a file without a Table sheet came in unticked, a subfolder file was added only with "Include subfolders", duplicates were ignored, backups landed in `Originals`
- The window was rendered to an image to check the layout

**Files Changed:**
- `DBI Scripting/Forms/Analytics/FrmCTableLink2.xaml`
- `DBI Scripting/Forms/Analytics/FrmCTableLink2.xaml.cs`
- `DBI Scripting/bin/Debug/Smart Survey.exe`, `.pdb`, `.zip` and `Publish/Smart Survey.exe` (rebuilt, still version 1.0.0.7)

**Commit:** `41244a6` - CTable Link: index several Excel files in one run (pushed to `origin/master`)

**Not Done:**
- Not tried by hand in the running app
- (Done later the same day) Table Link and RMS Connect got the file list, see the next entry

### Port: multi-file list in Table Link and in RMS Connect

**Request:**
Apply the multi-file CTable Link to Table Link and RMS Connect.

**Change:**
- `FrmTableLink2`: its window code was the same as CTable Link's apart from class names, so the new CTable Link window code was copied with `CTable` renamed to `Table` (title "Set Table Link", heading "Table Link"). Its builder keeps the DUMMY row deletion and the `DummyTotal` column removal; it now takes the shared Excel instance like CTable Link (`new TableLinkBuilder(opt, progress, excel.App)`, no Excel start/quit of its own)
- RMS Connect (`E:\MR Tools\RMS Connect (Desk)`): both windows (`.xaml` and `.xaml.cs`) are copies of the SmartSurvey files with `DBI_Scripting` renamed to `RMS_Connect`. This also fixes the RMS sheet-name reading bug
- Tested through reflection on copies for SmartSurvey Table Link, RMS CTable Link and RMS Table Link: the 5 Final Analysis workbooks (already indexed by the user with the new CTable Link, `Originals` folder present) plus a locked file, a file with no Table sheet and a subfolder file. Each window: 6 indexed (121 tables), 1 skipped, the no-Table-sheet file left unticked, backups made, Excel gone 2 s after the run, and the re-indexed workbooks identical to the user's own indexed files (Index date line aside)

**Files Changed:**
- `DBI Scripting/Forms/Analytics/FrmTableLink2.xaml`, `FrmTableLink2.xaml.cs`
- `DBI Scripting/bin/Debug/Smart Survey.exe`, `.pdb`, `.zip` and `Publish/Smart Survey.exe` (rebuilt, still version 1.0.0.7)

**Commit:** `d230955` - Table Link: index several Excel files in one run. RMS Connect: `ec34615` (both windows, exe, pdb, Publish exe). Both pushed

**Not Done:**
- None of the three ported windows has been tried by hand in the apps

---

## Session: 2026-12-19

### Feature: *TIMER question type (QType 34)

**Request:**
The Android app has a new Timer question (QType 34, `9980203`, app 1.1.0.0). Build it from the script with `*TIMER`; the duration comes from the existing `*DELAY n` (agreed with the user, same field and unit as `*IMAGE ... *DELAY n`).

**Change:**
- `*TIMER` = QType 34 in both question parsers (normal and `*REPEAT`), tested before `*TIME`, which also matches it. `*DELAY n` = seconds in `T_Question.ShowInReport`
- `checkTimer()`: warning when `*DELAY` is missing (the app uses 30 seconds); errors for 0 or a too large number, attributes, `*VIDEO`, `*NONEXTBTN`. `*TIMER` on an attribute line of a form is an error (it would have been read as `*TIME`)
- `QType.ini` (both copies): row `34 Timer`, ShowInReport 2, ResponseType 0, like `*INFO`
- `FrmTransPlaceholder`: 34 exported like 49. `FrmDummyData`: 34 skipped like 49
- Docs corrected: `*DELAY` is in seconds and locks Next, it does not auto-advance, and it has no effect on `*INFO`

**Tested** (real Build Script form driven by a small x86 harness in a scratch folder):
- `Test Scripts/Timer/Timer_OK.q`: build successful with one warning; QType, ShowInReport, FilePath, language text and the `T_QType` row are right, also in `*REPEAT`; `*TIME` is still 15 and `*IMAGE *DELAY` is unchanged
- `Test Scripts/Timer/Timer_Errors.q`: all 9 cases reported, no database
- `Eagle_(May_26)_v5.q` (357 questions): old and new exe give the same database

**Files Changed:**
- `DBI Scripting/Forms/Scripting/FrmBuildScript.xaml.cs`, `FrmTransPlaceholder.xaml.cs`, `FrmDummyData.xaml.cs`
- `DBI Scripting/bin/Debug/QType.ini`, `Publish/QType.ini`
- `Docs/01`, `04`, `05`, `06`, `07`, `Claude Rule/Build Script Rule.md`, `Test Scripts/Timer/`
- `DBI Scripting/bin/Debug/Smart Survey.exe`, `.pdb`, `.zip` and `Publish/Smart Survey.exe` (rebuilt, still version 1.0.0.7)

**Not Done:**
- A built script has not been run on a device. The translation export and dummy data changes compile but were not run
- The live server needs its `qtypes` row 34 (migration `2026_12_18_000001`, see the Android log); the web survey has no Timer screen
- RMS Connect has `*TIMER` since 2026-12-19, but its Android app does not support QType 34 yet

---

## Session: 2026-12-20

### Feature: checks for *FORM *DELAY (QType 48)

**Request:**
The Android app shows a countdown on a form (`0762a72`, after app 1.1.0.0). Build it from the script with `*DELAY`.

**Change:**
- `*FORM *DELAY n` already wrote the seconds to `T_Question.ShowInReport`, which the app reads, so only checks were added
- `checkFormDelay()` in both question parsers: errors for 0, a too large number, and `*NONEXTBTN` with `*DELAY`. `*DELAY` stays optional, with no warning
- `*DELAY` on a form field is an error (a bare `*DELAY` was ignored before)

**Tested** (old and new exe, same harness as 2026-12-19):
- `Test Scripts/FormDelay/FormDelay_OK.q`: builds without a warning, ShowInReport is right, also in `*REPEAT`
- `Test Scripts/FormDelay/FormDelay_Errors.q`: all 8 questions reported, no database
- `Timer_OK.q` and `Eagle_(May_26)_v5.q` (357 questions): same database from both exes. `Timer_Errors.q`: same errors

**Files Changed:**
- `DBI Scripting/Forms/Scripting/FrmBuildScript.xaml.cs`, `Docs/01`, `05`, `07`, `Claude Rule/Build Script Rule.md`, `Test Scripts/FormDelay/`
- `DBI Scripting/bin/Debug/Smart Survey.exe`, `.pdb`, `.zip` and `Publish/Smart Survey.exe` (rebuilt, still version 1.0.0.7)

**Not Done:**
- Not run on a device
- The Setup Factory installer must be rebuilt to include this exe
- RMS Connect does not have these checks

---

## Session: 2026-12-24

### Feature: HourOf[Now] in Build Script; DateOf / DayOf in *IF

**Request:**
The Android app has `HourOf[NOW]` (`33ba55c`, APK after 1.1.0.2). Accept it in Build Script and review the IF condition check.

**Found:**
- `HourOf[Now]` was rejected everywhere: not in the function list of `CheckLogicalExp`, and no branch in the two `*INCLUDE` / `*EXCLUDE` chains of `FrmBuildScript` (`prepareIf` and `prepareIncludeExclude`)
- `DateOf[Today]`, `DayOf[Today]` and `TimeOf[Now]` were also rejected in `*IF`, although `Docs/02_Logic_System.md` showed them there
- `checkIfCondition` added `Interview` and `User` to the caller's question list on every call, so they became valid question ids on later lines

**Change:**
- `CheckLogicalExp`: `HourOf[Now]`, `DateOf[Today]`, `DayOf[Today]` accepted on the **left** of the operator, each with its own keyword only. On the right they are an error, and `TimeOf[Now]` stays an error in `*IF`: the Android `FunctionalCondition` evaluates only these three, and only on the left (`getComparedValue()` returns nothing for them)
- `checkIfCondition` works on a copy of the question list
- `FrmBuildScript`: `^HOUROF\[NOW\]$` branch in both `*INCLUDE` / `*EXCLUDE` chains, stored as `Include[HourOf[Now]]`
- `Docs/02_Logic_System.md` and `Claude Rule/Build Script Rule.md` (§13) corrected to match

**Tested:**
- `CheckLogicalExp.cs` compiled with a small harness in a scratch folder: 24 conditions, all as expected (left and right side, `&`, `|`, brackets, wrong keywords, `TypeOf[Interview]`, `DateDiffOf`), and the caller's list is unchanged
- Project builds with 0 errors

**Files Changed:**
- `DBI Scripting/Classes/CheckLogicalExp.cs`, `DBI Scripting/Forms/Scripting/FrmBuildScript.xaml.cs`
- `Docs/02_Logic_System.md`, `Claude Rule/Build Script Rule.md`
- `DBI Scripting/bin/Debug/Smart Survey.exe`, `.pdb`, `.zip` and `Publish/Smart Survey.exe` (rebuilt, still version 1.0.0.9)

**Commit:** `031a142` - Build Script: HourOf[Now] and date/time functions in *IF (pushed). It accepted the functions on either side and `TimeOf[Now]` in `*IF`; the left-only rule, the rule files and the rebuilt exe, pdb, zip and Publish exe are in `8928da1` (pushed)

**Not Done:**
- No script with `HourOf[Now]` has been built through the app, and none run on a device. The `*INCLUDE` / `*EXCLUDE` branches compile but were not run
- A script that used `Interview` or `User` as a question id outside a condition is now an invalid QId
- Other gaps of the IF check were left as they are: the list has `SUBSTRUCTOF` / `DEVIDEOF` while the app and `*INCLUDE` use `SubtractOf` / `DivideOf`; `NumberOf`, `LanguageOf`, `DistanceBtnOf` are not in the list; the `*INCLUDE` patterns are not anchored; the `*IF ... *INCLUDE` chain has no `SvrDataOf` / `LclDataOf`
- The Setup Factory installer must be rebuilt to include this exe
- RMS Connect: ported the same day (checker, both `*INCLUDE` chains, docs), with rebuilt exe and Publish exe: `091939a` in that repository, pushed. Its Android app (1.0.6) has no `HourOf[Now]`

### Fix: TimeDiffOf rejected valid question ids; Qx.n and Qx.row.column in TimeDiffOf

**Request:**
`*INCLUDE S12c TimeDiffOf[S12a1,S12b1]` failed with "Should be [Number to Number]" (script Bubbly_Aisle_Observation_v1.q). Then: accept `Qx.n` and `Qx.row.column`, and use the `DateDiffOf` check in `*IF` too.

**Found:**
- The `*INCLUDE` / `*EXCLUDE` pattern for `TimeDiffOf` had no `+` after the last character class, so the second id could have only one character after its leading letters: `EDTimeInt` and `Q2` passed, `Q12` and `S12b1` did not
- It took plain ids only, while the Android app reads `Qx`, `Qx.n` and `Qx.row.column` (`GetData.getTimeDifferenceOf2Question`, `FunctionalCondition.executeTimeDifference`)
- In `*IF`, `TimeDiffOf` went through the generic branch: only the first id was checked, and a dot in the second reference only was rejected

**Change:**
- `FrmBuildScript` (`prepareIf` and `prepareIncludeExclude`): `^TIMEDIFFOF\[.*\]$` branch that calls `CheckLogicalExp.IsValidDateDiffArgs`; stored text unchanged (`Include[TimeDiffOf[a,b]]`, `*EXCLUDE` still allowed); own error message
- `CheckLogicalExp.checkIfCondition`: `TIMEDIFFOF` uses `IsValidDateDiffArgs` on the left and on the right
- `Docs/02_Logic_System.md` and `Claude Rule/Build Script Rule.md` (§13) describe it, with the app's results: whole hours in `*IF`, `m:ss` / `h:mm:ss` in `*INCLUDE`

**Tested:**
- `IsValidDateDiffArgs` called from the built exe: 13 argument strings as expected
- `checkIfCondition` called from the built exe: 20 conditions as expected
- Project builds with 0 errors

**Files Changed:**
- `DBI Scripting/Classes/CheckLogicalExp.cs`, `DBI Scripting/Forms/Scripting/FrmBuildScript.xaml.cs`
- `Docs/02_Logic_System.md`, `Claude Rule/Build Script Rule.md`
- `DBI Scripting/bin/Debug/Smart Survey.exe`, `.pdb`, `.zip` and `Publish/Smart Survey.exe` (rebuilt, still version 1.0.0.9)

**Commit:** `db95818` - Build Script: TimeDiffOf takes Qx, Qx.n, Qx.row.column; publish exe (pushed)

**Not Done:**
- The user's script was not built through the app here, and nothing was run on a device
- Stricter than before: a `TimeDiffOf` with an unknown or later-defined question id is now a build error
- `TimeDiffOf` on the right of the operator in `*IF` is accepted; whether the app evaluates it there was not checked
- RMS Connect: ported the same day (checker, both `*INCLUDE` chains, docs), with rebuilt exe and Publish exe: `c466feb` in that repository, pushed. Its Android app (1.0.6) has the older `TimeDiffOf`: no `*IF` on saved questions, and the include expects HH:mm:ss
- The Setup Factory installer must be rebuilt to include this exe

### Feature: build fails when PanelInfoOf is used without a panel sheet

**Request:**
If `PanelInfoOf` is used in the script and no Excel sheet is selected for the panel table, stop the build with a clear message.

**Change:**
- `FrmBuildScript.PreparePanelData`: when no panel Excel file and worksheet are selected, the first line outside `#` comments that matches `(?<![A-Za-z])PANELINFOOF\s*\[` (any case) gets the error "PanelInfoOf is used but no panel data Excel sheet is selected. Open Panel Data (Optional), select the Excel file and its worksheet, then build again"
- It is a normal build error (BUILD FAILED, the rest of the script is still checked). `RespPanelInfoOf` does not trigger it
- `Docs/02_Logic_System.md` and `Claude Rule/Build Script Rule.md` (§13) describe it

**Tested:**
- The pattern and the comment rule on 8 sample lines, as expected
- Project builds with 0 errors

**Files Changed:**
- `DBI Scripting/Forms/Scripting/FrmBuildScript.xaml.cs`
- `Docs/02_Logic_System.md`, `Claude Rule/Build Script Rule.md`
- `DBI Scripting/bin/Debug/Smart Survey.exe`, `.pdb`, `.zip` and `Publish/Smart Survey.exe` (rebuilt, version 1.0.1.0 unchanged)

**Commit:** `a6f555c` - Build Script: fail when PanelInfoOf is used without a panel sheet; publish exe (pushed)

**Not Done:**
- Not run in the app: neither the failing case nor a build with the sheet selected
- RMS Connect: ported the same day, with rebuilt exe and Publish exe: `4e3f559` in that repository, pushed
- The Setup Factory installer must be rebuilt to include this exe
