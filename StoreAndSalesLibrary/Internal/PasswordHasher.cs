using System;
using System.Security.Cryptography;
using System.Text;

namespace StoreAndSalesLibrary.Internal
{
    /// <summary>
    /// تجزئة كلمات المرور بـ PBKDF2 مع Salt عشوائي لكل كلمة.
    /// الصيغة المخزنة: PBKDF2$SHA1$iterations$saltBase64$hashBase64
    /// عدد التكرارات والخوارزمية داخل النص نفسه، فيمكن رفعهما لاحقاً دون كسر الحسابات القديمة.
    /// (Rfc2898DeriveBytes في .NET 4.7.1 يدعم SHA1 فقط. عند الترقية إلى 4.7.2 يمكن إضافة SHA256.)
    /// </summary>
    public static class PasswordHasher
    {
        private const string Prefix = "PBKDF2";
        private const string Algorithm = "SHA1";
        private const int SaltSize = 16;
        private const int HashSize = 32;

        public const int Iterations = 100000;

        public static bool IsHashed(string stored)
        {
            return stored != null && stored.StartsWith(Prefix + "$", StringComparison.Ordinal);
        }

        public static string Hash(string password)
        {
            if (password == null) throw new ArgumentNullException("password");

            byte[] salt = new byte[SaltSize];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            byte[] hash = Derive(password, salt, Iterations, HashSize);

            return string.Join("$", Prefix, Algorithm, Iterations,
                Convert.ToBase64String(salt), Convert.ToBase64String(hash));
        }

        /// <summary>
        /// تتحقق من كلمة المرور. تقبل أيضاً القيمة القديمة المخزنة كنص صريح
        /// (مرحلة الانتقال فقط، وتُحوَّل إلى بصمة فور نجاح الدخول).
        /// المقارنة حساسة لحالة الأحرف.
        /// </summary>
        public static bool Verify(string password, string stored)
        {
            if (password == null || stored == null) return false;

            if (!IsHashed(stored))
            {
                return ConstantTimeEquals(Encoding.UTF8.GetBytes(password), Encoding.UTF8.GetBytes(stored));
            }

            string[] parts = stored.Split('$');
            if (parts.Length != 5 || parts[1] != Algorithm) return false;

            int iterations;
            if (!int.TryParse(parts[2], out iterations) || iterations < 1) return false;

            byte[] salt, expected;
            try
            {
                salt = Convert.FromBase64String(parts[3]);
                expected = Convert.FromBase64String(parts[4]);
            }
            catch (FormatException)
            {
                return false;
            }

            byte[] actual = Derive(password, salt, iterations, expected.Length);
            return ConstantTimeEquals(actual, expected);
        }

        /// <summary>هل تحتاج القيمة المخزنة إلى إعادة تجزئة (نص صريح أو تكرارات أقل من الحالي)؟</summary>
        public static bool NeedsRehash(string stored)
        {
            if (!IsHashed(stored)) return true;

            string[] parts = stored.Split('$');
            int iterations;
            if (parts.Length != 5 || !int.TryParse(parts[2], out iterations)) return true;

            return iterations < Iterations;
        }

        private static byte[] Derive(string password, byte[] salt, int iterations, int size)
        {
            using (var kdf = new Rfc2898DeriveBytes(password, salt, iterations))
            {
                return kdf.GetBytes(size);
            }
        }

        private static bool ConstantTimeEquals(byte[] a, byte[] b)
        {
            int diff = a.Length ^ b.Length;
            for (int i = 0; i < a.Length && i < b.Length; i++)
            {
                diff |= a[i] ^ b[i];
            }
            return diff == 0;
        }
    }
}
