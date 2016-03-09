CREATE TABLE [dbo].[PaymentMethods] (
    [PaymentMethodID] INT          NOT NULL,
    [PaymentMethod]   VARCHAR (50) NOT NULL,
    [SwitchInd]       BIT          NOT NULL,
    CONSTRAINT [PK_PaymentTypes] PRIMARY KEY CLUSTERED ([PaymentMethodID] ASC)
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Indicates that this payment method involves switching funds from the Money marked account.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PaymentMethods', @level2type = N'COLUMN', @level2name = N'SwitchInd';

