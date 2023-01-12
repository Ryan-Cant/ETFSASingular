BEGIN TRAN
	INSERT INTO SystemSettingValues (SystemSettingID, PropertyName, PropertyValue)
	VALUES(1, 'MaximumTradeValue', 150000)

	SELECT SystemSettingValueID, SystemSettingID, PropertyName, PropertyName 
	FROM SystemSettingValues
	WHERE SystemSettingValueID = SCOPE_IDENTITY()
ROLLBACK