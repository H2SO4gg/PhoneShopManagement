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
    public partial class FormAdmin : Form
    {

        private bool isEditMode = false;
        private bool isEditingRow = false;

        private DataAccess Da { get; set; }
        public FormAdmin()
        {
            InitializeComponent();
            this.Da = new DataAccess();

            this.dgvEmployee.CellValueChanged += dgvEmployee_CellValueChanged;
        }
        private void PopulateGridView(string sql = "SELECT * FROM Employee;")
        {
            var ds = this.Da.ExecuteQuery(sql);
            dgvEmployee.AutoGenerateColumns = false; 
            dgvEmployee.DataSource = ds.Tables[0];
            dgvEmployee.ClearSelection();
        }
        private void FormAdmin_Load(object sender, EventArgs e)
        {
            this.employeeTableAdapter.Fill(this.sampelproDataSet2.Employee);

            panelCrud.Hide();
            panelEmployeeList.Hide();
            dgvEmployee.ClearSelection();

            btnSalesman.Show();
            btnInventory.Show();
            btnSave.Hide();
            btnAdd.Show();
            btnUpdate.Hide();
            btnDelete.Hide();
            btnBack.Hide();
            txtSearch.Show();
            dgvEmployee.Show();

        }

        private void btnSalesman_Click(object sender, EventArgs e)
        {
            panelCrud.Hide();  
            panelEmployeeList.Show();  

            btnSalesman.Hide();
            btnInventory.Hide();
            txtSearch.Show();
            btnBack.Show();
            btnAdd.Show();
            btnEdit.Show();
            btnDelete.Hide();
            btnSave.Hide();
            dgvEmployee.ClearSelection();

           


        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            Inventory I1 = new Inventory();
            I1.ShowDialog();
            this.Hide();
        }



        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var sql = @"select * from Employee 
            where Name like '" + this.txtSearch.Text + @"%' 
               or Id like '" + this.txtSearch.Text + @"%' 
               or Role like '" + this.txtSearch.Text + @"%';";

            this.PopulateGridView(sql);

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            panelCrud.Hide();
            panelEmployeeList.Hide(); 

          
            btnSalesman.Show();
            btnInventory.Show();
            btnSave.Hide();
            btnAdd.Hide();
            btnUpdate.Hide();
            btnDelete.Hide();
            btnBack.Hide();


            dgvEmployee.ClearSelection();

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvEmployee.CurrentRow == null)
            {
                MessageBox.Show("Please select a row first.");
                return;
            }

            isEditMode = true;
            isEditingRow = true;

           
            panelEmployeeList.Hide();  
            panelCrud.Show();  

            txtID.Text = dgvEmployee.CurrentRow.Cells[0].Value.ToString();
            txtName.Text = dgvEmployee.CurrentRow.Cells[1].Value.ToString();
            txtRole.Text = dgvEmployee.CurrentRow.Cells[2].Value.ToString();
            txtSalary.Text = dgvEmployee.CurrentRow.Cells[3].Value.ToString();

            
            btnSave.Hide();
            btnAdd.Hide();
            btnUpdate.Show();
            btnDelete.Show();
          
            btnBack.Hide();
            txtSearch.Hide();
            btnBackEdit.Show();
            txtID.ReadOnly = true; 
        }

        private void dgvEmployee_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
           
        }

       
        private void dgvEmployee_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (!isEditMode) return; 

            if (e.Control is TextBox tb)
            {
                tb.TextChanged -= Tb_TextChanged; 
                tb.TextChanged += Tb_TextChanged;
            }
        }
        private void Tb_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void dgvEmployee_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEmployee.CurrentRow == null) return;

            
            if (isEditingRow)
            {
                txtID.Text = dgvEmployee.CurrentRow.Cells[0].Value.ToString();
                txtName.Text = dgvEmployee.CurrentRow.Cells[1].Value.ToString();
                txtRole.Text = dgvEmployee.CurrentRow.Cells[2].Value.ToString();
                txtSalary.Text = dgvEmployee.CurrentRow.Cells[3].Value.ToString();
            }
            else
            {
                
                if (dgvEmployee.SelectedRows.Count > 0)
                {
                    btnEdit.Show();
                    btnDelete.Show();
                    btnSave.Hide();
                    btnAdd.Hide();
                }
                else
                {
                    btnEdit.Hide();
                    btnDelete.Hide();
                    btnSave.Hide();
                    btnAdd.Show();
                    btnBackEdit.Show();
                }
            }
        }


        private void dgvEmployee_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex == -1) 
            {
               ClearSelection();
            }
        }

        private void dgvEmployee_MouseDown(object sender, MouseEventArgs e)
        {
            var hit = dgvEmployee.HitTest(e.X, e.Y);
            if (hit.RowIndex == -1) 
            {
                ClearSelection();
            }
        }

        private void FormAdmin_MouseClick(object sender, MouseEventArgs e)
        {
            dgvEmployee.ClearSelection();
           
        }

        private void btnBackEdit_Click(object sender, EventArgs e)
        {
            panelCrud.Hide();  
            panelEmployeeList.Show();  

          
            btnSalesman.Show();
            btnInventory.Show();
            btnAdd.Show();
            btnSave.Hide();
            btnUpdate.Hide();
            btnDelete.Hide();
            btnBack.Hide();
            dgvEmployee.Enabled = true;
            dgvEmployee.ClearSelection();
            btnBack.Visible = true;
            isEditingRow = false;
            isEditMode = false;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvEmployee.CurrentRow == null && string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("No row selected to update.");
                return;
            }

            try
            {
                string id = txtID.Text.Trim();
                string name = txtName.Text.Trim();
                string role = txtRole.Text.Trim();
                string salary = txtSalary.Text.Trim();

                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(role) || string.IsNullOrEmpty(salary))
                {
                    MessageBox.Show("Please fill in all fields.");
                    return;
                }

               
                string sql = "UPDATE Employee SET Name = '" + name + "', Role = '" + role + "', Salary = '" + salary + "' WHERE Id = '" + id + "';";
                int result = this.Da.ExecuteDMLQuery(sql);

                if (result == 1)
                {
                    MessageBox.Show("Employee updated successfully!");
                    isEditingRow = false;

                    this.PopulateGridView();
                    txtID.Clear();
                    txtName.Clear();
                    txtRole.Clear();
                    txtSalary.Clear();

                  
                    foreach (DataGridViewRow row in dgvEmployee.Rows)
                    {
                        if (row.Cells[0].Value?.ToString() == id)
                        {
                            row.Selected = true;
                            dgvEmployee.CurrentCell = row.Cells[0];
                            break;
                        }
                    }

                    btnBackEdit.PerformClick();
                }
                else
                {
                    MessageBox.Show("Update failed.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvEmployee.CurrentRow == null)
            {
                MessageBox.Show("Please select a row first.");
                return;
            }

            string id = dgvEmployee.CurrentRow.Cells[0].Value.ToString();

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this employee?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                string sql = "DELETE FROM Employee WHERE Id = '" + id + "';";
                int count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                {
                    MessageBox.Show("Employee deleted successfully!");
                    PopulateGridView();
                    dgvEmployee.ClearSelection();
                    btnBack.Show();
                    this.PopulateGridView();
                    txtID.Clear();
                    txtName.Clear();
                    txtRole.Clear();
                    txtSalary.Clear();
                    btnBackEdit_Click(sender, e);

                }
                else
                {
                    MessageBox.Show("Delete failed.");
                }
            }
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtID.Text) ||
                    string.IsNullOrWhiteSpace(txtName.Text) ||
                    string.IsNullOrWhiteSpace(txtRole.Text) ||
                    string.IsNullOrWhiteSpace(txtSalary.Text))
                {
                    MessageBox.Show("Please fill all the fields");
                    return;
                }

                string sql = "INSERT INTO Employee (Id, Name, Role, Salary) " +
                             "VALUES ('" + txtID.Text + "', '" + txtName.Text + "', '" + txtRole.Text + "', '" + txtSalary.Text + "');";

                int count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show("Employee added successfully!");

                else
                    MessageBox.Show("Failed to add employee.");

                this.PopulateGridView();

               
                txtID.Clear();
                txtName.Clear();
                txtRole.Clear();
                txtSalary.Clear();

        btnBackEdit_Click(sender, e);
                dgvEmployee.Enabled = true;

              
                AutoIdGenerate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void AutoIdGenerate()
        {
            var query = "select max(Id) from Employee;";
            var dt = this.Da.ExecuteQueryTable(query);

            string oldId = dt.Rows.Count > 0 ? dt.Rows[0][0]?.ToString() : null;

            if (string.IsNullOrWhiteSpace(oldId))
            {
                txtID.Text = "S-001"; 
                return;
            }

            var s = oldId.Split('-');
            int num = 0;
            if (s.Length == 2 && int.TryParse(s[1], out num))
            {
                txtID.Text = "S-" + (++num).ToString("D3");
            }
            else
            {
               
                txtID.Text = "S-001";
            }
        }



        private void btnAdd_Click(object sender, EventArgs e)
        {
            
            panelEmployeeList.Hide();
            panelCrud.Show();

            isEditMode = false;
            isEditingRow = false;

            txtName.Clear();
            txtRole.Clear();
            txtSalary.Clear();

            
            AutoIdGenerate();
            txtID.ReadOnly = true;

            
            btnAdd.Hide();
            btnSave.Show();
            btnUpdate.Hide();
            btnDelete.Hide();
            btnBackEdit.Show();

            btnBack.Hide();
            txtSearch.Hide();
            dgvEmployee.Enabled = false;
            txtName.Focus();
        }




        private void dgvEmployee_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvEmployee.SelectedRows.Count > 0)
            {
                btnEdit.Show();
                btnDelete.Show();
                btnBack.Hide();  
            }
        }
        private void ClearSelection()
        {
            dgvEmployee.ClearSelection();
            btnEdit.Hide();
            btnDelete.Hide();
            btnBack.Show();   
        }

        private void txtSalary_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; 

                Control ctrl = (Control)sender;

                if (ctrl == txtSalary) 
                {
                    btnSave.PerformClick(); 
                    return;
                }

           
                this.SelectNextControl(ctrl, true, true, true, true);
            }
        }

        
       

        private void btnSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Visible=true;
            btnSearch.Visible = false;
            txtSearch.Focus();

        }

        private void lblSalary_Click(object sender, EventArgs e)
        {

        }
    }
}

