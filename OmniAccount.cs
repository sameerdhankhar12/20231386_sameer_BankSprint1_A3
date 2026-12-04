namespace BankSprint1
{
    /// <summary>
    /// Represents an omni account with overdraft, interest, and failed transaction fees.
    /// </summary>
    public class OmniAccount : Account
    {
        private double interestRate;
        private double overdraftLimit;
        private double failedTransactionFee;

        /// <summary>
        /// Gets the interest rate for this account.
        /// </summary>
        public double InterestRate => interestRate;

        /// <summary>
        /// Gets the overdraft limit for this account.
        /// </summary>
        public double OverdraftLimit => overdraftLimit;

        /// <summary>
        /// Gets the failed transaction fee for this account.
        /// </summary>
        public double FailedTransactionFee => failedTransactionFee;

        /// <summary>
        /// Creates an omni account.
        /// </summary>
        /// <param name="id">Account ID.</param>
        /// <param name="name">Account name.</param>
        /// <param name="initialBalance">Starting balance.</param>
        /// <param name="rate">Interest rate.</param>
        /// <param name="overdraft">Overdraft limit.</param>
        /// <param name="fee">Failed transaction fee.</param>
        public OmniAccount(int id, string name, double initialBalance, 
                           double rate, double overdraft, double fee)
            : base(id, name, initialBalance)
        {
            interestRate = rate;
            overdraftLimit = overdraft;
            failedTransactionFee = fee;
        }

        /// <summary>
        /// Withdraws using default customer context (no staff initiator).
        /// </summary>
        /// <param name="amount">Amount to withdraw.</param>
        public override void Withdraw(double amount)
        {
            Withdraw(amount, null);
        }

        /// <summary>
        /// Withdraws money and enforces overdraft and fee rules.
        /// </summary>
        /// <param name="amount">Amount to withdraw.</param>
        /// <param name="initiatedBy">Optional staff initiator for fee discount.</param>
        public override void Withdraw(double amount, BankStaff initiatedBy)
        {
            if (amount <= 0)
            {
                throw new BankingException("Withdrawal failed: amount must be positive.");
            }

            if (amount > Balance + overdraftLimit)
            {
                double feeToCharge = ApplyStaffFeeDiscount(failedTransactionFee, initiatedBy);
                Balance -= feeToCharge;
                AddTransactionStatus($"Withdrawal failed: overdraft limit exceeded. Fee of ${feeToCharge:F2} charged.");
                throw new BankingException($"Withdrawal failed: overdraft limit exceeded. A fee of ${feeToCharge:F2} has been charged.");
            }

            Balance -= amount;
            AddTransactionStatus($"Withdrawal of ${amount:F2} successful. New balance: ${Balance:F2}");
        }

        /// <summary>
        /// Calculates and applies interest for this omni account.
        /// </summary>
        public override void CalculateInterest()
        {
            if (Balance > 1000)
            {
                double interest = (Balance - 1000) * interestRate;
                Balance += interest;
                AddTransactionStatus($"Interest of ${interest:F2} applied on balance over $1000 at rate {interestRate:P}. New balance: ${Balance:F2}");
            }
            else
            {
                AddTransactionStatus("No interest earned: balance not over $1,000.");
            }
        }
    }
}
