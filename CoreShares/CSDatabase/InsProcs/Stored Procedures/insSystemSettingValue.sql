CREATE PROCEDURE [InsProcs].[insSystemSettingValue]
(
  @SystemSettingValueID int OUTPUT,
  @SystemSettingID int,
  @PropertyName varchar(50),
  @PropertyValue sql_variant,
  @PropertyBytes varBinary(Max)
)
AS

-- Insert statement
INSERT INTO SystemSettingValues
(
  SystemSettingID,
  PropertyName,
  PropertyValue,
  PropertyBytes
)
VALUES
(
  @SystemSettingID,
  @PropertyName,
  @PropertyValue,
  @PropertyBytes
)
SET @SystemSettingValueID = SCOPE_IDENTITY()


RETURN