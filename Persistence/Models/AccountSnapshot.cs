using System;

namespace BankSprint1.Persistence.Models
{
    /// <summary>
    /// Data transfer object used to persist account data.
    /// </summary>
    public class AccountSnapshot
    {
        /// <summary>
        /// Gets or sets the account type discriminator.
        /// </summary>
        public string AccountType { get; set; }

        /// <summary>
        /// Gets or sets account ID.
        /// </summary>
        public int AccountId { get; set; }

        /// <summary>
        /// Gets or sets account name.
        /// </summary>
        public string AccountName { get; set; }

        /// <summary>
        /// Gets or sets account balance.
        /// </summary>
        public double Balance { get; set; }

        /// <summary>
        /// Gets or sets optional interest rate.
        /// </summary>
        public double? InterestRate { get; set; }

        /// <summary>
        /// Gets or sets optional overdraft limit.
        /// </summary>
        public double? OverdraftLimit { get; set; }

        /// <summary>
        /// Gets or sets optional failed transaction fee.
        /// </summary>
        public double? FailedTransactionFee { get; set; }

        /// <summary>
        /// Checks if required account snapshot values are present.
        /// </summary>
        /// <returns>True when required fields are valid; otherwise false.</returns>
        public bool IsValidBasic()
        {
            return !string.IsNullOrWhiteSpace(AccountType) &&
                   !string.IsNullOrWhiteSpace(AccountName);
        }

        /// <summary>
        /// Normalizes account type text for consistent comparisons.
        /// </summary>
        /// <returns>Trimmed account type text.</returns>
        public string NormalizeType()
        {
            return (AccountType ?? string.Empty).Trim();
        }
    }
}
