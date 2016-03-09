CREATE PROCEDURE [UpdProcs].[updSystemSettingValue]
(
  @SystemSettingValueID int,
  @SystemSettingID int,
  @PropertyName varchar(50),
  @PropertyValue sql_variant,
  @PropertyBytes varBinary(Max)
)
AS

-- Update statement
UPDATE SystemSettingValues
SET
  SystemSettingID = @SystemSettingID,
  PropertyName = @PropertyName,
  PropertyValue = @PropertyValue,
  PropertyBytes = @PropertyBytes
WHERE SystemSettingValueID = @SystemSettingValueID


RETURN