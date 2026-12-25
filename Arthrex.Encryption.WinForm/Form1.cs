using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Arthrex.Encryption.WinForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            button2.Enabled = false;
            
        }




        private void OnClick_EncryptButton(object sender, EventArgs e)
        {
            if (!textBox1.Text.IsNullOrEmpty())
            {
                textBox1.Text = textBox1.Text.Encrypt();
            }

            button1.Enabled = false;
            button2.Enabled = true;
        }

        private void OnClick_DecryptButton(object sender, EventArgs e)
        {
            if (!textBox1.Text.IsNullOrEmpty())
            {
                textBox1.Text = textBox1.Text.Decrypt();
            }

            button2.Enabled = false;
            button1.Enabled = true;
        }

        private void PasswordTextBox(object sender, EventArgs e)
        {
            
        }
    }
}
