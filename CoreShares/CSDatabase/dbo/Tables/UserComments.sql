CREATE TABLE [dbo].[UserComments] (
    [UserCommertID] INT            IDENTITY (1, 1) NOT NULL,
    [UserID]        INT            NOT NULL,
    [CallTypeID]    INT            NOT NULL,
    [Comment]       VARCHAR (1500) CONSTRAINT [DF_UserComments_Comment] DEFAULT ('') NOT NULL,
    [CommentDate]   DATETIME       NOT NULL,
    CONSTRAINT [PK_UserComments] PRIMARY KEY CLUSTERED ([UserCommertID] ASC),
    CONSTRAINT [CK_UserComments_CommentRequired] CHECK (len([Comment])>(0)),
    CONSTRAINT [FK_UserComments_CallTypes] FOREIGN KEY ([CallTypeID]) REFERENCES [dbo].[CallTypes] ([CallTypeID]),
    CONSTRAINT [FK_UserComments_Users] FOREIGN KEY ([UserID]) REFERENCES [dbo].[Users] ([UserID])
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Comment is required', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'UserComments', @level2type = N'CONSTRAINT', @level2name = N'CK_UserComments_CommentRequired';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'UserComments and CallTypes relationship', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'UserComments', @level2type = N'CONSTRAINT', @level2name = N'FK_UserComments_CallTypes';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'User and UserComment  relationship.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'UserComments', @level2type = N'CONSTRAINT', @level2name = N'FK_UserComments_Users';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Date on which the comment was captured', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'UserComments', @level2type = N'COLUMN', @level2name = N'CommentDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Comments that the User has Captured', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'UserComments', @level2type = N'COLUMN', @level2name = N'Comment';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The type of the that a user has recorded in the DB', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'UserComments', @level2type = N'COLUMN', @level2name = N'CallTypeID';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'User who captured the comment.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'UserComments', @level2type = N'COLUMN', @level2name = N'UserID';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'System Generated ID', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'UserComments', @level2type = N'COLUMN', @level2name = N'UserCommertID';

