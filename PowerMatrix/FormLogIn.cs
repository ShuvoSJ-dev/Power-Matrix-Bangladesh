using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PowerMatrix
{
    public partial class FormLogin : Form
    {
        private DataAccess Da { get; set; }
        public FormLogin()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (String.IsNullOrEmpty(this.txtUserId.Text) || String.IsNullOrEmpty(this.txtPassword.Text))
                {
                    MessageBox.Show("UserId and Password can not be empty.");
                    return;
                }

                string sql = "select * from Users where UID = '" + this.txtUserId.Text + "' and UPassword = '" + this.txtPassword.Text + "';";
                DataSet ds = this.Da.ExecuteQuery(sql);

                if (ds.Tables[0].Rows.Count == 1)
                {
                    var name = ds.Tables[0].Rows[0][1].ToString();
                    this.Hide();

                    if (ds.Tables[0].Rows[0][3].ToString().Equals("Admin"))
                    {
                        new FormAdminDeshBoard(name, this).Show();
                        this.txtUserId.Text = "";
                        this.txtPassword.Text = "";
                    }
                    else if (ds.Tables[0].Rows[0][3].ToString().Equals("Employee"))
                    {
                        new FormEmployeeDeshBoard(name, this).Show();
                        this.txtUserId.Text = "";
                        this.txtPassword.Text = "";
                    }
                    
                }
                else
                {
                    MessageBox.Show("Wrong UserID or Password.");
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured.");
            }
        }
        private void btnClear_Click_1(object sender, EventArgs e)
        {
            this.txtUserId.Clear();
            this.txtPassword.Clear();
        }
    }
}
