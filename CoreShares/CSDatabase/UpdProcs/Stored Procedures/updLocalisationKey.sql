CREATE PROCEDURE [UpdProcs].[updLocalisationKey]
(
  @LocalisationKeyID int,
  @Key varchar(100),
  @DefaultValue varchar(1024)
)
AS

-- Update statement
UPDATE LocalisationKeys
SET
  [Key] = @Key,
  DefaultValue = @DefaultValue
WHERE LocalisationKeyID = @LocalisationKeyID


RETURN