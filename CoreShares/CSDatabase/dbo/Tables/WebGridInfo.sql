CREATE TABLE [dbo].[WebGridInfo] (
    [WebGridInfoID] INT           IDENTITY (1, 1) NOT NULL,
    [UniqueKey]     VARCHAR (100) NOT NULL,
    CONSTRAINT [PK_WebGridInfo] PRIMARY KEY CLUSTERED ([WebGridInfoID] ASC)
);

