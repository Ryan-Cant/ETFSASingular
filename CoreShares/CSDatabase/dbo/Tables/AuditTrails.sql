CREATE TABLE [dbo].[AuditTrails] (
    [AuditTrailID]       INT              IDENTITY (1, 1) NOT NULL,
    [AuditTrailTableID]  INT              NOT NULL,
    [KeyValue]           INT              NOT NULL,
    [AuditTrailType]     TINYINT          NOT NULL,
    [AuditTrailUserID]   INT              NOT NULL,
    [ChangeDateTime]     DATETIME         NOT NULL,
    [InsertID]           UNIQUEIDENTIFIER NOT NULL,
    [DeletedDescription] VARCHAR (255)    CONSTRAINT [DF_AuditTrails_DeletedDescription] DEFAULT ('') NOT NULL,
    CONSTRAINT [PK_AuditTrails] PRIMARY KEY CLUSTERED ([AuditTrailID] ASC) WITH (FILLFACTOR = 80),
    CONSTRAINT [FK_AuditTrails_AuditTrailTables] FOREIGN KEY ([AuditTrailTableID]) REFERENCES [dbo].[AuditTrailTables] ([AuditTrailTableID]),
    CONSTRAINT [FK_AuditTrails_AuditTrailUsers] FOREIGN KEY ([AuditTrailUserID]) REFERENCES [dbo].[AuditTrailUsers] ([AuditTrailUserID])
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'ID used to help link audit trail details to audit trails', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'AuditTrails', @level2type = N'COLUMN', @level2name = N'InsertID';

