

CREATE PROCEDURE InsProcs.insInvestorType
(
  @InvestorTypeID int OUTPUT,
  @InvestorType varchar(50)
)
AS

-- Insert statement
INSERT INTO InvestorTypes
(
  InvestorType
)
VALUES
(
  @InvestorType
)
SET @InvestorTypeID = SCOPE_IDENTITY()


RETURN