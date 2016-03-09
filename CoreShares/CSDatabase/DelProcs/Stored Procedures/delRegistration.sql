

CREATE PROCEDURE DelProcs.delRegistration
(
  @RegistrationID int
)
AS

DELETE FROM Registrations WHERE RegistrationID = @RegistrationID


RETURN