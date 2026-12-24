CREATE TABLE [dbo].[ItemUnit]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY, 
    [ItemId] INT NOT NULL, 
	[UnitId] INT NOT NULL, 
    [UnitPrice] MONEY NOT NULL, 
    [ConversionFactor] DECIMAL(18,4) NULL, -- عدد الوحدات الأساسية داخل هذه الوحدة (كرتونة = 12 ، حبة = 1). NULL = غير محدد
    CONSTRAINT [CK_ItemUnit_ConversionFactor] CHECK ([ConversionFactor] IS NULL OR [ConversionFactor] > 0),
    CONSTRAINT [FK_ItemUnits_Item] FOREIGN KEY (ItemId) REFERENCES Item(Id),
    CONSTRAINT [FK_ItemUnits_Unit] FOREIGN KEY (UnitId) REFERENCES Unit(Id)

)
