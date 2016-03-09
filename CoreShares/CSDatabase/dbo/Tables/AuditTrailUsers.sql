CREATE TABLE [dbo].[AuditTrailUsers] (
    [AuditTrailUserID] INT          IDENTITY (1, 1) NOT NULL,
    [UserID]           INT          NULL,
    [LoginName]        VARCHAR (50) NOT NULL,
    [MachineName]      VARCHAR (50) NOT NULL,
    CONSTRAINT [PK_AuditTrailUsers] PRIMARY KEY CLUSTERED ([AuditTrailUserID] ASC) WITH (FILLFACTOR = 80)
);

