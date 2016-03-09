
CREATE PROCEDURE GetProcs.getCallTypeList
AS

SET NOCOUNT ON

SELECT CallTypeID, CallType
FROM CallTypes



RETURN