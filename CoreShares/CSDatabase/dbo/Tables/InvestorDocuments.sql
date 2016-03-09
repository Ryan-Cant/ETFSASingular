CREATE TABLE [dbo].[InvestorDocuments] (
    [InvestorDocumentID] INT              IDENTITY (1, 1) NOT NULL,
    [RecordUID]          UNIQUEIDENTIFIER NOT NULL,
    [InvestorID]         INT              NOT NULL,
    [DocumentID]         INT              NOT NULL,
    [DocumentTypeID]     INT              NOT NULL,
    [CreatedDate]        DATETIME         CONSTRAINT [DF_InvestorDocuments_CreatedDate] DEFAULT (getdate()) NOT NULL,
    CONSTRAINT [PK_InvestorDocuments] PRIMARY KEY CLUSTERED ([InvestorDocumentID] ASC),
    CONSTRAINT [FK_InvestorDocuments_Documents] FOREIGN KEY ([DocumentID]) REFERENCES [dbo].[Documents] ([DocumentID]),
    CONSTRAINT [FK_InvestorDocuments_DocumentTypes] FOREIGN KEY ([DocumentTypeID]) REFERENCES [dbo].[DocumentTypes] ([DocumentTypeID]),
    CONSTRAINT [FK_InvestorDocuments_Investors] FOREIGN KEY ([InvestorID]) REFERENCES [dbo].[Investors] ([InvestorID])
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'GUID to unquely identify records with the font end application', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'InvestorDocuments', @level2type = N'COLUMN', @level2name = N'RecordUID';

