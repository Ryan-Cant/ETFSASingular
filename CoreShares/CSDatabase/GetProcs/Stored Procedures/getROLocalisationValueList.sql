CREATE PROCEDURE [GetProcs].[getROLocalisationValueList]
AS

SELECT lv.LocalisationValueID, lv.LocalisationKeyID, lv.LanguageID, lv.Value
FROM LocalisationValues lv




RETURN