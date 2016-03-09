CREATE TABLE [dbo].[ServerPrograms] (
    [ServerProgramID] INT             NOT NULL,
    [ServerProgram]   VARCHAR (50)    NOT NULL,
    [Info]            VARBINARY (MAX) NULL,
    [ActiveInd]       BIT             NOT NULL,
    CONSTRAINT [PK_ServerProgramTypes] PRIMARY KEY CLUSTERED ([ServerProgramID] ASC)
);

