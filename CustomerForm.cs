using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace BankSprint1
{
    public partial class CustomerForm : Form
    {
        private readonly CustomerController controller;
        private Customer selectedCustomer;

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
            btnAddAccount.Click += BtnAddAccount_Click;
            btnDeleteAccount.Click += BtnDeleteAccount_Click;
            cmbAccountType.SelectedIndexChanged += CmbAccountType_SelectedIndexChanged;
            dgvCustomers.SelectionChanged += DgvCustomers_SelectionChanged;
            cmbAccountType.SelectedIndex = 0;
            UpdateAccountInputState();
        }

        private void RefreshGrid()
        {
            var list = controller.GetAllCustomers();
            dgvCustomers.DataSource = null;
            dgvCustomers.DataSource = list;
            ConfigureCustomerGridColumns();
            dgvCustomers.ClearSelection();

            selectedCustomer = null;
            RefreshAccountsGrid();
        }

        private void RefreshAccountsGrid()
        {
            if (selectedCustomer == null)
            {
                dgvAccounts.DataSource = null;
                lblAccounts.Text = "Accounts for Selected Customer";
                return;
            }

            List<Account> accounts = controller.GetAccountsForCustomer(selectedCustomer.CustomerNumber);
            var display = accounts.Select(account => new AccountDisplayRow
            {
                AccountId = account.AccountId,
                AccountName = account.AccountName,
                AccountType = account.GetType().Name.Replace("Account", string.Empty),
                Balance = account.Balance
            }).ToList();

            dgvAccounts.DataSource = null;
            dgvAccounts.DataSource = display;
            ConfigureAccountsGridColumns();
            dgvAccounts.ClearSelection();

            lblAccounts.Text =
                $"Accounts for Customer #{selectedCustomer.CustomerNumber} - {selectedCustomer.Name} ({selectedCustomer.ContactDetails})";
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
            SetOperationStatus($"Customer {number} added.");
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
            SetOperationStatus($"Customer {number} updated.");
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
                    ClearAccountFields();
                    SetOperationStatus($"Customer {cust.CustomerNumber} deleted.");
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
            selectedCustomer = null;
            RefreshAccountsGrid();
        }

        private void DgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count == 0) return;
            var row = dgvCustomers.SelectedRows[0];
            if (row.DataBoundItem is Customer cust)
            {
                selectedCustomer = controller.GetCustomerByNumber(cust.CustomerNumber);
                txtCustomerNumber.Text = cust.CustomerNumber.ToString();
                txtName.Text = cust.Name;
                txtContact.Text = cust.ContactDetails;
                RefreshAccountsGrid();
            }
        }

        private void BtnAddAccount_Click(object sender, EventArgs e)
        {
            if (selectedCustomer == null)
            {
                MessageBox.Show("Select a customer first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtAccountId.Text.Trim(), out int accountId))
            {
                MessageBox.Show("Enter a valid account ID.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtOpeningBalance.Text.Trim(), out double openingBalance))
            {
                MessageBox.Show("Enter a valid opening balance.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string accountType = cmbAccountType.SelectedItem?.ToString();
            string accountName = txtAccountName.Text.Trim();
            if (string.IsNullOrWhiteSpace(accountName))
            {
                MessageBox.Show("Enter an account name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Account account = BuildAccountFromInputs(accountType, accountId, accountName, openingBalance);
                controller.AddAccountToCustomer(selectedCustomer.CustomerNumber, account);
                RefreshAccountsGrid();
                ClearAccountFields();
                SetOperationStatus($"Account {accountId} added to customer {selectedCustomer.CustomerNumber}.");
            }
            catch (BankingException ex)
            {
                MessageBox.Show(ex.Message, "Account Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDeleteAccount_Click(object sender, EventArgs e)
        {
            if (selectedCustomer == null)
            {
                MessageBox.Show("Select a customer first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvAccounts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an account from the accounts table.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvAccounts.SelectedRows[0];
            if (!(row.DataBoundItem is AccountDisplayRow accountRow))
            {
                return;
            }

            var confirm = MessageBox.Show(
                $"Delete account {accountRow.AccountId} ({accountRow.AccountName})?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            bool removed = controller.DeleteAccountFromCustomer(selectedCustomer.CustomerNumber, accountRow.AccountId);
            if (!removed)
            {
                MessageBox.Show("Account not found. Delete failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            RefreshAccountsGrid();
            SetOperationStatus($"Account {accountRow.AccountId} deleted from customer {selectedCustomer.CustomerNumber}.");
        }

        private void CmbAccountType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateAccountInputState();
        }

        private void UpdateAccountInputState()
        {
            string selectedType = cmbAccountType.SelectedItem?.ToString() ?? "Everyday";
            bool isInvestment = selectedType == "Investment";
            bool isOmni = selectedType == "Omni";

            txtInterestRate.Enabled = isInvestment || isOmni;
            txtOverdraft.Enabled = isOmni;
            txtFailedFee.Enabled = isInvestment || isOmni;

            if (!txtInterestRate.Enabled) txtInterestRate.Text = "0.00";
            if (!txtOverdraft.Enabled) txtOverdraft.Text = "0.00";
            if (!txtFailedFee.Enabled) txtFailedFee.Text = "0.00";
        }

        private Account BuildAccountFromInputs(string accountType, int accountId, string accountName, double openingBalance)
        {
            switch (accountType)
            {
                case "Everyday":
                    return new EverydayAccount(accountId, accountName, openingBalance);
                case "Investment":
                    if (!double.TryParse(txtInterestRate.Text.Trim(), out double invRate) ||
                        !double.TryParse(txtFailedFee.Text.Trim(), out double invFee))
                    {
                        throw new BankingException("Enter valid interest rate and failed fee for Investment accounts.");
                    }
                    return new InvestmentAccount(accountId, accountName, openingBalance, invRate, invFee);
                case "Omni":
                    if (!double.TryParse(txtInterestRate.Text.Trim(), out double omniRate) ||
                        !double.TryParse(txtOverdraft.Text.Trim(), out double overdraft) ||
                        !double.TryParse(txtFailedFee.Text.Trim(), out double omniFee))
                    {
                        throw new BankingException("Enter valid interest rate, overdraft limit and failed fee for Omni accounts.");
                    }
                    return new OmniAccount(accountId, accountName, openingBalance, omniRate, overdraft, omniFee);
                default:
                    throw new BankingException("Unsupported account type.");
            }
        }

        private void ClearAccountFields()
        {
            txtAccountId.Text = string.Empty;
            txtAccountName.Text = string.Empty;
            txtOpeningBalance.Text = "0.00";
            txtInterestRate.Text = "0.05";
            txtOverdraft.Text = "0.00";
            txtFailedFee.Text = "10.00";
            cmbAccountType.SelectedIndex = 0;
        }

        private void ConfigureCustomerGridColumns()
        {
            if (dgvCustomers.Columns.Count == 0)
            {
                return;
            }

            if (dgvCustomers.Columns["Accounts"] != null)
            {
                dgvCustomers.Columns["Accounts"].Visible = false;
            }

            if (dgvCustomers.Columns["CustomerNumber"] != null)
            {
                dgvCustomers.Columns["CustomerNumber"].HeaderText = "Customer #";
            }

            if (dgvCustomers.Columns["ContactDetails"] != null)
            {
                dgvCustomers.Columns["ContactDetails"].HeaderText = "Contact";
            }
        }

        private void ConfigureAccountsGridColumns()
        {
            if (dgvAccounts.Columns.Count == 0)
            {
                return;
            }

            if (dgvAccounts.Columns["AccountId"] != null)
            {
                dgvAccounts.Columns["AccountId"].HeaderText = "Account #";
            }

            if (dgvAccounts.Columns["AccountType"] != null)
            {
                dgvAccounts.Columns["AccountType"].HeaderText = "Type";
            }

            if (dgvAccounts.Columns["Balance"] != null)
            {
                dgvAccounts.Columns["Balance"].DefaultCellStyle.Format = "C2";
            }
        }

        private void SetOperationStatus(string message)
        {
            this.Text = $"Customer Management - {message}";
        }

        private class AccountDisplayRow
        {
            public int AccountId { get; set; }
            public string AccountName { get; set; }
            public string AccountType { get; set; }
            public double Balance { get; set; }
        }
    }
}
