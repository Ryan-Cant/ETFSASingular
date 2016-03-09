CREATE PROCEDURE [DelProcs].[delLocalisationKey]
(
  @LocalisationKeyID int
)
AS

DELETE FROM LocalisationKeys WHERE LocalisationKeyID = @LocalisationKeyID


RETURN