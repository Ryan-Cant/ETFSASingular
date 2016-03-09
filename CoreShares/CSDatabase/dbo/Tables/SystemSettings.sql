CREATE TABLE [dbo].[SystemSettings] (
    [SystemSettingID] INT          IDENTITY (1, 1) NOT NULL,
    [SystemSetting]   VARCHAR (50) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    CONSTRAINT [PK_SystemSettings] PRIMARY KEY CLUSTERED ([SystemSettingID] ASC)
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Class name that holds the properties defined by the system setting values.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'SystemSettings', @level2type = N'COLUMN', @level2name = N'SystemSetting';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'System Generated Unique ID', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'SystemSettings', @level2type = N'COLUMN', @level2name = N'SystemSettingID';

