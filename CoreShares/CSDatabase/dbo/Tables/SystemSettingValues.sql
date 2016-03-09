CREATE TABLE [dbo].[SystemSettingValues] (
    [SystemSettingValueID] INT             IDENTITY (1, 1) NOT NULL,
    [SystemSettingID]      INT             NOT NULL,
    [PropertyName]         VARCHAR (50)    COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    [PropertyValue]        SQL_VARIANT     NULL,
    [PropertyBytes]        VARBINARY (MAX) NULL,
    CONSTRAINT [PK_SystemSettingValues] PRIMARY KEY CLUSTERED ([SystemSettingValueID] ASC),
    CONSTRAINT [FK_SystemSettingValues_SystemSettings] FOREIGN KEY ([SystemSettingID]) REFERENCES [dbo].[SystemSettings] ([SystemSettingID])
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'System generated unique ID', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'SystemSettingValues', @level2type = N'COLUMN', @level2name = N'SystemSettingValueID';

