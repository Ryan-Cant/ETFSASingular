


CREATE PROCEDURE [DelProcs].[delSecurityGroupUser]
(
  @SecurityGroupUserID int
)
AS

DELETE FROM SecurityGroupUsers WHERE SecurityGroupUserID = @SecurityGroupUserID