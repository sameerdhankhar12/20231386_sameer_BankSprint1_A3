namespace BankSprint1
{
    /// <summary>
    /// Represents a bank staff member who receives transaction fee discounts.
    /// </summary>
    public class BankStaff : Customer
    {
        /// <summary>
        /// Creates a bank staff member.
        /// </summary>
        /// <param name="number">Unique customer/staff number.</param>
        /// <param name="name">Staff name.</param>
        /// <param name="contact">Staff contact details.</param>
        public BankStaff(int number, string name, string contact)
            : base(number, name, contact) { }

        /// <summary>
        /// Applies the 50% staff discount to a transaction fee.
        /// </summary>
        /// <param name="fee">The original fee value.</param>
        /// <returns>The discounted fee amount.</returns>
        public double ApplyStaffDiscount(double fee)
        {
            return fee * 0.5;
        }
    }
}
