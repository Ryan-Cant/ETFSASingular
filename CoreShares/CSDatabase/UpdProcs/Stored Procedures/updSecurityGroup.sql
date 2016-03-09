CREATE PROCEDURE [UpdProcs].[updSecurityGroup]
(
  @SecurityGroupID int,
  @SecurityGroup varchar(50),
  @Description varchar(255)
)
AS

-- Update statement
UPDATE SecurityGroups
SET
  SecurityGroup = @SecurityGroup,
  Description = @Description
WHERE SecurityGroupID = @SecurityGroupID


RETURN