CREATE TABLE [dbo].[BankBranches] (
    [BankBranchID] INT  NOT NULL,
    [BankID]       INT  NOT NULL,
    [ImportDate]   DATE NOT NULL,
    CONSTRAINT [PK_BankBranches] PRIMARY KEY CLUSTERED ([BankBranchID] ASC),
    CONSTRAINT [FK_BankBranches_Banks] FOREIGN KEY ([BankID]) REFERENCES [dbo].[Banks] ([BankID])
);

