Project Name : Form Delay Test
Project Code : 9903
Script Version : 1.0.0.1
Script Name : FDELAYER
Scripted By : Form delay test
# *FORM *DELAY errors - every E question must be reported, no database is made.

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

# E1: 0 seconds
*QUESTION E1 *FORM *DELAY 0
E1. text
1:Name *ALPHA
2:Visit time *TIME

# E2: not a number
*QUESTION E2 *FORM *DELAY abc
E2. text
1:Name *ALPHA
2:Visit time *TIME

# E3: larger than the app can read
*QUESTION E3 *FORM *DELAY 99999999999
E3. text
1:Name *ALPHA
2:Visit time *TIME

# E4: *NONEXTBTN
*QUESTION E4 *FORM *DELAY 10 *NONEXTBTN
E4. text
1:Name *ALPHA
2:Visit time *TIME

# E5: *DELAY n on a field
*QUESTION E5 *FORM
E5. text
1:Name *ALPHA *DELAY 5
2:Visit time *TIME

# E6: *DELAY without a number on a field
*QUESTION E6 *FORM
E6. text
1:Name *ALPHA *DELAY
2:Visit time *TIME

# E7, E8: the same checks inside *REPEAT
*REPEAT [7 TO 8]
*QUESTION E?R *FORM *DELAY 0 *NONEXTBTN
E?R. text
1:Name *ALPHA *DELAY
2:Visit time *TIME

*ENDREPEAT

*QUESTION FN *END
Interview has been completed successfully.

*QUESTION TN *TERMINATE
Interview has been Terminated.

*END
