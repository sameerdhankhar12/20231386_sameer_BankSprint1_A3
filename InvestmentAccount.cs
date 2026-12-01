namespace BankSprint1
{
    public class InvestmentAccount : Account
    {
        private double interestRate;
        private double failedTransactionFee;

        public double InterestRate => interestRate;
        public double FailedTransactionFee => failedTransactionFee;

        public InvestmentAccount(int id, string name, double initialBalance, 
                                 double rate, double fee)
            : base(id, name, initialBalance)
        {
            interestRate = rate;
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

        public override void CalculateInterest()
        {
            double interest = Balance * interestRate;
            Balance += interest;
            AddTransactionStatus($"Interest of ${interest:F2} applied at rate {interestRate:P}. New balance: ${Balance:F2}");
        }
    }
}
