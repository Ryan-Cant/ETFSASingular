CREATE TABLE [dbo].[DebitOrderFrequencies] (
    [DebitOrderFrequencyID] INT          NOT NULL,
    [DebitOrderFrequency]   VARCHAR (50) NOT NULL,
    CONSTRAINT [PK_DebitOrderFrequencies] PRIMARY KEY CLUSTERED ([DebitOrderFrequencyID] ASC),
    CONSTRAINT [CK_DebitOrderFrequencies] CHECK (len([DebitOrderFrequency])>(0))
);

