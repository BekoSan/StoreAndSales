CREATE TABLE [dbo].[RolePermissions]
(
    [RoleId] INT NOT NULL,
    [Permission] NVARCHAR(50) NOT NULL,
    CONSTRAINT [PK_RolePermissions] PRIMARY KEY CLUSTERED ([RoleId], [Permission]),
    CONSTRAINT [FK_RolePermissions_UserRoles] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[UserRoles]([Id]) ON DELETE CASCADE
)
