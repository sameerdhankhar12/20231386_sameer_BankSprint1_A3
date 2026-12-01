using System.Collections.Generic;

namespace BankSprint1
{
    public class Customer
    {
        private int customerNumber;
        private string name;
        private string contactDetails;
        private List<Account> accounts;

        public int CustomerNumber => customerNumber;
        public string Name => name;
        public string ContactDetails => contactDetails;
        public List<Account> Accounts => accounts;

        public Customer(int number, string name, string contact)
        {
            customerNumber = number;
            this.name = name;
            contactDetails = contact;
            accounts = new List<Account>();
        }

        public void AddAccount(Account acc)
        {
            accounts.Add(acc);
        }

        public List<Account> GetAccounts() => accounts;


        public void UpdateDetails(string newName, string newContact)
        {
            name = newName;
            contactDetails = newContact;
        }

    }
}
