BEGIN TRAN

SELECT * 
FROM ServerPrograms

INSERT INTO ServerPrograms (ServerProgramID, ServerProgram , Info, ActiveInd)
VALUES (11, 'Recurring Trade Request Discrepancy Checker', NULL, 0) 

SELECT * 
FROM ServerPrograms

ROLLBACK