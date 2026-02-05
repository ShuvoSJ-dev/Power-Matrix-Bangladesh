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
    public partial class FormReport : Form
    {
        private DataAccess Da { get; set; }
        public FormReport()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGridView();
        }

        private void PopulateGridView(string sql = "select * from OrderTable;")
        {
            var ds = this.Da.ExecuteQuery(sql);

            this.dgvSalesReport.AutoGenerateColumns = false;
            this.dgvSalesReport.DataSource = ds.Tables[0];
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

        private void FormReport_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'mydbDataSet3.OrderTable' table. You can move, or remove it, as needed.
            this.orderTableTableAdapter.Fill(this.mydbDataSet3.OrderTable);

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblDate.Text = DateTime.Now.ToString();
        }

        private void btnDateSearch_Click(object sender, EventArgs e)
        {

        }
    }
}
