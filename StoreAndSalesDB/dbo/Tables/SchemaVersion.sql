CREATE TABLE [dbo].[SchemaVersion]
(
    [Id] INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    [ScriptName] NVARCHAR(200) NOT NULL,
    [Checksum] NVARCHAR(64) NULL,
    [AppliedOn] DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    [AppVersion] NVARCHAR(50) NULL,
    CONSTRAINT [UQ_SchemaVersion_ScriptName] UNIQUE ([ScriptName])
)
