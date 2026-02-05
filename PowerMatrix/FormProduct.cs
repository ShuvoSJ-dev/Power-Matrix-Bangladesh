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
    public partial class FormProduct : Form
    {
        private DataAccess Da { get; set; }
        public FormProduct()
        {
            InitializeComponent();
            this.Da = new DataAccess();

            this.PopulateGridView();
        }
        private void PopulateGridView(string sql = "select * from Product;")
        {
            var ds = this.Da.ExecuteQuery(sql);

            this.dgvProduct.AutoGenerateColumns = false;
            this.dgvProduct.DataSource = ds.Tables[0];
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

        private void btnOrder_Click(object sender, EventArgs e)
        {
            
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            FormReport re = new FormReport();
            re.Show();

            this.Hide();
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            FormUsers users = new FormUsers();
            users.Show();

            this.Hide();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to Logout?", "Exit message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var sql = "SELECT * FROM Product WHERE PName = '" + this.txtSearch.Text + "';";
            this.PopulateGridView(sql);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var sql = "select * from Product where PName like '" + this.txtSearch.Text + "%';";
            this.PopulateGridView(sql);
        }

        private void btnShowDetails_Click(object sender, EventArgs e)
        {
            this.PopulateGridView();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblTimeAndDate.Text = DateTime.Now.ToString();
        }
    }
}
