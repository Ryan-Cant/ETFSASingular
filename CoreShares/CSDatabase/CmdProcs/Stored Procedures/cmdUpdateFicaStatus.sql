
/*
--
User 1: 'TIM_352CFB18-B6D2307F-72E34917'

SELECT *
FROM Investors WHERE UserID = 1

EXEC [CmdProcs].[cmdUpdateFicaStatus] 1, NULL, '', 'TIM_352CFB18-B6D2307F-72E34917'

SELECT *
FROM Investors WHERE UserID = 1

*/

CREATE PROCEDURE [CmdProcs].[cmdUpdateFicaStatus]
(
	@InvestorID Int,
	@FicaVerified Bit = NULL,
	@ErrorMessage Varchar(255) = '',
	@tim_id varchar(255) = ''
)
AS

--DECLARE @InvestorID int = NULL
--SET @InvestorID = Fn.GetInvestorID(@UserID)

DECLARE @OldInvestorStatusID Int

SELECT @OldInvestorStatusID = InvestorStatusID
FROM Investors
WHERE InvestorID = @InvestorID

UPDATE Investors 
SET FicaVerified = @FicaVerified, 
	FicaFailedReason = @ErrorMessage, 
	FicaSubmittedDate = GetDate(),
	tim_id = CASE WHEN ISNULL(tim_id,'') = '' THEN @tim_id ELSE tim_id END
WHERE InvestorID = @InvestorID

EXEC [CmdProcs].[cmdInsInvestorStatusHistory] @InvestorID