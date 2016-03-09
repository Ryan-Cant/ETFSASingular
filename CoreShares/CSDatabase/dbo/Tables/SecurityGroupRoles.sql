CREATE TABLE [dbo].[SecurityGroupRoles] (
    [SecurityGroupRoleID] INT IDENTITY (1, 1) NOT NULL,
    [SecurityGroupID]     INT NOT NULL,
    [SecurityRoleID]      INT NOT NULL,
    CONSTRAINT [PK_SecurityGroupRoles] PRIMARY KEY CLUSTERED ([SecurityGroupRoleID] ASC),
    CONSTRAINT [FK_SecurityGroupRoles_SecurityGroups] FOREIGN KEY ([SecurityGroupID]) REFERENCES [dbo].[SecurityGroups] ([SecurityGroupID]) ON DELETE CASCADE,
    CONSTRAINT [FK_SecurityGroupRoles_SecurityRoles] FOREIGN KEY ([SecurityRoleID]) REFERENCES [dbo].[SecurityRoles] ([SecurityRoleID]) ON DELETE CASCADE
);

