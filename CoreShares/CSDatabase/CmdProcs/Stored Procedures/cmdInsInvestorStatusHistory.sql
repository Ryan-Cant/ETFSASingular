
/*
-- This proc will check if the investor's status has changed. If status has changed the proc will insert a new status history record.


SELECT *
FROM Investors

EXEC [CmdProcs].[cmdInsInvestorStatusHistory] 13

*/

CREATE PROCEDURE [CmdProcs].[cmdInsInvestorStatusHistory]
(
	@InvestorID Int
)
AS

--DECLARE @InvestorID int = NULL

--SET @InvestorID = Fn.GetInvestorID(@UserID) -- ISNULL((SELECT InvestorID FROM Investors WHERE @UserID = UserID),0)

DECLARE @OldInvestorStatusID Int

SELECT @OldInvestorStatusID = InvestorStatusID
FROM Investors
WHERE InvestorID = @InvestorID

DECLARE @InvestorStatusID Int
SELECT @InvestorStatusID = InvestorStatusID
FROM [Fn].[GetInvestorStatus](@InvestorID)

-- If the Investor Status changes, add a history record
IF ISNULL(@OldInvestorStatusID,0) <> ISNULL(@InvestorStatusID,0)
BEGIN
	UPDATE Investors
	SET InvestorStatusID = @InvestorStatusID
	WHERE InvestorID = @InvestorID

	INSERT INTO InvestorStatusHistory(InvestorID, InvestorStatusID, CreatedDate)
	VALUES (@InvestorID, @InvestorStatusID, GetDate())
END