Project Name : Timer Test
Project Code : 9902
Script Version : 1.0.0.1
Script Name : TIMEROK
Scripted By : Timer test
# *TIMER (QType 34) - every question here must build.
# Expected: Build successful, one warning (T3 has no *DELAY).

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

# QType 34, ShowInReport 45, FilePath card.png
*QUESTION T1 *TIMER *DELAY 45 *PICT "card.png"
T1. Please look at the card until the timer ends.

# *DELAY before the type, with a condition: QType 34, ShowInReport 8
*QUESTION T2 *DELAY 8 *TIMER *IF [Centre=1]
T2. Please read the text until the timer ends.

# No *DELAY: warning, ShowInReport empty (the app uses 30 seconds)
*QUESTION T3 *TIMER
T3. Please wait.

# *TIME must still be QType 15
*QUESTION T4 *TIME
T4. What time is it?

# *IMAGE with *DELAY must be unchanged: QType 6, ShowInReport 10
*QUESTION T5 *IMAGE *PICT "card.png" *DELAY 10
T5. Look at the picture.

# Form with a time field: LinkId1 15
*QUESTION T6 *FORM
T6. Visit details
1:Visit time *TIME
2:Shop name *ALPHA

# Second parser (*REPEAT): TR1 and TR2 are QType 34, ShowInReport 5
*REPEAT [1 TO 2]
*QUESTION TR?R *TIMER *DELAY 5
TR?R. Card ?R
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

*QUESTION T1
T1. Please look at the card until the timer ends. (L1)

*QUESTION T2
T2. Please read the text until the timer ends. (L1)

*QUESTION T3
T3. Please wait. (L1)

*QUESTION T4
T4. What time is it? (L1)

*QUESTION T5
T5. Look at the picture. (L1)

*QUESTION T6
T6. Visit details (L1)
1:Visit time (L1)
2:Shop name (L1)

*REPEAT [1 TO 2]
*QUESTION TR?R
TR?R. Card ?R (L1)
*ENDREPEAT

*QUESTION FN
Interview has been completed successfully. (L1)

*QUESTION TN
Interview has been Terminated. (L1)

*END
