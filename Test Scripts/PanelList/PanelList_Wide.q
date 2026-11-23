#####################################################
Project Name : Panel List Wide Test
Project Code : 9903
Script Version : 1.0.0.1
Script Name : PANELWID
Scripted By : Panel list test
#####################################################
# Panel list test - 50 data columns.
# Panel Excel : PanelList_Test.xlsx
#   worksheet "Wide50" (columns B..AY = F1..F50) : builds; T_PanelData.pdata50 must hold v50 / w50
#   worksheet "Wide51" (columns B..AZ = F1..F51) : build error
#       Panel sheet column AZ (F51) is beyond the 50 data columns (B to AY) that T_PanelData stores
# expected marker for W1: LabelTakenFrom = 1.50   ExceptionalValue = 49:V:v49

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

*QUESTION W1 *SR *INCLUDE [Panel,F49,v49]
W1. Select the record
*USELIST "Panel.F1.F50"

*QUESTION FN *END
Interview has been completed successfully.

*QUESTION TN *TERMINATE
Interview has been Terminated.

*END
