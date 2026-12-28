/* معامل تحويل الوحدات: عدد الوحدات الأساسية داخل الوحدة (كرتونة = 12 ، حبة = 1). NULL = غير محدد */
IF COL_LENGTH(N'dbo.ItemUnit', N'ConversionFactor') IS NULL
    ALTER TABLE dbo.ItemUnit ADD ConversionFactor DECIMAL(18,4) NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints
               WHERE name = N'CK_ItemUnit_ConversionFactor' AND parent_object_id = OBJECT_ID(N'dbo.ItemUnit'))
    ALTER TABLE dbo.ItemUnit ADD CONSTRAINT CK_ItemUnit_ConversionFactor
        CHECK (ConversionFactor IS NULL OR ConversionFactor > 0);
GO
