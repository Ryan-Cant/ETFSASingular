
SELECT * FROM SystemSettingValues
WHERE SystemSettingID = 1

INSERT INTO SystemSettingValues (SystemSettingID, PropertyName, PropertyValue)
VALUES (1, 'InvestorDocumentsLocalLocation', 'C:\InvestorDocuments\Incoming')

SELECT * FROM SystemSettingValues
WHERE SystemSettingID = 1