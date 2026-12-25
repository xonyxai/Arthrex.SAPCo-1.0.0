using System;

namespace Arthrex.Encryption.WinForm
{
    /// <summary>
    ///     Interface IEncryptionService
    /// </summary>
    public interface IEncryptionService
    {
        /// <summary>
        ///     Encrypts the specified value, uses MD5.  Please use the Encrypt256 method.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <returns>System.String.</returns>
        [Obsolete("This method is obsolete as it uses 3Des and MD5. Use Encrypt256.", false)]
        string Encrypt(EncryptionPackage package);

        /// <summary>
        ///     Decrypts the specified value, uses MD5.  Please use the Decrypt256 method.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <returns>System.String.</returns>
        [Obsolete("This method is obsolete as it uses 3Des and MD5. Use Decrypt256.", false)]
        string Decrypt(EncryptionPackage package);

        /// <summary>
        ///     Encrypts the specified value, uses Aes and Sha256.
        /// </summary>
        /// <param name="package">The package type includes text to be encrypted and a salt.  Salt is required.</param>
        /// <returns>System.String.</returns>
        string AesEncrypt256(EncryptionPackage package);

        /// <summary>
        ///     Decrypts the specified value, uses Aes and  Sha256.
        /// </summary>
        /// <param name="package">The package type includes text to be decrypted and a salt.  Salt is required.</param>
        /// <returns>System.String.</returns>
        string AesDecrypt256(EncryptionPackage package);
        
        /// <summary>
        ///     Gets the unique key.
        /// </summary>
        /// <param name="maxSize">The maximum size.</param>
        /// <returns>System.String.</returns>
        string GetUniqueKey(int maxSize);

        /// <summary>
        ///     Hashes the specified plain text.
        /// </summary>
        /// <param name="plainText">The plain text.</param>
        /// <returns>System.String.</returns>
        string Hash(string plainText);

        /// <summary>
        ///     Hashes the specified plain text.
        /// </summary>
        /// <param name="plainText">The plain text.</param>
        /// <param name="hashAlgorithm">The hash algorithm.</param>
        /// <param name="salt">The salt.</param>
        /// <param name="iterations">The iterations.</param>
        /// <returns>System.String.</returns>
        string Hash(string plainText, EncryptionSettings.HashAlgorithmType hashAlgorithm, string salt, int iterations);

        /// <summary>
        ///     Verifies the hash.
        /// </summary>
        /// <param name="plainText">The plain text.</param>
        /// <param name="hashAlgorithm">The hash algorithm.</param>
        /// <param name="hashValue">The hash value.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        bool VerifyHash(string plainText, EncryptionSettings.HashAlgorithmType hashAlgorithm, string hashValue);

        /// <summary>
        /// Returns a random string to be used as a Salt value
        /// </summary>
        /// <param name="length">An integer defining the length of string to be returned</param>
        /// <returns></returns>
        string GetRandomSalt(int length);

    }
}