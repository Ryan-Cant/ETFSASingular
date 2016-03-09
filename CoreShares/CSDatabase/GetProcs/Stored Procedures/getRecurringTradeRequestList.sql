
CREATE PROCEDURE GetProcs.getRecurringTradeRequestList
AS

SET NOCOUNT ON

SELECT RecurringTradeRequestID, PortfolioID, DebitOrderFrequencyID, EscalationPercentage, DebitOrderDate, 
		StartDate, EndDate, SubmittedDateTime, CreatedDateTime, ModifiedDateTime
FROM RecurringTradeRequests


	EXEC GetProcs.getRecurringTradeRequestDetailList

RETURN