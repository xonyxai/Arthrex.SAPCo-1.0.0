using System;
using System.Security.Cryptography;
using System.Text;

namespace Arthrex.Encryption.WinForm
{
    /// <summary>
    /// Custom encryption/decryption methods for protecting data.
    /// </summary>
    public class Encryption
    {
        public const string _encryptionKey = "A921i3213kjndfk4j3";

        /// <summary>
        /// Encrypts the specified value.
        /// </summary>
        /// <param name="value">The value to be encrypted</param>
        /// <returns>A string of the Encrypted value</returns>
        public static string Encrypt(string value)
        {
            return Encrypt(value, _encryptionKey);
        }

        /// <summary>
        /// Encrypts the specified value.
        /// </summary>
        /// <param name="value">The value to be encrypted</param>
        /// <param name="salt">The salt.</param>
        /// <returns>
        /// A string of the Encrypted value
        /// </returns>
        public static string Encrypt(string value, string salt)
        {
            byte[] results;
            var UTF8 = new UTF8Encoding();

            // Step 1. We hash the passphrase using MD5
            // We use the MD5 hash generator as the result is a 128 bit byte array
            // which is a valid length for the TripleDES encoder we use below

            var hashProvider = new MD5CryptoServiceProvider();
            byte[] TDESKey = hashProvider.ComputeHash(UTF8.GetBytes(salt));

            // Step 2. Create a new TripleDESCryptoServiceProvider object
            var TDESAlgorithm = new TripleDESCryptoServiceProvider();

            // Step 3. Setup the encoder
            TDESAlgorithm.Key = TDESKey;
            TDESAlgorithm.Mode = CipherMode.ECB;
            TDESAlgorithm.Padding = PaddingMode.PKCS7;

            // Step 4. Convert the input string to a byte[]
            byte[] dataToEncrypt = UTF8.GetBytes(value);

            // Step 5. Attempt to encrypt the string
            try
            {
                ICryptoTransform encryptor = TDESAlgorithm.CreateEncryptor();
                results = encryptor.TransformFinalBlock(dataToEncrypt, 0, dataToEncrypt.Length);
            }
            finally
            {
                // Clear the TripleDes and HashProvider services of any sensitive information
                TDESAlgorithm.Clear();
                hashProvider.Clear();
            }

            // Step 6. Return the encrypted string as a base64 encoded string
            return Convert.ToBase64String(results);
        }

        /// <summary>
        /// Decrypts the specified value.
        /// </summary>
        /// <param name="value">The value to decrypt.</param>
        /// <returns>A string of the Decrypted value</returns>
        public static string Decrypt(string value)
        {
            return Decrypt(value, _encryptionKey);
        }

        /// <summary>
        /// Decrypts the specified value.
        /// </summary>
        /// <param name="value">The value to decrypt.</param>
        /// <param name="salt">The salt.</param>
        /// <returns>
        /// A string of the Decrypted value
        /// </returns>
        public static string Decrypt(string value, string salt)
        {
            byte[] results;
            var utf8 = new UTF8Encoding();

            // Step 1. We hash the passphrase using MD5
            // We use the MD5 hash generator as the result is a 128 bit byte array
            // which is a valid length for the TripleDES encoder we use below

            var hashProvider = new MD5CryptoServiceProvider();
            byte[] TDESKey = hashProvider.ComputeHash(utf8.GetBytes(salt));

            // Step 2. Create a new TripleDESCryptoServiceProvider object
            var TDESAlgorithm = new TripleDESCryptoServiceProvider
            {
                Key = TDESKey,
                Mode = CipherMode.ECB,
                Padding = PaddingMode.PKCS7
            };


            // Step 3. Convert the input string to a byte[]
            byte[] dataToDecrypt = Convert.FromBase64String(value);

            // Step 4. Attempt to decrypt the string
            try
            {
                ICryptoTransform decryptor = TDESAlgorithm.CreateDecryptor();
                results = decryptor.TransformFinalBlock(dataToDecrypt, 0, dataToDecrypt.Length);
            }
            finally
            {
                // Clear the TripleDes and HashProvider services of any sensitive information
                TDESAlgorithm.Clear();
                hashProvider.Clear();
            }

            // Step 5. Return the decrypted string in UTF8 format
            return utf8.GetString(results);
        }

        /// <summary>
        /// Gets the unique key.
        /// </summary>
        /// <param name="maxSize">The maximum size.</param>
        /// <returns>A string of the unique key</returns>
        public static string GetUniqueKey(int maxSize)
        {
            const string a = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
            var chars = a.ToCharArray();
            int size = maxSize;
            var crypto = new RNGCryptoServiceProvider();
            var data = new byte[size];
            crypto.GetNonZeroBytes(data);
            var result = new StringBuilder(size);
            foreach (byte b in data)
            {
                result.Append(chars[b % (chars.Length - 1)]);
            }
            return result.ToString();
        }


        /// <summary>
        /// Hash a value for one way security of data.
        /// </summary>
        /// <param name="value">The value to generate the hash from</param>
        /// <returns>A string of the hashed value</returns>
        public static string Hash(string value)
        {
            //Create fixed salt for simplicity
            var saltBytes = new byte[5];

            return ComputeHash(value, "MD5", saltBytes, "BASE64", true);
        }

        /// <summary>
        /// Hashes the specified plain text.
        /// </summary>
        /// <param name="plainText">The plain text.</param>
        /// <param name="hashAlgorithm">The hash algorithm.</param>
        /// <param name="salt">The salt.</param>
        /// <param name="iterations">The number of iterations.</param>
        /// <returns>A string of the hashed value</returns>
        public static string Hash(string plainText, string hashAlgorithm, string salt, int iterations)
        {
            //Create fixed salt for simplicity
            byte[] saltBytes = Encoding.UTF8.GetBytes(salt);

            for (int i = 0; i < iterations; i++)
            {
                plainText = ComputeHash(plainText, hashAlgorithm, saltBytes, "HEX", false);
            }

            return plainText;
        }


        /// <summary>
        /// Generates a hash for the given plain text value and returns either a
        /// base64-encoded or hex-encoded result. Before the hash is computed, a generated random salt
        /// or the passed in salt is appended to the plain text.
        /// </summary>
        /// <param name="plainText">
        /// Plaintext value to be hashed. The function does not check whether
        /// this parameter is null.
        /// </param>
        /// <param name="hashAlgorithm">
        /// Name of the hash algorithm. Allowed values are: "MD5", "SHA1",
        /// "SHA256", "SHA384", and "SHA512" (if any other value is specified
        /// MD5 hashing algorithm will be used). This value is case-insensitive.
        /// </param>
        /// <param name="saltBytes">
        /// Salt bytes. This parameter can be null, in which case a random salt
        /// value will be generated.
        /// </param>
        /// <param name="stringEncoding">
        /// Name of the encoding for the string return value: Allowed values are:
        /// "BASE64" and "HEX" (if any other value is specified BASE64 will be used)
        /// This value is case-insensitive
        /// </param>
        /// <param name="appendSalt">
        /// True/False value to indicate if the salt should be appended to the hashed value.
        /// </param>
        /// <returns>
        /// Hash value formatted as a base64-encoded string.
        /// </returns>
        private static string ComputeHash(string plainText,
                                         string hashAlgorithm,
                                         byte[] saltBytes,
                                         string stringEncoding,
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
                int saltSize = random.Next(minSaltSize, maxSaltSize);

                // Allocate a byte array, which will hold the salt.
                saltBytes = new byte[saltSize];

                // Initialize a random number generator.
                var rng = new RNGCryptoServiceProvider();

                // Fill the salt with cryptographically strong byte values.
                rng.GetNonZeroBytes(saltBytes);
            }

            // Convert plain text into a byte array.
            byte[] plainTextBytes = Encoding.UTF8.GetBytes(plainText);

            // Allocate array, which will hold plain text and salt.
            byte[] plainTextWithSaltBytes =
                    new byte[plainTextBytes.Length + saltBytes.Length];

            // Copy plain text bytes into resulting array.
            for (int i = 0; i < plainTextBytes.Length; i++)
                plainTextWithSaltBytes[i] = plainTextBytes[i];

            // Append salt bytes to the resulting array.
            for (int i = 0; i < saltBytes.Length; i++)
                plainTextWithSaltBytes[plainTextBytes.Length + i] = saltBytes[i];

            // Because we support multiple hashing algorithms, we must define
            // hash object as a common (abstract) base class. We will specify the
            // actual hashing algorithm class later during object creation.
            HashAlgorithm hash;

            // Make sure hashing algorithm name is specified.
            if (hashAlgorithm == null)
                hashAlgorithm = "";

            // Initialize appropriate hashing algorithm class.
            switch (hashAlgorithm.ToUpper())
            {
                case "SHA1":
                    hash = new SHA1Managed();
                    break;

                case "SHA256":
                    hash = new SHA256Managed();
                    break;

                case "SHA384":
                    hash = new SHA384Managed();
                    break;

                case "SHA512":
                    hash = new SHA512Managed();
                    break;

                default:
                    hash = new MD5CryptoServiceProvider();
                    break;
            }

            // Compute hash value of our plain text with appended salt.
            byte[] hashBytes = hash.ComputeHash(plainTextWithSaltBytes);

            string hashValue;

            if (appendSalt)
            {

                // Create array which will hold hash and original salt bytes.
                var hashWithSaltBytes = new byte[hashBytes.Length +
                                                    saltBytes.Length];

                // Copy hash bytes into resulting array.
                for (int i = 0; i < hashBytes.Length; i++)
                    hashWithSaltBytes[i] = hashBytes[i];

                // Append salt bytes to the result.
                for (int i = 0; i < saltBytes.Length; i++)
                    hashWithSaltBytes[hashBytes.Length + i] = saltBytes[i];

                switch (stringEncoding.ToUpper())
                {
                    case "BASE64":
                        // Convert result into a base64-encoded string.
                        hashValue = Convert.ToBase64String(hashWithSaltBytes);
                        break;
                    case "HEX":
                        // Convert result into a base64-encoded string.
                        hashValue = String.Join(String.Empty, Array.ConvertAll(hashWithSaltBytes, x => x.ToString("X2")));
                        break;
                    default:
                        // Convert result into a base64-encoded string.
                        hashValue = Convert.ToBase64String(hashWithSaltBytes);
                        break;
                }

            }
            else
            {
                switch (stringEncoding.ToUpper())
                {
                    case "BASE64":
                        // Convert result into a base64-encoded string.
                        hashValue = Convert.ToBase64String(hashBytes);
                        break;
                    case "HEX":
                        // Convert result into a base64-encoded string.
                        hashValue = String.Join(String.Empty, Array.ConvertAll(hashBytes, x => x.ToString("X2")));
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
        /// Compares a hash of the specified plain text value to a given hash
        /// value. Plain text is hashed with the same salt value as the original
        /// hash.
        /// </summary>
        /// <param name="plainText">
        /// Plain text to be verified against the specified hash. The function
        /// does not check whether this parameter is null.
        /// </param>
        /// <param name="hashAlgorithm">
        /// Name of the hash algorithm. Allowed values are: "MD5", "SHA1", 
        /// "SHA256", "SHA384", and "SHA512" (if any other value is specified,
        /// MD5 hashing algorithm will be used). This value is case-insensitive.
        /// </param>
        /// <param name="hashValue">
        /// Base64-encoded hash value produced by ComputeHash function. This value
        /// includes the original salt appended to it.
        /// </param>
        /// <returns>
        /// If computed hash matches the specified hash the function the return
        /// value is true; otherwise, the function returns false.
        /// </returns>
        public static bool VerifyHash(string plainText,
                                      string hashAlgorithm,
                                      string hashValue)
        {
            // Convert base64-encoded hash value into a byte array.
            byte[] hashWithSaltBytes = Convert.FromBase64String(hashValue);

            // We must know size of hash (without salt).
            int hashSizeInBits;

            // Make sure that hashing algorithm name is specified.
            if (hashAlgorithm == null)
                hashAlgorithm = "";

            // Size of hash is based on the specified algorithm.
            switch (hashAlgorithm.ToUpper())
            {
                case "SHA1":
                    hashSizeInBits = 160;
                    break;

                case "SHA256":
                    hashSizeInBits = 256;
                    break;

                case "SHA384":
                    hashSizeInBits = 384;
                    break;

                case "SHA512":
                    hashSizeInBits = 512;
                    break;

                default: // Must be MD5
                    hashSizeInBits = 128;
                    break;
            }

            // Convert size of hash from bits to bytes.
            var hashSizeInBytes = hashSizeInBits / 8;

            // Make sure that the specified hash value is long enough.
            if (hashWithSaltBytes.Length < hashSizeInBytes)
                return false;

            // Allocate array to hold original salt bytes retrieved from hash.
            byte[] saltBytes = new byte[hashWithSaltBytes.Length -
                                        hashSizeInBytes];

            // Copy salt from the end of the hash to the new array.
            for (int i = 0; i < saltBytes.Length; i++)
                saltBytes[i] = hashWithSaltBytes[hashSizeInBytes + i];

            // Compute a new hash string.
            string expectedHashString =
                        ComputeHash(plainText, hashAlgorithm, saltBytes, "BASE64", true);

            // If the computed hash matches the specified hash,
            // the plain text value must be correct.
            return (hashValue == expectedHashString);
        }
    }
}
