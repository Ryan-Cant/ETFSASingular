CREATE TABLE [dbo].[SecurityGroupUsers] (
    [SecurityGroupUserID] INT IDENTITY (1, 1) NOT NULL,
    [SecurityGroupID]     INT NOT NULL,
    [UserID]              INT NOT NULL,
    CONSTRAINT [PK_SecurityGroupUsers] PRIMARY KEY CLUSTERED ([SecurityGroupUserID] ASC),
    CONSTRAINT [FK_SecurityGroupUsers_SecurityGroups] FOREIGN KEY ([SecurityGroupID]) REFERENCES [dbo].[SecurityGroups] ([SecurityGroupID]),
    CONSTRAINT [FK_SecurityGroupUsers_Users] FOREIGN KEY ([UserID]) REFERENCES [dbo].[Users] ([UserID]) ON DELETE CASCADE
);

