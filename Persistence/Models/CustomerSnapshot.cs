using System.Collections.Generic;

namespace BankSprint1.Persistence.Models
{
    /// <summary>
    /// Data transfer object used to persist customer data.
    /// </summary>
    public class CustomerSnapshot
    {
        /// <summary>
        /// Gets or sets customer number.
        /// </summary>
        public int CustomerNumber { get; set; }

        /// <summary>
        /// Gets or sets customer name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets customer contact details.
        /// </summary>
        public string ContactDetails { get; set; }

        /// <summary>
        /// Gets or sets account snapshots for this customer.
        /// </summary>
        public List<AccountSnapshot> Accounts { get; set; } = new List<AccountSnapshot>();

        /// <summary>
        /// Checks if required customer snapshot values are present.
        /// </summary>
        /// <returns>True when required fields are valid; otherwise false.</returns>
        public bool IsValidBasic()
        {
            return !string.IsNullOrWhiteSpace(Name) &&
                   !string.IsNullOrWhiteSpace(ContactDetails);
        }
    }
}
