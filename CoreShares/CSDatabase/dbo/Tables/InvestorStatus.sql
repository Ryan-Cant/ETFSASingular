CREATE TABLE [dbo].[InvestorStatus] (
    [InvestorStatusID] INT           NOT NULL,
    [InvestorStatus]   VARCHAR (100) NOT NULL,
    [StatusNotes]      VARCHAR (255) CONSTRAINT [DF_InvestorStatus_StatusNotes] DEFAULT ('') NOT NULL,
    CONSTRAINT [PK_InvestorStatus] PRIMARY KEY CLUSTERED ([InvestorStatusID] ASC)
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Notes or Reason for Status update if applicable.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'InvestorStatus', @level2type = N'COLUMN', @level2name = N'StatusNotes';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Description of the status of the investor''s 8-step registration process', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'InvestorStatus', @level2type = N'COLUMN', @level2name = N'InvestorStatus';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'System generated unique ID', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'InvestorStatus', @level2type = N'COLUMN', @level2name = N'InvestorStatusID';

