CREATE TYPE SaleDetailType AS TABLE
(
    ItemId   INT   NOT NULL,
    UnitId   INT   NOT NULL,
    Quantity INT   NOT NULL,
    Price    MONEY NOT NULL
);