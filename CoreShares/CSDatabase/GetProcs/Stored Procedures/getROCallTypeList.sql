
CREATE PROCEDURE GetProcs.getROCallTypeList
AS

SET NOCOUNT ON

SELECT CallTypeID, CallType
FROM CallTypes



RETURN