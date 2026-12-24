# SmartSurvey Build Script Rules

Extracted from `DBI Scripting/Forms/Scripting/FrmBuildScript.xaml.cs`

---

## 1. Script File Structure

A `.q` script file is read line-by-line with the following rules applied:

- **Blank lines** → skipped entirely
- **Lines starting with `#`** → comment, skipped
- **Lines starting with `$`** → skipped
- **All other lines** → trimmed, consecutive whitespace collapsed to single space, then processed

The file is split into sections by `@LANGUAGE` markers:
- Everything before the first `@LANGUAGE` = **English (main)** section
- Each subsequent `@LANGUAGE` marker starts a new language section (up to 9 languages)

---

## 2. Header / Script Info Rules

The first lines of the English section must define these fields using `FIELD: value` format:

| Field | Required |
|-------|----------|
| `PROJECT NAME: value` | Yes |
| `PROJECT CODE: value` | Yes |
| `SCRIPT VERSION: value` | Yes |
| `SCRIPT NAME: value` | Yes |
| `SCRIPTED BY: value` | Yes |

**Errors if missing:**
```
Line : 3 Project Name Missing
Line : 4 Project Code Missing
Line : 5 Script Version Missing
Line : 6 Script Name Missing
Line : 8 Scripted by name Missing
```

---

## 3. @LANGUAGE Declaration

```
@LANGUAGE "LanguageName"
```

- Must split by `"` into exactly **3 parts** → `['@LANGUAGE ', 'LanguageName', '']`
- Invalid syntax → **"Invalid @LANGUAGE Syntax"** shown in MessageBox
- Up to **9 language sections** supported (Language 1–9)

Language mapping in database:
- Language 1 → Bengali (DisplayOrder=2, `QuestionBengali` column)
- Language 2 → 3rd translation (DisplayOrder=3, `QuestionLang3`)
- Languages 3–9 → DisplayOrder 4–10, `QuestionLang4`–`QuestionLang10`

---

## 4. *LIST Rules

### Syntax
```
*LIST "ListName"
1:Label
2:Label *PROPERTY *PROPERTY
3:Label
```

### Validation
- **List name**: Extracted from quotes; must be unique (no duplicate list names)
- **Attribute line format**: `numeric:label` — colon-separated, exactly 2 parts
- **Attribute value (left of colon)**: Must match `^\d+$` (numeric only)
- **Attribute value uniqueness**: No duplicate values within the same list
- **Attribute label uniqueness**: Case-insensitive, no duplicates within the same list

### Attribute Properties (English section only)

| Property | Effect |
|----------|--------|
| `*OPEN` | TakeOpenended = "1" |
| `*ALPHA` | LinkId1 = "3" |
| `*NUMBER` | LinkId1 = "4" |
| `*NMUL` | IsExclusive = "1" |
| `*MANDATORY` | ForceAndMsgOpt = "11" |
| `*PICT "file"` | FilePath = "file" (must split by `"` into exactly 3 parts) |
| `*VIDEO "file"` | FilePath = "file" (must split by `"` into exactly 3 parts) |
| `*MIN n` | MinValue = n (must match `^\d+$` or `^\d.+$`) |
| `*MAX n` | MaxValue = n (must match `^\d+$` or `^\d.+$`) |

- Properties can be combined in any order (e.g. `1:Name *ALPHA *MANDATORY`).
- `*PICT` / `*VIDEO` and `*MANDATORY` share `ForceAndMsgOpt`: the first of them on the line keeps it.
- When the list is used by a `*GRIDNUM` / `*GRIDALPHA` / `*GRIDHYBRID` question (`*USELIST`), a `*PICT` file moves to `Comments` (row image).

> **Note:** Language sections (`*LIST` inside `@LANGUAGE` blocks) do **not** support attribute properties — only plain `numeric:label` pairs are allowed.

---

## 5. *GRIDLIST Rules

### Syntax
```
*GRIDLIST "GridListName"
1:Label
2:Label *PROPERTY
3:Label
```

### Validation
- **Grid list name**: Unique; in quotes
- **Attribute format**: Same as `*LIST` — `numeric:label`
- **Numeric values**: Must be `^\d+$`
- **Duplicate checks**: Values and labels (case-insensitive) must be unique per grid list

### Attribute Properties

| Property | Effect |
|----------|--------|
| `*OPEN` | TakeOpenended = "1" |
| `*NMUL` | IsExclusive = "1" |
| `*MANDATORY` | ForceAndMsgOpt = "11" |
| `*PICT "file"` | Comments = file (column image; ForceAndMsgOpt stays free for `*MANDATORY`) |
| `*VIDEO "file"` | ForceAndMsgOpt = file |
| `*MIN n` | MinValue |
| `*MAX n` | MaxValue |
| `*NUMBER` | TakeOpenended = "4" — number column of a `*GRIDHYBRID` question |
| `*ALPHA` | TakeOpenended = "3" — text column of a `*GRIDHYBRID` question |
| `*SR *USEGRIDLIST "List"` | TakeOpenended = "5", IsExclusive = List — single-response (dropdown) column of a `*GRIDHYBRID` question |

- Properties can be combined in any order (e.g. `3:Quantity *MANDATORY *NUMBER *MIN 1 *MAX 20`).
- Only one of `*NUMBER`, `*ALPHA`, `*SR` per column; none of them can be combined with `*OPEN`, `*NMUL` or `*VIDEO`.
- `*SR` needs `*USEGRIDLIST "List"`, and `*USEGRIDLIST` on a grid-list attribute needs `*SR`.
- `*MIN`/`*MAX` are only allowed on a `*NUMBER` column, must both be given, and `*MIN` must not be greater than `*MAX`.

> Language-section `*GRIDLIST` blocks do **not** allow attribute properties.

---

## 6. *QUESTION Rules

### General Syntax
```
*QUESTION QId *TYPE *PROPERTY *PROPERTY
Question text (one or more lines)
1:Attribute1 *PROPERTY
2:Attribute2
*USELIST "ListName"
```

### Question ID (QId) Rules
- Must match `^[a-zA-Z0-9]+$` (alphanumeric, no spaces/symbols)
- Must be unique across the entire script
- **Banned QId words** (cannot be used as a QId):

  | UNION | ABS | JOIN | SELECT | INTO |
  |-------|-----|------|--------|------|
  | WHERE | IF | EXISTS | ORDER | BY |
  | UPDATE | DELETE | MAX | MIN | |

### Question Text Rules
- Must be present and non-empty
- Appears on the line(s) immediately after the `*QUESTION` declaration line
- Leading/trailing whitespace trimmed

### Mandatory Questions
These QIds **must** exist in every script:

| QId | Description |
|-----|-------------|
| `RespName` | Respondent name |
| `RespMobile` | Respondent mobile number |
| `Centre` | Centre/location |
| `FIFSInfo` | FI/FS information |

Every script must also have:
- At least **one** `*END` question
- At least **one** `*TERMINATE` question

Errors if missing:
```
RespName question is missing..
RespMobile question is missing..
Centre question is missing..
FIFSInfo question is missing..
End Question not exist
Terminate Question not exist
```

---

## 7. Question Types

| Token | QType | Description |
|-------|-------|-------------|
| `*SR` | 1 | Single Response |
| `*MR` | 2 | Multi Response |
| `*OPEN` | 3 | Open Ended (alpha) |
| `*NUMBER` | 4 | Numeric |
| `*RANK` | 5 | Rank |
| `*IMAGE` | 6 | Image display |
| `*GRIDSR` | 7 | Grid Single Response |
| `*GRIDMR` | 8 | Grid Multi Response |
| `*MEDIA` | 9 | Media |
| `*RECORDING` | 10 | Audio recording |
| `*ALPHALIST` | 12 | Alphabetic list |
| `*NUMLIST` | 13 | Numeric list |
| `*DATE` | 14 | Date |
| `*TIME` | 15 | Time |
| `*TIMER` | 34 | Timer, display only: countdown of `*DELAY n` seconds locks Next (see §8) |
| `*CAPTUREIMAGE` | 16 | Camera capture (image) |
| `*CAPTUREVIDEO` | 11 | Camera capture (video) |
| `*NUMLISTTOTAL` | 17 | Numeric list with total |
| `*AUTOCOMPLETE` | 22 | Autocomplete |
| `*AUTOCOMPLETEANS` | 23 | Autocomplete answer |
| `*DROPDOWN` | 24 | Dropdown |
| `*DRAGDROP` | 26 | Drag and drop |
| `*GRIDNUM` | 27 | Grid numeric |
| `*GRIDALPHA` | 28 | Grid text |
| `*GRIDHYBRID` | 29 | Grid with a text, number or single-response column per grid-list attribute (see §17a) |
| `*SCALE7` | 32 | 7-point scale |
| `*MAXDIFF` | 40 | MaxDiff |
| `*GPS` | 41 | GPS location |
| `*FORM` | 48 | Form (multi-field) |
| `*IMGLIST` | 21 | Image list, display only: attribute list like `*SR`/`*MR`, each attribute `*PICT "file"` |
| `*INFO` | 49 | Info/display only |
| `*END` | 50 | End of interview |
| `*TERMINATE` | 51 | Terminate interview |
| `*FIFS` | 60 | FI/FS question |
| `*SCALE10` | 61 | 10-point scale |

---

## 8. Question Properties

| Property | Effect |
|----------|--------|
| `*RANDOM` | HasRandomAttrib = "2" |
| `*ROT` | HasRandomAttrib = "1" (rotate options) |
| `*QROT` | HasRandomQntr = "1" |
| `*GROUPROT n` | HasMessageLogic = n (n must be numeric) |
| `*FONTSIZE n` | WrittenOEInPaper = n (numeric) |
| `*MIN n` | NoOfResponseMin = n (numeric) |
| `*MAX n` | NoOfResponseMax = n (numeric) |
| `*OPTIONAL` | NoOfResponseMin = "0" — makes a `*CAPTUREIMAGE` / `*CAPTUREVIDEO` question optional (see below) |
| `*MAXTIME n` | NumberOfColumn = n — maximum video length in minutes for `*CAPTUREVIDEO` (see below) |
| `*COLUMN n` | NumberOfColumn = n (numeric) |
| `*HORIZONTAL` | NumberOfColumn = "2" |
| `*IMGADJBY n` | HasMediaPath = n (numeric) |
| `*IMGSIZE n` | HasMediaPath = n (numeric) |
| `*JUMPFOR n` | ResumeQntrJump = n (numeric) |
| `*BLOCK n` | ResumeQntrJump = n (numeric) |
| `*DUMMY1` | HasAutoResponse = "1" |
| `*DUMMY2` | HasAutoResponse = "2" |
| `*DELAY n` | ShowInReport = n (numeric) — seconds before Next unlocks |
| `*NOBACKBTN` | DisplayBackButton = "1" |
| `*NONEXTBTN` | DisplayNextButton = "1" |
| `*EXTCAMERA` | ForceToTakeOE = "1" |
| `*INRLD` | ForceToTakeOE = "1" |
| `*ADDRESS1`–`*ADDRESS4` | DisplayJumpButton = "1"–"4" |
| `*SHOWASFORM` | NumberOfColumn = "3" |
| `*DIRIMAGE` | WrittenOEInPaper = "1" |
| `*SHOWASNUMTEXT` | WrittenOEInPaper = "1" |
| `*PICT "file"` | FilePath = "file" |
| `*VIDEO "file"` | FilePath = "file" |

### *OPTIONAL (capture image / video)

```
*QUESTION Q16 *CAPTUREIMAGE *OPTIONAL
Q16. Take a photo of the shop front
```

- Only for `*CAPTUREIMAGE` (QType 16) and `*CAPTUREVIDEO` (QType 11); can be written anywhere on the question line.
  - Error: `"Question : QId  *OPTIONAL can only be used with *CAPTUREIMAGE or *CAPTUREVIDEO"`
- Writes `T_Question.NoOfResponseMin = "0"`. With nothing captured, the app offers *Capture now* / *Continue*; *Continue* saves the answer `Null` (test it with `ValueOf[Q16]=Null`).
- Cannot be combined with `*MIN n` (n > 0). `*MAX n` still sets the file limit in gallery mode (`*DIRIMAGE`).
  - Error: `"*OPTIONAL cannot be combined with *MIN n"`
- The older form `*MIN 0` still works and means the same.

### *MAXTIME (capture video length)

```
*QUESTION Q11 *CAPTUREVIDEO *MAXTIME 2.5
Q11. Record a short video of the shelf
```

- Maximum video length in **minutes**; whole or decimal (`2`, `2.5`), must be greater than 0.
  - Error: `"*MAXTIME must be a positive number of minutes (e.g. 2 or 2.5) x"`
- Only for `*CAPTUREVIDEO` (QType 11); can be written anywhere on the question line.
  - Error: `"Question : QId  *MAXTIME can only be used with *CAPTUREVIDEO"`
- Written to `T_Question.NumberOfColumn` exactly as typed; the Android app reads it from there.
- Cannot be combined with `*COLUMN`, `*HORIZONTAL`, `*SHOWASFORM` etc., which also write NumberOfColumn.
  - Error: `"*MAXTIME cannot be combined with *COLUMN (or another layout keyword), both use NumberOfColumn"`
- Without `*MAXTIME`, NumberOfColumn stays empty for a capture video question, as before.
- Like `*MAX`, it is not allowed on `@LANGUAGE` question lines.

### *TIMER (countdown before Next)

```
*QUESTION Q5 *TIMER *DELAY 45 *PICT "card.png"
Q5. Please look at the card until the timer ends.
```

- `*DELAY n` is the countdown in **seconds**, written to `T_Question.ShowInReport`.
  - Missing: `"Warning : Question QId : *TIMER has no *DELAY n (seconds), the app uses 30 seconds"` (does not stop the build)
  - 0 or too large: `"*DELAY for *TIMER must be a positive number of seconds n"`
- No attributes. Error: `"*TIMER question should not have attributes"`
- `*VIDEO` and `*NONEXTBTN` cannot be used with it (errors); `*PICT` can.
- A question type only. On a `*FORM` attribute: `"*TIMER is a question type, it cannot be used on an attribute"`
- In the parser `*TIMER` must be tested before `*TIME`, which also matches it.
- The app saves `Null`. Needs Android app 1.1.0.0 or later.

---

## 9. *DKCS Property Rules

Adds a "Don't Know / Can't Say" option to a question.

### Syntax
```
*DKCS "Label" "Code"
```

- Split by `"` must yield exactly **5 parts**: `['*DKCS ', 'Label', ' ', 'Code', '']`
- Label must **not** be empty
- Code must be numeric: `^\d+$`

Creates 2 predefined attributes:
1. `AttributeValue="1"`, `MinValue="5"` (the "none" marker)
2. `AttributeValue=Code`, `AttributeEnglish=Label`, `IsExclusive="1"`

---

## 10. *FIFS Property Rules

Attached to a question of QType 60.

Automatically creates **4 mandatory attributes**:

| # | Label | LinkId1 | ForceAndMsgOpt |
|---|-------|---------|---------------|
| 1 | FI Name | "3" (Alpha) | "11" (Mandatory) |
| 2 | FI Code | "3" | "11" |
| 3 | FS Name | "3" | "11" |
| 4 | FS Code | "3" | "11" |

---

## 11. *USELIST Rules

Attach an existing list to a question instead of defining attributes inline.

### Syntax
```
*USELIST "ListName"
```

- List name must exist in `dicListNameVsList` (previously defined `*LIST`)
- Error if not found: `"Invlaid use list name"`
- No additional attribute lines allowed after `*USELIST`

---

## 12. *USEGRIDLIST Rules

Attach a grid list to an attribute.

### Syntax
```
1:Label *USEGRIDLIST "GridListName"
```

- Split by space → exactly **2 parts**
- Grid list name in quotes: must match `^[a-zA-Z0-9]+$`
- Grid list must exist in `dicGridListForDupliCheck`
- Sets attribute `LinkId2 = GridListName`
- For **Form questions** (`*FORM`): attributes using `*SR`, `*MR`, `*DROPDOWN`, or `*AUTOCOMPLETE` **must** have `*USEGRIDLIST`
  - Error: `"USEGRIDLIST must be exist for Form attribute"`

---

## 13. *IF / *INCLUDE / *EXCLUDE Rules

### *IF (Conditional Logic)

```
*QUESTION QId *SR *IF [condition]
```

- Condition is extracted between `[` and `]`
- Validated by `CheckLogicalExp` class
- **MOBILENUMBER special case**: If condition contains `MOBILENUMBER`, the `[` character must appear exactly once
  - Error: `"Incorrect expression [ must be exist at least one"`

### *INCLUDE / *EXCLUDE

```
*QUESTION QId *MR *INCLUDE [PreviousQId]
*QUESTION QId *MR *EXCLUDE [PreviousQId]
```

- `[PreviousQId]` must match `^[a-zA-Z0-9]+$`
- Referenced QId must already exist in the script (already-processed questions)
- Error if not found: `"Invalid QId : X"`

### DateDiffOf[a,b] (days between two dates)

`DateDiffOf[a,b]` = days of date `a` minus date `b` (dd/MM/yyyy answers; can be negative).
`a` and `b` are `Qx`, `Qx.n` or a grid cell `Qx.row.column` of questions defined before.

```
*QUESTION C1 *SR *IF [DateDiffOf[D2,D1]>30]           show only if D2 is more than 30 days after D1
*IF [DateDiffOf[D2,D1]<0] *MSG "Use date is before purchase"
*IF [DateDiffOf[D2,D1]>365] *GOTO FN

*QUESTION DIFF *NUMBER *DUMMY2
Days between purchase and use
*INCLUDE DIFF DateDiffOf[D2,D1]                       hidden variable = the day count
*IF [D1!=Null] *INCLUDE DIFF DateDiffOf[DG.1.2,DG.1.1]
```

- In an IF condition it is compared with a number (negative numbers allowed) — stored as written in `T_LogicTable.IfCondition`.
- `*INCLUDE Var DateDiffOf[a,b]` writes `T_LogicAuto.Then = Include[DateDiffOf[a,b]]`; the app stores nothing when either date is missing.
- Exactly two arguments, each `Qx`, `Qx.n` or `Qx.row.column` of an existing question (name matched in any case); not allowed with `*EXCLUDE`.
  - IF error: `"Invlaid Syntax DateDiffOf[...]..."`
  - INCLUDE error: `"Invalid DateDiffOf[...], use DateDiffOf[a,b] with two references (Qx, Qx.n or Qx.row.column) of questions defined before"`

### PanelInfoOf[QId,n] needs the panel sheet

`*INCLUDE Var PanelInfoOf[QId,n]` reads column `pdata n` of `T_PanelData` on the device, and that table is filled from the Excel sheet selected under "Panel Data (Optional)" in the Build Script window.

- If any line (outside `#` comments) uses `PanelInfoOf[` and no Excel file **and** worksheet are selected, the build fails. Checked in `PreparePanelData`, before the English pass, in any letter case, with or without `*IF`.
- Error, reported once on the first line that uses it: `"PanelInfoOf is used but no panel data Excel sheet is selected. Open Panel Data (Optional), select the Excel file and its worksheet, then build again"`
- It is a normal build error: the rest of the script is still checked and the build ends as BUILD FAILED.
- `RespPanelInfoOf[NAME|MOBILE|ADDRESS]` does not trigger it.
- The panel list (`*USELIST "Panel.Field"`) has its own error: `"Panel list used but no panel data file selected"`.

### TimeDiffOf[a,b] (time between two times)

`TimeDiffOf[a,b]` = time from `a` to `b` (answers as H:m, HH:mm or HH:mm:ss).

```
*IF [TimeDiffOf[S12a.1,S12b.1]>=2] *MSG "More than 2 hours in the aisle, please check"
*INCLUDE S12c TimeDiffOf[S12a.1,S12b.1]               hidden variable = time spent
*INCLUDE LOIInt TimeDiffOf[STTimeInt,EDTimeInt]
```

- Same reference rule as `DateDiffOf` (`CheckLogicalExp.IsValidDateDiffArgs`): exactly two references, each `Qx`, `Qx.n` or `Qx.row.column`, of questions defined **before** the line. Checked in `*IF` (both sides of the operator) and in `*INCLUDE` / `*EXCLUDE`.
- In `*IF` the app compares **whole hours** (0 when `b` is before `a`); a missing or invalid time makes the comparison false.
- `*INCLUDE Var TimeDiffOf[a,b]` writes `T_LogicAuto.Then = Include[TimeDiffOf[a,b]]`; the app stores `m:ss`, or `h:mm:ss` from one hour, and nothing when a time is missing. An end before the start counts as after midnight.
- Errors:
  - IF error: `"Invlaid Syntax TimeDiffOf[...]..."`
  - INCLUDE error: `"Invalid TimeDiffOf[...], use TimeDiffOf[a,b] with two references (Qx, Qx.n or Qx.row.column) of questions defined before"`
- Before 2026-12-24 the `*INCLUDE` pattern took plain ids only and rejected a second id with more than one character after its first digit (`Q12`, `S12b1`); the `*IF` check looked at the first id only.

### HourOf[Now], DateOf[Today], DayOf[Today], TimeOf[Now] (device clock)

| Function | Value | `*IF` | `*INCLUDE` / `*EXCLUDE` |
|----------|-------|-------|--------------------------|
| `HourOf[Now]` | current hour, 0-23 (2 pm = 14) | yes | yes |
| `DateOf[Today]` | today as dd/MM/yyyy | yes | yes |
| `DayOf[Today]` | day of the week, 1-7 (Sunday = 1) | yes | yes |
| `TimeOf[Now]` | current time | no | yes |

```
*IF [HourOf[Now]<8] *MSG "Survey only available after 8 AM"
*IF [HourOf[Now]>=9&HourOf[Now]<18] *GOTO Q10
*INCLUDE HR HourOf[Now]                               hidden variable = the hour
```

- The argument is a keyword, not a QId: `Now` for `HourOf` and `TimeOf`, `Today` for `DateOf` and `DayOf` (any case). `HourOf[Q1]`, `HourOf[Today]` and `DateOf[Now]` are errors.
- In an IF condition the function must be on the **left** of the operator; the Android app does not evaluate it on the right (`Q5=HourOf[Now]` is an error). `TimeOf[Now]` in an IF condition is an error, because the app has it for `*INCLUDE` only.
  - IF error: `"Invlaid Syntax/Incorrect Qid HourOf[...]..."`
- `*INCLUDE Var HourOf[Now]` must be written exactly so (no spaces) and writes `T_LogicAuto.Then = Include[HourOf[Now]]`.
- `HourOf[Now]` needs the Android app after 1.1.0.2; an older app treats the comparison as false and includes nothing.
- `CheckLogicalExp` checks a condition against a copy of the question list, so its keywords `Interview` and `User` (for `TypeOf[Interview]`, `UserIdOf[Interview]`) are not accepted as question ids on other lines.

---

## 14. *REPEAT / *ENDREPEAT Block Rules

### Syntax
```
*REPEAT [source]
  *QUESTION ?R_QuestionSuffix *SR
  Question text ?R
  1:Option1
  2:Option2
*ENDREPEAT
```

### Source Types

**1. Numeric range:**
```
*REPEAT [1 TO 5]
```
- Format: `^\d+ TO \d+$` (case-insensitive)
- Start must be **less than** end (error if start >= end)
- Generates integers from start to end (inclusive)

**2. Question reference:**
```
*REPEAT [PreviousQId]
```
- QId must exist in `dicQidVsAttributeList`
- Iterates over each attribute value; stops at an attribute whose label contains "None"

### Variable Substitution
- `?R` is the placeholder — replaced with the current iteration value
- All generated QIds are pre-registered before parsing to allow cross-iteration `*IF` references

### Validation
- Every `*REPEAT` must be closed with `*ENDREPEAT`
- Error if not closed: `"*REPEAT block not closed with *ENDREPEAT"`
- Error for invalid source syntax: `"*REPEAT syntax invalid — missing [source]"`

---

## 15. *STARTREC / *ENDREC (Recording) Rules

### Syntax
```
*STARTREC "RecordingName"
  ... questions inside recording ...
*ENDREC
```

### Validation
- `*STARTREC`: Split by `"` must yield exactly **3 parts** → name is `parts[1]`
  - Error: `"Invlaid Syntax"` if not 3 parts
- `*ENDREC`: Trimmed string must be exactly **7 characters** (i.e. `*ENDREC` and nothing else)
  - Error: `"Invlaid Syntax"` if extra content follows

---

## 16. {QId} / {QId.N} Inline Reference Validation

Question text may reference another question's answer using curly braces.

### Supported Formats
- `{QId}` — reference the full answer of QId
- `{QId.N}` — reference attribute N of QId

### Validation Rules
- Pattern: `\{([^}]+)\}` (all `{...}` occurrences in question text)
- The QId part (everything before the first `.` if present) must be in `_globalQIds` (all registered question IDs up to that point in the script)
- **Exact match** → OK
- **Case-insensitive match** → WARNING: `"case mismatch, defined as '{matched}'"`
- **No match** → ERROR: `"QId 'X' is not defined"`

---

## 17. Form Question (*FORM) Rules

- Every attribute in a `*FORM` question must have a **type** property:
  - `*SR`, `*MR`, `*ALPHA`, `*NUMBER`, `*DROPDOWN`, `*AUTOCOMPLETE`
- Attributes using `*SR`, `*MR`, `*DROPDOWN`, or `*AUTOCOMPLETE` **must also** have `*USEGRIDLIST`
  - Error: `"USEGRIDLIST must be exist for Form attribute"`
- A `*FORM` question with zero attributes → Error: `"QId - Form Question has no attribute"`
- `*FORM *DELAY n` shows a countdown of n **seconds** (`T_Question.ShowInReport`) above the fields and locks Next until it ends. Optional: without it there is no countdown and no warning. Needs the Android app after 1.1.0.0.
  - 0 or too large: `"*DELAY for *FORM must be a positive number of seconds n"`
  - With `*NONEXTBTN`: `"*NONEXTBTN cannot be used with *FORM *DELAY, Next is needed after the countdown"`
  - On a field: `"*DELAY cannot be used on a Form attribute, put it on the *QUESTION line"`

---

## 17a. Grid Hybrid Question (*GRIDHYBRID, QType 29) Rules

```
*GRIDLIST "ShopType"
1:Supermarket
2:Grocery
3:Online

*GRIDLIST "PurchaseInfo"
1:Brand name *ALPHA
2:Quantity (kg) *NUMBER *MIN 0 *MAX 500
3:Shop name *ALPHA *MANDATORY
4:Shop type *SR *USEGRIDLIST "ShopType"

*QUESTION Q20 *GRIDHYBRID *USEGRIDLIST "PurchaseInfo"
Q20. For each item, tell me brand, quantity, shop and shop type
1:Rice *MANDATORY
2:Lentil
3:Edible oil *PICT "oil.png"
```

- Rows (question attributes, or `*USELIST` items) are stored like `*GRIDNUM` / `*GRIDALPHA`: `T_OptAttribute.LinkId1 = "29"`, `LinkId2 = grid list name`.
- Row `*PICT` for QType 27/28/29 goes to `T_OptAttribute.Comments` (the app reads the row image there); `ForceAndMsgOpt` only means mandatory (11).
- Columns (grid-list attributes) carry the cell type in `T_GridInfo.TakeOpenended`: `"3"` = text, `"4"` = number (validated with the column's `MinValue` / `MaxValue`), `"5"` = single response.
- A single-response column's options are the `*GRIDLIST` named in `IsExclusive`; the app shows them as a dropdown and saves the option code.
- Every column of a `*GRIDHYBRID` grid list must have `*NUMBER`, `*ALPHA` or `*SR`
  - Error: `"Question : QId  GRIDHYBRID grid list "X" attribute N (Label) must have *NUMBER, *ALPHA or *SR"`
- The option list of an `*SR` column must exist (defined before the question) and have items
  - Error: `"Question : QId  grid list "X" attribute N : *SR option list "L" does not exist (define it before the question)"`
- A grid list with `*NUMBER` / `*ALPHA` / `*SR` columns can only be used by `*GRIDHYBRID` questions (for QType 7/8 the app treats any TakeOpenended value as "ask for open-ended")
  - Error: `"Question : QId  grid list "X" has *NUMBER/*ALPHA/*SR attributes, which can only be used by *GRIDHYBRID questions"`
- `*SHOWASCARD` (or `*COLUMN 4`) is not supported — use the table layout or `*SHOWASFORM`
- A `*GRIDHYBRID` question must have at least one row
- Answers: one `T_RespAnswer` record per filled cell — `QId_<row>`, `rOrderTag` = column code, `Response` = value (option code for `*SR` cells).
- `T_QType` row (from `QType.ini`): `29  GridNumberString  1  1  29  3` (ResponseType 3 = grid, so data download builds `QId_row_col` columns).

---

## 18. Post-Build (checkScript) Validation

Runs after all questions are parsed.

| Check | Error |
|-------|-------|
| `*FORM` question has no attributes | `"QId - Form Question has no attribute"` |
| `*FIFS` question: attributes missing `LinkId1` | `"Invalid attribute properties, Form Question must have qtype"` |
| `*FIFS` question: attributes with LinkId1 1 or 2 missing `LinkId2` | Same error |
| `*SR` or `*MR` question: attribute has `LinkId1` or `LinkId2` | `"Attribute properties should not exist"` |

---

## 19. Language Cross-Check Rules

Called via `checkEnglishBengaliScript()` for each language section.

For **every English question** (excluding `DUMMY1`/`DUMMY2` auto-responses):
- The same QId must exist in the language section
  - Error: `"QId not exit in Language X"`
- Number of attributes must **exactly match** the English count
  - Error: `"QId Number of attributes are not same X"`
- Each attribute value must match
  - Error: `"QId : Attribute not matched in Language X"`

For **grid lists**:
- Same count as English required
- Same attribute values required

---

## 20. All Valid Script Keywords

**Question type tokens:**
`QUESTION, SR, MR, ALPHA, NUMBER, RANK, IMAGE, GRIDSR, GRIDMR, GRIDNUM, GRIDALPHA, GRIDHYBRID, MEDIA, ALPHALIST, NUMLIST, DATE, TIME, TIMER, CAPTUREIMAGE, NUMLISTTOTAL, AUTOCOMPLETE, AUTOCOMPLETELIST, AUTOCOMPLETEANS, DROPDOWN, DROPDOWNLIST, DRAGDROP, FORM, INFO, MAXDIFF, GPS, RECORDING, SCALE7, SCALE10, FIFS, END, TERMINATE`

**Property / constraint tokens:**
`IF, RANDOM, ROT, QROT, FROT, GROUPROT, BLOCK, GRANDOM, GROT, OTPGROUPROT, OTPROTGROUP, OTPROTGROUPROT, MIN, MAX, MANDATORY, COLUMN, INCLUDE, INCLUDEBYORDER, EXCLUDE, FILTER, GOTO, DELAY, EXCEPT, FONTSIZE, IMGADJBY, LAT, LON, COMPVAL`

**List / structure tokens:**
`LIST, USELIST, GRIDLIST, USEGRIDLIST, OPEN, NMUL, NOCON, DKCS, REPEAT, ENDREPEAT, STARTREC, ENDREC, NOBACKBTN, NONEXTBTN, SHOWASFORM, DIRIMAGE, SHOWASNUMTEXT, INRLD, QLABEL, IDOF, EXTCAMERA, ADDRESS1, ADDRESS2, ADDRESS3, ADDRESS4, PICT, VIDEO, TAKEONLYONE, DUMMY1, DUMMY2, HORIZONTAL, JUMPFOR`

---

## 21. Build Success Condition

A build is **successful** only if `BuildResult.txt` is **empty** after all processing. If empty:
- The text `"Build successful..."` is written to the file
- `prepareScriptDB()` is called to generate the SQLite database
- Translation update methods are called for each language present

If any errors were written to `BuildResult.txt`, the database is **not** generated.
