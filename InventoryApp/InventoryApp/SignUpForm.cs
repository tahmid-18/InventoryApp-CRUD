using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace InventoryApp
{
    public partial class SignUpForm : Form
    {
        public SignUpForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username.Length < 3)
            {
                ShowWarning("Username must be at least 3 characters.");
                return;
            }
            if (password.Length < 6)
            {
                ShowWarning("Password must be at least 6 characters.");
                return;
            }
            if (password != txtConfirm.Text)
            {
                ShowWarning("Passwords do not match.");
                return;
            }

            try
            {
                byte[] salt = PasswordHasher.CreateSalt();
                byte[] hash = PasswordHasher.Hash(password, salt);

                using (SqlConnection con = Db.GetConnection())
                using (var cmd = new SqlCommand(
                    "INSERT INTO Users (Username, PasswordHash, PasswordSalt) " +
                    "VALUES (@Username, @Hash, @Salt)", con))
                {
                    cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                    cmd.Parameters.Add("@Hash", SqlDbType.VarBinary, 32).Value = hash;
                    cmd.Parameters.Add("@Salt", SqlDbType.VarBinary, 16).Value = salt;
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Account created. You can sign in now.", "Sign Up",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ShowWarning("That username is already taken.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowWarning(string message)
        {
            MessageBox.Show(message, "Sign Up", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
