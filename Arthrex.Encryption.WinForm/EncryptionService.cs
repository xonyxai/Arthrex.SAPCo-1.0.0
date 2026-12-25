using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Arthrex.Encryption.WinForm
{
    /// <summary>
    ///     Custom encryption/decryption methods for protecting data.
    /// </summary>
    public class EncryptionService : IEncryptionService
    {
        public const string PrivateEncryptionKey = "A921i3213kjndfk4j3";
        private readonly EncryptionSettings _settings;

        /// <summary>
        ///     Initializes a new instance of the <see cref="EncryptionService" /> class.
        /// </summary>
        public EncryptionService()
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="EncryptionService" /> class.
        /// </summary>
        /// <param name="settings">The settings.</param>
        public EncryptionService(EncryptionSettings settings)
        {
            _settings = settings;
        }


        /// <summary>
        ///     Encrypts the specified value, uses MD5.  Please use the Encrypt256 method.
        /// </summary>
        /// <param name="package">The value to be encrypted</param>
        /// <returns>
        ///     A string of the Encrypted value
        /// </returns>
            [Obsolete("This method is obsolete as it uses 3Des and MD5. Use AesEncrypt256.", false)]
        public string Encrypt(EncryptionPackage package)
        {
            package.Salt = package.Salt ?? PrivateEncryptionKey;
            byte[] results;
            var utf8 = new UTF8Encoding();

            // Step 1. We hash the passphrase using MD5
            // We use the MD5 hash generator as the result is a 128 bit byte array
            // which is a valid length for the TripleDES encoder we use below

            var hashProvider = new MD5CryptoServiceProvider();
            var tdesKey = hashProvider.ComputeHash(utf8.GetBytes(package.Salt));

            // Step 2. Create a new TripleDESCryptoServiceProvider object
            var tdesAlgorithm = new TripleDESCryptoServiceProvider
            {
                Key = tdesKey,
                Mode = CipherMode.ECB,
                Padding = PaddingMode.PKCS7
            };

            // Step 3. Setup the encoder

            // Step 4. Convert the input string to a byte[]
            var dataToEncrypt = utf8.GetBytes(package.Text);

            // Step 5. Attempt to encrypt the string
            try
            {
                var encryptor = tdesAlgorithm.CreateEncryptor();
                results = encryptor.TransformFinalBlock(dataToEncrypt, 0, dataToEncrypt.Length);
            }
            finally
            {
                // Clear the TripleDes and HashProvider services of any sensitive information
                tdesAlgorithm.Clear();
                hashProvider.Clear();
            }

            // Step 6. Return the encrypted string as a base64 encoded string
            return Convert.ToBase64String(results);
        }


        /// <summary>
        ///     Decrypts the specified value, uses MD5.  Please use the Decrypt256 method.
        /// </summary>
        /// <param name="package">The value to decrypt.</param>
        /// <returns>A string of the Decrypted value</returns>
        [Obsolete("This method is obsolete as it uses 3Des and MD5. Use AesDecrypt256.", false)]
        public string Decrypt(EncryptionPackage package)
        {
            package.Salt = package.Salt ?? PrivateEncryptionKey;
            byte[] results;
            var utf8 = new UTF8Encoding();

            // Step 1. We hash the passphrase using MD5
            // We use the MD5 hash generator as the result is a 128 bit byte array
            // which is a valid length for the TripleDES encoder we use below

            var hashProvider = new MD5CryptoServiceProvider();
            var tdesKey = hashProvider.ComputeHash(utf8.GetBytes(package.Salt));

            // Step 2. Create a new TripleDESCryptoServiceProvider object
            var tdesAlgorithm = new TripleDESCryptoServiceProvider
            {
                Key = tdesKey,
                Mode = CipherMode.ECB,
                Padding = PaddingMode.PKCS7
            };


            // Step 3. Convert the input string to a byte[]
            var dataToDecrypt = Convert.FromBase64String(package.Text);

            // Step 4. Attempt to decrypt the string
            try
            {
                var decrypter = tdesAlgorithm.CreateDecryptor();
                results = decrypter.TransformFinalBlock(dataToDecrypt, 0, dataToDecrypt.Length);
            }
            finally
            {
                // Clear the TripleDes and HashProvider services of any sensitive information
                tdesAlgorithm.Clear();
                hashProvider.Clear();
            }

            // Step 5. Return the decrypted string in UTF8 format
            return utf8.GetString(results);
        }


        /// <summary>
        ///     Encrypts the specified value using Aes and Sha256.
        /// </summary>
        /// <param name="package">The value to be encrypted</param>
        /// <returns>
        ///     A string of the Encrypted value
        /// </returns>
        public string AesEncrypt256(EncryptionPackage package)
        {
            if (string.IsNullOrEmpty(package.Salt))
                throw new ArgumentNullException("Salt");
            byte[] results;
            var utf8 = new UTF8Encoding();
            var sha = SHA256.Create();
            var shaKey = sha.ComputeHash(utf8.GetBytes(package.Salt));
            var aesAlg = Aes.Create();
            var iv = new byte[aesAlg.IV.Length];
            Array.Copy(shaKey, iv, aesAlg.IV.Length);
            var dataToEncrypt = utf8.GetBytes(package.Text);
            try
            {
                var encryptor = aesAlg.CreateEncryptor(shaKey, iv);
                results = encryptor.TransformFinalBlock(dataToEncrypt, 0, dataToEncrypt.Length);
            }
            finally
            {
                aesAlg.Clear();
                sha.Clear();
            }
            return Convert.ToBase64String(results);
        }

        /// <summary>
        ///     Decrypts the specified value using Aes and Sha256.
        /// </summary>
        /// <param name="package">The value to decrypt.</param>
        /// <returns>A string of the Decrypted value</returns>
        public string AesDecrypt256(EncryptionPackage package)
        {
            if (string.IsNullOrEmpty(package.Salt))
                throw new ArgumentNullException("Salt");
            byte[] results;
            var sha = SHA256.Create();
            var utf8 = new UTF8Encoding();
            var shaKey = sha.ComputeHash(utf8.GetBytes(package.Salt));
            var aesAlg = Aes.Create();
            var iv = new byte[aesAlg.IV.Length];
            Array.Copy(shaKey, iv, aesAlg.IV.Length);
            var dataToDecrypt = Convert.FromBase64String(package.Text);

            try
            {
                var decryptor = aesAlg.CreateDecryptor(shaKey, iv);
                results = decryptor.TransformFinalBlock(dataToDecrypt, 0, dataToDecrypt.Length);
            }
            finally
            {
                aesAlg.Clear();
                sha.Clear();
            }
            return utf8.GetString(results);
        }


        /// <summary>
        ///     Gets the unique key.
        /// </summary>
        /// <param name="maxSize">The maximum size of the unique key to return.</param>
        /// <returns>A string of the unique key</returns>
        public string GetUniqueKey(int maxSize)
        {
            const string a = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
            var chars = a.ToCharArray();
            var crypto = new RNGCryptoServiceProvider();
            var data = new byte[maxSize];
            crypto.GetNonZeroBytes(data);
            var result = new StringBuilder(maxSize);
            foreach (var b in data)
                result.Append(chars[b%(chars.Length - 1)]);
            return result.ToString();
        }


        /// <summary>
        ///     Hash a value for one way security of data.
        /// </summary>
        /// <param name="plainText">The value to generate the hash from</param>
        /// <returns>A string of the hashed value</returns>
        public string Hash(string plainText)
        {
            //Create fixed salt for simplicity
            var saltBytes = new byte[5];

            return ComputeHash(plainText, _settings.HashAlgorithm, saltBytes, _settings.StringEncoding, true);
        }

        /// <summary>
        ///     Hashes the specified plain text.
        /// </summary>
        /// <param name="plainText">The plain text.</param>
        /// <param name="hashAlgorithm">The hash algorithm.</param>
        /// <param name="salt">The salt.</param>
        /// <param name="iterations">The number of iterations.</param>
        /// <returns>A string of the hashed value</returns>
        public string Hash(string plainText, EncryptionSettings.HashAlgorithmType hashAlgorithm, string salt,
            int iterations)
        {
            //Create fixed salt for simplicity
            var saltBytes = Encoding.UTF8.GetBytes(salt);

            for (var i = 0; i < iterations; i++)
                plainText = ComputeHash(plainText, hashAlgorithm, saltBytes, EncryptionSettings.StringEncodingType.Hex,
                    false);

            return plainText;
        }

        /// <summary>
        ///     Compares a hash of the specified plain text value to a given hash
        ///     value. Plain text is hashed with the same salt value as the original
        ///     hash.
        /// </summary>
        /// <param name="plainText">
        ///     Plain text to be verified against the specified hash. The function
        ///     does not check whether this parameter is null.
        /// </param>
        /// <param name="hashAlgorithm">
        ///     Name of the hash algorithm. Allowed values are: "MD5", "SHA1",
        ///     "SHA256", "SHA384", and "SHA512" (if any other value is specified,
        ///     MD5 hashing algorithm will be used). This value is case-insensitive.
        /// </param>
        /// <param name="hashValue">
        ///     Base64-encoded hash value produced by ComputeHash function. This value
        ///     includes the original salt appended to it.
        /// </param>
        /// <returns>
        ///     If computed hash matches the specified hash the function the return
        ///     value is true; otherwise, the function returns false.
        /// </returns>
        public bool VerifyHash(string plainText,
            EncryptionSettings.HashAlgorithmType hashAlgorithm,
            string hashValue)
        {
            // Convert base64-encoded hash value into a byte array.
            var hashWithSaltBytes = Convert.FromBase64String(hashValue);

            // We must know size of hash (without salt).
            int hashSizeInBits;

            // Size of hash is based on the specified algorithm.
            switch (hashAlgorithm)
            {
                case EncryptionSettings.HashAlgorithmType.Sha1:
                    hashSizeInBits = 160;
                    break;

                case EncryptionSettings.HashAlgorithmType.Sha256:
                    hashSizeInBits = 256;
                    break;

                case EncryptionSettings.HashAlgorithmType.Sha384:
                    hashSizeInBits = 384;
                    break;

                case EncryptionSettings.HashAlgorithmType.Sha512:
                    hashSizeInBits = 512;
                    break;

                case EncryptionSettings.HashAlgorithmType.Md5:
                    hashSizeInBits = 128;
                    break;

                default: // Must be MD5
                    hashSizeInBits = 128;
                    break;
            }

            // Convert size of hash from bits to bytes.
            var hashSizeInBytes = hashSizeInBits/8;

            // Make sure that the specified hash value is long enough.
            if (hashWithSaltBytes.Length < hashSizeInBytes)
                return false;

            // Allocate array to hold original salt bytes retrieved from hash.
            var saltBytes = new byte[hashWithSaltBytes.Length -
                                     hashSizeInBytes];

            // Copy salt from the end of the hash to the new array.
            for (var i = 0; i < saltBytes.Length; i++)
                saltBytes[i] = hashWithSaltBytes[hashSizeInBytes + i];

            // Compute a new hash string.
            var expectedHashString =
                ComputeHash(plainText, hashAlgorithm, saltBytes, EncryptionSettings.StringEncodingType.Base64, true);

            // If the computed hash matches the specified hash,
            // the plain text value must be correct.
            return hashValue == expectedHashString;
        }


        /// <summary>
        ///     Generates a hash for the given plain text value and returns either a
        ///     base64-encoded or hex-encoded result. Before the hash is computed, a generated random salt
        ///     or the passed in salt is appended to the plain text.
        /// </summary>
        /// <param name="plainText">
        ///     Plain text value to be hashed. The function does not check whether
        ///     this parameter is null.
        /// </param>
        /// <param name="hashAlgorithm">
        ///     Name of the hash algorithm. Allowed values are: "MD5", "SHA1",
        ///     "SHA256", "SHA384", and "SHA512" (if any other value is specified
        ///     MD5 hashing algorithm will be used). This value is case-insensitive.
        /// </param>
        /// <param name="saltBytes">
        ///     Salt bytes. This parameter can be null, in which case a random salt
        ///     value will be generated.
        /// </param>
        /// <param name="stringEncoding">
        ///     Name of the encoding for the string return value: Allowed values are:
        ///     "BASE64" and "HEX" (if any other value is specified BASE64 will be used)
        ///     This value is case-insensitive
        /// </param>
        /// <param name="appendSalt">
        ///     True/False value to indicate if the salt should be appended to the hashed value.
        /// </param>
        /// <returns>
        ///     Hash value formatted as a base64-encoded string.
        /// </returns>
        private static string ComputeHash(string plainText,
            EncryptionSettings.HashAlgorithmType hashAlgorithm,
            byte[] saltBytes,
            EncryptionSettings.StringEncodingType stringEncoding,
            bool appendSalt)
        {
            // If salt is not specified, generate it on the fly.
            if (saltBytes == null)
            {
                // Define min and max salt sizes.
                const int minSaltSize = 4;
                const int maxSaltSize = 8;

                // Generate a random number for the size of the salt.
                var random = new Random();
                var saltSize = random.Next(minSaltSize, maxSaltSize);

                // Allocate a byte array, which will hold the salt.
                saltBytes = new byte[saltSize];

                // Initialize a random number generator.
                var rng = new RNGCryptoServiceProvider();

                // Fill the salt with cryptographically strong byte values.
                rng.GetNonZeroBytes(saltBytes);
            }

            // Convert plain text into a byte array.
            var plainTextBytes = Encoding.UTF8.GetBytes(plainText);

            // Allocate array, which will hold plain text and salt.
            var plainTextWithSaltBytes =
                new byte[plainTextBytes.Length + saltBytes.Length];

            // Copy plain text bytes into resulting array.
            for (var i = 0; i < plainTextBytes.Length; i++)
                plainTextWithSaltBytes[i] = plainTextBytes[i];

            // Append salt bytes to the resulting array.
            for (var i = 0; i < saltBytes.Length; i++)
                plainTextWithSaltBytes[plainTextBytes.Length + i] = saltBytes[i];

            // Because we support multiple hashing algorithms, we must define
            // hash object as a common (abstract) base class. We will specify the
            // actual hashing algorithm class later during object creation.
            HashAlgorithm hash;

            // Initialize appropriate hashing algorithm class.
            switch (hashAlgorithm)
            {
                case EncryptionSettings.HashAlgorithmType.Sha1:
                    hash = new SHA1Managed();
                    break;

                case EncryptionSettings.HashAlgorithmType.Sha256:
                    hash = new SHA256Managed();
                    break;

                case EncryptionSettings.HashAlgorithmType.Sha384:
                    hash = new SHA384Managed();
                    break;

                case EncryptionSettings.HashAlgorithmType.Sha512:
                    hash = new SHA512Managed();
                    break;

                case EncryptionSettings.HashAlgorithmType.Md5:
                    hash = new MD5CryptoServiceProvider();
                    break;

                default:
                    hash = new MD5CryptoServiceProvider();
                    break;
            }

            // Compute hash value of our plain text with appended salt.
            var hashBytes = hash.ComputeHash(plainTextWithSaltBytes);

            string hashValue;

            if (appendSalt)
            {
                // Create array which will hold hash and original salt bytes.
                var hashWithSaltBytes = new byte[hashBytes.Length +
                                                 saltBytes.Length];

                // Copy hash bytes into resulting array.
                for (var i = 0; i < hashBytes.Length; i++)
                    hashWithSaltBytes[i] = hashBytes[i];

                // Append salt bytes to the result.
                for (var i = 0; i < saltBytes.Length; i++)
                    hashWithSaltBytes[hashBytes.Length + i] = saltBytes[i];

                switch (stringEncoding)
                {
                    case EncryptionSettings.StringEncodingType.Base64:
                        // Convert result into a base64-encoded string.
                        hashValue = Convert.ToBase64String(hashWithSaltBytes);
                        break;
                    case EncryptionSettings.StringEncodingType.Hex:
                        // Convert result into a base64-encoded string.
                        hashValue = string.Join(string.Empty, Array.ConvertAll(hashWithSaltBytes, x => x.ToString("X2")));
                        break;
                    default:
                        // Convert result into a base64-encoded string.
                        hashValue = Convert.ToBase64String(hashWithSaltBytes);
                        break;
                }
            }
            else
            {
                switch (stringEncoding)
                {
                    case EncryptionSettings.StringEncodingType.Base64:
                        // Convert result into a base64-encoded string.
                        hashValue = Convert.ToBase64String(hashBytes);
                        break;
                    case EncryptionSettings.StringEncodingType.Hex:
                        // Convert result into a base64-encoded string.
                        hashValue = string.Join(string.Empty, Array.ConvertAll(hashBytes, x => x.ToString("X2")));
                        break;
                    default:
                        // Convert result into a base64-encoded string.
                        hashValue = Convert.ToBase64String(hashBytes);
                        break;
                }
            }
            return hashValue;
        }

        /// <summary>
        /// Returns a random string to be used as a Salt value
        /// </summary>
        /// <param name="length">An integer defining the length of string to be returned</param>
        /// <returns></returns>
        public string GetRandomSalt(int length)
        {
            var r = new Random();
            var rString = new string(Enumerable.Range(0, length).Select(n => (char)(r.Next(32, 127))).ToArray());
            return rString;
        }
    }
}