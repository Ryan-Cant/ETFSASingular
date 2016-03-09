
/*

EXEC [CmdProcs].[cmdCreateOTP] 113, '1234', 10

SELECT *
FROM Investors

	
*/
CREATE PROCEDURE [CmdProcs].[cmdCreateOTP]
(
	@InvestorID Int,
	@OTP VarChar(10),
	@MinutesToExpire Int = NULL
)
As

DECLARE @ExpiryDate as DateTime
SET @ExpiryDate = DATEADD(MINUTE, @MinutesToExpire, GetDate())

UPDATE Investors SET OTP = @OTP, OTPExpiryDate = @ExpiryDate
WHERE InvestorID = @InvestorID