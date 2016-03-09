

CREATE PROCEDURE UpdProcs.updLanguage
(
  @LanguageID int,
  @Language varchar(30),
  @CultureCode varchar(5)
)
AS

-- Update statement
UPDATE Languages
SET
  Language = @Language,
  CultureCode = @CultureCode
WHERE LanguageID = @LanguageID


RETURN