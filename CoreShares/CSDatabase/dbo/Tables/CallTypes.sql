CREATE TABLE [dbo].[CallTypes] (
    [CallTypeID] INT           IDENTITY (1, 1) NOT NULL,
    [CallType]   VARCHAR (100) CONSTRAINT [DF_CallTypes_CallType] DEFAULT ('') NOT NULL,
    CONSTRAINT [PK_CallTypes] PRIMARY KEY CLUSTERED ([CallTypeID] ASC)
);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_CallTypes_CallType_Unique]
    ON [dbo].[CallTypes]([CallType] ASC);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Call Type must be unique', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'CallTypes', @level2type = N'INDEX', @level2name = N'IX_CallTypes_CallType_Unique';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Call Type that the user has answered', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'CallTypes', @level2type = N'COLUMN', @level2name = N'CallType';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'System generated ID', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'CallTypes', @level2type = N'COLUMN', @level2name = N'CallTypeID';

