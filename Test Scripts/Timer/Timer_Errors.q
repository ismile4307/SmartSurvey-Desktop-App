Project Name : Timer Test
Project Code : 9902
Script Version : 1.0.0.1
Script Name : TIMERERR
Scripted By : Timer test
# *TIMER errors - every E question must be reported, no database is made.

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
*QUESTION E1 *TIMER *DELAY 0
E1. text

# E2: not a number
*QUESTION E2 *TIMER *DELAY abc
E2. text

# E3: larger than the app can read
*QUESTION E3 *TIMER *DELAY 99999999999
E3. text

# E4: attributes
*QUESTION E4 *TIMER *DELAY 5
E4. text
1:Yes
2:No

# E5: *VIDEO
*QUESTION E5 *TIMER *DELAY 5 *VIDEO "a.mp4"
E5. text

# E6: *NONEXTBTN
*QUESTION E6 *TIMER *DELAY 5 *NONEXTBTN
E6. text

# E7: *TIMER on a form attribute
*QUESTION E7 *FORM
E7. text
1:Wait *TIMER
2:Name *ALPHA

# E8, E9: the same checks inside *REPEAT
*REPEAT [8 TO 9]
*QUESTION E?R *TIMER *DELAY 0
E?R. text
*ENDREPEAT

*QUESTION FN *END
Interview has been completed successfully.

*QUESTION TN *TERMINATE
Interview has been Terminated.

*END
