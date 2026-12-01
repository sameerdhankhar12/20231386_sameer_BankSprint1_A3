namespace BankSprint1
{
    public class OmniAccount : Account
    {
        private double interestRate;
        private double overdraftLimit;
        private double failedTransactionFee;

        public double InterestRate => interestRate;
        public double OverdraftLimit => overdraftLimit;
        public double FailedTransactionFee => failedTransactionFee;

        public OmniAccount(int id, string name, double initialBalance, 
                           double rate, double overdraft, double fee)
            : base(id, name, initialBalance)
        {
            interestRate = rate;
            overdraftLimit = overdraft;
            failedTransactionFee = fee;
        }

        public override void Withdraw(double amount)
        {
            Withdraw(amount, null);
        }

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
