# Panel list test scripts

Tests for the panel list of the Build Script form:

```
*QUESTION Outlet *SR *INCLUDE [Panel,FRO,USER]
Select the outlet
*USELIST "Panel.OutletName.Address.Owner"
```

Use the shell database `SYSHELDB.db` (the `SYSPNLDB*.db` shells only have `pdata1..pdata10`).
Build each script from a copy in a scratch folder: the tool writes `BuildResult.txt`, the script
database and a `temp` folder next to the `.q` file.

## Panel workbook `PanelList_Test.xlsx`

Column A is the key (`my_key`), column B is `pdata1`, C is `pdata2`, and so on.

### Worksheet `Panel` (valid)

| A Key | B OutletName | C Address | D Owner | E FRO | F Zone | G Type | H Area |
|---|---|---|---|---|---|---|---|
| 1001 | Rahim Store | 12 Lake Road | Rahim | FRO01 | 1 | Grocery | 1 |
| 1002 | Karim Traders | 5 Station Road | Karim | FRO01 | 2 | Pharmacy | 2 |
| 1003 | Maa Enterprise | 44 College Road | Salma | FRO02 | 1 | Grocery | 1 |
| 1004 | City Mart | 9 New Market | Jamal | FRO02 | 2 | Grocery | 2 |
| 1005 | Bismillah Store | 7 Bazar Road | Nasir | FRO03 | 1 | Grocery | 3 |

pdata numbers: OutletName 1, Address 2, Owner 3, FRO 4, Zone 5, Type 6, Area 7.

### Other worksheets

| Worksheet | Content | Used for |
|---|---|---|
| `BadKeys` | row 3 key 1001 again, row 4 key empty, row 5 key `A1004` | key errors |
| `BadHeader` | column C header `Outlet Address`, column I header `owner` (same as D) | header errors |
| `Wide50` | headers `F1..F50` in B..AY, keys 2001 and 2002, values `v1..v50` / `w1..w50` | 50 data columns stored |
| `Wide51` | headers `F1..F51` in B..AZ | column limit error |

## Runs and expected results

| # | Script | Worksheet | Expected |
|---|---|---|---|
| 1 | `PanelList_OK.q` | `Panel` | Build successful, one warning for P5, `Panel data inserted: 5 rows` |
| 2 | `PanelList_Errors.q` | `Panel` | 11 errors (E1 to E11, texts are in the script comments), no database |
| 3 | `PanelList_Errors.q` | none selected | `Panel list used but no panel data file selected`, no database |
| 4 | `PanelList_OK.q` | `BadKeys` | row 3 duplicate key, row 4 empty key, row 5 non-numeric key, no database |
| 5 | `PanelList_OK.q` | `BadHeader` | invalid header (column C), duplicate header (column I), `Unknown panel field : Address` |
| 6 | `PanelList_Wide.q` | `Wide50` | Build successful, marker `1.50` / `49:V:v49`, `pdata50` = `v50`, `w50` |
| 7 | `PanelList_Wide.q` | `Wide51` | `Panel sheet column AZ (F51) is beyond the 50 data columns ...`, no database |

### Run 1: what to check in `PANELOK.db`

`T_OptAttrbFilter` (rows with a QId; every second row is the tool's blank row):

| QId | InheritedQId | FilterType | ExceptionalValue | LabelTakenFrom | Case |
|---|---|---|---|---|---|
| P1 | PANEL | 6 | `4:U` | `1` | one label field, filter by USER |
| P2 | PANEL | 6 | `7:Q:QArea` | `1.2.3` | three label fields, filter by an earlier QId |
| P3 | PANEL | 6 | `6:V:Grocery` | `1.2` | filter by fixed text |
| P4 | PANEL | 6 | `4:U,7:Q:QArea` | `1.3` | two conditions, field names in another case |
| P5 | PANEL | 6 | (empty) | `1` | no filter (warning) |
| PR1 | PANEL | 6 | `5:V:1` | `1.2` | `*REPEAT` block |
| PR2 | PANEL | 6 | `5:V:2` | `1.2` | `*REPEAT` block |

```sql
SELECT QId, InheritedQId, FilterType, ExceptionalValue, LabelTakenFrom FROM T_OptAttrbFilter WHERE QId <> '';
SELECT COUNT(*) FROM T_OptAttribute WHERE QId IN ('P1','P2','P3','P4','P5','PR1','PR2');   -- must be 0
SELECT my_key, pdata1, pdata2, pdata3, pdata4, pdata5, pdata6, pdata7 FROM T_PanelData;     -- 5 rows, as the sheet
SELECT QId, QuestionBengali FROM T_Question WHERE QId LIKE 'P%';                            -- "(L1)" texts
```

All seven runs gave these results on 2026-11-23 (tool built from the working tree, driven by a
small test harness that fills the form and presses Execute).
