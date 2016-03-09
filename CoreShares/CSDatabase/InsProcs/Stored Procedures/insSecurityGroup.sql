CREATE PROCEDURE [InsProcs].[insSecurityGroup]
(
  @SecurityGroupID int OUTPUT,
  @SecurityGroup varchar(50),
  @Description varchar(255)
)
AS

-- Insert statement
INSERT INTO SecurityGroups
(
  SecurityGroup,
  Description
)
VALUES
(
  @SecurityGroup,
  @Description
)
SET @SecurityGroupID = SCOPE_IDENTITY()


RETURN