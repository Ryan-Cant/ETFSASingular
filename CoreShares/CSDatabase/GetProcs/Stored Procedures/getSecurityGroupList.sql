CREATE PROCEDURE [GetProcs].[getSecurityGroupList]
AS

SELECT SecurityGroupID, SecurityGroup, Description
FROM SecurityGroups


	EXEC GetProcs.getSecurityGroupRoleList

RETURN