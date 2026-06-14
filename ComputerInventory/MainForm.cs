using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComputerInventory
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
              this.equipmentTableAdapter.Fill(this.computerInventoryDBDataSet.Equipment);
            {
                this.equipmentTableAdapter.Fill(this.computerInventoryDBDataSet.Equipment);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            equipmentBindingSource.AddNew();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            equipmentBindingSource.RemoveCurrent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();

                equipmentBindingSource.EndEdit();

                tableAdapterManager.UpdateAll(computerInventoryDBDataSet);

                MessageBox.Show("Изменения сохранены");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.equipmentTableAdapter.Fill(this.computerInventoryDBDataSet.Equipment);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            equipmentBindingSource.Filter =$"InventoryNumber LIKE '%{txtSearch.Text}%'" + $" OR Name LIKE '%{txtSearch.Text}%'";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
