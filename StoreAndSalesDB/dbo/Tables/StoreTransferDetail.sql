CREATE TABLE [dbo].[StoreTransferDetail]
(
    [Id] INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    [TransferId] INT NOT NULL,
    [ItemId] INT NOT NULL,
    [UnitId] INT NOT NULL,
    [Quantity] INT NOT NULL,
    CONSTRAINT [CK_StoreTransferDetail_Quantity] CHECK ([Quantity] > 0),
    CONSTRAINT [FK_StoreTransferDetail_Transfer] FOREIGN KEY ([TransferId]) REFERENCES [dbo].[StoreTransfer]([Id]),
    CONSTRAINT [FK_StoreTransferDetail_Item] FOREIGN KEY ([ItemId]) REFERENCES [dbo].[Item]([Id]),
    CONSTRAINT [FK_StoreTransferDetail_Unit] FOREIGN KEY ([UnitId]) REFERENCES [dbo].[Unit]([Id])
)
