CREATE PROCEDURE [UpdProcs].[updLocalisationValue]
(
  @LocalisationValueID int,
  @LocalisationKeyID int,
  @LanguageID int,
  @Value varchar(1024)
)
AS

-- Update statement
UPDATE LocalisationValues
SET
  LocalisationKeyID = @LocalisationKeyID,
  LanguageID = @LanguageID,
  Value = @Value
WHERE LocalisationValueID = @LocalisationValueID


RETURN