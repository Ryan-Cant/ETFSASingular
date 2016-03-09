CREATE TABLE [dbo].[Documents] (
    [DocumentID]       INT             IDENTITY (1, 1) NOT NULL,
    [Document]         VARBINARY (MAX) NULL,
    [DocumentName]     VARCHAR (255)   NOT NULL,
    [CreatedBy]        INT             NOT NULL,
    [CreatedDateTime]  DATETIME        NOT NULL,
    [ModifiedBy]       INT             NOT NULL,
    [ModifiedDateTime] DATETIME        NOT NULL,
    [DocumentHash]     BINARY (32)     NULL,
    CONSTRAINT [PK_Documents] PRIMARY KEY CLUSTERED ([DocumentID] ASC) WITH (FILLFACTOR = 90)
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Description of document', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Documents', @level2type = N'COLUMN', @level2name = N'DocumentName';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'System generated unique ID', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Documents', @level2type = N'COLUMN', @level2name = N'DocumentID';

