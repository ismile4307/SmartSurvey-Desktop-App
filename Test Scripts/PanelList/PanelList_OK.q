#####################################################
Project Name : Panel List Test
Project Code : 9901
Script Version : 1.0.0.1
Script Name : PANELOK
Scripted By : Panel list test
#####################################################
# Panel list test - every question here must build without errors.
# Panel Excel : PanelList_Test.xlsx, worksheet "Panel"   (see README.md)
# Shell DB    : SYSHELDB.db (T_PanelData with pdata1..pdata50)
#
# Sheet columns:  A Key | B OutletName | C Address | D Owner | E FRO | F Zone | G Type | H Area
# pdata number :          1              2           3         4       5        6        7

*QUESTION FIFSInfo *FIFS
Information Of FI and FS

*QUESTION Centre *SR
Centre
1:Dhaka
2:Chattogram

*QUESTION RespName *OPEN
Respondent name

*QUESTION RespMobile *OPEN
Respondent mobile number

*QUESTION QArea *SR
Select the area
1:North
2:South
3:East

# 1. One label field, filter by the interviewer (USER)
#    expected marker: LabelTakenFrom = 1      ExceptionalValue = 4:U
*QUESTION P1 *SR *INCLUDE [Panel,FRO,USER]
P1. Select the outlet (one label line, my outlets)
*USELIST "Panel.OutletName"

# 2. Three label fields, filter by an earlier QId
#    expected marker: LabelTakenFrom = 1.2.3  ExceptionalValue = 7:Q:QArea
*QUESTION P2 *SR *INCLUDE [Panel,Area,QArea]
P2. Select the outlet (three label lines, outlets of the selected area)
*USELIST "Panel.OutletName.Address.Owner"

# 3. Filter by fixed text
#    expected marker: LabelTakenFrom = 1.2    ExceptionalValue = 6:V:Grocery
*QUESTION P3 *SR *INCLUDE [Panel,Type,Grocery]
P3. Select the grocery outlet
*USELIST "Panel.OutletName.Address"

# 4. Two conditions (both must match); field names typed in another case
#    expected marker: LabelTakenFrom = 1.3    ExceptionalValue = 4:U,7:Q:QArea
*QUESTION P4 *SR *INCLUDE [Panel,fro,USER;AREA,QArea]
P4. Select the outlet (my outlets in the selected area)
*USELIST "Panel.outletname.OWNER"

# 5. No filter - allowed, with a warning in the build result
#    expected marker: LabelTakenFrom = 1      ExceptionalValue = (empty)
*QUESTION P5 *SR
P5. Select the outlet (all outlets)
*USELIST "Panel.OutletName"

# 6. Panel question inside a *REPEAT block
#    expected markers: PR1 -> 1.2 / 5:V:1      PR2 -> 1.2 / 5:V:2
*REPEAT [1 TO 2]
*QUESTION PR?R *SR *INCLUDE [Panel,Zone,?R]
PR?R. Select the outlet of zone ?R
*USELIST "Panel.OutletName.Address"
*ENDREPEAT

*QUESTION FN *END
Interview has been completed successfully.

*QUESTION TN *TERMINATE
Interview has been Terminated.

*END

@LANGUAGE "Bengali"

*QUESTION FIFSInfo
Information Of FI and FS (L1)
1:FI Name
2:FI Code
3:FS Name
4:FS Code

*QUESTION Centre
Centre (L1)
1:Dhaka (L1)
2:Chattogram (L1)

*QUESTION RespName
Respondent name (L1)

*QUESTION RespMobile
Respondent mobile number (L1)

*QUESTION QArea
Select the area (L1)
1:North (L1)
2:South (L1)
3:East (L1)

*QUESTION P1
P1. Select the outlet (L1)
*USELIST "Panel.OutletName"

*QUESTION P2
P2. Select the outlet (L1)
*USELIST "Panel.OutletName.Address.Owner"

*QUESTION P3
P3. Select the grocery outlet (L1)
*USELIST "Panel.OutletName.Address"

*QUESTION P4
P4. Select the outlet (L1)
*USELIST "Panel.outletname.OWNER"

*QUESTION P5
P5. Select the outlet (L1)
*USELIST "Panel.OutletName"

*REPEAT [1 TO 2]
*QUESTION PR?R
PR?R. Select the outlet of zone ?R (L1)
*USELIST "Panel.OutletName.Address"
*ENDREPEAT

*QUESTION FN
Interview has been completed successfully. (L1)

*QUESTION TN
Interview has been Terminated. (L1)

*END
