using System.Collections.Generic;

namespace BankSprint1
{
    /// <summary>
    /// Represents a banking customer and the accounts owned by that customer.
    /// </summary>
    public class Customer
    {
        private int customerNumber;
        private string name;
        private string contactDetails;
        private List<Account> accounts;

        /// <summary>
        /// Gets the unique customer number.
        /// </summary>
        public int CustomerNumber => customerNumber;

        /// <summary>
        /// Gets the customer name.
        /// </summary>
        public string Name => name;

        /// <summary>
        /// Gets the customer contact details.
        /// </summary>
        public string ContactDetails => contactDetails;

        /// <summary>
        /// Gets the accounts linked to this customer.
        /// </summary>
        public List<Account> Accounts => accounts;

        /// <summary>
        /// Creates a customer with basic identity details.
        /// </summary>
        /// <param name="number">Customer number.</param>
        /// <param name="name">Customer name.</param>
        /// <param name="contact">Customer contact details.</param>
        public Customer(int number, string name, string contact)
        {
            customerNumber = number;
            this.name = name;
            contactDetails = contact;
            accounts = new List<Account>();
        }

        /// <summary>
        /// Adds an account to the customer.
        /// </summary>
        /// <param name="acc">Account to add.</param>
        public void AddAccount(Account acc)
        {
            if (acc == null)
            {
                throw new BankingException("Account cannot be null.");
            }
            accounts.Add(acc);
        }

        /// <summary>
        /// Returns all accounts owned by the customer.
        /// </summary>
        /// <returns>List of customer accounts.</returns>
        public List<Account> GetAccounts() => accounts;

        /// <summary>
        /// Finds an account by ID for this customer.
        /// </summary>
        /// <param name="accountId">Account ID to search for.</param>
        /// <returns>The matching account, or null if not found.</returns>
        public Account GetAccountById(int accountId)
        {
            return accounts.Find(account => account.AccountId == accountId);
        }


        /// <summary>
        /// Updates the customer's name and contact details.
        /// </summary>
        /// <param name="newName">New customer name.</param>
        /// <param name="newContact">New customer contact details.</param>
        public void UpdateDetails(string newName, string newContact)
        {
            name = newName;
            contactDetails = newContact;
        }

    }
}
