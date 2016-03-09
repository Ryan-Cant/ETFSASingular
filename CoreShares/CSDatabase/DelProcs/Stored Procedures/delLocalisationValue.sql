CREATE PROCEDURE [DelProcs].[delLocalisationValue]
(
  @LocalisationValueID int
)
AS

DELETE FROM LocalisationValues WHERE LocalisationValueID = @LocalisationValueID


RETURN