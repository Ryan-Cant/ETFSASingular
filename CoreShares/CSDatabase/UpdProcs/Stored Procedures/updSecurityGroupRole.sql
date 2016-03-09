CREATE PROCEDURE [UpdProcs].[updSecurityGroupRole]
(
  @SecurityGroupRoleID int,
  @SecurityGroupID int,
  @SecurityRoleID int,
  @SelectedInd Bit
)
AS

IF @SelectedInd = 0 
BEGIN

	DELETE FROM SecurityGroupRoles WHERE SecurityGroupRoleID = @SecurityGroupRoleID

END

---- Update statement
--UPDATE SecurityGroupRoles
--SET
--  SecurityGroupID = @SecurityGroupID,
--  SecurityRoleID = @SecurityRoleID
--WHERE SecurityGroupRoleID = @SecurityGroupRoleID


RETURN