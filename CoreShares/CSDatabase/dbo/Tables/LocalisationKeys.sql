CREATE TABLE [dbo].[LocalisationKeys] (
    [LocalisationKeyID] INT            IDENTITY (1, 1) NOT NULL,
    [Key]               VARCHAR (100)  COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    [DefaultValue]      VARCHAR (1024) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    CONSTRAINT [PK_LocalisationKeys] PRIMARY KEY CLUSTERED ([LocalisationKeyID] ASC)
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The Word / Phrase in the default language of the system.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'LocalisationKeys', @level2type = N'COLUMN', @level2name = N'DefaultValue';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The key used to reference this word / phrase.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'LocalisationKeys', @level2type = N'COLUMN', @level2name = N'Key';

