using System;

namespace BankSprint1
{
    /// <summary>
    /// Represents business rule errors in banking operations.
    /// </summary>
    public class BankingException : Exception
    {
        /// <summary>
        /// Creates a new banking exception with a message.
        /// </summary>
        /// <param name="message">The error message.</param>
        public BankingException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Creates a new banking exception with a message and inner error.
        /// </summary>
        /// <param name="message">The error message.</param>
        /// <param name="innerException">The original exception that caused this error.</param>
        public BankingException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
