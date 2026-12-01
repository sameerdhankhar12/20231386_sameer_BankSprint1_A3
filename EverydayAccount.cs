namespace BankSprint1
{
    public class EverydayAccount : Account
    {
        public EverydayAccount(int id, string name, double initialBalance)
            : base(id, name, initialBalance) { }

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

        public override void CalculateInterest()
        {
            AddTransactionStatus("Everyday account does not earn interest.");
        }
    }
}
