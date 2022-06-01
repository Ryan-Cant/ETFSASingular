BEGIN TRANSACTION

INSERT INTO SystemSettingValues (SystemSettingID, PropertyName, PropertyValue)
VALUES(1, 'SellFeeNominatedInstrument', 'SHARECASHZAR')


INSERT INTO SystemSettingValues (SystemSettingID, PropertyName, PropertyValue)
VALUES(1, 'SellFeeFundingStrategy', 3)

SELECT TOP 2 * FROM SystemSettingValues
ORDER BY 1 DESC

ROLLBACK