CREATE PROCEDURE InsProcs.insSystemSetting
(
  @SystemSettingID int OUTPUT,
  @SystemSetting varchar(50)
)
AS

-- Insert statement
INSERT INTO SystemSettings
(
  SystemSetting
)
VALUES
(
  @SystemSetting
)
SET @SystemSettingID = SCOPE_IDENTITY()


RETURN