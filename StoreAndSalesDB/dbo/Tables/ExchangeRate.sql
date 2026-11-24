CREATE TABLE [dbo].[ExchangeRate]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY, 
    [Rate] DECIMAL(18, 4) NOT NULL, 
    [EffectiveDate] DATETIME2 NOT NULL CONSTRAINT [DF_ExchangeRate_EffectiveDate] DEFAULT sysdatetime(), 
    [UserId] INT NULL, 
    CONSTRAINT [CK_ExchangeRate_Rate] CHECK ([Rate] > 0),
    CONSTRAINT [FK_ExchangeRate_Users] FOREIGN KEY ([UserId]) REFERENCES [Users]([Id])
)
