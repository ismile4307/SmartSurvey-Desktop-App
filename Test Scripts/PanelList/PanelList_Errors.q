#####################################################
Project Name : Panel List Error Test
Project Code : 9902
Script Version : 1.0.0.1
Script Name : PANELERR
Scripted By : Panel list test
#####################################################
# Panel list test - every case below must give a build error. No database is built.
# Panel Excel : PanelList_Test.xlsx, worksheet "Panel"   (see README.md)
# Run it a second time with NO panel Excel selected: the first error must then be
#   "Panel list used but no panel data file selected"
# and E2 / E4 (unknown field) are not reported, because there is no sheet to check against.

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

# E1. Reserved list name
#     -> List name "Panel" is reserved for the panel list, use another list name
*LIST "Panel"
1:One
2:Two

# E2. Unknown label field
#     -> Unknown panel field : ShopName
*QUESTION E2 *SR *INCLUDE [Panel,FRO,USER]
E2. Unknown label field
*USELIST "Panel.ShopName"

# E3. Type is not *SR
#     -> Panel list can only be used with a *SR question
*QUESTION E3 *MR *INCLUDE [Panel,FRO,USER]
E3. Not a single response question
*USELIST "Panel.OutletName"

# E4. Unknown filter field
#     -> Unknown panel field : Region
*QUESTION E4 *SR *INCLUDE [Panel,Region,USER]
E4. Unknown filter field
*USELIST "Panel.OutletName"

# E5. Attribute line after the panel list
#     -> No attribute line is allowed after *USELIST "Panel..." : 99:Outlet closed
*QUESTION E5 *SR *INCLUDE [Panel,FRO,USER]
E5. Extra attribute line
*USELIST "Panel.OutletName"
99:Outlet closed

# E6. Space inside the brackets
#     -> Syntax for *INCLUDE [Panel,Field,Value] is invalid, no space is allowed inside the brackets
*QUESTION E6 *SR *INCLUDE [Panel,FRO, USER]
E6. Space inside the brackets
*USELIST "Panel.OutletName"

# E7. Panel filter without a panel list
#     -> *INCLUDE [Panel,...] needs a *USELIST "Panel.<field>" line on the same question
*QUESTION E7 *SR *INCLUDE [Panel,FRO,USER]
E7. Panel filter, normal options
1:Yes
2:No

# E8. Normal *INCLUDE [QId] on a panel question
#     -> Panel list cannot be combined with *INCLUDE / *EXCLUDE / *INCLUDEBYORDER [QId], use *INCLUDE [Panel,Field,Value]
*QUESTION E8 *SR *INCLUDE [QArea]
E8. Normal include with a panel list
*USELIST "Panel.OutletName"

# E9. No field after Panel.
#     -> Panel list needs at least one field, e.g. *USELIST "Panel.OutletName"
*QUESTION E9 *SR
E9. No label field
*USELIST "Panel"

# E10. Filter value with a character that is not allowed
#     -> Invalid panel filter value "A/B", use USER, an earlier QId or fixed text (letters, digits, _ - . only)
*QUESTION E10 *SR *INCLUDE [Panel,Type,A/B]
E10. Bad fixed text
*USELIST "Panel.OutletName"

# E11. Condition without a value
#     -> Invalid panel condition "FRO", use Field,Value
*QUESTION E11 *SR *INCLUDE [Panel,FRO]
E11. Condition without a value
*USELIST "Panel.OutletName"

*QUESTION FN *END
Interview has been completed successfully.

*QUESTION TN *TERMINATE
Interview has been Terminated.

*END
