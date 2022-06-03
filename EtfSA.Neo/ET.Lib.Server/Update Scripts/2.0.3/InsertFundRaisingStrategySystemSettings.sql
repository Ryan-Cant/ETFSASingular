BEGIN TRANSACTION

INSERT INTO SystemSettingValues (SystemSettingID, PropertyName, PropertyValue)
VALUES(1, 'SellFeeNominatedInstrument', '')


INSERT INTO SystemSettingValues (SystemSettingID, PropertyName, PropertyValue)
VALUES(1, 'SellFeeFundingStrategy', '')

SELECT TOP 2 * FROM SystemSettingValues
ORDER BY 1 DESC

ROLLBACK