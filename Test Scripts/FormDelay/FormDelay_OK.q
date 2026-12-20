Project Name : Form Delay Test
Project Code : 9903
Script Version : 1.0.0.1
Script Name : FDELAYOK
Scripted By : Form delay test
# *FORM *DELAY n (QType 48, seconds in ShowInReport) - every question here must build without a warning.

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

# QType 48, ShowInReport 45
*QUESTION F1 *FORM *DELAY 45
F1. Please fill in the details.
1:Name *ALPHA
2:Visit time *TIME

# *DELAY before the type, with a condition: ShowInReport 8
*QUESTION F2 *DELAY 8 *FORM *IF [Centre=1]
F2. Please fill in the details.
1:Name *ALPHA
2:Visit time *TIME

# No *DELAY: ShowInReport empty, no countdown, no warning
*QUESTION F3 *FORM
F3. Please fill in the details.
1:Name *ALPHA
2:Visit time *TIME

# No *DELAY: *NONEXTBTN stays allowed, as before
*QUESTION F4 *FORM *NONEXTBTN
F4. Please fill in the details.
1:Name *ALPHA
2:Visit time *TIME

# Second parser (*REPEAT): FR1 and FR2 have ShowInReport 5
*REPEAT [1 TO 2]
*QUESTION FR?R *FORM *DELAY 5
FR?R. Please fill in the details.
1:Name *ALPHA
2:Visit time *TIME

*ENDREPEAT

*QUESTION FN *END
Interview has been completed successfully.

*QUESTION TN *TERMINATE
Interview has been Terminated.

*END
