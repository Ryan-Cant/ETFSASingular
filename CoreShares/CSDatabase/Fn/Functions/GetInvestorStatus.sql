/*

-- This function will identify the progress through the 8 step sign on process, by verfifying which details have been updated.
-- If nay of these details are changed after the sign up process is complete, the investor's status may move back to an old status.
-- Investor Statuses:					
--		1 - Email Confirmed
--		2 - Investor Type Selected
--		3 - OTP Method Defined
--		4 - Account Type Selected
--		5 - All Mandates Signed
--		6 - FICA Pending
--		7 - FICA Failed
--		8 - FICA Verified
--		9 - Ready To Invest


SELECT *
FROM [Fn].[GetInvestorStatus] (92)


*/
CREATE FUNCTION [Fn].[GetInvestorStatus]
(
	@InvestorID int = NULL
)
RETURNS TABLE 
AS

RETURN 

/*

SELECT *
FROM [Fn].[GetInvestorStatus] (NULL)


*/


SELECT i.InvestorID, --OTPMethod, CellNo, IDNo, i.InvestorTypeID, FicaVerified, ReadyToInvest, MissingMandates, InvestorBankDetailID,
	CASE WHEN i.InvestorTypeID IS NULL THEN 1 
		ELSE CASE WHEN i.OTPMethod IS NULL THEN 2
			ELSE CASE WHEN p.MissingMandates IS NULL THEN 3 
				ELSE CASE WHEN p.MissingMandates <> 0 THEN 4
					ELSE CASE WHEN FicaSubmittedDate IS NULL THEN 5 -- Update this one
						ELSE CASE WHEN i.FicaVerified IS NULL THEN 6
							ELSE CASE WHEN i.FicaVerified = 0 THEN 7
									ELSE CASE WHEN ISNULL(i.ReadyToInvest,0) = 0 THEN 8
										ELSE
										 9
										End
								END
						END
					END
				END 
			END 
		END
	END AS InvestorStatusID
FROM Investors i
LEFT JOIN InvestorTypes it ON it.InvestorTypeID = i.InvestorTypeID
LEFT JOIN 
	(
		SELECT TOP 1 InvestorID, InvestorBankDetailID
		FROM InvestorBankDetails ibd
		WHERE OldInd = 0
			AND BankDetailAuthorisedDate IS NOT NULL
			AND (@InvestorID IS NULL OR @InvestorID = ibd.InvestorID)
	) ibd ON ibd.InvestorID = i.InvestorID
LEFT JOIN 
	(
		SELECT InvestorID, SUM(CASE WHEN TermsAcceptedDate IS NULL THEN 1 ELSE 0 END) AS MissingMandates
		FROM Portfolios p
		WHERE (@InvestorID IS NULL OR @InvestorID = p.InvestorID)
		GROUP BY InvestorID
	) p ON p.InvestorID = i.InvestorID
WHERE (@InvestorID IS NULL OR @InvestorID = i.InvestorID)