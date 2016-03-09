CREATE PROCEDURE [GetProcs].[getROSecurityRoleList]
	AS

	SELECT SectionName
	FROM SecurityRoles 
	GROUP BY SectionName

	SELECT SecurityRoleID, SectionName, SecurityRole, Description 
	FROM SecurityRoles 
	ORDER BY SectionName, SecurityRole
	

RETURN