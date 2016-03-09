CREATE TABLE [dbo].[WebErrors] (
    [ErrorID]     INT            IDENTITY (1, 1) NOT NULL,
    [UserID]      INT            NULL,
    [Page]        VARCHAR (100)  NOT NULL,
    [Browser]     VARCHAR (100)  NOT NULL,
    [StackTrace]  VARCHAR (1024) NOT NULL,
    [Error]       VARCHAR (1024) NOT NULL,
    [CreatedDate] DATETIME       NOT NULL,
    [OtherData]   VARCHAR (1024) COLLATE SQL_Latin1_General_CP1_CI_AS CONSTRAINT [DF_WebErrors_OtherData_1] DEFAULT ('') NOT NULL,
    CONSTRAINT [PK_WebErrors] PRIMARY KEY CLUSTERED ([ErrorID] ASC) WITH (FILLFACTOR = 80),
    CONSTRAINT [FK_WebErrors_Users] FOREIGN KEY ([UserID]) REFERENCES [dbo].[Users] ([UserID])
);

