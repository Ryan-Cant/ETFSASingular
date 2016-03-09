CREATE TABLE [dbo].[BankAccountTypes] (
    [BankAccountTypeID] INT          IDENTITY (1, 1) NOT NULL,
    [BankAccountType]   VARCHAR (30) NOT NULL,
    CONSTRAINT [PK_BankAccountTypes] PRIMARY KEY CLUSTERED ([BankAccountTypeID] ASC),
    CONSTRAINT [CK_BankAccountTypes] CHECK (len([BankAccountType])>(0))
);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_BankAccountTypes_Unique]
    ON [dbo].[BankAccountTypes]([BankAccountType] ASC);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Bank Account Type must be unique', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'BankAccountTypes', @level2type = N'INDEX', @level2name = N'IX_BankAccountTypes_Unique';

