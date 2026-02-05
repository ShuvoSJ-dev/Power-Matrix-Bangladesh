using PowerMatrix;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PowerMatrix
{
    public partial class FormAddProduct : Form
    {
        private DataAccess Da { get; set; }
        public FormAddProduct()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGridView();
            this.AutoGenaratedID();
        }

        private void PopulateGridView(string sql = "select * from Product;")
        {
            var ds = this.Da.ExecuteQuery(sql);

            this.dgvAddProduct.AutoGenerateColumns = false;
            this.dgvAddProduct.DataSource = ds.Tables[0];
        }
        private void btnShowDetails_Click(object sender, EventArgs e)
        {
            this.PopulateGridView();
        }

        private void AutoGenaratedID()
        {
            string sql = "SELECT MAX(PID) FROM Product;";
            var ds = this.Da.ExecuteQuery(sql);
            var oldId = ds.Tables[0].Rows[0][0]?.ToString();

            if (string.IsNullOrEmpty(oldId))
            {
                this.txtProductID.Text = "P-001";
                return;
            }

            String[] tmp = oldId.Split('-');
            int num = Convert.ToInt32(tmp[1]);
            string newId = "P-" + (++num).ToString("d3");
            this.txtProductID.Text = newId;
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToSave())
                {
                    MessageBox.Show("Please fill all the empty fields");
                    return;
                }

                var query = "select * from Product where PID = '" + this.txtProductID.Text + "'";
                DataTable dt = this.Da.ExecuteQueryTable(query);

                if (dt.Rows.Count == 1)
                {
                    MessageBox.Show("Product already exists. Use the Update button to modify it.");
                    return;
                }

                var sql = @"INSERT INTO Product (PID, PName, Category, BuyingPrice, SellingPrice, Brand, PQuantity)
                    VALUES ('" + this.txtProductID.Text + "', '" + this.txtProductName.Text + "', '" + this.txtCategory.Text + "', '" + this.txtBuyingPrice.Text + "', '" + this.txtSellingPrice.Text + "', '" + this.txtBrand.Text + "', '" + this.txtQuntity.Text + "');";
                int count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show("Product added successfully!");
                else
                    MessageBox.Show("Failed to add product.");

                this.PopulateGridView();
                this.ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error occurred: " + exc.Message);
            }
        }



            private bool IsValidToSave()
        {
            if (string.IsNullOrEmpty(this.txtProductID.Text) || string.IsNullOrEmpty(this.txtProductName.Text) ||
                string.IsNullOrEmpty(this.txtCategory.Text) ||string.IsNullOrEmpty(this.txtBuyingPrice.Text) ||
                string.IsNullOrEmpty(this.txtSellingPrice.Text) ||string.IsNullOrEmpty(this.txtBrand.Text) ||
                string.IsNullOrEmpty(this.txtQuntity.Text))
                return false;
            else
                return true;
        }


        private void btnClear_Click(object sender, EventArgs e)
        {
            this.ClearAll();
            
        }

        private void ClearAll()
        {
            this.txtProductID.Clear();
            this.txtQuntity.Clear();
            this.txtBrand.Clear();
            this.txtSellingPrice.Clear();
            this.txtBuyingPrice.Clear();
            this.txtCategory.Clear();
            this.txtProductName.Clear();


            this.dgvAddProduct.ClearSelection();

            this.AutoGenaratedID();
        }



        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you want to exit application?", "Exit message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
            FormAdminDeshBoard fadb = new FormAdminDeshBoard();
            fadb.Show();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToSave())
                {
                    MessageBox.Show("Please fill all the empty fields");
                    return;
                }

                var query = "select * from Product where PID = '" + this.txtProductID.Text + "'";
                DataTable dt = this.Da.ExecuteQueryTable(query);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Product does not exist. Use the Add button to insert a new product.");
                    return;
                }

                var sql = @"UPDATE Product
                    SET PName = '" + this.txtProductName.Text + @"',
                        Category = '" + this.txtCategory.Text + @"',
                        BuyingPrice = '" + this.txtBuyingPrice.Text + @"',
                        SellingPrice = '" + this.txtSellingPrice.Text + @"',
                        Brand = '" + this.txtBrand.Text + @"',
                        PQuantity = '" + this.txtQuntity.Text + @"'
                    WHERE PID = '" + this.txtProductID.Text + "';";
                int count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show("Product updated successfully!");
                else
                    MessageBox.Show("Failed to update product.");

                this.PopulateGridView();
                this.ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error occurred: " + exc.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(this.txtProductID.Text))
                {
                    MessageBox.Show("Please enter a Product ID to delete.");
                    return;
                }

                var query = "SELECT * FROM Product WHERE PID = '" + this.txtProductID.Text + "'";
                DataTable dt = this.Da.ExecuteQueryTable(query);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Product does not exist.");
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to delete this product?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.No)
                {
                    return;
                }

                var sql = "DELETE FROM Product WHERE PID = '" + this.txtProductID.Text + "'";
                int count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show("Product deleted successfully!");
                else
                    MessageBox.Show("Failed to delete product.");

                this.PopulateGridView();
                this.ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error occurred: " + exc.Message);
            }
        }

        private void txtautosearch_TextChanged(object sender, EventArgs e)
        {
            var sql = "select * from Product where PName like '" + this.txtautosearch.Text + "%';";
            this.PopulateGridView(sql);
        }

        private void dgvAddProduct_DoubleClick(object sender, EventArgs e)
        {
            this.txtProductID.Text = this.dgvAddProduct.CurrentRow.Cells["PID"].Value.ToString();
            this.txtProductName.Text = this.dgvAddProduct.CurrentRow.Cells["PName"].Value.ToString();
            this.txtCategory.Text = this.dgvAddProduct.CurrentRow.Cells["Category"].Value.ToString();
            this.txtBuyingPrice.Text = this.dgvAddProduct.CurrentRow.Cells["BuyingPrice"].Value.ToString();
            this.txtSellingPrice.Text = this.dgvAddProduct.CurrentRow.Cells["SellingPrice"].Value.ToString();
            this.txtBrand.Text = this.dgvAddProduct.CurrentRow.Cells["Brand"].Value.ToString();
            this.txtQuntity.Text = this.dgvAddProduct.CurrentRow.Cells["PQuantity"].Value.ToString();
        }

        private void dgvAddProduct_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAddProduct.Rows[e.RowIndex];

                this.txtProductID.Text = row.Cells["PID"].Value.ToString();
                this.txtProductName.Text = row.Cells["PName"].Value.ToString();
                this.txtCategory.Text = row.Cells["Category"].Value.ToString();
                this.txtBuyingPrice.Text = row.Cells["BuyingPrice"].Value.ToString();
                this.txtSellingPrice.Text = row.Cells["SellingPrice"].Value.ToString();
                this.txtBrand.Text = row.Cells["Brand"].Value.ToString();
                this.txtQuntity.Text = row.Cells["PQuantity"].Value.ToString();
            }
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            this.ClearAll();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblTimeAndDate.Text = DateTime.Now.ToString();
        }
    }
}
