
CREATE PROCEDURE GetProcs.getLanguageList
AS

SET NOCOUNT ON

SELECT LanguageID, Language, CultureCode
FROM Languages



RETURN