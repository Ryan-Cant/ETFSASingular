CREATE TABLE [dbo].[AuditTrailDetails] (
    [AuditTrailDetailID] INT          IDENTITY (1, 1) NOT NULL,
    [AuditTrailID]       INT          NOT NULL,
    [ColumnName]         VARCHAR (50) NOT NULL,
    [PreviousValue]      SQL_VARIANT  NULL,
    [NewValue]           SQL_VARIANT  NULL,
    CONSTRAINT [PK_AuditTrailDetails] PRIMARY KEY CLUSTERED ([AuditTrailDetailID] ASC) WITH (FILLFACTOR = 80),
    CONSTRAINT [FK_AuditTrailDetails_AuditTrails] FOREIGN KEY ([AuditTrailID]) REFERENCES [dbo].[AuditTrails] ([AuditTrailID])
);

