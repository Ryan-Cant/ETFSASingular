

CREATE PROCEDURE UpdProcs.updInvestorType
(
  @InvestorTypeID int,
  @InvestorType varchar(50)
)
AS

-- Update statement
UPDATE InvestorTypes
SET
  InvestorType = @InvestorType
WHERE InvestorTypeID = @InvestorTypeID


RETURN