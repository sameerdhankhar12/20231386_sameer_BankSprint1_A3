
using System.Collections.Generic;

namespace BankSprint1
{
    public class CustomerController
    {
        private readonly List<Customer> customers;

        public CustomerController()
        {
            customers = new List<Customer>();
        }

        // CREATE: Add a new customer
        public void AddCustomer(Customer customer)
        {
            customers.Add(customer);
        }

        // READ: Get all customers
        public List<Customer> GetAllCustomers()
        {
            return new List<Customer>(customers);
        }

        // READ: Find one customer by number
        public Customer GetCustomerByNumber(int number)
        {
            return customers.Find(
                customer => customer.CustomerNumber == number);
        }


        public bool UpdateCustomer(
            int number, string newName, string newContact)
        {
            Customer customer = GetCustomerByNumber(number);

            if (customer == null)
            {
                return false;
            }

            customer.UpdateDetails(newName, newContact);
            return true;
        }


        // DELETE: Remove a customer
        public bool DeleteCustomer(int number)
        {
            Customer customer = GetCustomerByNumber(number);

            if (customer == null)
            {
                return false;
            }

            return customers.Remove(customer);
        }
    }
}
