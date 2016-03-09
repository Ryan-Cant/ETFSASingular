CREATE TABLE [dbo].[LocalisationValues] (
    [LocalisationValueID] INT            IDENTITY (1, 1) NOT NULL,
    [LocalisationKeyID]   INT            NOT NULL,
    [LanguageID]          INT            NOT NULL,
    [Value]               VARCHAR (1024) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    CONSTRAINT [PK_LocalisationValues] PRIMARY KEY CLUSTERED ([LocalisationValueID] ASC),
    CONSTRAINT [FK_LocalisationValues_Languages] FOREIGN KEY ([LanguageID]) REFERENCES [dbo].[Languages] ([LanguageID]),
    CONSTRAINT [FK_LocalisationValues_LocalisationKeys] FOREIGN KEY ([LocalisationKeyID]) REFERENCES [dbo].[LocalisationKeys] ([LocalisationKeyID])
);

