using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BankSprint1
{
    public partial class TransferForm : Form
    {
        private readonly CustomerController controller;

        public TransferForm(CustomerController controller)
        {
            InitializeComponent();
            this.controller = controller ?? throw new ArgumentNullException(nameof(controller));
            ApplyBranding();
            WireEvents();
            LoadCustomers();
        }

        private void ApplyBranding()
        {
            var navy = ColorTranslator.FromHtml("#0A2540");
            var teal = ColorTranslator.FromHtml("#0FA3A3");
            var white = ColorTranslator.FromHtml("#FFFFFF");
            var lightGrey = ColorTranslator.FromHtml("#F2F4F7");
            var darkText = ColorTranslator.FromHtml("#1F2D3D");

            BackColor = lightGrey;

            foreach (Control ctrl in Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.BackColor = teal;
                    btn.ForeColor = white;
                    btn.FlatAppearance.BorderColor = navy;
                }

                if (ctrl is Label lbl && lbl != lblMessage)
                {
                    lbl.ForeColor = darkText;
                }
            }

            lblMessage.BackColor = white;
            lblMessage.ForeColor = darkText;
        }

        private void WireEvents()
        {
            cmbCustomer.SelectedIndexChanged += CmbCustomer_SelectedIndexChanged;
            cmbSourceAccount.SelectedIndexChanged += CmbSourceAccount_SelectedIndexChanged;
            btnTransfer.Click += BtnTransfer_Click;
            btnClear.Click += BtnClear_Click;
        }

        private void LoadCustomers()
        {
            List<Customer> customers = controller.GetAllCustomers();
            var items = customers
                .Select(c => new CustomerComboItem(c.CustomerNumber, $"{c.CustomerNumber} - {c.Name}"))
                .ToList();

            cmbCustomer.DataSource = null;
            cmbCustomer.DataSource = items;
            cmbCustomer.DisplayMember = nameof(CustomerComboItem.Display);
            cmbCustomer.ValueMember = nameof(CustomerComboItem.CustomerNumber);

            if (items.Count > 0)
            {
                cmbCustomer.SelectedIndex = 0;
                LoadAccountsForSelectedCustomer();
            }
            else
            {
                cmbSourceAccount.DataSource = null;
                cmbDestinationAccount.DataSource = null;
                lblCustomerInfo.Text = "No customer selected.";
                ShowMessage("No customers available. Add a customer first.", true);
            }

            UpdateTransferButtonState();
        }

        private void CmbCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAccountsForSelectedCustomer();
        }

        private void CmbSourceAccount_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDestinationAccounts();
        }

        private void LoadAccountsForSelectedCustomer()
        {
            int customerNumber = GetSelectedCustomerNumber();
            if (customerNumber <= 0)
            {
                lblCustomerInfo.Text = "No customer selected.";
                UpdateTransferButtonState();
                return;
            }

            Customer selectedCustomer = controller.GetCustomerByNumber(customerNumber);
            if (selectedCustomer != null)
            {
                lblCustomerInfo.Text =
                    $"Customer #{selectedCustomer.CustomerNumber} | {selectedCustomer.Name} | {selectedCustomer.ContactDetails}";
            }

            List<Account> accounts;
            try
            {
                accounts = controller.GetAccountsForCustomer(customerNumber);
            }
            catch (BankingException ex)
            {
                ShowMessage(ex.Message, true);
                UpdateTransferButtonState();
                return;
            }

            var accountItems = accounts
                .Select(a => new AccountComboItem(a.AccountId, $"{a.AccountId} - {a.AccountName} (${a.Balance:F2})"))
                .ToList();

            cmbSourceAccount.DataSource = null;
            cmbSourceAccount.DataSource = accountItems;
            cmbSourceAccount.DisplayMember = nameof(AccountComboItem.Display);
            cmbSourceAccount.ValueMember = nameof(AccountComboItem.AccountId);

            if (accountItems.Count > 0)
            {
                cmbSourceAccount.SelectedIndex = 0;
            }

            LoadDestinationAccounts();
            UpdateTransferButtonState();
        }

        private void LoadDestinationAccounts()
        {
            int customerNumber = GetSelectedCustomerNumber();
            if (customerNumber <= 0)
            {
                return;
            }

            List<Account> accounts = controller.GetAccountsForCustomer(customerNumber);
            int sourceAccountId = GetSelectedSourceAccountId();

            var destinationItems = accounts
                .Where(a => a.AccountId != sourceAccountId)
                .Select(a => new AccountComboItem(a.AccountId, $"{a.AccountId} - {a.AccountName} (${a.Balance:F2})"))
                .ToList();

            cmbDestinationAccount.DataSource = null;
            cmbDestinationAccount.DataSource = destinationItems;
            cmbDestinationAccount.DisplayMember = nameof(AccountComboItem.Display);
            cmbDestinationAccount.ValueMember = nameof(AccountComboItem.AccountId);

            if (destinationItems.Count > 0)
            {
                cmbDestinationAccount.SelectedIndex = 0;
            }

            UpdateTransferButtonState();
        }

        private void BtnTransfer_Click(object sender, EventArgs e)
        {
            int customerNumber = GetSelectedCustomerNumber();
            int sourceAccountId = GetSelectedSourceAccountId();
            int destinationAccountId = GetSelectedDestinationAccountId();

            if (customerNumber <= 0 || sourceAccountId <= 0 || destinationAccountId <= 0)
            {
                ShowMessage("Please select customer, source account and destination account.", true);
                return;
            }

            if (!double.TryParse(txtAmount.Text.Trim(), out double amount))
            {
                ShowMessage("Enter a valid transfer amount.", true);
                return;
            }

            try
            {
                controller.TransferBetweenCustomerAccounts(customerNumber, sourceAccountId, destinationAccountId, amount);
                ShowMessage("Transfer completed successfully.", false);
                LoadAccountsForSelectedCustomer();
                txtAmount.Text = string.Empty;
                UpdateTransferButtonState();
            }
            catch (BankingException ex)
            {
                ShowMessage(ex.Message, true);
                LoadAccountsForSelectedCustomer();
                UpdateTransferButtonState();
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtAmount.Text = string.Empty;
            lblMessage.Text = "Select a customer and accounts to perform a transfer.";
            lblMessage.ForeColor = ColorTranslator.FromHtml("#1F2D3D");

            if (cmbCustomer.Items.Count > 0)
            {
                cmbCustomer.SelectedIndex = 0;
            }

            UpdateTransferButtonState();
        }

        private int GetSelectedCustomerNumber()
        {
            var selected = cmbCustomer.SelectedItem as CustomerComboItem;
            return selected?.CustomerNumber ?? 0;
        }

        private int GetSelectedSourceAccountId()
        {
            var selected = cmbSourceAccount.SelectedItem as AccountComboItem;
            return selected?.AccountId ?? 0;
        }

        private int GetSelectedDestinationAccountId()
        {
            var selected = cmbDestinationAccount.SelectedItem as AccountComboItem;
            return selected?.AccountId ?? 0;
        }

        private void ShowMessage(string message, bool isError)
        {
            lblMessage.Text = message;
            lblMessage.ForeColor = isError
                ? ColorTranslator.FromHtml("#B71C1C")
                : ColorTranslator.FromHtml("#1B5E20");
        }

        private void UpdateTransferButtonState()
        {
            bool hasCustomer = GetSelectedCustomerNumber() > 0;
            bool hasSource = GetSelectedSourceAccountId() > 0;
            bool hasDestination = GetSelectedDestinationAccountId() > 0;

            btnTransfer.Enabled = hasCustomer && hasSource && hasDestination;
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

        private class AccountComboItem
        {
            public AccountComboItem(int accountId, string display)
            {
                AccountId = accountId;
                Display = display;
            }

            public int AccountId { get; }
            public string Display { get; }
        }
    }
}
