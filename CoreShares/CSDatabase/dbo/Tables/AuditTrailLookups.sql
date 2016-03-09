CREATE TABLE [dbo].[AuditTrailLookups] (
    [AuditTrailLookupID] INT           IDENTITY (1, 1) NOT NULL,
    [AuditTrailTableID]  INT           NULL,
    [ColumnName]         VARCHAR (50)  NOT NULL,
    [LookupTable]        VARCHAR (50)  NOT NULL,
    [LookupColumns]      VARCHAR (255) NOT NULL,
    [LookupIDColumn]     VARCHAR (50)  NOT NULL,
    CONSTRAINT [PK_AuditTrailLookups] PRIMARY KEY CLUSTERED ([AuditTrailLookupID] ASC) WITH (FILLFACTOR = 80),
    CONSTRAINT [FK_AuditTrailLookups_AuditTrailTables] FOREIGN KEY ([AuditTrailTableID]) REFERENCES [dbo].[AuditTrailTables] ([AuditTrailTableID])
);

