/*
EXEC GetProcs.getSchedulerTradeRequestList @TradeTypeID=1,@UnsentOnly=1
*/
CREATE PROCEDURE [GetProcs].[getSchedulerTradeRequestList]
(
	@TradeTypeID INT = NULL,
	@UnsentOnly BIT = 1
)
AS
SELECT tr.PortfolioID, tr.InstrumentID, ins.Instrument, ins.InstrumentCode, pm.PaymentMethodID, pm.PaymentMethod, tt.TradeTypeID, tt.TradeType, 
	SUM(Amount) AS Amount, SUM(NoOfUnits) AS NoOfUnits, TaxFree, i.InvestorID, i.IDNo,
	CAST(CASE WHEN tr.Amount < 0 THEN 1 ELSE 0 END AS BIT) AS SellInd, ins.MoneyMarketInd, ibd.AccountNo
FROM TradeRequests tr
INNER JOIN TradeTypes tt ON tr.TradeTypeID = tt.TradeTypeID
INNER JOIN Portfolios p ON tr.PortfolioID = p.PortfolioID
INNER JOIN Instruments ins ON tr.InstrumentID = ins.InstrumentID
INNER JOIN PortfolioTypes pt ON pt.PortfolioTypeID = p.PortfolioTypeID
INNER JOIN Investors i ON i.InvestorID = p.InvestorID
LEFT JOIN PaymentMethods pm ON pm.PaymentMethodID = tr.PaymentMethodID
LEFT JOIN InvestorBankDetails ibd ON ibd.InvestorID = i.InvestorID
		AND ibd.OldInd = 0 AND ibd.BankDetailAuthorisedDate IS NOT NULL
WHERE (SubmittedDateTime IS NULL OR @UnsentOnly = 0)
	AND CancelledDateTime IS NULL
	AND (tr.TradeTypeID = @TradeTypeID OR @TradeTypeID IS NULL)
GROUP BY tr.PortfolioID, tr.InstrumentID, ins.Instrument, ins.InstrumentCode, TaxFree, i.InvestorID, i.IDNo, pm.PaymentMethodID, pm.PaymentMethod,
	CAST(CASE WHEN tr.Amount < 0 THEN 1 ELSE 0 END AS BIT), tt.TradeTypeID, tt.TradeType, ins.MoneyMarketInd, ibd.AccountNo

UNION ALL

SELECT rtr.PortfolioID, NULL AS InstrumentID, '' AS Instrument, '' AS InstrumentCode, pm.PaymentMethodID, pm.PaymentMethod, tt.TradeTypeID, tt.TradeType, 
	SUM(Amount) AS Amount, 0 AS NoOfUnits, TaxFree, i.InvestorID, i.IDNo,
	CAST(0 AS BIT) AS SellInd, CAST(0 AS BIT) AS MoneyMarketInd, ibd.AccountNo
FROM RecurringTradeRequests rtr
INNER JOIN Portfolios p ON rtr.PortfolioID = p.PortfolioID
INNER JOIN PortfolioTypes pt ON pt.PortfolioTypeID = p.PortfolioTypeID
INNER JOIN Investors i ON i.InvestorID = p.InvestorID
INNER JOIN PaymentMethods pm ON pm.PaymentMethodID = 3
INNER JOIN TradeTypes tt ON tt.TradeTypeID = 1
LEFT JOIN RecurringTradeRequestDetails rtrd ON rtr.RecurringTradeRequestID = rtrd.RecurringTradeRequestID
LEFT JOIN InvestorBankDetails ibd ON ibd.InvestorID = i.InvestorID
		AND ibd.OldInd = 0 AND ibd.BankDetailAuthorisedDate IS NOT NULL
WHERE (SubmittedDateTime IS NULL OR @UnsentOnly = 0)
	AND @TradeTypeID = 1
GROUP BY rtr.PortfolioID, pm.PaymentMethodID, pm.PaymentMethod, tt.TradeTypeID, tt.TradeType, TaxFree, i.InvestorID, i.IDNo, ibd.AccountNo

SELECT *, CAST(CASE WHEN tr.Amount < 0 THEN 1 ELSE 0 END AS BIT) AS SellInd
FROM TradeRequests tr
WHERE (SubmittedDateTime IS NULL OR @UnsentOnly = 0)
	AND CancelledDateTime IS NULL
	AND (tr.TradeTypeID = @TradeTypeID OR @TradeTypeID IS NULL)


SELECT rtrd.*, rtr.PortfolioID
FROM RecurringTradeRequests rtr
INNER JOIN RecurringTradeRequestDetails rtrd ON rtr.RecurringTradeRequestID = rtrd.RecurringTradeRequestID
WHERE (SubmittedDateTime IS NULL OR @UnsentOnly = 0)
	AND @TradeTypeID = 1