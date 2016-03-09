
CREATE PROCEDURE [GetProcs].[getROProvinceList]
AS

SET NOCOUNT ON

SELECT ProvinceID, Province
FROM Provinces



RETURN