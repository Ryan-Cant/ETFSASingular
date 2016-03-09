CREATE PROCEDURE [GetProcs].[getSecurityGroupRoleList]
AS

SELECT SecurityGroupRoleID, SecurityGroupID, SecurityRoleID
FROM SecurityGroupRoles



RETURN