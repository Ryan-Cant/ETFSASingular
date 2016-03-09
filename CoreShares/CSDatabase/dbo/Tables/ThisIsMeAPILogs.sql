CREATE TABLE [dbo].[ThisIsMeAPILogs] (
    [ThisIsMeAPILogID]    INT           IDENTITY (1, 1) NOT NULL,
    [Address]             VARCHAR (MAX) CONSTRAINT [DF_ThisIsMeAPILogs_Address] DEFAULT ('') NOT NULL,
    [InputJson]           VARCHAR (MAX) CONSTRAINT [DF_ThisIsMeAPILogs_InputJson] DEFAULT ('') NOT NULL,
    [OutputJson]          VARCHAR (MAX) CONSTRAINT [DF_ThisIsMeAPILogs_OutputJson] DEFAULT ('') NOT NULL,
    [HttpHandlerResponse] VARCHAR (MAX) CONSTRAINT [DF_ThisIsMeAPILogs_HttpHandlerResponse] DEFAULT ('') NOT NULL,
    CONSTRAINT [PK__ThisIsMeAPILogs] PRIMARY KEY CLUSTERED ([ThisIsMeAPILogID] ASC)
);

