using System;
using System.ComponentModel;

namespace Arthrex.Encryption.WinForm
{
    /// <summary>
    ///     Class EncryptionSettings.
    /// </summary>
    public class EncryptionSettings
    {
        /// <summary>
        ///     Gets or sets the encryption key.
        /// </summary>
        /// <value>The encryption key.</value>
        public string EncryptionKey { get; set; }

        /// <summary>
        ///     Gets or sets the hash algorithm.
        /// </summary>
        /// <value>The hash algorithm.</value>
        public HashAlgorithmType HashAlgorithm { get; set; }

        /// <summary>
        ///     Gets or sets the string encoding.
        /// </summary>
        /// <value>The string encoding.</value>
        public StringEncodingType StringEncoding { get; set; }

        #region Enums

        /// <summary>
        ///     Specifies the algorithm used for generating message authentication codes (MACs).
        /// </summary>
        /// <tocexclude />
        public enum HashAlgorithmType
        {
            /// <summary>
            ///     The Message Digest 5 (MD5) hashing algorithm.  Due to collision problems with MD5, Microsoft recommends SHA256.
            /// </summary>
            [Obsolete("This hash algorithm is obsolete. Use Sha256 or higher.", false)]
            [Description("MD5")] Md5,

            /// <summary>
            ///     The Secure Hashing Algorithm 2 (SHA-2), using a 256-bit digest
            /// </summary>
            [Description("SHA256")] Sha256,

            /// <summary>
            ///     The Secure Hashing Algorithm 2 (SHA-2), using a 384-bit digest
            /// </summary>
            [Description("SHA384")] Sha384,

            /// <summary>
            ///     The Secure Hashing Algorithm 2 (SHA-2), using a 512-bit digest
            /// </summary>
            [Description("SHA512")] Sha512,

            /// <summary>
            ///     The Secure Hashing Algorithm (SHA1).  Due to collision problems with MD5, Microsoft recommends SHA256.
            /// </summary>
            [Obsolete("This hash algorithm is obsolete. Use Sha256 or higher.", false)]
            [Description("SHA1")] Sha1
        }

        /// <summary>
        ///     Determine how strings are encoded
        /// </summary>
        /// <tocexclude />
        public enum StringEncodingType
        {
            /// <summary>
            ///     Converts the value of an array of 8-bit unsigned integers to its equivalent string representation that is encoded with base-64 digits.
            /// </summary>
            [Description("BASE64")] Base64,

            /// <summary>
            ///     Converts a subset of an array of 8-bit unsigned integers to its equivalent string representation that is encoded with uppercase hex characters
            /// </summary>
            [Description("HEX")] Hex
        }

        #endregion Enums
    }
}