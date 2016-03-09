CREATE TABLE [dbo].[Countries] (
    [CountryID]   INT          IDENTITY (1, 1) NOT NULL,
    [CountryName] VARCHAR (30) CONSTRAINT [DF_Countries_CountryName] DEFAULT ('') NOT NULL,
    CONSTRAINT [PK_Countries] PRIMARY KEY CLUSTERED ([CountryID] ASC)
);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_Countries_CountryName]
    ON [dbo].[Countries]([CountryName] ASC);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Country Name must be unique', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Countries', @level2type = N'INDEX', @level2name = N'IX_Countries_CountryName';

