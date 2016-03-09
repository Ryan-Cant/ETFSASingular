
/*
 [RptProcs].[rptTradeReport] 1,1
*/
CREATE PROCEDURE [RptProcs].[rptTradeReport] 
(
 @TradeTypeID int = NULL,
 @InstrumentID int  = NULL


)
AS


SELECT i.FirstName +' '+i.Surname AS [Investor Name],i.IDNo AS [Investor ID Number], ins.Instrument,tt.TradeType, pm.PaymentMethod,tr.RequestDateTime,SubmittedDateTime, tr.NoOfUnits, Amount    
FROM TradeRequests tr
INNER JOIN PortFolios pf ON pf.PortfolioID = tr.PortfolioID
INNER JOIN Investors i ON i.InvestorID = pf.InvestorID
INNER JOIN Instruments ins  ON ins.InstrumentID = tr.InstrumentID
INNER JOIN TradeTypes tt ON tt.TradeTypeID = tr.TradeTypeID
LEFT JOIN PaymentMethods pm ON pm.PaymentMethodID = tr.PaymentMethodID
WHERE (@TradeTypeID IS NULL OR tr.TradeTypeID = @TradeTypeID)
AND (@InstrumentID IS NULL OR tr.InstrumentID = @InstrumentID)

select * from TradeTypes
select * from  Instruments