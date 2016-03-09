

CREATE PROCEDURE InsProcs.insLanguage
(
  @LanguageID int OUTPUT,
  @Language varchar(30),
  @CultureCode varchar(5)
)
AS

-- Insert statement
INSERT INTO Languages
(
  Language,
  CultureCode
)
VALUES
(
  @Language,
  @CultureCode
)
SET @LanguageID = SCOPE_IDENTITY()


RETURN