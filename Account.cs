using System;
using System.Collections.Generic;

namespace BankSprint1
{
    public abstract class Account
    {
        private int accountId;
        private string accountName;
        private double balance;
        private List<string> transactionHistory;

        public int AccountId => accountId;
        public string AccountName => accountName;
        public double Balance { get => balance; protected set => balance = value; }

        public Account(int id, string name, double initialBalance)
        {
            accountId = id;
            accountName = name;
            balance = initialBalance;
            transactionHistory = new List<string>();
            transactionHistory.Add("Account created.");
        }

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

        public virtual void Withdraw(double amount, BankStaff initiatedBy)
        {
            Withdraw(amount);
        }

        public abstract void CalculateInterest();

        public string GetAccountInfo()
        {
            return $"Account {accountId}: {accountName}, Balance: ${balance:F2}";
        }

        public string GetAllTransactionStatus()
        {
            if (transactionHistory.Count == 0)
                return "No transactions yet.";

            return string.Join(Environment.NewLine, transactionHistory);
        }

        protected void AddTransactionStatus(string status)
        {
            transactionHistory.Add(status);
        }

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
