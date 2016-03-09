CREATE PROCEDURE [InsProcs].[insSecurityGroupUser]
(
  @SecurityGroupUserID int OUTPUT,
  @SecurityGroupID int,
  @UserID int
)
AS

-- Insert statement
INSERT INTO SecurityGroupUsers
(
  SecurityGroupID,
  UserID
)
VALUES
(
  @SecurityGroupID,
  @UserID
)
SET @SecurityGroupUserID = SCOPE_IDENTITY()


RETURN