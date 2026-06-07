using System;
using System.Windows.Forms;
using DecodeVaultApp.Services;

namespace DecodeVaultApp.UI
{
    public partial class MainForm : Form
    {
        private readonly CustomerService _customerService;

        public MainForm()
        {
            InitializeComponent();
            _customerService = new CustomerService();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgvCustomers.DataSource = _customerService.GetAllCustomers();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtBoxName.Text) && !string.IsNullOrEmpty(txtBoxEmail.Text))
            {
                bool success = _customerService.CreateCustomer(txtBoxName.Text.Trim(), txtBoxEmail.Text.Trim());
                if (success)
                {
                    RefreshGrid();
                    txtBoxName.Clear();
                    txtBoxEmail.Clear();
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvCustomers.CurrentRow.Cells["CustomerID"].Value);
                bool success = _customerService.UpdateCustomer(id, txtBoxName.Text.Trim(), txtBoxEmail.Text.Trim());
                if (success)
                {
                    RefreshGrid();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvCustomers.CurrentRow.Cells["CustomerID"].Value);
                bool success = _customerService.DeleteCustomer(id);
                if (success)
                {
                    RefreshGrid();
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}