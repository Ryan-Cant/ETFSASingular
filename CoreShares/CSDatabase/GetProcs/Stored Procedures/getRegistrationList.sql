/*

EXEC [GetProcs].[getRegistrationList]
EXEC [GetProcs].[getRegistrationList] '15136D44-6C14-4A74-9FC0-B9194C09BE7A'


*/
CREATE PROCEDURE [GetProcs].[getRegistrationList]
(
	@RecordUID uniqueidentifier = NULL
)
AS

SET NOCOUNT ON

SELECT RegistrationID, RecordUID, FirstName, Surname, EmailAddress, '' AS [Password], CreatedDate, Activated
FROM Registrations
WHERE @RecordUID IS NULL OR @RecordUID = RecordUID


RETURN