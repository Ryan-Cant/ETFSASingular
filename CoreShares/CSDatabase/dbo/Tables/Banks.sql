CREATE TABLE [dbo].[Banks] (
    [BankID]            INT          IDENTITY (1, 1) NOT NULL,
    [BankName]          VARCHAR (50) NOT NULL,
    [DefaultBranchCode] VARCHAR (30) NOT NULL,
    [ImportDate]        DATETIME     NOT NULL,
    CONSTRAINT [PK_Banks] PRIMARY KEY CLUSTERED ([BankID] ASC)
);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_Banks_DefaultBranchCode_Unique]
    ON [dbo].[Banks]([DefaultBranchCode] ASC);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_Banks_BankName_Unique]
    ON [dbo].[Banks]([BankName] ASC);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Default Branch Code must be unique', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Banks', @level2type = N'INDEX', @level2name = N'IX_Banks_DefaultBranchCode_Unique';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Bank Name must be unique', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Banks', @level2type = N'INDEX', @level2name = N'IX_Banks_BankName_Unique';

