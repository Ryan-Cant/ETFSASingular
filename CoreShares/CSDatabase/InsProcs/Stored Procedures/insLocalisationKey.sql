CREATE PROCEDURE [InsProcs].[insLocalisationKey]
(
  @LocalisationKeyID int OUTPUT,
  @Key varchar(100),
  @DefaultValue varchar(1024)
)
AS

-- Insert statement
INSERT INTO LocalisationKeys
(
  [Key],
  DefaultValue
)
VALUES
(
  @Key,
  @DefaultValue
)
SET @LocalisationKeyID = SCOPE_IDENTITY()


RETURN