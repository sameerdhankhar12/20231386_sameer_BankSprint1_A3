using System;

namespace BankSprint1
{
    public class BankingException : Exception
    {
        public BankingException(string message)
            : base(message)
        {
        }
    }
}
