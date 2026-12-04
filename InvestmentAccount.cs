namespace BankSprint1
{
    /// <summary>
    /// Represents an investment account with interest and failed transaction fees.
    /// </summary>
    public class InvestmentAccount : Account
    {
        private double interestRate;
        private double failedTransactionFee;

        /// <summary>
        /// Gets the interest rate used for this account.
        /// </summary>
        public double InterestRate => interestRate;

        /// <summary>
        /// Gets the failed transaction fee for this account.
        /// </summary>
        public double FailedTransactionFee => failedTransactionFee;

        /// <summary>
        /// Creates an investment account.
        /// </summary>
        /// <param name="id">Account ID.</param>
        /// <param name="name">Account name.</param>
        /// <param name="initialBalance">Starting balance.</param>
        /// <param name="rate">Interest rate.</param>
        /// <param name="fee">Failed transaction fee.</param>
        public InvestmentAccount(int id, string name, double initialBalance, 
                                 double rate, double fee)
            : base(id, name, initialBalance)
        {
            interestRate = rate;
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
        /// Withdraws money and applies failed transaction fee rules.
        /// </summary>
        /// <param name="amount">Amount to withdraw.</param>
        /// <param name="initiatedBy">Optional staff initiator for fee discount.</param>
        public override void Withdraw(double amount, BankStaff initiatedBy)
        {
            if (amount <= 0)
            {
                throw new BankingException("Withdrawal failed: amount must be positive.");
            }

            if (amount > Balance)
            {
                double feeToCharge = ApplyStaffFeeDiscount(failedTransactionFee, initiatedBy);
                Balance -= feeToCharge;
                AddTransactionStatus($"Withdrawal failed: insufficient funds. Fee of ${feeToCharge:F2} charged.");
                throw new BankingException($"Withdrawal failed: insufficient funds. A fee of ${feeToCharge:F2} has been charged.");
            }

            Balance -= amount;
            AddTransactionStatus($"Withdrawal of ${amount:F2} successful. New balance: ${Balance:F2}");
        }

        /// <summary>
        /// Calculates and applies interest for this investment account.
        /// </summary>
        public override void CalculateInterest()
        {
            double interest = Balance * interestRate;
            Balance += interest;
            AddTransactionStatus($"Interest of ${interest:F2} applied at rate {interestRate:P}. New balance: ${Balance:F2}");
        }
    }
}
