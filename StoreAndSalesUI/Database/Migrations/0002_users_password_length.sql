/* كلمة المرور صارت بصمة PBKDF2 (نحو 100 حرف) بدل نص من 8 أحرف */
IF COL_LENGTH(N'dbo.Users', N'Password') < 400   -- الطول بالبايت: 200 حرفاً = 400
    ALTER TABLE dbo.Users ALTER COLUMN [Password] NVARCHAR(200) NOT NULL;
GO
