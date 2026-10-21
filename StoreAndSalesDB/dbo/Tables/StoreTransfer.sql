CREATE TABLE [dbo].[StoreTransfer]
(
    [Id] INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    [FromStoreId] INT NOT NULL,
    [ToStoreId] INT NOT NULL,
    [TransferDate] DATETIME2 NOT NULL CONSTRAINT [DF_StoreTransfer_TransferDate] DEFAULT (SYSDATETIME()),
    [Notes] NVARCHAR(2000) NULL,
    [UserId] INT NOT NULL,
    CONSTRAINT [FK_StoreTransfer_FromStore] FOREIGN KEY ([FromStoreId]) REFERENCES [dbo].[Store]([Id]),
    CONSTRAINT [FK_StoreTransfer_ToStore] FOREIGN KEY ([ToStoreId]) REFERENCES [dbo].[Store]([Id])
)
