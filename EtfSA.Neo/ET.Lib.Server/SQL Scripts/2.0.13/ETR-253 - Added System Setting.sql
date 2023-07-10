USE EtfSA_Neo_Dev

BEGIN TRAN

SELECT * 
FROM SystemSettingValues
WHERE SystemSettingID = 2
ORDER BY 1 DESC

INSERT INTO SystemSettingValues (SystemSettingID, PropertyName, PropertyValue)
VALUES (2, 'AttachStatementsToStatementProgram', 1)

SELECT * 
FROM SystemSettingValues
WHERE SystemSettingID = 2
ORDER BY 1 DESC

ROLLBACK TRAN