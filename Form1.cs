using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace BankSprint1
{
    public partial class Form1 : Form
    {
        private Customer currentCustomer;
        private List<Account> accountList;
        private Account selectedAccount;
        private readonly CustomerController customerController;

        public Form1()
            : this(new CustomerController())
        {
        }

        public Form1(CustomerController controller)
        {
            this.customerController = controller ?? throw new ArgumentNullException(nameof(controller));

            InitializeComponent();
            ApplyBranding();

            this.cmbCustomers.SelectedIndexChanged += new EventHandler(cmbCustomers_SelectedIndexChanged);
            this.cmbAccounts.SelectedIndexChanged += new EventHandler(cmbAccounts_SelectedIndexChanged);
            this.btnDeposit.Click += new EventHandler(btnDeposit_Click);
            this.btnWithdraw.Click += new EventHandler(btnWithdraw_Click);
            this.btnInterest.Click += new EventHandler(btnInterest_Click);
            this.btnCustomerManagement.Click += new EventHandler(btnCustomerManagement_Click);
            this.btnTransfer.Click += new EventHandler(btnTransfer_Click);

            InitializeBankData();
        }

        private void ApplyBranding()
        {
            // Colour palette
            var navy = System.Drawing.ColorTranslator.FromHtml("#0A2540");
            var teal = System.Drawing.ColorTranslator.FromHtml("#0FA3A3");
            var white = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            var lightGrey = System.Drawing.ColorTranslator.FromHtml("#F2F4F7");
            var darkText = System.Drawing.ColorTranslator.FromHtml("#1F2D3D");

            // Form background
            this.BackColor = lightGrey;

            // Header panel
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
            // Ensure header is at back so controls remain visible after we shift them
            this.Controls.SetChildIndex(header, 0);

            // Shift existing controls down to avoid overlap with header
            foreach (System.Windows.Forms.Control c in this.Controls)
            {
                if (c == header) continue;
                // don't shift those that are docked to Top already
                if (c.Dock == System.Windows.Forms.DockStyle.Top) continue;
                c.Top += headerHeight;
            }

            // Style buttons and labels and inputs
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

        private void btnCustomerManagement_Click(object sender, EventArgs e)
        {
            var form = new CustomerForm(this.customerController);
            form.ShowDialog();
            RefreshDashboardCustomerContext();
        }

        private void btnTransfer_Click(object sender, EventArgs e)
        {
            var form = new TransferForm(this.customerController);
            form.ShowDialog();
            RefreshDashboardCustomerContext();
        }

        private void InitializeBankData()
        {
            if (!customerController.HasCustomers())
            {
                SeedDefaultCustomers();
            }

            List<Customer> allCustomers = customerController.GetAllCustomers();
            if (allCustomers.Count > 0)
            {
                currentCustomer = allCustomers[0];
                LoadCustomersIntoDashboard(currentCustomer.CustomerNumber);
                return;
            }

            LoadCustomersIntoDashboard(0);
        }

        private void SeedDefaultCustomers()
        {
            currentCustomer = new Customer(1001, "John Doe", "john@example.com");
            Customer secondCustomer = new Customer(1002, "Jane Smith", "jane@example.com");

            EverydayAccount everyday = new EverydayAccount(101, "Everyday", 500.00);
            InvestmentAccount investment = new InvestmentAccount(102, "Investment", 2000.00, 0.05, 10.00);
            OmniAccount omni = new OmniAccount(103, "Omni", 1500.00, 0.03, 500.00, 15.00);

            EverydayAccount secondEveryday = new EverydayAccount(201, "Everyday", 800.00);
            OmniAccount secondOmni = new OmniAccount(202, "Omni", 1200.00, 0.03, 300.00, 12.00);

            currentCustomer.AddAccount(everyday);
            currentCustomer.AddAccount(investment);
            currentCustomer.AddAccount(omni);

            secondCustomer.AddAccount(secondEveryday);
            secondCustomer.AddAccount(secondOmni);

            customerController.AddCustomer(currentCustomer);
            customerController.AddCustomer(secondCustomer);

            // Remove initial creation status so UI starts empty
            everyday.RemoveInitialCreatedStatus();
            investment.RemoveInitialCreatedStatus();
            omni.RemoveInitialCreatedStatus();
            secondEveryday.RemoveInitialCreatedStatus();
            secondOmni.RemoveInitialCreatedStatus();
        }

        private void RefreshDashboardCustomerContext()
        {
            int selectedCustomerNumber = GetSelectedCustomerNumber();
            LoadCustomersIntoDashboard(selectedCustomerNumber);
        }

        private int GetSelectedCustomerNumber()
        {
            if (cmbCustomers.SelectedItem is CustomerComboItem selected)
            {
                return selected.CustomerNumber;
            }

            return currentCustomer?.CustomerNumber ?? 0;
        }

        private void LoadCustomersIntoDashboard(int preferredCustomerNumber)
        {
            List<Customer> allCustomers = customerController.GetAllCustomers();
            var items = allCustomers
                .Select(customer => new CustomerComboItem(customer.CustomerNumber, $"{customer.CustomerNumber} - {customer.Name}"))
                .ToList();

            cmbCustomers.DataSource = null;
            cmbCustomers.DataSource = items;
            cmbCustomers.DisplayMember = nameof(CustomerComboItem.Display);
            cmbCustomers.ValueMember = nameof(CustomerComboItem.CustomerNumber);

            if (items.Count == 0)
            {
                currentCustomer = null;
                accountList = new List<Account>();
                cmbAccounts.DataSource = null;
                selectedAccount = null;
                lblCustomerSummary.Text = "No customer data available.";
                lblBalance.Text = "Balance: $0.00";
                txtStatus.Text = "No customer data available.";
                listHistory.Items.Clear();
                return;
            }

            int selectedIndex = items.FindIndex(item => item.CustomerNumber == preferredCustomerNumber);
            if (selectedIndex < 0)
            {
                selectedIndex = 0;
            }

            cmbCustomers.SelectedIndex = selectedIndex;
            currentCustomer = customerController.GetCustomerByNumber(items[selectedIndex].CustomerNumber);
            BindAccountsForCurrentCustomer();
            UpdateCustomerSummary();
        }

        private void BindAccountsForCurrentCustomer()
        {
            if (currentCustomer == null)
            {
                cmbAccounts.DataSource = null;
                selectedAccount = null;
                lblBalance.Text = "Balance: $0.00";
                txtStatus.Text = "No customer selected.";
                listHistory.Items.Clear();
                return;
            }

            accountList = currentCustomer.GetAccounts();
            cmbAccounts.DataSource = null;
            cmbAccounts.DataSource = accountList;
            cmbAccounts.DisplayMember = "AccountName";
            cmbAccounts.ValueMember = "AccountId";

            if (cmbAccounts.Items.Count > 0)
            {
                cmbAccounts.SelectedIndex = 0;
                selectedAccount = cmbAccounts.SelectedItem as Account;
                UpdateUI();
            }
            else
            {
                selectedAccount = null;
                lblBalance.Text = "Balance: $0.00";
                txtStatus.Text = "No accounts available for selected customer.";
                listHistory.Items.Clear();
            }
        }

        private void cmbCustomers_SelectedIndexChanged(object sender, EventArgs e)
        {
            int customerNumber = GetSelectedCustomerNumber();
            if (customerNumber <= 0)
            {
                return;
            }

            currentCustomer = customerController.GetCustomerByNumber(customerNumber);
            BindAccountsForCurrentCustomer();
            UpdateCustomerSummary();
        }

        private void cmbAccounts_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedAccount = cmbAccounts.SelectedItem as Account;
            if (selectedAccount != null)
            {
                UpdateUI();
            }
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            if (selectedAccount == null) return;
            if (double.TryParse(txtAmount.Text, out double amount))
            {
                selectedAccount.Deposit(amount);
                UpdateUI();
            }
            else
            {
                MessageBox.Show("Please enter a valid amount (e.g., 100.50).");
            }
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            if (selectedAccount == null) return;
            if (double.TryParse(txtAmount.Text, out double amount))
            {
                try
                {
                    selectedAccount.Withdraw(amount);
                    UpdateUI();
                }
                catch (BankingException ex)
                {
                    MessageBox.Show(ex.Message, "Withdrawal Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    UpdateUI();
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid amount (e.g., 100.50).");
            }
        }

        private void btnInterest_Click(object sender, EventArgs e)
        {
            if (selectedAccount == null) return;
            selectedAccount.CalculateInterest();
            UpdateUI();
        }

        private void UpdateUI()
        {
            if (selectedAccount == null)
            {
                lblBalance.Text = "Balance: $0.00";
                txtStatus.Text = "No account selected.";
                listHistory.Items.Clear();
                return;
            }

            lblBalance.Text = $"Balance: ${selectedAccount.Balance:F2}";

            string fullHistory = selectedAccount.GetAllTransactionStatus();
            string[] lines = fullHistory.Split(new[] { Environment.NewLine }, StringSplitOptions.None);

            if (lines.Length > 0)
            {
                txtStatus.Text = lines[lines.Length - 1];
            }
            else
            {
                txtStatus.Text = "No transactions yet.";
            }

            RefreshHistory(fullHistory);
            UpdateCustomerSummary();
        }

        private void RefreshHistory(string fullHistory)
        {
            listHistory.Items.Clear();
            string[] lines = fullHistory.Split(new[] { Environment.NewLine }, StringSplitOptions.None);
            foreach (string line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                    listHistory.Items.Add(line);
            }
        }

        private void UpdateCustomerSummary()
        {
            if (currentCustomer == null)
            {
                lblCustomerSummary.Text = "No customer selected.";
                return;
            }

            int accountCount = currentCustomer.GetAccounts().Count;
            lblCustomerSummary.Text =
                $"Customer #{currentCustomer.CustomerNumber} | {currentCustomer.Name} | {currentCustomer.ContactDetails} | Accounts: {accountCount}";
        }

        private class CustomerComboItem
        {
            public CustomerComboItem(int customerNumber, string display)
            {
                CustomerNumber = customerNumber;
                Display = display;
            }

            public int CustomerNumber { get; }
            public string Display { get; }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
