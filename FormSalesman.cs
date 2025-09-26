using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhoneShopPro
{
    public partial class FormSalesman : Form
    {
        private DataAccess Da { get; set; }

        private List<CartItem> cart = new List<CartItem>();


        public FormSalesman()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            this.mobileTableAdapter1.Fill(this.sampelproDataSet2.Mobile);
            this.mobileTableAdapter.Fill(this.sampelproDataSet.Mobile);

            panelCart.Visible = false;
            dGVSalesman.Visible = false;
            dGVSalesman.AutoGenerateColumns = true;
            dGVSalesman.AllowUserToAddRows = false;
            comboBox1.SelectedIndex =0;
            comboBox1.Items.Add("None");
            comboBox1.Items.Add("5%");
            comboBox1.Items.Add("10%");
            comboBox1.Items.Add("15%");
            comboBox1.SelectedIndex = 0;
            comboBox1.SelectedIndexChanged += new EventHandler(comboBox1_SelectedIndexChanged);
           dGVSalesman.ClearSelection();

            pictureBox1.Visible = true;


        }


        private void txtproductname_TextChanged(object sender, EventArgs e)
        {

            string keyword = txtproductname.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                dGVSalesman.Visible = false;
                return;
            }

            string sql = "SELECT * FROM Mobile " +
                 "WHERE Name LIKE '%" + txtproductname.Text + "%' " +
                 "OR Model LIKE '%" + txtproductname.Text + "%';";

            PopulateGridView(sql);
        }
       

        private void PopulateGridView(string sql = "select * from Mobile;")
        {
            var ds = this.Da.ExecuteQuery(sql);

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                this.dGVSalesman.AutoGenerateColumns = true;
                this.dGVSalesman.DataSource = ds.Tables[0];
                dGVSalesman.Visible = true;
                dGVSalesman.ClearSelection();
            }
            else
            {
                dGVSalesman.DataSource = null;
                dGVSalesman.Visible = false; 
            }
        }
        private void ClearCartSelection()
        {
          
            dgvCart.ClearSelection();  
        }


        private void btnaddtocart_Click(object sender, EventArgs e)
        {
            if (dGVSalesman.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product first.");
                return;
            }

            var row = dGVSalesman.SelectedRows[0];
            var item = new CartItem
            {
                ProductId = row.Cells[0].Value.ToString(),  
                Name = row.Cells[1].Value.ToString(), 
                Model = row.Cells[2].Value.ToString(),  
                Price = Convert.ToDecimal(row.Cells[3].Value), 
                Quantity = (int)numQuantity.Value         
            };

            cart.Add(item);
            MessageBox.Show($"{item.Name} {item.Model} added to cart!");
        }





        private void btmviewcart_Click_1(object sender, EventArgs e)
        {
            panelCart.Visible = true;
            PopulateCartGrid();
            pictureBox1.Visible = false;

            
            
            

        }

        private void dGVSalesman_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtproductname_TextChanged_1(object sender, EventArgs e)
        {
            string keyword = txtproductname.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                dGVSalesman.DataSource = null;
                dGVSalesman.Visible = false;
                return;
            }

            string sql = "SELECT * FROM Mobile " +
                         "WHERE Name LIKE '%" + keyword + "%' " +
                         "OR Model LIKE '%" + keyword + "%';";

            PopulateGridView(sql);
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void PopulateCartGrid()
        {
           
            DataTable cartTable = new DataTable();
            cartTable.Columns.Add("ID");
            cartTable.Columns.Add("Name");
            cartTable.Columns.Add("Model");
            cartTable.Columns.Add("Price");
            cartTable.Columns.Add("Quantity");
            cartTable.Columns.Add("Total");

            
            foreach (var item in cart)
            {
                cartTable.Rows.Add(item.ProductId, item.Name, item.Model, item.Price, item.Quantity, item.Price * item.Quantity);
            }

           
            dgvCart.DataSource = cartTable;

            CalculateAndUpdateCartTotal();
        }

        private void CalculateAndUpdateCartTotal()
        {
            decimal subtotal = 0;
            decimal vatAndShipping = 0;
            decimal grandTotal = 0;
            decimal discount = 0;


            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                if (row.Cells[3].Value != null && row.Cells[4].Value != null)
                {
                    decimal price = Convert.ToDecimal(row.Cells[3].Value);  
                    int quantity = Convert.ToInt32(row.Cells[4].Value);      
                    subtotal += price * quantity;  
                }
            }

            lblSubtotal.Text = subtotal.ToString("F2");
            vatAndShipping = subtotal * 0.15m;
            grandTotal = subtotal + vatAndShipping;
            if (comboBox1.SelectedItem.ToString() == "5%")
            {
                discount = grandTotal * 0.05m;  
            }
            else if (comboBox1.SelectedItem.ToString() == "10%")
            {
                discount = grandTotal * 0.10m; 
            }
            else if (comboBox1.SelectedItem.ToString() == "15%")
            {
                discount = grandTotal * 0.15m;  
            }

            
            grandTotal -= discount;

            lblTotal.Text = grandTotal.ToString("F2");


        }


        private void btnback_Click(object sender, EventArgs e)
        {
            panelCart.Visible = false;
            pictureBox1.Visible = true;
            dGVSalesman.ClearSelection();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateAndUpdateCartTotal();
            ClearCartSelection();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("");
        }
    }

}

