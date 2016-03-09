CREATE TABLE [dbo].[InvestorBankDetails] (
    [InvestorBankDetailID]     INT           IDENTITY (1, 1) NOT NULL,
    [InvestorID]               INT           NOT NULL,
    [BankID]                   INT           NOT NULL,
    [AccountNo]                VARCHAR (30)  NOT NULL,
    [BankAccountTypeID]        INT           NOT NULL,
    [BranchCode]               VARCHAR (30)  NOT NULL,
    [AccountName]              VARCHAR (100) NOT NULL,
    [BankDetailAuthorisedDate] DATE          NULL,
    [OldInd]                   BIT           CONSTRAINT [DF_InvestorBankDetails_OldInd] DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_InvestorBankDetails] PRIMARY KEY CLUSTERED ([InvestorBankDetailID] ASC),
    CONSTRAINT [FK_InvestorBankDetails_BankAccountTypes] FOREIGN KEY ([BankAccountTypeID]) REFERENCES [dbo].[BankAccountTypes] ([BankAccountTypeID]),
    CONSTRAINT [FK_InvestorBankDetails_Banks] FOREIGN KEY ([BankID]) REFERENCES [dbo].[Banks] ([BankID]),
    CONSTRAINT [FK_InvestorBankDetails_Investors] FOREIGN KEY ([InvestorID]) REFERENCES [dbo].[Investors] ([InvestorID])
);

