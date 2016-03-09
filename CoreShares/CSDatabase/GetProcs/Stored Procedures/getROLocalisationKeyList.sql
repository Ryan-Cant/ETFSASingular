CREATE PROCEDURE [GetProcs].[getROLocalisationKeyList]
AS

SELECT LocalisationKeyID, [Key], DefaultValue
FROM LocalisationKeys

SELECT LanguageID, CultureCode, [Language]
FROM Languages

EXEC GetProcs.getROLocalisationValueList

RETURN