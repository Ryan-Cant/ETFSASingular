CREATE TABLE [dbo].[Languages] (
    [LanguageID]  INT          IDENTITY (1, 1) NOT NULL,
    [Language]    VARCHAR (30) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    [CultureCode] VARCHAR (5)  COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    CONSTRAINT [PK_Languages] PRIMARY KEY CLUSTERED ([LanguageID] ASC),
    CONSTRAINT [IX_Languages_Language_Unique] UNIQUE NONCLUSTERED ([Language] ASC)
);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_Languages_CultureCode_Unique]
    ON [dbo].[Languages]([CultureCode] ASC);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Culture Code must be Unique', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Languages', @level2type = N'INDEX', @level2name = N'IX_Languages_CultureCode_Unique';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Language must be unique', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Languages', @level2type = N'CONSTRAINT', @level2name = N'IX_Languages_Language_Unique';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Language description', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Languages', @level2type = N'COLUMN', @level2name = N'Language';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Unique ID for language', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Languages', @level2type = N'COLUMN', @level2name = N'LanguageID';

