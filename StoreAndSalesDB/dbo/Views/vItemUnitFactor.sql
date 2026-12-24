/*
  معامل التحويل لكل وحدة صنف، وهل الصنف "محوَّل":
  الصنف يُحسب مخزونه بالوحدة الأساسية إذا كانت له وحدة واحدة فقط، أو إذا حُدد معامل كل وحداته.
  وإلا (أكثر من وحدة وبعضها بلا معامل) يبقى المخزون منفصلاً لكل وحدة كما كان سابقاً.
*/
CREATE VIEW [dbo].[vItemUnitFactor]
AS
SELECT
    iu.ItemId,
    iu.UnitId,
    ISNULL(iu.ConversionFactor, CAST(1 AS DECIMAL(18,4))) AS Factor,
    CAST(CASE
            WHEN COUNT(*) OVER (PARTITION BY iu.ItemId) = 1
              OR COUNT(iu.ConversionFactor) OVER (PARTITION BY iu.ItemId) = COUNT(*) OVER (PARTITION BY iu.ItemId)
            THEN 1 ELSE 0
         END AS BIT) AS Converted
FROM dbo.ItemUnit iu
