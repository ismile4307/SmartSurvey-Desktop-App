# SmartSurvey - Claude Session Log

---

## Resume Here (state on 2026-12-07)

A new Claude session has no memory of the earlier chats. Read this section first, then the newest session entry at the bottom of the file.

**Where things stand:**
- Branch `master`, remote `https://github.com/ismile4307/SmartSurvey-Desktop-App.git`. Last code commit, pushed: `ab85b5d` (CTable Link and Table Link base fix, see Session 2026-12-07)
- Version is `1.0.0.7` (`DBI Scripting/Properties/AssemblyInfo.cs`); it was not bumped for the server list change or the CTable Link and Table Link fixes
- Default server is `https://smartsurveybd.com` (commit `4659bea`)

**Open items:**
1. The new Settings > Server window compiles but has not been tried in the running app. Check: the list shows, Test Connection works, Use This Server switches without a restart and asks for the login again, and Build Script writes the server in use to `T_ProjectInfo.WebServerAddress`
2. The CTable Link and Table Link base fix compiles but has not been run on a fresh table output that has `Base (valid responses)` rows

**How the work is done in this project:**
- Solution `DBI Scripting_SS.sln`, project `DBI Scripting/Smart Survey.csproj` (WPF, .NET Framework, namespace `DBI_Scripting`)
- Build: `& "D:\Microsoft Visual Studio\MSBuild\Current\Bin\MSBuild.exe" "E:\MR Tools\SmartSurvey (Desk)\DBI Scripting\Smart Survey.csproj" /p:Configuration=Debug /v:m /nologo`
- Publish: copy `DBI Scripting/bin/Debug/Smart Survey.exe` to `Publish/Smart Survey.exe` and re-zip it as `DBI Scripting/bin/Debug/Smart Survey.zip`
- Commits go straight to `master` and include the source, the `bin/Debug` exe, pdb and zip, and the Publish exe. Leave out `DBI Scripting/obj/`, `.vs/` and `.claude/settings.local.json`
- Source files use CRLF line endings. Do not run `sed -i` on them from Git Bash, it strips the CR
- The sister app RMS Connect is at `E:\MR Tools\RMS Connect (Desk)` (namespace `RMS_Connect`). The two code bases are nearly the same, so a feature can usually be ported by copying the files and renaming the namespace
- After each piece of work, add a session entry at the bottom of this file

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
