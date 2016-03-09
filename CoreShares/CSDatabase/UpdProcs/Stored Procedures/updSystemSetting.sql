CREATE PROCEDURE UpdProcs.updSystemSetting
(
  @SystemSettingID int,
  @SystemSetting varchar(50)
)
AS

-- Update statement
UPDATE SystemSettings
SET
  SystemSetting = @SystemSetting
WHERE SystemSettingID = @SystemSettingID


RETURN