using System;
using System.Collections.Generic;

namespace BankSprint1
{
    /// <summary>
    /// Defines common data and behavior for all account types.
    /// </summary>
    public abstract class Account
    {
        private int accountId;
        private string accountName;
        private double balance;
        private List<string> transactionHistory;

        /// <summary>
        /// Gets the account ID.
        /// </summary>
        public int AccountId => accountId;

        /// <summary>
        /// Gets the account display name.
        /// </summary>
        public string AccountName => accountName;

        /// <summary>
        /// Gets or sets the current account balance.
        /// </summary>
        public double Balance { get => balance; protected set => balance = value; }

        /// <summary>
        /// Creates an account with an ID, name, and starting balance.
        /// </summary>
        /// <param name="id">Account ID.</param>
        /// <param name="name">Account name.</param>
        /// <param name="initialBalance">Initial account balance.</param>
        public Account(int id, string name, double initialBalance)
        {
            accountId = id;
            accountName = name;
            balance = initialBalance;
            transactionHistory = new List<string>();
            transactionHistory.Add("Account created.");
        }

        /// <summary>
        /// Deposits money into the account.
        /// </summary>
        /// <param name="amount">Amount to deposit.</param>
        public virtual void Deposit(double amount)
        {
            if (amount <= 0)
            {
                transactionHistory.Add("Deposit failed: amount must be positive.");
                return;
            }
            balance += amount;
            transactionHistory.Add($"Deposit of ${amount:F2} successful. New balance: ${balance:F2}");
        }

        /// <summary>
        /// Withdraws money from the account.
        /// </summary>
        /// <param name="amount">Amount to withdraw.</param>
        public virtual void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                transactionHistory.Add("Withdrawal failed: amount must be positive.");
                return;
            }
            if (amount > balance)
            {
                transactionHistory.Add("Withdrawal failed: insufficient funds.");
                return;
            }
            balance -= amount;
            transactionHistory.Add($"Withdrawal of ${amount:F2} successful. New balance: ${balance:F2}");
        }

        /// <summary>
        /// Withdraws money from the account with an optional staff initiator.
        /// </summary>
        /// <param name="amount">Amount to withdraw.</param>
        /// <param name="initiatedBy">Staff member that initiated the operation.</param>
        public virtual void Withdraw(double amount, BankStaff initiatedBy)
        {
            Withdraw(amount);
        }

        /// <summary>
        /// Calculates and applies account-specific interest rules.
        /// </summary>
        public abstract void CalculateInterest();

        /// <summary>
        /// Returns a simple account summary string.
        /// </summary>
        /// <returns>Formatted account information.</returns>
        public string GetAccountInfo()
        {
            return $"Account {accountId}: {accountName}, Balance: ${balance:F2}";
        }

        /// <summary>
        /// Returns all transaction status messages for this account.
        /// </summary>
        /// <returns>All transaction messages separated by new lines.</returns>
        public string GetAllTransactionStatus()
        {
            if (transactionHistory.Count == 0)
                return "No transactions yet.";

            return string.Join(Environment.NewLine, transactionHistory);
        }

        /// <summary>
        /// Adds one message entry to the transaction history.
        /// </summary>
        /// <param name="status">Message to add.</param>
        protected void AddTransactionStatus(string status)
        {
            transactionHistory.Add(status);
        }

        /// <summary>
        /// Applies the staff discount to a fee when a staff initiator is provided.
        /// </summary>
        /// <param name="fee">Base fee value.</param>
        /// <param name="initiatedBy">Staff member that triggered the transaction.</param>
        /// <returns>The discounted or original fee.</returns>
        protected double ApplyStaffFeeDiscount(double fee, BankStaff initiatedBy)
        {
            if (fee < 0)
            {
                throw new BankingException("Transaction fee cannot be negative.");
            }

            if (initiatedBy == null)
            {
                return fee;
            }

            return initiatedBy.ApplyStaffDiscount(fee);
        }

        /// <summary>
        /// Removes the default "Account created." message from history when needed.
        /// </summary>
        public void RemoveInitialCreatedStatus()
        {
            if (transactionHistory == null || transactionHistory.Count == 0) return;
            if (transactionHistory[0] == "Account created.")
            {
                transactionHistory.RemoveAt(0);
            }
        }
    }
}
