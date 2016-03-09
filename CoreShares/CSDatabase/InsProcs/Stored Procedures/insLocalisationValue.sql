CREATE PROCEDURE [InsProcs].[insLocalisationValue]
(
  @LocalisationValueID int OUTPUT,
  @LocalisationKeyID int,
  @LanguageID int,
  @Value varchar(1024)
)
AS

-- Insert statement
INSERT INTO LocalisationValues
(
  LocalisationKeyID,
  LanguageID,
  Value
)
VALUES
(
  @LocalisationKeyID,
  @LanguageID,
  @Value
)
SET @LocalisationValueID = SCOPE_IDENTITY()


RETURN