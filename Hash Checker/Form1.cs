using System;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace Hash_Checker
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            lblResult.Text = "Choose a file and compare hashes to see the result.";
            lblResult.ForeColor = Color.Black;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // Nothing needed here for now
        }

        private void btnChooseFile_Click(object sender, EventArgs e)
        {
            using OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Title = "Select a file to hash";
            openFileDialog.Filter = "All files (*.*)|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;

                txtFilePath.Text = filePath;

                try
                {
                    string hash = CalculateSHA256(filePath);

                    txtCalculatedHash.Text = hash;

                    lblResult.Text = "Hash calculated. Paste the expected SHA256 hash and click Compare Hashes.";
                    lblResult.ForeColor = Color.Black;
                    lblResult.BackColor = SystemColors.Control;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Could not calculate the SHA256 hash:\n\n" + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void btnCompare_Click(object sender, EventArgs e)
        {
            string calculatedHash = CleanHash(txtCalculatedHash.Text);
            string expectedHash = CleanHash(txtExpectedHash.Text);

            if (string.IsNullOrWhiteSpace(calculatedHash))
            {
                lblResult.Text = "Please choose a file first.";
                lblResult.ForeColor = Color.DarkOrange;
                lblResult.BackColor = Color.LightYellow;
                return;
            }

            if (string.IsNullOrWhiteSpace(expectedHash))
            {
                lblResult.Text = "Please paste the expected SHA256 hash.";
                lblResult.ForeColor = Color.DarkOrange;
                lblResult.BackColor = Color.LightYellow;
                return;
            }

            if (calculatedHash.Equals(expectedHash, StringComparison.OrdinalIgnoreCase))
            {
                lblResult.Text = "MATCH: The hashes are identical.";
                lblResult.ForeColor = Color.DarkGreen;
                lblResult.BackColor = Color.Honeydew;
            }
            else
            {
                lblResult.Text = "NO MATCH: The hashes are different.";
                lblResult.ForeColor = Color.DarkRed;
                lblResult.BackColor = Color.MistyRose;
            }
        }

        private void btnCopyHash_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtCalculatedHash.Text))
            {
                Clipboard.SetText(txtCalculatedHash.Text);
                lblResult.Text = "Calculated hash copied to clipboard.";
                lblResult.ForeColor = Color.Black;
                lblResult.BackColor = SystemColors.Control;
            }
            else
            {
                lblResult.Text = "There is no calculated hash to copy yet.";
                lblResult.ForeColor = Color.DarkOrange;
                lblResult.BackColor = Color.LightYellow;
            }
        }

        private string CalculateSHA256(string filePath)
        {
            using FileStream stream = File.OpenRead(filePath);
            using SHA256 sha256 = SHA256.Create();

            byte[] hashBytes = sha256.ComputeHash(stream);

            StringBuilder builder = new StringBuilder();

            foreach (byte b in hashBytes)
            {
                builder.Append(b.ToString("x2"));
            }

            return builder.ToString();
        }

        private string CleanHash(string input)
        {
            return input
                .Trim()
                .Replace(" ", "")
                .Replace("-", "")
                .Replace("\r", "")
                .Replace("\n", "");
        }

       
    }
}