CREATE TABLE [dbo].[SecurityGroups] (
    [SecurityGroupID] INT           IDENTITY (1, 1) NOT NULL,
    [SecurityGroup]   VARCHAR (50)  COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    [Description]     VARCHAR (255) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    CONSTRAINT [PK_SecurityGroups] PRIMARY KEY CLUSTERED ([SecurityGroupID] ASC)
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'A Short Description of the Group.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'SecurityGroups', @level2type = N'COLUMN', @level2name = N'Description';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The Name of the Group.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'SecurityGroups', @level2type = N'COLUMN', @level2name = N'SecurityGroup';

