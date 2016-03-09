

CREATE PROCEDURE DelProcs.delCallType
(
  @CallTypeID int
)
AS

DELETE FROM CallTypes WHERE CallTypeID = @CallTypeID


RETURN