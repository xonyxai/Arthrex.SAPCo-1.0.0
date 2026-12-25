namespace Arthrex.Encryption.WinForm
{
    /// <summary>
    ///     Class EncryptionPackage.
    /// </summary>
    public class EncryptionPackage
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="EncryptionPackage" /> class.
        /// </summary>
        /// <param name="text">The text to be encrypted or decrypted</param>
        /// <param name="salt">The salt to be used during encryption/decryption.  No default value is provided for newer Encryption methods</param>
        public EncryptionPackage(string text, string salt = null)
        {
            Text = text;
            Salt = salt;
        }

        /// <summary>
        ///     Gets or sets the text to be encrypted/decrypted.
        /// </summary>
        /// <value>The text to be encrypted or decrypted</value>
        public string Text { get; set; }

        /// <summary>
        ///     Gets or sets the salt value for encryption.
        /// </summary>
        /// <value>The salt to be used during encryption/decryption.  No default value is provided for newer Encryption methods</value>
        public string Salt { get; set; }
    }
}