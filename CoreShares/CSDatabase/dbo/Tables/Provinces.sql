CREATE TABLE [dbo].[Provinces] (
    [ProvinceID] INT          IDENTITY (1, 1) NOT NULL,
    [Province]   VARCHAR (50) NOT NULL,
    CONSTRAINT [PK_Provinces] PRIMARY KEY CLUSTERED ([ProvinceID] ASC),
    CONSTRAINT [CK_Provinces_Province_Required] CHECK (len([Province])>(0))
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Province is required', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Provinces', @level2type = N'CONSTRAINT', @level2name = N'CK_Provinces_Province_Required';

