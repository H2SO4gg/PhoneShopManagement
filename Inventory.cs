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
    public partial class Inventory : Form

    {

        private DataAccess Da { get; set; }

        public Inventory()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }

        private void Inventory_Load(object sender, EventArgs e)
        {
            this.mobileTableAdapter2.Fill(this.sampelproDataSet11.Mobile);
            this.mobileTableAdapter1.Fill(this.sampelproDataSet1.Mobile);
            dgvInventory.Show();

            dtpDateAdder.Format = DateTimePickerFormat.Custom;
            dtpDateAdder.CustomFormat = " ";
            btnBack.Visible = true;
            ToggleInventoryInputs(false);
            dgvInventory.Visible = true;
            btnDelete.Visible = false;
            dgvInventory.ClearSelection();
            this.PopulateGridView();
            btnBack.Visible = true;


        }
        private void ToggleInventoryInputs(bool show, bool isEditMode = false)
        {
            pnlCrud.Visible = show;


            btnSave.Visible = show && !isEditMode;
            btnUpdate.Visible = show && isEditMode;
            txtID.ReadOnly = isEditMode;

            if (show) txtName.Focus();
        }
        private void ResetCrudFields()
        {
            txtID.Clear();
            txtName.Clear();
            txtModel.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            dtpDateAdder.Value = DateTime.Now;
            dtpDateAdder.Checked = false;
            
            dtpDateAdder.Format = DateTimePickerFormat.Custom;
            dtpDateAdder.CustomFormat = " ";
        }
        private void ReturnToListMode()
        {
            ToggleInventoryInputs(false);
            dgvInventory.Visible = true;

            btnAdd.Visible = true;
            btnEdit.Visible = true;
            btnDelete.Visible = false;
            btnSearch.Visible = true;
            txtSearch.Visible = true;

            dgvInventory.ClearSelection();
            ResetCrudFields();
        }


        private void AutoIdGenerate()
        {
            var query = "SELECT MAX(Id) FROM Mobile;";
            var dt = this.Da.ExecuteQueryTable(query);

            string oldId = dt.Rows[0][0].ToString();

            if (string.IsNullOrEmpty(oldId))
            {
                txtID.Text = "M-001";
                return;
            }
            var parts = oldId.Split('-');
            int num = Convert.ToInt32(parts[1]);       
            num++;                                     
            txtID.Text = "M-" + num.ToString("D3");  
        }

        private void PopulateGridView(string sql = "select * from Mobile;")
        {
            var ds = this.Da.ExecuteQuery(sql);

            this.dgvInventory.AutoGenerateColumns = false;
            this.dgvInventory.DataSource = ds.Tables[0];

            dgvInventory.ClearSelection();
        }




        private void dtpDateAdder_ValueChanged(object sender, EventArgs e)
        {
            dtpDateAdder.Format = DateTimePickerFormat.Custom;
            dtpDateAdder.CustomFormat = "yyyy-MM-dd";
        }



        private void btnAdd_Click(object sender, EventArgs e)
        {
            txtID.ReadOnly = true;

            dgvInventory.ClearSelection();
            ToggleInventoryInputs(true, false);

            dgvInventory.Visible = false;
            btnAdd.Visible = false;
            btnDelete.Visible = false;
            btnEdit.Visible = false;
            btnSearch.Visible = false;
            txtSearch.Visible = false;

            ResetCrudFields();
            AutoIdGenerate();
            txtID.Text = txtID.Text; 
            dtpDateAdder.Checked = false;
            txtName.Focus();
        }

        private void btnCalcel_Click(object sender, EventArgs e)
        {
            ToggleInventoryInputs(false);
            dgvInventory.Visible = true;

            btnAdd.Visible = true;
            btnEdit.Visible = true;
            btnDelete.Visible = false;
            btnSearch.Visible = true;
            txtSearch.Visible = true;
            btnBack.Visible = true;

            dgvInventory.ClearSelection();
            ResetCrudFields();

        }

        private void dgvInventory_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtID.Text = dgvInventory.CurrentRow.Cells[0].Value?.ToString();
                txtName.Text = dgvInventory.CurrentRow.Cells[1].Value?.ToString();
                txtModel.Text = dgvInventory.CurrentRow.Cells[2].Value?.ToString();
                txtPrice.Text = dgvInventory.CurrentRow.Cells[3].Value?.ToString();
                txtQuantity.Text = dgvInventory.CurrentRow.Cells[4].Value?.ToString();
                dtpDateAdder.Value = DateTime.ParseExact(
                    dgvInventory.CurrentRow.Cells[5].Value.ToString(),
                    "dd-MM-yyyy",
                    System.Globalization.CultureInfo.InvariantCulture
                );

                ToggleInventoryInputs(true, true); 
                dgvInventory.Visible = false;
                btnSave.Visible = false; 
                btnDelete.Visible = true;
                btnAdd.Visible = false;
                btnEdit.Visible = false;
                btnSearch.Visible = false;
                btnBack.Visible = false;
                txtSearch.Visible = false;
            }
        }




        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvInventory.CurrentRow == null)
            {
                MessageBox.Show("Please select a row first.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtID.Text = dgvInventory.CurrentRow.Cells[0].Value.ToString();
            txtName.Text = dgvInventory.CurrentRow.Cells[1].Value.ToString();
            txtModel.Text = dgvInventory.CurrentRow.Cells[2].Value.ToString();
            txtPrice.Text = dgvInventory.CurrentRow.Cells[3].Value.ToString();
            txtQuantity.Text = dgvInventory.CurrentRow.Cells[4].Value.ToString();
            dtpDateAdder.Value = DateTime.ParseExact(
                dgvInventory.CurrentRow.Cells[5].Value.ToString(),
                "dd-MM-yyyy",
                System.Globalization.CultureInfo.InvariantCulture
            );

            ToggleInventoryInputs(true, true); 
            dgvInventory.Visible = false;
            btnAdd.Visible = false;
            btnEdit.Visible = false;
            btnDelete.Visible = true;
            btnSearch.Visible = false;
            txtSearch.Visible = false;
            btnBackEdit.Visible = true;

        }


        private void Inventory_MouseClick(object sender, MouseEventArgs e)
        {
            dgvInventory.ClearSelection();
            btnSearch.Visible = true;
            txtSearch.Visible = true;
            this.ActiveControl = null;
            PopulateGridView();
        }

        private void txtQuantity_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                Control ctrl = (Control)sender;

                if (ctrl == txtQuantity)
                {
                    btnSave.PerformClick();
                    return;
                }
                this.SelectNextControl(ctrl, true, true, true, true);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Visible = true;
            txtSearch.Focus();
            btnSearch.Visible = false;


        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            string sql = "SELECT * FROM Mobile WHERE " +
                         "Id LIKE '%" + keyword + "%' OR " +
                         "Name LIKE '%" + keyword + "%' OR " +
                         "Model LIKE '%" + keyword + "%';";

            PopulateGridView(sql);
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                txtSearch.Clear();
                txtSearch.Visible = false;
                btnSearch.Visible = true;
                PopulateGridView(); 
                dgvInventory.ClearSelection();
            }
        }

        private void dgvInventory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dtpDateAdder_ValueChanged_1(object sender, EventArgs e)
        {
            dtpDateAdder.Format = DateTimePickerFormat.Custom;
            dtpDateAdder.CustomFormat = "dd-MM-yyyy";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ReturnToListMode();
        }

      
        private void txtQuantity_KeyDown_2(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                this.SelectNextControl((Control)sender, true, true, true, true);
                if (((Control)sender).Name == "txtQuantity")
                {
                    if (btnSave.Visible) btnSave.PerformClick();
                    else if (btnUpdate.Visible) btnUpdate.PerformClick();
                }

            }
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            if (dgvInventory.CurrentRow == null)
            {
                MessageBox.Show("No row selected to update.");
                return;
            }
            try
            {
                string id = txtID.Text.Trim();
                string name = txtName.Text.Trim();
                string model = txtModel.Text.Trim();
                string price = txtPrice.Text.Trim();
                string quantity = txtQuantity.Text.Trim();
                string date = dtpDateAdder.Value.ToString("dd-MM-yyyy");

                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(model) ||
                    string.IsNullOrEmpty(price) || string.IsNullOrEmpty(quantity))
                {
                    MessageBox.Show("Please fill in all fields.");
                    return;
                }
                string sql = "UPDATE Mobile SET Name = '" + name +
                             "', Model = '" + model +
                             "', Price = '" + price +
                             "', Quantity = '" + quantity +
                             "', Date = '" + date +
                             "' WHERE Id = '" + id + "';";

                int result = this.Da.ExecuteDMLQuery(sql);

                if (result == 1)
                {
                    MessageBox.Show("Mobile updated successfully!");

                    this.PopulateGridView();
                    ReturnToListMode();

                    foreach (DataGridViewRow row in dgvInventory.Rows)
                    {
                        if (row.Cells[0].Value.ToString() == id)
                        {
                            row.Selected = true;
                            dgvInventory.CurrentCell = row.Cells[0];
                            break;
                        }
                    }
                    txtName.Clear();
                    txtModel.Clear();
                    txtPrice.Clear();
                    txtQuantity.Clear();
                    dtpDateAdder.Value = DateTime.Now;

                    ToggleInventoryInputs(false);
                    dgvInventory.Visible = true;
                    btnAdd.Visible = true;
                    btnDelete.Visible = false;
                    btnEdit.Visible = true;
                    btnSearch.Visible = true;
                    txtSearch.Visible = true;



                }
                else
                {
                    MessageBox.Show("Update failed.");
                }

                btnCancel.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (dgvInventory.CurrentRow == null)
            {
                MessageBox.Show("Please select a row first.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string id = dgvInventory.CurrentRow.Cells[0].Value.ToString();    // Id column
            string name = dgvInventory.CurrentRow.Cells[1].Value.ToString();  // Name column

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete '{name}' from inventory?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    string sql = $"DELETE FROM Mobile WHERE Id = '" + id + "';";
                    int count = this.Da.ExecuteDMLQuery(sql);

                    if (count == 1)
                    {
                        MessageBox.Show($"{name} has been deleted successfully!");
                        PopulateGridView();     
                        dgvInventory.ClearSelection(); 
                        txtID.Clear();
                        txtName.Clear();
                        txtModel.Clear();
                        txtPrice.Clear();
                        txtQuantity.Clear();
                        dtpDateAdder.Value = DateTime.Now;
                    }
                    else
                    {
                        MessageBox.Show("Delete failed!");
                    }
                    btnCancel.Visible = true;
                    btnSearch.Visible = false;
                    txtSearch.Visible = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtID.Text) || string.IsNullOrEmpty(txtName.Text) ||
                    string.IsNullOrEmpty(txtModel.Text) || string.IsNullOrEmpty(txtPrice.Text) ||
                    string.IsNullOrEmpty(txtQuantity.Text) || string.IsNullOrEmpty(dtpDateAdder.Text))
                {
                    MessageBox.Show("Please fill all the fields");
                    return;
                }
                string date = dtpDateAdder.Value.ToString("dd-MM-yyyy");
                string sql = "INSERT INTO Mobile (Id, Name, Model, Date, Price, Quantity) " +
                             "VALUES ('" + txtID.Text + "', '" + txtName.Text + "', '" + txtModel.Text + "', '" + date + "', '" + txtPrice.Text + "', '" + txtQuantity.Text + "');";

                int count = this.Da.ExecuteDMLQuery(sql);
                if (count == 1)
                    MessageBox.Show("Mobile added successfully!");
                else
                    MessageBox.Show("Failed to add mobile.");
                ReturnToListMode();

                this.PopulateGridView();

                string newID = txtID.Text;
                txtName.Clear();
                txtModel.Clear();
                txtPrice.Clear();
                txtQuantity.Clear();
                txtID.Clear();
                
                dtpDateAdder.Checked = false;
                AutoIdGenerate();


                
                foreach (DataGridViewRow row in dgvInventory.Rows)
                {
                    if (row.Cells[0].Value != null && row.Cells[0].Value.ToString() == newID)
                    {
                        row.Selected = true;
                        dgvInventory.CurrentCell = row.Cells[0];
                        break;
                    }
                }
                txtName.Focus();
            }

            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void pnlCrud_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnBackEdit_Click(object sender, EventArgs e)
        {
            btnBackEdit.Visible = false;
            pnlCrud.Visible = false;
            dgvInventory.Visible = true;
            btnAdd.Visible = true;
            btnEdit.Visible = true; 
            btnSearch.Visible = true;
            txtSearch.Visible = true;
            btnBack.Visible = true;
        }
        private readonly Form _parent;
        public Inventory(Form parent)
        {
            InitializeComponent();
            this.Da = new DataAccess();
            _parent = parent; 
        }

        private void btnBack_Click(object sender, EventArgs e)
        {

            _parent?.Show();
            this.Close();
        }
    }


}