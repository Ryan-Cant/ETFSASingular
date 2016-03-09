CREATE TABLE [dbo].[ServerProgramLog] (
    [ServerProgramLogID] INT           IDENTITY (1, 1) NOT NULL,
    [ServerProgramID]    INT           NOT NULL,
    [Message]            VARCHAR (512) NOT NULL,
    [CreatedDate]        DATETIME      NOT NULL,
    CONSTRAINT [PK_ServerProgramProgress] PRIMARY KEY CLUSTERED ([ServerProgramLogID] ASC)
);

