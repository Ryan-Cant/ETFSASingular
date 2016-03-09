CREATE TABLE [dbo].[LoginAudits] (
    [LoginAuditID]      INT           IDENTITY (1, 1) NOT NULL,
    [UserID]            INT           NOT NULL,
    [CreatedDate]       DATETIME      NOT NULL,
    [MachineName]       VARCHAR (128) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    [WindowsName]       VARCHAR (128) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    [LoginType]         INT           NOT NULL,
    [RefreshedRolesInd] BIT           CONSTRAINT [DF_LoginAudits_RefreshedRolesInd] DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_LoginAudits] PRIMARY KEY CLUSTERED ([LoginAuditID] ASC) WITH (FILLFACTOR = 90),
    CONSTRAINT [FK_LoginAudits_Users] FOREIGN KEY ([UserID]) REFERENCES [dbo].[Users] ([UserID]) ON DELETE CASCADE
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'0 = Incorrect Password / User Name, 1 = Successfull, 2 = Locked Out', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'LoginAudits', @level2type = N'COLUMN', @level2name = N'LoginType';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'USerID ex User table', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'LoginAudits', @level2type = N'COLUMN', @level2name = N'UserID';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'System Generated unique ID', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'LoginAudits', @level2type = N'COLUMN', @level2name = N'LoginAuditID';

