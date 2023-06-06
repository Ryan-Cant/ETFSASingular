
SELECT * FROM SystemSettingValues
WHERE SystemSettingID = 1

INSERT INTO SystemSettingValues (SystemSettingID, PropertyName, PropertyValue)
VALUES (1, 'InvestorDocumentsLocalLocation', 'C:\InvestorDocuments\In')

SELECT * FROM SystemSettingValues
WHERE SystemSettingID = 1