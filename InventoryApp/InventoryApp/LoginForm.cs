using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace InventoryApp
{
    public partial class LoginForm : Form
    {
        public string Username { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username.Length == 0 || password.Length == 0)
            {
                MessageBox.Show("Enter both username and password.", "Sign In",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = Db.GetConnection())
                using (var cmd = new SqlCommand(
                    "SELECT PasswordHash, PasswordSalt FROM Users WHERE Username = @Username", con))
                {
                    cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read() &&
                            PasswordHasher.Verify(password, (byte[])reader["PasswordSalt"],
                                                  (byte[])reader["PasswordHash"]))
                        {
                            Username = username;
                            DialogResult = DialogResult.OK;
                            return;
                        }
                    }
                }

                MessageBox.Show("Invalid username or password.", "Sign In",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            using (var signUp = new SignUpForm())
            {
                signUp.ShowDialog(this);
            }
        }
    }
}
