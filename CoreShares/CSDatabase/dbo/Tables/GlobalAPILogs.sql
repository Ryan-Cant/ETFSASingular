CREATE TABLE [dbo].[GlobalAPILogs] (
    [GlobalAPILogID] INT           IDENTITY (1, 1) NOT NULL,
    [Address]        VARCHAR (MAX) CONSTRAINT [DF_GlobalAPILogs_Address] DEFAULT ('') NOT NULL,
    [InputJson]      VARCHAR (MAX) CONSTRAINT [DF_GlobalAPILogs_Json1] DEFAULT ('') NOT NULL,
    [OutputJson]     VARCHAR (MAX) CONSTRAINT [DF__GlobalAPIL__Json__61BB7BD9] DEFAULT ('') NOT NULL,
    CONSTRAINT [PK__GlobalAPILogs] PRIMARY KEY CLUSTERED ([GlobalAPILogID] ASC)
);

