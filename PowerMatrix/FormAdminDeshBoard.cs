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
    public partial class FormAdminDeshBoard : Form
    {
        private FormLogin Fl { set; get; }
        private DataAccess Da { get; set; }
        public FormAdminDeshBoard()
        {
            InitializeComponent();

        }
        public FormAdminDeshBoard(FormLogin Fl, bool isAdmin)
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.Fl = Fl;
        }
        public FormAdminDeshBoard(string info, FormLogin fl) : this()
        {
            this.lblUsername.Text += info.ToUpper();
            this.Fl = fl;
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you want to exit application?", "Exit message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to Logout?", "Exit message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void lblTimeAndDate_Click(object sender, EventArgs e)
        {

        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            this.Close();
            FormAddProduct back = new FormAddProduct();
            back.Show();
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            FormUsers users = new FormUsers();
            users.Show();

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
            FormReport report = new FormReport();
            report.Show();

            this.Hide();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblTimeAndDate.Text = DateTime.Now.ToString();
        }
    }
}
