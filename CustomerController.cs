using System;
using System.Collections.Generic;

namespace BankSprint1
{
    public class CustomerController
    {
        private readonly List<Customer> customers;

        public CustomerController()
        {
            customers = new List<Customer>();
        }

        // CREATE: Add a new customer
        public void AddCustomer(Customer customer)
        {
            if (customer == null)
            {
                throw new BankingException("Customer cannot be null.");
            }

            if (GetCustomerByNumber(customer.CustomerNumber) != null)
            {
                throw new BankingException("A customer with this number already exists.");
            }

            customers.Add(customer);
        }

        // READ: Get all customers
        public List<Customer> GetAllCustomers()
        {
            return new List<Customer>(customers);
        }

        // READ: Find one customer by number
        public Customer GetCustomerByNumber(int number)
        {
            return customers.Find(
                customer => customer.CustomerNumber == number);
        }


        public bool UpdateCustomer(
            int number, string newName, string newContact)
        {
            if (string.IsNullOrWhiteSpace(newName) || string.IsNullOrWhiteSpace(newContact))
            {
                throw new BankingException("Customer name and contact details are required.");
            }

            Customer customer = GetCustomerByNumber(number);

            if (customer == null)
            {
                return false;
            }

            customer.UpdateDetails(newName, newContact);
            return true;
        }


        // DELETE: Remove a customer
        public bool DeleteCustomer(int number)
        {
            Customer customer = GetCustomerByNumber(number);

            if (customer == null)
            {
                return false;
            }

            return customers.Remove(customer);
        }

        public List<Account> GetAccountsForCustomer(int customerNumber)
        {
            Customer customer = GetCustomerByNumber(customerNumber);
            if (customer == null)
            {
                throw new BankingException("Customer not found.");
            }

            return new List<Account>(customer.GetAccounts());
        }

        public void AddAccountToCustomer(int customerNumber, Account account)
        {
            if (account == null)
            {
                throw new BankingException("Account cannot be null.");
            }

            Customer customer = GetCustomerByNumber(customerNumber);
            if (customer == null)
            {
                throw new BankingException("Customer not found.");
            }

            if (customer.GetAccountById(account.AccountId) != null)
            {
                throw new BankingException("An account with this ID already exists for the selected customer.");
            }

            customer.AddAccount(account);
        }

        public bool DeleteAccountFromCustomer(int customerNumber, int accountId)
        {
            Customer customer = GetCustomerByNumber(customerNumber);
            if (customer == null)
            {
                throw new BankingException("Customer not found.");
            }

            Account account = customer.GetAccountById(accountId);
            if (account == null)
            {
                return false;
            }

            return customer.Accounts.Remove(account);
        }

        public void TransferBetweenCustomerAccounts(
            int customerNumber,
            int sourceAccountId,
            int targetAccountId,
            double amount)
        {
            TransferBetweenCustomerAccounts(customerNumber, sourceAccountId, targetAccountId, amount, null);
        }

        public void TransferBetweenCustomerAccounts(
            int customerNumber,
            int sourceAccountId,
            int targetAccountId,
            double amount,
            BankStaff initiatedBy)
        {
            if (amount <= 0)
            {
                throw new BankingException("Transfer amount must be positive.");
            }

            if (sourceAccountId == targetAccountId)
            {
                throw new BankingException("Source and target accounts must be different.");
            }

            Customer customer = GetCustomerByNumber(customerNumber);
            if (customer == null)
            {
                throw new BankingException("Customer not found.");
            }

            Account sourceAccount = customer.GetAccountById(sourceAccountId);
            if (sourceAccount == null)
            {
                throw new BankingException("Source account was not found for this customer.");
            }

            Account targetAccount = customer.GetAccountById(targetAccountId);
            if (targetAccount == null)
            {
                throw new BankingException("Target account was not found for this customer.");
            }

            double sourceBalanceBefore = sourceAccount.Balance;
            sourceAccount.Withdraw(amount, initiatedBy);

            if (!WasWithdrawalSuccessful(sourceBalanceBefore, sourceAccount.Balance, amount))
            {
                throw new BankingException("Transfer failed: source account could not withdraw the requested amount.");
            }

            try
            {
                targetAccount.Deposit(amount);
            }
            catch (Exception ex)
            {
                sourceAccount.Deposit(amount);

                if (Math.Abs(sourceAccount.Balance - sourceBalanceBefore) > 0.0001)
                {
                    throw new BankingException("Transfer failed during destination deposit and source balance could not be fully restored.", ex);
                }

                throw new BankingException("Transfer failed during destination deposit. Source withdrawal was reversed.", ex);
            }
        }

        private bool WasWithdrawalSuccessful(double balanceBefore, double balanceAfter, double amount)
        {
            double withdrawnAmount = balanceBefore - balanceAfter;
            return withdrawnAmount >= amount - 0.0001;
        }
    }
}
