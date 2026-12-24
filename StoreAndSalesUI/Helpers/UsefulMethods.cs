using Microsoft.Win32;
using StoreAndSalesLibrary.Internal;
using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace StoreAndSalesUI.Helpers
{
    public static class UsefulMethods
    {

        // تقبل الأرقام وفاصلة عشرية واحدة وحتى 3 منازل عشرية. تحسب النص الناتج بعد
        // احتساب موضع المؤشر والنص المحدد، فلا تمنع الكتابة الصحيحة ولا تقبل غيرها.
        public static void AcceptJustNumbers(KeyPressEventArgs e, TextBox textBox)
        {
            if (char.IsControl(e.KeyChar)) return;

            if (!(e.KeyChar >= '0' && e.KeyChar <= '9') && e.KeyChar != '.')
            {
                e.Handled = true;
                return;
            }

            string candidate = textBox.Text
                .Remove(textBox.SelectionStart, textBox.SelectionLength)
                .Insert(textBox.SelectionStart, e.KeyChar.ToString());

            int dot = candidate.IndexOf('.');
            bool secondDot = dot >= 0 && candidate.IndexOf('.', dot + 1) >= 0;
            bool tooManyDecimals = dot >= 0 && candidate.Length - dot - 1 > 3;

            if (secondDot || tooManyDecimals) e.Handled = true;
        }

        public static string GetInstalledServerName()
        {
            string output = "";

            var instances = GetInstalledInstances();

            if (instances == null)
            {
                MessageBox.Show("لم يتم تنصيب السيرفر بعد", "تنصيب السيرفر", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return output;
            }

            if (instances.Length > 0)
            {
                foreach (string element in instances)
                {
                    if (element == "MSSQLSERVER")
                    {
                        output = Environment.MachineName;
                    }
                    else
                    {
                        output = Environment.MachineName + @"\" + element;
                    }
                }
            }

            return output;
        }

        private static string[] GetInstalledInstances()
        {
            string[] output;

            var localMachine32 = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32);
            var rk32 = localMachine32.OpenSubKey(@"SOFTWARE\Microsoft\Microsoft SQL Server");

            output = (string[])rk32.GetValue("InstalledInstances");

            if (output == null)
            {
                var localMachine64 = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
                var rk64 = localMachine64.OpenSubKey(@"SOFTWARE\Microsoft\Microsoft SQL Server");
                output = (string[])rk64.GetValue("InstalledInstances");
            }

            return output;
        }

        private static string Decrypt(string encreptedText)
        {
            string output = "";

            byte[] data = Convert.FromBase64String(encreptedText); // decrypt the incrypted text
            using (MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider())
            {
                byte[] keys = md5.ComputeHash(UTF8Encoding.UTF8.GetBytes("MAKV2SPBNI99212"));
                using (TripleDESCryptoServiceProvider tripDes = new TripleDESCryptoServiceProvider() { Key = keys, Mode = CipherMode.ECB, Padding = PaddingMode.PKCS7 })
                {
                    ICryptoTransform transform = tripDes.CreateDecryptor();
                    byte[] results = transform.TransformFinalBlock(data, 0, data.Length);
                    output = UTF8Encoding.UTF8.GetString(results);
                }
            }

            return output;
        }

        public static string GetServerID()
        {
            if (ConfigurationManager.AppSettings["ServerId"] == "N/A") return "N/A";

            string latestValue = "";

            for (int i = 1; i <= 3; i++)
            {
                if (i == 1)
                    latestValue = Decrypt(ConfigurationManager.AppSettings["ServerId"]);
                else
                    latestValue = Decrypt(latestValue);
            }

            return latestValue;
        }

        public static string ConnectionStringName()
        {
            return ConnectionSettings.Name;
        }

        public static int GetDefaultUnitId()
        {
            return ConfigurationManager.AppSettings["DefaultUnitId"].ToString().ParseToInt();
        }

        public static string GetReportDBName()
        {
            return ConfigurationManager.AppSettings["DatabaseName"];
        }

        public static string GetReportUserName()
        {
            return ConfigurationManager.AppSettings["usr"];
        }

        public static string GetReportPassword()
        {
            return ConfigurationManager.AppSettings["pwd"];
        }

        public static bool IsLanConnection()
        {
            return bool.Parse(ConfigurationManager.AppSettings["isLan"]);
        }

        public static string GetServerName()
        {
            return ConfigurationManager.AppSettings["ServerName"];
        }


        public static int ParseToInt(this string str)
        {
            int output;
            int.TryParse(str, out output);
            return output;
        }

        public static decimal ParseToDecimal(this string str)
        {
            decimal  output;
            decimal.TryParse(str, out output);
            return output;
        }

        public static string GetLogFilePath()
        {
            return ConfigurationManager.AppSettings["logFile"];
        }


        public static void LogException(Exception ex)
        {
            try
            {
                // ex.ToString() يشمل النوع والرسالة والتتبع الكامل والاستثناءات الداخلية
                string path = GetLogFilePath();
                if (string.IsNullOrWhiteSpace(path))
                    path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log.txt");

                new Logger().Log(ex.ToString(), path);
            }
            catch
            {
                // فشل التسجيل يجب ألا يكسر معالجة الخطأ الأصلي
            }
        }

    }
}
