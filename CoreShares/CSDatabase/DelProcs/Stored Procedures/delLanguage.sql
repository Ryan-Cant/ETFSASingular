

CREATE PROCEDURE DelProcs.delLanguage
(
  @LanguageID int
)
AS

DELETE FROM Languages WHERE LanguageID = @LanguageID


RETURN