CREATE TABLE [dbo].[InvestorRequiredDocumentTypes] (
    [InvestorRequiredDocumentTypeID] INT NOT NULL,
    [InvestorTypeID]                 INT NOT NULL,
    [DocumentTypeID]                 INT NOT NULL,
    CONSTRAINT [PK_InvestorRequiredDocumentTypes] PRIMARY KEY CLUSTERED ([InvestorRequiredDocumentTypeID] ASC),
    CONSTRAINT [FK_InvestorRequiredDocumentTypes_DocumentTypes] FOREIGN KEY ([DocumentTypeID]) REFERENCES [dbo].[DocumentTypes] ([DocumentTypeID]),
    CONSTRAINT [FK_InvestorRequiredDocumentTypes_InvestorTypes] FOREIGN KEY ([InvestorTypeID]) REFERENCES [dbo].[InvestorTypes] ([InvestorTypeID])
);

