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
    public partial class FormUsers : Form
    {
        private DataAccess Da { get; set; }
        public FormUsers()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGridView();
            this.AutoIdGenerate();
        }

        private void PopulateGridView(string sql = "select * from Users;")
        {
            var ds = this.Da.ExecuteQuery(sql);

            this.dgvUser.AutoGenerateColumns = false;
            this.dgvUser.DataSource = ds.Tables[0];
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you want to exit application?", "Exit message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnDeshboard_Click(object sender, EventArgs e)
        {
            FormAdminDeshBoard deshBoard = new FormAdminDeshBoard();
            deshBoard.Show();

            this.Hide();
        }

        private void btnProduct_Click(object sender, EventArgs e)
        {
            FormProduct product = new FormProduct();
            product.Show();

            this.Hide();
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to Logout?", "Exit message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnShowDetails_Click(object sender, EventArgs e)
        {
            this.PopulateGridView();
            this.ClearAll();
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {

            try
            {
                if (!this.IsValidToSave())
                {
                    MessageBox.Show("Please fill all the empty fields");
                    return;
                }

                var query = "select * from Users where UID = '" + this.txtUserID.Text + "'";
                DataTable dt = this.Da.ExecuteQueryTable(query);

                if (dt.Rows.Count == 1)
                {
                    MessageBox.Show("User already exists. Use the Update button to modify it.");
                    return;
                }

                string joiningDate = this.dtpJoining.Value.ToString("yyyy-MM-dd");

                var sql = @"INSERT INTO Users (UID, UName, UPassword, URole, UAddress, UPhone, UEmail, JoiningDate)
                    VALUES ('" + this.txtUserID.Text + "', '" + this.txtUsername.Text + "', '" + this.txtPassword.Text + "', '" + this.txtRole.Text + "', '" + this.txtAddress.Text + "', '" + this.txtPhone.Text + "', '" + this.txtEmail.Text + "', '" + joiningDate + "');";

                int count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show("User added successfully!");
                else
                    MessageBox.Show("Failed to add User.");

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

            if (string.IsNullOrEmpty(this.txtUserID.Text) || string.IsNullOrEmpty(this.txtUsername.Text) || string.IsNullOrEmpty(this.txtEmail.Text) || string.IsNullOrEmpty(this.txtPassword.Text) || string.IsNullOrEmpty(this.txtPhone.Text) || string.IsNullOrEmpty(this.txtRole.Text) || string.IsNullOrEmpty(this.dtpJoining.Text))
                return false;
            else
                return true;

        }

        private void FormAllProduct_Load(object sender, EventArgs e)
        {
            this.dgvUser.ClearSelection();
            this.AutoIdGenerate();
        }

        private void AutoIdGenerate()
        {
            string sql = "SELECT MAX(UID) FROM Users;";
            var ds = this.Da.ExecuteQuery(sql);
            var oldId = ds.Tables[0].Rows[0][0]?.ToString();

            if (string.IsNullOrEmpty(oldId))
            {
                this.txtUserID.Text = "U-001";
                return;
            }

            String[] tmp = oldId.Split('-');
            int num = Convert.ToInt32(tmp[1]);
            string newId = "U-" + (++num).ToString("d3");
            this.txtUserID.Text = newId;

        }
        private void ClearAll()
        {

            this.txtUsername.Clear();
            this.txtEmail.Clear();
            this.txtPassword.Clear();
            this.txtUserID.Clear();
            this.txtAddress.Clear();
            this.txtPhone.Clear();
            this.txtRole.Clear();
            this.dtpJoining.Value = DateTime.Now;
            this.dgvUser.ClearSelection();
            this.AutoIdGenerate();
        }

        private void txtAutoSearch_TextChanged(object sender, EventArgs e)
        {
            var sql = "select * from Users where UName like '" + this.txtAutoSearch.Text + "%';";
            this.PopulateGridView(sql);
        }

        private void txtUserID_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.ClearAll();
        }

        private void dgvUser_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUser.Rows[e.RowIndex];

                this.txtUserID.Text = row.Cells["UID"].Value.ToString();
                this.txtUsername.Text = row.Cells["UName"].Value.ToString();
                this.txtPassword.Text = row.Cells["UPassword"].Value.ToString();
                this.txtRole.Text = row.Cells["URole"].Value.ToString();
                this.txtAddress.Text = row.Cells["UAddress"].Value.ToString();
                this.txtPhone.Text = row.Cells["UPhone"].Value.ToString();
                this.txtEmail.Text = row.Cells["UEmail"].Value.ToString();
                this.dtpJoining.Text = row.Cells["JoiningDate"].Value.ToString();
            }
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

                
                var query = "select * from Users where UID = '" + this.txtUserID.Text + "'";
                DataTable dt = this.Da.ExecuteQueryTable(query);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("User does not exist. Use the Add button to create a new user.");
                    return;
                }

                
                string joiningDate = this.dtpJoining.Value.ToString("yyyy-MM-dd");

                
                var sql = @"UPDATE Users 
                    SET UName = '" + this.txtUsername.Text + @"',
                        UPassword = '" + this.txtPassword.Text + @"',
                        URole = '" + this.txtRole.Text + @"',
                        UAddress = '" + this.txtAddress.Text + @"',
                        UPhone = '" + this.txtPhone.Text + @"',
                        UEmail = '" + this.txtEmail.Text + @"',
                        JoiningDate = '" + joiningDate + @"'
                    WHERE UID = '" + this.txtUserID.Text + "';";

                
                int count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show("User updated successfully!");
                else
                    MessageBox.Show("Failed to update user.");

                this.PopulateGridView();
                this.ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error occurred: " + exc.Message);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(this.txtUserID.Text))
                {
                    MessageBox.Show("Please enter a valid User ID.");
                    return;
                }

               
                var query = "select * from Users where UID = '" + this.txtUserID.Text + "'";
                DataTable dt = this.Da.ExecuteQueryTable(query);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("User does not exist.");
                    return;
                }

              
                DialogResult result = MessageBox.Show("Are you sure you want to remove this user?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.No)
                    return;

                var sql = "DELETE FROM Users WHERE UID = '" + this.txtUserID.Text + "';";

                int count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show("User removed successfully!");
                else
                    MessageBox.Show("Failed to remove user.");

                this.PopulateGridView();
                this.ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error occurred: " + exc.Message);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblTimeAndDate.Text = DateTime.Now.ToString();
        }
    }
}
