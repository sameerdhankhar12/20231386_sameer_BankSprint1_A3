namespace BankSprint1
{
    /// <summary>
    /// Represents an everyday transaction account without overdraft and without interest.
    /// </summary>
    public class EverydayAccount : Account
    {
        /// <summary>
        /// Creates an everyday account.
        /// </summary>
        /// <param name="id">Account ID.</param>
        /// <param name="name">Account name.</param>
        /// <param name="initialBalance">Starting balance.</param>
        public EverydayAccount(int id, string name, double initialBalance)
            : base(id, name, initialBalance) { }

        /// <summary>
        /// Withdraws from an everyday account and blocks overdraft.
        /// </summary>
        /// <param name="amount">Amount to withdraw.</param>
        public override void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                throw new BankingException("Withdrawal failed: amount must be positive.");
            }

            if (amount > Balance)
            {
                throw new BankingException("Withdrawal failed: insufficient funds. Overdraft is not allowed for Everyday accounts.");
            }

            Balance -= amount;
            AddTransactionStatus($"Withdrawal of ${amount:F2} successful. New balance: ${Balance:F2}");
        }

        /// <summary>
        /// Applies interest rules for an everyday account.
        /// </summary>
        public override void CalculateInterest()
        {
            AddTransactionStatus("Everyday account does not earn interest.");
        }
    }
}
