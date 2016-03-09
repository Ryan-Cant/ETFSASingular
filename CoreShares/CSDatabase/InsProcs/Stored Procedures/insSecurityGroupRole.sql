CREATE PROCEDURE [InsProcs].[insSecurityGroupRole]
(
  @SecurityGroupRoleID int OUTPUT,
  @SecurityGroupID int,
  @SecurityRoleID int,
  @SelectedInd Bit --The object will not call the save if this is false, so this can be ignored in the stored proc.
)
AS

-- Insert statement
INSERT INTO SecurityGroupRoles
(
  SecurityGroupID,
  SecurityRoleID
)
VALUES
(
  @SecurityGroupID,
  @SecurityRoleID
)
SET @SecurityGroupRoleID = SCOPE_IDENTITY()


RETURN