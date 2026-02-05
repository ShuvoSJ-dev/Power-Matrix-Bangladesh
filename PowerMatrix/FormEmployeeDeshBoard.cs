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
    public partial class FormEmployeeDeshBoard : Form
    {
        public FormLogin Fl { set; get; }
        private DataAccess Da { get; set; }
        public FormEmployeeDeshBoard()
        {
            InitializeComponent();
        }
        public FormEmployeeDeshBoard(FormLogin Fl, bool isEmployee)
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.Fl = Fl;
        }

        public FormEmployeeDeshBoard(string info, FormLogin fl) : this()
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

        private void btnProduct_Click(object sender, EventArgs e)
        {
            FormEProduct eproduct = new FormEProduct();
            eproduct.Show();

            this.Hide();
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            FormOrder order = new FormOrder();
            order.Show();

            this.Hide();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblTimeAndDate.Text = DateTime.Now.ToString();
        }
    }
}
