CREATE TABLE [dbo].[WebGridUserInfo] (
    [WebGridUserInfoID] INT           IDENTITY (1, 1) NOT NULL,
    [WebGridInfoID]     INT           NOT NULL,
    [UserID]            INT           NOT NULL,
    [LayoutInfo]        VARCHAR (MAX) NOT NULL,
    [LayoutName]        VARCHAR (100) NOT NULL,
    [LayoutType]        INT           CONSTRAINT [DF_WebGridUserInfo_LayoutType] DEFAULT ((1)) NOT NULL,
    [ParentLayoutID]    INT           NULL,
    [AllUsers]          BIT           CONSTRAINT [DF_WebGridUserInfo_AllUsers] DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_WebGridUserInfo] PRIMARY KEY CLUSTERED ([WebGridUserInfoID] ASC),
    CONSTRAINT [FK_WebGridUserInfo_WebGridUserInfo] FOREIGN KEY ([WebGridInfoID]) REFERENCES [dbo].[WebGridInfo] ([WebGridInfoID]),
    CONSTRAINT [FK_WebGridUserInfo_WebGridUserInfo1] FOREIGN KEY ([ParentLayoutID]) REFERENCES [dbo].[WebGridUserInfo] ([WebGridUserInfoID])
);




GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Link to the parent layout required for this layout. (Graphs require a grid layout for the graph data)', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'WebGridUserInfo', @level2type = N'COLUMN', @level2name = N'ParentLayoutID';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'1 = Grid Layout, 2 = Graph', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'WebGridUserInfo', @level2type = N'COLUMN', @level2name = N'LayoutType';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Users description of the layout.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'WebGridUserInfo', @level2type = N'COLUMN', @level2name = N'LayoutName';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'JSON object of the grids layout / groupings and filters.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'WebGridUserInfo', @level2type = N'COLUMN', @level2name = N'LayoutInfo';

