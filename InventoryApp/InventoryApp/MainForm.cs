using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace InventoryApp
{
    public partial class MainForm : Form
    {
        private int selectedId;   // 0 means no row is selected

        public bool LoggedOut { get; private set; }

        public MainForm(string username)
        {
            InitializeComponent();
            lblUser.Text = "Signed in as: " + username;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }

        // ---------- READ (with search) ----------
        private void LoadProducts()
        {
            try
            {
                using (SqlConnection con = Db.GetConnection())
                using (var cmd = new SqlCommand(
                    "SELECT ProductID, ProductName, Category, Price, Quantity, Supplier, DateAdded " +
                    "FROM Products " +
                    "WHERE ProductName LIKE @Search OR Category LIKE @Search OR Supplier LIKE @Search " +
                    "ORDER BY ProductID", con))
                using (var adapter = new SqlDataAdapter(cmd))
                {
                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 102).Value =
                        "%" + txtSearch.Text.Trim() + "%";

                    var table = new DataTable();
                    adapter.Fill(table);
                    dgvProducts.DataSource = table;
                }
                ClearInputs();
            }
            catch (SqlException ex)
            {
                ShowError(ex);
            }
        }

        // ---------- CREATE ----------
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryReadInputs(out decimal price, out int quantity)) return;

            try
            {
                using (SqlConnection con = Db.GetConnection())
                using (var cmd = new SqlCommand(
                    "INSERT INTO Products (ProductName, Category, Price, Quantity, Supplier) " +
                    "VALUES (@Name, @Category, @Price, @Quantity, @Supplier)", con))
                {
                    AddProductParameters(cmd, price, quantity);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadProducts();
                ShowInfo("Product added.");
            }
            catch (SqlException ex)
            {
                ShowError(ex);
            }
        }

        // ---------- UPDATE ----------
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                ShowWarning("Click a row in the table first.");
                return;
            }
            if (!TryReadInputs(out decimal price, out int quantity)) return;

            try
            {
                using (SqlConnection con = Db.GetConnection())
                using (var cmd = new SqlCommand(
                    "UPDATE Products SET ProductName = @Name, Category = @Category, Price = @Price, " +
                    "Quantity = @Quantity, Supplier = @Supplier WHERE ProductID = @Id", con))
                {
                    AddProductParameters(cmd, price, quantity);
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = selectedId;
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadProducts();
                ShowInfo("Product updated.");
            }
            catch (SqlException ex)
            {
                ShowError(ex);
            }
        }

        // ---------- DELETE ----------
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                ShowWarning("Click a row in the table first.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Delete \"" + txtName.Text + "\"?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                using (SqlConnection con = Db.GetConnection())
                using (var cmd = new SqlCommand("DELETE FROM Products WHERE ProductID = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = selectedId;
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadProducts();
                ShowInfo("Product deleted.");
            }
            catch (SqlException ex)
            {
                ShowError(ex);
            }
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // header clicked

            DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
            selectedId = Convert.ToInt32(row.Cells["ProductID"].Value);
            txtName.Text = row.Cells["ProductName"].Value.ToString();
            txtCategory.Text = row.Cells["Category"].Value.ToString();
            txtPrice.Text = row.Cells["Price"].Value.ToString();
            txtQuantity.Text = row.Cells["Quantity"].Value.ToString();
            txtSupplier.Text = row.Cells["Supplier"].Value.ToString();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            ClearInputs();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoggedOut = true;
            Close();
        }

        private bool TryReadInputs(out decimal price, out int quantity)
        {
            price = 0;
            quantity = 0;

            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtCategory.Text) ||
                string.IsNullOrWhiteSpace(txtSupplier.Text))
            {
                ShowWarning("Name, Category and Supplier are required.");
                return false;
            }
            if (!decimal.TryParse(txtPrice.Text, out price) || price < 0 || price > 99999999.99m)
            {
                ShowWarning("Price must be a number from 0 to 99999999.99.");
                return false;
            }
            if (!int.TryParse(txtQuantity.Text, out quantity) || quantity < 0)
            {
                ShowWarning("Quantity must be a whole number, 0 or more.");
                return false;
            }
            return true;
        }

        private void AddProductParameters(SqlCommand cmd, decimal price, int quantity)
        {
            cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = txtName.Text.Trim();
            cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 50).Value = txtCategory.Text.Trim();
            cmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = price;
            cmd.Parameters["@Price"].Precision = 10;
            cmd.Parameters["@Price"].Scale = 2;
            cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;
            cmd.Parameters.Add("@Supplier", SqlDbType.NVarChar, 100).Value = txtSupplier.Text.Trim();
        }

        private void ClearInputs()
        {
            selectedId = 0;
            txtName.Clear();
            txtCategory.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            txtSupplier.Clear();
            dgvProducts.ClearSelection();
        }

        private void ShowInfo(string message) =>
            MessageBox.Show(message, "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private void ShowWarning(string message) =>
            MessageBox.Show(message, "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private void ShowError(Exception ex) =>
            MessageBox.Show("Database error: " + ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
