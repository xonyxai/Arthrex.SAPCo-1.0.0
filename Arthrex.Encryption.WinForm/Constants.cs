using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arthrex.Encryption.WinForm
{
    public static class Constants
    {
        private static IEncryptionService _encryptionService { get; } = new EncryptionService();
        private static EncryptionPackage _encryptionPackage { get; } = new EncryptionPackage("",EncryptionService.PrivateEncryptionKey);

        public static bool HasValue(this object obj) => obj != null;
        public static bool IsNullOrEmpty(this string str) => str == null | str == "";

        public static string Encrypt(this string str)
        {
            _encryptionPackage.Text = str;
            return _encryptionService.AesEncrypt256(_encryptionPackage);
        }

        public static string Decrypt(this string str)
        {
            _encryptionPackage.Text = str;
            return _encryptionService.AesDecrypt256(_encryptionPackage);
        }
    }
}
