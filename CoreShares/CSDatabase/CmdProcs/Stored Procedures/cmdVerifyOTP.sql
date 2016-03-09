
/*

EXEC [CmdProcs].[cmdVerifyOTP] 113, 1234

SELECT OTP, OTPExpiryDate, GetDate()
FROM Investors
WHERE InvestorID = 113

*/
CREATE PROCEDURE [CmdProcs].[cmdVerifyOTP]
(
	@InvestorID Int,
	@OTP VarChar(10)
)
As

DECLARE @IsAuthenticated Bit = 0

SELECT @IsAuthenticated = 1
FROM Investors 
WHERE InvestorID = @InvestorID
	AND OTPExpiryDate >= GetDate()
	AND ISNULL(OTP,'') <> ''
	AND OTP = @OTP

IF @IsAuthenticated = 1
BEGIN
	UPDATE Investors SET OTP = '' WHERE InvestorID = @InvestorID 
END

SELECT @IsAuthenticated