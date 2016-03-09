CREATE TABLE [dbo].[APIEvents] (
    [APIEventID]  INT            IDENTITY (1, 1) NOT NULL,
    [UserID]      INT            NULL,
    [RequestUrl]  VARCHAR (100)  NOT NULL,
    [Method]      VARCHAR (10)   NOT NULL,
    [CreatedDate] DATETIME       NOT NULL,
    [OtherData]   VARCHAR (1024) NOT NULL,
    CONSTRAINT [PK_APIEvents] PRIMARY KEY CLUSTERED ([APIEventID] ASC)
);

