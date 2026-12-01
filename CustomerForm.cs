using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BankSprint1
{
    public partial class CustomerForm : Form
    {
        private readonly CustomerController controller;

        public CustomerForm(CustomerController controller)
        {
            InitializeComponent();
            this.controller = controller ?? throw new ArgumentNullException(nameof(controller));
            ApplyBranding();
            WireEvents();
            RefreshGrid();
        }

        private void ApplyBranding()
        {
            var navy = System.Drawing.ColorTranslator.FromHtml("#0A2540");
            var teal = System.Drawing.ColorTranslator.FromHtml("#0FA3A3");
            var white = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            var lightGrey = System.Drawing.ColorTranslator.FromHtml("#F2F4F7");
            var darkText = System.Drawing.ColorTranslator.FromHtml("#1F2D3D");

            this.BackColor = lightGrey;

            int headerHeight = 60;
            var header = new System.Windows.Forms.Panel()
            {
                Name = "pnlHeader",
                BackColor = navy,
                Height = headerHeight,
                Width = this.ClientSize.Width,
                Left = 0,
                Top = 0,
                Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right
            };

            var lblLogo = new System.Windows.Forms.Label()
            {
                Text = "BankSprint",
                ForeColor = white,
                BackColor = navy,
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0))),
                Left = 12,
                Top = 12
            };

            header.Controls.Add(lblLogo);
            this.Controls.Add(header);
            this.Controls.SetChildIndex(header, 0);

            // Shift controls down
            foreach (System.Windows.Forms.Control c in this.Controls)
            {
                if (c == header) continue;
                if (c.Dock == System.Windows.Forms.DockStyle.Top) continue;
                c.Top += headerHeight;
            }

            foreach (var ctrl in this.Controls)
            {
                if (ctrl is System.Windows.Forms.Button btn)
                {
                    btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                    btn.BackColor = teal;
                    btn.ForeColor = white;
                    btn.FlatAppearance.BorderColor = navy;
                }

                if (ctrl is System.Windows.Forms.Label lbl && lbl != lblLogo)
                {
                    lbl.ForeColor = darkText;
                }

                if (ctrl is System.Windows.Forms.DataGridView dgv)
                {
                    dgv.BackgroundColor = white;
                    dgv.GridColor = System.Drawing.ColorTranslator.FromHtml("#E6E9EE");
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = navy;
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = white;
                    dgv.EnableHeadersVisualStyles = false;
                    dgv.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.ColorTranslator.FromHtml("#F8FAFB");
                }
            }
        }

        private void WireEvents()
        {
            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;
            dgvCustomers.SelectionChanged += DgvCustomers_SelectionChanged;
        }

        private void RefreshGrid()
        {
            var list = controller.GetAllCustomers();
            dgvCustomers.DataSource = null;
            dgvCustomers.DataSource = list;
            dgvCustomers.ClearSelection();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCustomerNumber.Text.Trim(), out int number))
            {
                MessageBox.Show("Please enter a valid customer number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = txtName.Text.Trim();
            string contact = txtContact.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(contact))
            {
                MessageBox.Show("Please fill in all fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var existing = controller.GetCustomerByNumber(number);
            if (existing != null)
            {
                MessageBox.Show("A customer with this number already exists.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var customer = new Customer(number, name, contact);
            controller.AddCustomer(customer);
            RefreshGrid();
            ClearFields();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a customer from the list to update.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtCustomerNumber.Text.Trim(), out int number))
            {
                MessageBox.Show("Please enter a valid customer number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = txtName.Text.Trim();
            string contact = txtContact.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(contact))
            {
                MessageBox.Show("Please fill in all fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var success = controller.UpdateCustomer(number, name, contact);
            if (!success)
            {
                MessageBox.Show("Customer not found. Update failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            RefreshGrid();
            ClearFields();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a customer from the list to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvCustomers.SelectedRows[0];
            if (row.DataBoundItem is Customer cust)
            {
                var confirm = MessageBox.Show($"Delete customer {cust.CustomerNumber} - {cust.Name}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    controller.DeleteCustomer(cust.CustomerNumber);
                    RefreshGrid();
                    ClearFields();
                }
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtCustomerNumber.Text = string.Empty;
            txtName.Text = string.Empty;
            txtContact.Text = string.Empty;
            dgvCustomers.ClearSelection();
        }

        private void DgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count == 0) return;
            var row = dgvCustomers.SelectedRows[0];
            if (row.DataBoundItem is Customer cust)
            {
                txtCustomerNumber.Text = cust.CustomerNumber.ToString();
                txtName.Text = cust.Name;
                txtContact.Text = cust.ContactDetails;
            }
        }
    }
}
