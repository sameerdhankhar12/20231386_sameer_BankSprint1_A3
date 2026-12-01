namespace BankSprint1
{
    public class BankStaff : Customer
    {
        public BankStaff(int number, string name, string contact)
            : base(number, name, contact) { }

        public double ApplyStaffDiscount(double fee)
        {
            return fee * 0.5;
        }
    }
}
