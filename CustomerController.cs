using System;
using System.Collections.Generic;
using BankSprint1.Persistence;
using BankSprint1.Persistence.Models;

namespace BankSprint1
{
    /// <summary>
    /// Handles customer, account, transfer, and persistence mapping operations.
    /// </summary>
    public class CustomerController
    {
        private readonly List<Customer> customers;

        /// <summary>
        /// Creates a new customer controller with an empty customer list.
        /// </summary>
        public CustomerController()
        {
            customers = new List<Customer>();
        }

        /// <summary>
        /// Checks whether there are any customers currently loaded.
        /// </summary>
        /// <returns>True when at least one customer exists; otherwise false.</returns>
        public bool HasCustomers()
        {
            return customers.Count > 0;
        }

        /// <summary>
        /// Adds a new customer to the system.
        /// </summary>
        /// <param name="customer">Customer object to add.</param>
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

        /// <summary>
        /// Returns all customers.
        /// </summary>
        /// <returns>A copy of the customer list.</returns>
        public List<Customer> GetAllCustomers()
        {
            return new List<Customer>(customers);
        }

        /// <summary>
        /// Finds one customer by customer number.
        /// </summary>
        /// <param name="number">Customer number to search.</param>
        /// <returns>The customer if found; otherwise null.</returns>
        public Customer GetCustomerByNumber(int number)
        {
            return customers.Find(
                customer => customer.CustomerNumber == number);
        }


        /// <summary>
        /// Updates an existing customer's name and contact details.
        /// </summary>
        /// <param name="number">Customer number to update.</param>
        /// <param name="newName">New customer name.</param>
        /// <param name="newContact">New customer contact details.</param>
        /// <returns>True if the customer was found and updated; otherwise false.</returns>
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

        /// <summary>
        /// Deletes a customer by customer number.
        /// </summary>
        /// <param name="number">Customer number to delete.</param>
        /// <returns>True if removed; otherwise false.</returns>
        public bool DeleteCustomer(int number)
        {
            Customer customer = GetCustomerByNumber(number);

            if (customer == null)
            {
                return false;
            }

            return customers.Remove(customer);
        }

        /// <summary>
        /// Gets all accounts for a specific customer.
        /// </summary>
        /// <param name="customerNumber">Customer number.</param>
        /// <returns>A copy of the customer's account list.</returns>
        public List<Account> GetAccountsForCustomer(int customerNumber)
        {
            Customer customer = GetCustomerByNumber(customerNumber);
            if (customer == null)
            {
                throw new BankingException("Customer not found.");
            }

            return new List<Account>(customer.GetAccounts());
        }

        /// <summary>
        /// Adds an account to a specific customer.
        /// </summary>
        /// <param name="customerNumber">Customer number.</param>
        /// <param name="account">Account to add.</param>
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

        /// <summary>
        /// Deletes an account from a specific customer.
        /// </summary>
        /// <param name="customerNumber">Customer number.</param>
        /// <param name="accountId">Account ID to delete.</param>
        /// <returns>True if account removed; otherwise false.</returns>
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

        /// <summary>
        /// Transfers funds between two accounts owned by the same customer.
        /// </summary>
        /// <param name="customerNumber">Customer number.</param>
        /// <param name="sourceAccountId">Source account ID.</param>
        /// <param name="targetAccountId">Target account ID.</param>
        /// <param name="amount">Amount to transfer.</param>
        public void TransferBetweenCustomerAccounts(
            int customerNumber,
            int sourceAccountId,
            int targetAccountId,
            double amount)
        {
            TransferBetweenCustomerAccounts(customerNumber, sourceAccountId, targetAccountId, amount, null);
        }

        /// <summary>
        /// Transfers funds between two accounts with an optional staff initiator.
        /// </summary>
        /// <param name="customerNumber">Customer number.</param>
        /// <param name="sourceAccountId">Source account ID.</param>
        /// <param name="targetAccountId">Target account ID.</param>
        /// <param name="amount">Amount to transfer.</param>
        /// <param name="initiatedBy">Optional staff member initiating the transfer.</param>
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

        /// <summary>
        /// Checks if a withdrawal reduced the source balance by the expected amount.
        /// </summary>
        /// <param name="balanceBefore">Balance before withdrawal.</param>
        /// <param name="balanceAfter">Balance after withdrawal.</param>
        /// <param name="amount">Requested withdrawal amount.</param>
        /// <returns>True if withdrawal amount was effectively applied; otherwise false.</returns>
        private bool WasWithdrawalSuccessful(double balanceBefore, double balanceAfter, double amount)
        {
            double withdrawnAmount = balanceBefore - balanceAfter;
            return withdrawnAmount >= amount - 0.0001;
        }

        /// <summary>
        /// Exports current customers into snapshot DTOs for persistence.
        /// </summary>
        /// <returns>List of customer snapshots.</returns>
        public List<CustomerSnapshot> ExportCustomerSnapshots()
        {
            return CustomerSnapshotMapper.ToSnapshots(customers);
        }

        /// <summary>
        /// Replaces the internal customer list using snapshot DTO input.
        /// </summary>
        /// <param name="snapshots">Snapshot data to import.</param>
        public void ReplaceCustomersFromSnapshots(List<CustomerSnapshot> snapshots)
        {
            if (snapshots == null)
            {
                throw new BankingException("Snapshot data cannot be null.");
            }

            List<Customer> mappedCustomers = CustomerSnapshotMapper.ToCustomers(snapshots);
            customers.Clear();
            customers.AddRange(mappedCustomers);
        }
    }
}
