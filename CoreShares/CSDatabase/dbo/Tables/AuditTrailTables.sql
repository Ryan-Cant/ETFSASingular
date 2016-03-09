CREATE TABLE [dbo].[AuditTrailTables] (
    [AuditTrailTableID] INT           IDENTITY (1, 1) NOT NULL,
    [TableName]         VARCHAR (100) NOT NULL,
    [PKColumn]          VARCHAR (50)  CONSTRAINT [DF_AuditTrailTables_PKColumn] DEFAULT ('') NOT NULL,
    [Description]       VARCHAR (255) NOT NULL,
    [ParentTableID]     INT           NULL,
    [ParentPKColumn]    VARCHAR (50)  NULL,
    CONSTRAINT [PK_Table_1] PRIMARY KEY CLUSTERED ([AuditTrailTableID] ASC) WITH (FILLFACTOR = 80),
    CONSTRAINT [FK_AuditTrailTables_AuditTrailTables] FOREIGN KEY ([ParentTableID]) REFERENCES [dbo].[AuditTrailTables] ([AuditTrailTableID])
);

