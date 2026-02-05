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
    public partial class FormOrder : Form
    {
        private object txtOrderId;
        private object dgvProduct;

        private DataAccess Da { get; set; }
        public object DateTime { get; private set; }

        public FormOrder()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.AutoIdGenerate();

            this.PopulateGridView();
        }

        private void PopulateGridView(string sql = "select * from Product;")
        {
            var ds = this.Da.ExecuteQuery(sql);

            this.dgvOrder.AutoGenerateColumns = false;
            this.dgvOrder.DataSource = ds.Tables[0];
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
            FormEmployeeDeshBoard deshBoard = new FormEmployeeDeshBoard();
            deshBoard.Show();

            this.Hide();
        }

        private void btnProduct_Click(object sender, EventArgs e)
        {
            
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            
        }

        private void btnUser_Click(object sender, EventArgs e)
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
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var sql = "select * from Product where PName = '" + this.txtSearch.Text + "';";
            this.PopulateGridView(sql);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var sql = "select * from Product where PName like '" + this.txtSearch.Text + "%';";
            this.PopulateGridView(sql);
        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            string value = txtDiscount.Text;

            if (value == "")
            {

            }
            else
            {
                decimal totalAmount = decimal.Parse(txtTotalAmount.Text);

                decimal discount = decimal.Parse(value);
                decimal payable = ((100 - discount) / 100) * totalAmount;

                this.txtPayableAmount.Text = payable.ToString();
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToConfirm())
                {
                    MessageBox.Show("Fill all data Please ");
                    return;
                }
                var query = "select * from Buyer where OrderId = '" + this.txtOrderID.Text + "'";
                DataTable dt = this.Da.ExecuteQueryTable(query);
                if (dt.Rows.Count == 1)
                {



                    //int count = this.Da.ExecuteDMLQuery(sql);


                }
                else
                {
                    var sql = "INSERT INTO Buyer VALUES('" + this.txtCustomerName.Text + "', '" + this.txtCostomerNumber.Text + "', '" + this.dtpOrderDate.Text + "', " + this.txtOrderID.Text + ", '" + this.txtProduct.Text + "', " + this.txtUnitPrice.Text + ", " + this.nudQuantity.Text + ", " + this.txtTotalAmount.Text + ", " + this.txtDiscount.Text + ", " + this.txtPayableAmount.Text + ", '" + this.cbPaymentType.Text + "');";
                    int count = this.Da.ExecuteDMLQuery(sql);
                    if (count == 1)
                        MessageBox.Show("Data has been added properly");
                    else
                        MessageBox.Show("Data hasn't been added properly");

                    this.PopulateGridView();
                    this.ClearAll();
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occurred, please check: " + exc.Message);
            }

            /*
            DGVPrinter printer = new DGVPrinter();


            printer.Title = "\r\n\r\nPower Matrix LTD.";
            printer.SubTitle = "Dhaka,Bangladesh\r\n Phone : 0123456789";
            StringFormat format = new StringFormat(StringFormatFlags.LineLimit | StringFormatFlags.NoClip);

            printer.PageNumbers = true;
            printer.PageNumberInHeader = false;
            printer.PorportionalColumns = true;
            printer.HeaderCellAlignment = StringAlignment.Near ;
            printer.Footer = "Discount: " + txtDiscount.Text + "%\r\nTotal Bill:\r\n\r\nThank You for Your Purchase!";

            printer.FooterSpacing = 15;
            //printer.PrintDataGridView();
            */
        }
        private bool IsValidToConfirm()
        {
            if (string.IsNullOrEmpty(this.txtOrderID.Text) || string.IsNullOrEmpty(this.txtCustomerName.Text) ||
                string.IsNullOrEmpty(this.dtpOrderDate.Text) || string.IsNullOrEmpty(this.txtProduct.Text) ||
                string.IsNullOrEmpty(this.txtUnitPrice.Text) || string.IsNullOrEmpty(this.nudQuantity.Text) ||
                string.IsNullOrEmpty(this.txtTotalAmount.Text) || string.IsNullOrEmpty(this.txtDiscount.Text) ||
                string.IsNullOrEmpty(this.txtPayableAmount.Text) || string.IsNullOrEmpty(this.cbPaymentType.Text))
                return false;
            else
                return true;
        }



        private void AutoIdGenerate()
        {
            var query = "select max(OrderId) from Buyer;";
            var dt = this.Da.ExecuteQueryTable(query);
            var oldId = dt.Rows[0][0].ToString();
            string[] temp = oldId.Split('-');
            var num = Convert.ToInt32(temp[1]);
            var newId = "O-" + (++num).ToString("d3");

            this.txtOrderID.Text = newId;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.ClearAll();
        }
        private void ClearAll()
        {
            this.txtOrderID.Text = "";
            this.txtCustomerName.Clear();
            this.dtpOrderDate.Text = "";
            this.txtProduct.Clear();
            this.txtUnitPrice.Clear();
            this.nudQuantity.Value = 0;
            this.txtTotalAmount.Clear();
            this.txtDiscount.Clear();
            this.txtPayableAmount.Clear();
            this.cbPaymentType.SelectedIndex = -1;

            this.txtSearch.Clear();
            this.txtSearch.Clear();

            this.dgvOrder.ClearSelection();

            this.AutoIdGenerate();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            decimal price = decimal.Parse(txtUnitPrice.Text);
            decimal qty = decimal.Parse(nudQuantity.Text);

            decimal totalPrice = price * qty;
            this.txtTotalAmount.Text = totalPrice.ToString();
        }

        private void dgvOrder_DoubleClick_1(object sender, EventArgs e)
        {
            this.txtProduct.Text = this.dgvOrder.CurrentRow.Cells["PName"].Value.ToString();


            this.txtUnitPrice.Text = this.dgvOrder.CurrentRow.Cells["SellingPrice"].Value.ToString();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
         
        }
    }
}
