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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
        }
        

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

            DataAccess da = new DataAccess();

            string sql = "SELECT * FROM FormLogin WHERE Username = '" + this.txtName.Text.ToLower() + "' AND Password = '" + this.txtPassword.Text.ToLower() + "'";

            DataTable dt = da.ExecuteQueryTable(sql);

            if (dt.Rows.Count == 1)
            {

                //if (dt.Rows.Count == 1)
                //{
                if (dt.Rows[0][3].ToString() == "Admin")
                {
                    MessageBox.Show("Valid user ");
                    FormAdmin Fa = new FormAdmin();
                    Fa.ShowDialog();
                    this.Close();
                 
                }
                else if (dt.Rows[0][3].ToString().Equals("Salesman"))
                {
                    MessageBox.Show("Valid User");
                    FormSalesman s1 = new FormSalesman();
                    s1.ShowDialog();

                    this.Close();
                }
                    this.Hide();
                
            }
            else 
            { 
                MessageBox.Show("Invalid User");
                txtPassword.Clear();
                txtName.Focus();
            }

               


            
            
        }

        private void txtName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                txtPassword.Focus();
            }

        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnLogin.PerformClick();
            }

        }
    }
}
