CREATE PROCEDURE [GetProcs].[getSystemSettingValueList]
(
	@SystemSetting Varchar(50) = ''
)
AS

SELECT ssv.SystemSettingValueID, ssv.SystemSettingID, ssv.PropertyName, ssv.PropertyValue, ssv.PropertyBytes
FROM SystemSettingValues ssv 
INNER JOIN SystemSettings ss ON ss.SystemSettingID = ssv.SystemSettingID
WHERE (@SystemSetting = '' OR SystemSetting = @SystemSetting)



RETURN