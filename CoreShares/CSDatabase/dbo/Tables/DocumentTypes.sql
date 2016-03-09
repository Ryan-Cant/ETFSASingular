CREATE TABLE [dbo].[DocumentTypes] (
    [DocumentTypeID] INT          IDENTITY (1, 1) NOT NULL,
    [DocumentType]   VARCHAR (50) CONSTRAINT [DF_DocumentTypes_DocumentType] DEFAULT ('') NOT NULL,
    CONSTRAINT [PK_DocumentTypes] PRIMARY KEY CLUSTERED ([DocumentTypeID] ASC)
);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_DocumentTypes_DocumentType_Unique]
    ON [dbo].[DocumentTypes]([DocumentType] ASC);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Document Type must be unique', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'DocumentTypes', @level2type = N'INDEX', @level2name = N'IX_DocumentTypes_DocumentType_Unique';

