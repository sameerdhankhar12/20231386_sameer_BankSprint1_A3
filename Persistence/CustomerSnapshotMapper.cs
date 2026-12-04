using System;
using System.Collections.Generic;
using BankSprint1.Persistence.Models;

namespace BankSprint1.Persistence
{
    /// <summary>
    /// Converts runtime customer/account objects to and from persistence snapshots.
    /// </summary>
    public static class CustomerSnapshotMapper
    {
        /// <summary>
        /// Maps customer domain objects to serializable snapshot DTOs.
        /// </summary>
        /// <param name="customers">Customer domain objects.</param>
        /// <returns>Snapshot DTO list for persistence.</returns>
        public static List<CustomerSnapshot> ToSnapshots(IEnumerable<Customer> customers)
        {
            var snapshots = new List<CustomerSnapshot>();
            if (customers == null)
            {
                return snapshots;
            }

            foreach (var customer in customers)
            {
                if (customer == null)
                {
                    continue;
                }

                var customerSnapshot = new CustomerSnapshot
                {
                    CustomerNumber = customer.CustomerNumber,
                    Name = customer.Name,
                    ContactDetails = customer.ContactDetails
                };

                foreach (var account in customer.GetAccounts())
                {
                    if (account == null)
                    {
                        continue;
                    }

                    var accountSnapshot = new AccountSnapshot
                    {
                        AccountId = account.AccountId,
                        AccountName = account.AccountName,
                        Balance = account.Balance
                    };

                    if (account is EverydayAccount)
                    {
                        accountSnapshot.AccountType = "Everyday";
                    }
                    else if (account is InvestmentAccount investment)
                    {
                        accountSnapshot.AccountType = "Investment";
                        accountSnapshot.InterestRate = investment.InterestRate;
                        accountSnapshot.FailedTransactionFee = investment.FailedTransactionFee;
                    }
                    else if (account is OmniAccount omni)
                    {
                        accountSnapshot.AccountType = "Omni";
                        accountSnapshot.InterestRate = omni.InterestRate;
                        accountSnapshot.OverdraftLimit = omni.OverdraftLimit;
                        accountSnapshot.FailedTransactionFee = omni.FailedTransactionFee;
                    }
                    else
                    {
                        continue;
                    }

                    customerSnapshot.Accounts.Add(accountSnapshot);
                }

                snapshots.Add(customerSnapshot);
            }

            return snapshots;
        }

        /// <summary>
        /// Maps snapshot DTOs back into customer domain objects.
        /// </summary>
        /// <param name="snapshots">Snapshot DTO input.</param>
        /// <returns>Customer domain objects created from snapshots.</returns>
        public static List<Customer> ToCustomers(IEnumerable<CustomerSnapshot> snapshots)
        {
            var customers = new List<Customer>();
            if (snapshots == null)
            {
                return customers;
            }

            var customerNumbers = new HashSet<int>();

            foreach (var snapshot in snapshots)
            {
                if (snapshot == null || !snapshot.IsValidBasic())
                {
                    continue;
                }

                if (!customerNumbers.Add(snapshot.CustomerNumber))
                {
                    continue;
                }

                var customer = new Customer(snapshot.CustomerNumber, snapshot.Name, snapshot.ContactDetails);
                var accountNumbers = new HashSet<int>();

                foreach (var accountSnapshot in snapshot.Accounts ?? new List<AccountSnapshot>())
                {
                    if (accountSnapshot == null || !accountSnapshot.IsValidBasic())
                    {
                        continue;
                    }

                    if (!accountNumbers.Add(accountSnapshot.AccountId))
                    {
                        continue;
                    }

                    Account account = CreateAccount(accountSnapshot);
                    if (account != null)
                    {
                        customer.AddAccount(account);
                    }
                }

                customers.Add(customer);
            }

            return customers;
        }

        /// <summary>
        /// Creates a concrete account object from a snapshot record.
        /// </summary>
        /// <param name="snapshot">Account snapshot data.</param>
        /// <returns>A concrete account instance, or null if type is unsupported.</returns>
        private static Account CreateAccount(AccountSnapshot snapshot)
        {
            string normalizedType = snapshot.NormalizeType();

            if (normalizedType.Equals("Everyday", StringComparison.OrdinalIgnoreCase))
            {
                return new EverydayAccount(snapshot.AccountId, snapshot.AccountName, snapshot.Balance);
            }

            if (normalizedType.Equals("Investment", StringComparison.OrdinalIgnoreCase))
            {
                double rate = snapshot.InterestRate ?? 0;
                double failedFee = snapshot.FailedTransactionFee ?? 0;
                return new InvestmentAccount(snapshot.AccountId, snapshot.AccountName, snapshot.Balance, rate, failedFee);
            }

            if (normalizedType.Equals("Omni", StringComparison.OrdinalIgnoreCase))
            {
                double rate = snapshot.InterestRate ?? 0;
                double overdraft = snapshot.OverdraftLimit ?? 0;
                double failedFee = snapshot.FailedTransactionFee ?? 0;
                return new OmniAccount(snapshot.AccountId, snapshot.AccountName, snapshot.Balance, rate, overdraft, failedFee);
            }

            return null;
        }
    }
}
