CREATE PROCEDURE [GetProcs].[getSystemSettingList]
(
	@SystemSetting Varchar(50) = ''
)
AS

SELECT SystemSettingID, SystemSetting
FROM SystemSettings
WHERE (@SystemSetting = '' OR SystemSetting = @SystemSetting)


	EXEC GetProcs.getSystemSettingValueList @SystemSetting

RETURN