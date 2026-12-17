CREATE TABLE [dbo].[CashMove]
(
    [Id] INT NOT NULL PRIMARY KEY IDENTITY,
    [Account] TINYINT NOT NULL,      -- 1 كاش، 2 بنكك
    [Amount] MONEY NOT NULL,         -- موجب داخل، سالب خارج
    [Kind] NVARCHAR(50) NOT NULL,
    [RefId] INT NULL,
    [Notes] NVARCHAR(500) NOT NULL DEFAULT '',
    [MoveDate] DATETIME2 NOT NULL DEFAULT sysdatetime(),
    [UserId] INT NULL
)
