BEGIN TRAN

SELECT * FROM InvestorTypes

UPDATE InvestorTypes 
SET InvestorType = 'Minor'
WHERE InvestorTypeID = 2;

IF NOT EXISTS (SELECT * FROM InvestorTypes WHERE InvestorTypeID = 3) 
BEGIN
	INSERT INTO InvestorTypes (InvestorType, WorkflowID) VALUES ('Company', '9da52464-0fa9-4a7d-8487-3409f26526ce')
END

IF NOT EXISTS (SELECT * FROM InvestorTypes WHERE InvestorTypeID = 4) 
BEGIN
	INSERT INTO InvestorTypes (InvestorType, WorkflowID) VALUES ('Trust', '9e5e03f1-cf22-40c3-bf4a-0de7b1945485');
END

IF NOT EXISTS (SELECT * FROM InvestorTypes WHERE InvestorTypeID = 5) 
BEGIN
	INSERT INTO InvestorTypes (InvestorType, WorkflowID) VALUES ('Club_Association_Stokvel', '9e03425f-cb4f-4dc6-8051-7cd92da30078');
END

IF NOT EXISTS (SELECT * FROM InvestorTypes WHERE InvestorTypeID = 6) 
BEGIN
	INSERT INTO InvestorTypes (InvestorType, WorkflowID) VALUES ('ClosedCorporation', '9e421245-ec88-4cc3-b489-309f2dd8f436');
END

SELECT * FROM InvestorTypes

ROLLBACK TRAN