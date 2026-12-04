using System;
using System.Collections.Generic;
using System.Globalization;
using BankSprint1;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reqnroll;

namespace BankSprint1.Tests.BDD.Steps
{
    [Binding]
    public class BankingFeatureSteps
    {
        private const double DefaultInvestmentRate = 0.05;
        private const double DefaultOmniRate = 0.03;

        private readonly CustomerController controller = new CustomerController();
        private readonly Dictionary<int, Customer> customers = new Dictionary<int, Customer>();
        private readonly Dictionary<int, BankStaff> staffMembers = new Dictionary<int, BankStaff>();

        private BankingException lastBankingException;
        private bool lastTransferSucceeded;
        private bool lastWithdrawalSucceeded;

        [Given("customer (\\d+) exists with the following accounts")]
        public void GivenCustomerExistsWithTheFollowingAccounts(int customerNumber, Table table)
        {
            var customer = GetOrCreateCustomer(customerNumber);

            foreach (var row in table.Rows)
            {
                int accountId = ParseInt(row["AccountId"]);
                string accountType = row["AccountType"];
                string accountName = row["AccountName"];
                double balance = ParseDouble(row["Balance"]);
                double overdraftLimit = ParseDouble(row["OverdraftLimit"]);
                double failedFee = ParseDouble(row["FailedFee"]);

                if (customer.GetAccountById(accountId) != null)
                {
                    continue;
                }

                var account = CreateAccount(accountType, accountId, accountName, balance, overdraftLimit, failedFee);
                customer.AddAccount(account);
            }
        }

        [Given("customer (\\d+) owns source account (\\d+) and target account (\\d+)")]
        public void GivenCustomerOwnsSourceAccountAndTargetAccount(int customerNumber, int sourceAccountId, int targetAccountId)
        {
            var customer = GetOrCreateCustomer(customerNumber);

            if (customer.GetAccountById(sourceAccountId) == null)
            {
                customer.AddAccount(new EverydayAccount(sourceAccountId, "Source", 500.00));
            }

            if (customer.GetAccountById(targetAccountId) == null)
            {
                customer.AddAccount(new EverydayAccount(targetAccountId, "Target", 100.00));
            }
        }

        [Given("source account (\\d+) belongs to customer (\\d+)")]
        public void GivenSourceAccountBelongsToCustomer(int accountId, int customerNumber)
        {
            var customer = RequireCustomer(customerNumber);
            Assert.IsNotNull(customer.GetAccountById(accountId), "Source account ownership precondition failed.");
        }

        [Given("target account (\\d+) belongs to customer (\\d+)")]
        public void GivenTargetAccountBelongsToCustomer(int accountId, int customerNumber)
        {
            var customer = RequireCustomer(customerNumber);
            Assert.IsNotNull(customer.GetAccountById(accountId), "Target account ownership precondition failed.");
        }

        [Given("customer (\\d+) owns everyday account (\\d+) with balance ([0-9]+(?:\\.[0-9]+)?)")]
        public void GivenCustomerOwnsEverydayAccountWithBalance(int customerNumber, int accountId, string balanceText)
        {
            var customer = GetOrCreateCustomer(customerNumber);
            double balance = ParseDouble(balanceText);

            ReplaceOrAddAccount(customer, new EverydayAccount(accountId, "Everyday", balance));
        }

        [Given("source account (\\d+) is an everyday account with balance ([0-9]+(?:\\.[0-9]+)?)")]
        public void GivenSourceAccountIsAnEverydayAccountWithBalance(int accountId, string balanceText)
        {
            var customer = FindCustomerByAccountId(accountId);
            if (customer == null)
            {
                customer = GetOrCreateCustomer(1001);
            }

            ReplaceOrAddAccount(customer, new EverydayAccount(accountId, "Source", ParseDouble(balanceText)));
        }

        [Given("account (\\d+) has balance ([0-9]+(?:\\.[0-9]+)?) and overdraft limit ([0-9]+(?:\\.[0-9]+)?)")]
        public void GivenAccountHasBalanceAndOverdraftLimit(int accountId, string balanceText, string overdraftLimitText)
        {
            double expectedBalance = ParseDouble(balanceText);
            double expectedOverdraftLimit = ParseDouble(overdraftLimitText);

            var account = RequireAccount(accountId);
            Assert.AreEqual(expectedBalance, account.Balance, 0.0001);

            var omni = account as OmniAccount;
            Assert.IsNotNull(omni, "Expected an Omni account for overdraft rule validation.");
            Assert.AreEqual(expectedOverdraftLimit, omni.OverdraftLimit, 0.0001);
        }

        private Customer FindCustomerByAccountId(int accountId)
        {
            foreach (var customer in customers.Values)
            {
                if (customer.GetAccountById(accountId) != null)
                {
                    return customer;
                }
            }

            return null;
        }

        private static void ReplaceOrAddAccount(Customer customer, Account newAccount)
        {
            var existing = customer.GetAccountById(newAccount.AccountId);
            if (existing != null)
            {
                customer.Accounts.Remove(existing);
            }

            customer.AddAccount(newAccount);
        }

        [Given("customer (\\d+) has investment account (\\d+) with balance ([0-9]+(?:\\.[0-9]+)?) and failed fee ([0-9]+(?:\\.[0-9]+)?)")]
        public void GivenCustomerHasInvestmentAccountWithBalanceAndFailedFee(int customerNumber, int accountId, string balanceText, string feeText)
        {
            var customer = GetOrCreateCustomer(customerNumber);
            if (customer.GetAccountById(accountId) == null)
            {
                customer.AddAccount(new InvestmentAccount(accountId, "Investment", ParseDouble(balanceText), DefaultInvestmentRate, ParseDouble(feeText)));
            }
        }

        [Given("customer (\\d+) has omni account (\\d+) with balance ([0-9]+(?:\\.[0-9]+)?) and overdraft limit ([0-9]+(?:\\.[0-9]+)?) and failed fee ([0-9]+(?:\\.[0-9]+)?)")]
        public void GivenCustomerHasOmniAccountWithBalanceOverdraftAndFailedFee(int customerNumber, int accountId, string balanceText, string overdraftText, string feeText)
        {
            var customer = GetOrCreateCustomer(customerNumber);
            if (customer.GetAccountById(accountId) == null)
            {
                customer.AddAccount(new OmniAccount(accountId, "Omni", ParseDouble(balanceText), DefaultOmniRate, ParseDouble(overdraftText), ParseDouble(feeText)));
            }
        }

        [Given("customer (\\d+) has (Investment|Omni) account (\\d+) with balance ([0-9]+(?:\\.[0-9]+)?), failed fee ([0-9]+(?:\\.[0-9]+)?), and overdraft limit ([0-9]+(?:\\.[0-9]+)?)")]
        public void GivenCustomerHasTypedAccountWithFeeAndOverdraft(int customerNumber, string accountType, int accountId, string balanceText, string feeText, string overdraftText)
        {
            var customer = GetOrCreateCustomer(customerNumber);
            if (customer.GetAccountById(accountId) != null)
            {
                return;
            }

            var account = CreateAccount(accountType, accountId, accountType, ParseDouble(balanceText), ParseDouble(overdraftText), ParseDouble(feeText));
            customer.AddAccount(account);
        }

        [Given("customer (\\d+) has target account (\\d+) with balance ([0-9]+(?:\\.[0-9]+)?)")]
        public void GivenCustomerHasTargetAccountWithBalance(int customerNumber, int accountId, string balanceText)
        {
            var customer = GetOrCreateCustomer(customerNumber);
            if (customer.GetAccountById(accountId) != null)
            {
                return;
            }

            customer.AddAccount(new EverydayAccount(accountId, "Target", ParseDouble(balanceText)));
        }

        [Given("bank staff member (\\d+) initiates the transfer")]
        public void GivenBankStaffMemberInitiatesTheTransfer(int staffNumber)
        {
            EnsureStaff(staffNumber);
        }

        [Given("bank staff member (\\d+) initiates the withdrawal")]
        public void GivenBankStaffMemberInitiatesTheWithdrawal(int staffNumber)
        {
            EnsureStaff(staffNumber);
        }

        [When("customer (\\d+) transfers ([0-9]+(?:\\.[0-9]+)?) from account (\\d+) to account (\\d+)")]
        public void WhenCustomerTransfersFromAccountToAccount(int customerNumber, string amountText, int sourceAccountId, int targetAccountId)
        {
            ResetOutcome();

            try
            {
                controller.TransferBetweenCustomerAccounts(customerNumber, sourceAccountId, targetAccountId, ParseDouble(amountText));
                lastTransferSucceeded = true;
            }
            catch (BankingException ex)
            {
                lastBankingException = ex;
                lastTransferSucceeded = false;
            }
        }

        [When("customer (\\d+) transfers ([0-9]+(?:\\.[0-9]+)?) from account (\\d+) to account (\\d+) with staff initiator (\\d+)")]
        public void WhenCustomerTransfersWithStaffInitiator(int customerNumber, string amountText, int sourceAccountId, int targetAccountId, int staffNumber)
        {
            ResetOutcome();

            try
            {
                controller.TransferBetweenCustomerAccounts(
                    customerNumber,
                    sourceAccountId,
                    targetAccountId,
                    ParseDouble(amountText),
                    EnsureStaff(staffNumber));
                lastTransferSucceeded = true;
            }
            catch (BankingException ex)
            {
                lastBankingException = ex;
                lastTransferSucceeded = false;
            }
        }

        [When("customer (\\d+) withdraws ([0-9]+(?:\\.[0-9]+)?) from account (\\d+)")]
        public void WhenCustomerWithdrawsFromAccount(int customerNumber, string amountText, int accountId)
        {
            ResetOutcome();
            var account = RequireCustomer(customerNumber).GetAccountById(accountId);
            Assert.IsNotNull(account, "Withdrawal account not found.");

            try
            {
                account.Withdraw(ParseDouble(amountText));
                lastWithdrawalSucceeded = true;
            }
            catch (BankingException ex)
            {
                lastBankingException = ex;
                lastWithdrawalSucceeded = false;
            }
        }

        [When("bank staff (\\d+) withdraws ([0-9]+(?:\\.[0-9]+)?) from account (\\d+)")]
        public void WhenBankStaffWithdrawsFromAccount(int staffNumber, string amountText, int accountId)
        {
            ResetOutcome();

            var account = RequireAccount(accountId);
            try
            {
                account.Withdraw(ParseDouble(amountText), EnsureStaff(staffNumber));
                lastWithdrawalSucceeded = true;
            }
            catch (BankingException ex)
            {
                lastBankingException = ex;
                lastWithdrawalSucceeded = false;
            }
        }

        [Then("the transfer is successful")]
        public void ThenTheTransferIsSuccessful()
        {
            Assert.IsTrue(lastTransferSucceeded, "Expected transfer success but it failed.");
            Assert.IsNull(lastBankingException, "No exception expected for successful transfer.");
        }

        [Then("the transfer is rejected")]
        public void ThenTheTransferIsRejected()
        {
            Assert.IsFalse(lastTransferSucceeded, "Transfer should have been rejected.");
            Assert.IsNotNull(lastBankingException, "A BankingException is expected for rejected transfer.");
        }

        [Then("the withdrawal is rejected")]
        public void ThenTheWithdrawalIsRejected()
        {
            Assert.IsFalse(lastWithdrawalSucceeded, "Withdrawal should have been rejected.");
            Assert.IsNotNull(lastBankingException, "A BankingException is expected for rejected withdrawal.");
        }

        [Then("the error message contains \"(.*)\"")]
        public void ThenTheErrorMessageContains(string expectedText)
        {
            Assert.IsNotNull(lastBankingException, "No BankingException captured for error message assertion.");
            StringAssert.Contains(lastBankingException.Message, expectedText);
        }

        [Then("account (\\d+) balance becomes ([0-9-]+(?:\\.[0-9]+)?)")]
        [Then("account (\\d+) balance remains ([0-9-]+(?:\\.[0-9]+)?)")]
        public void ThenAccountBalanceMatches(int accountId, string expectedBalanceText)
        {
            var account = RequireAccount(accountId);
            Assert.AreEqual(ParseDouble(expectedBalanceText), account.Balance, 0.0001);
        }

        private Customer GetOrCreateCustomer(int customerNumber)
        {
            if (customers.TryGetValue(customerNumber, out var existing))
            {
                return existing;
            }

            var customer = new Customer(customerNumber, $"Customer {customerNumber}", $"customer{customerNumber}@example.com");
            customers[customerNumber] = customer;
            controller.AddCustomer(customer);
            return customer;
        }

        private Customer RequireCustomer(int customerNumber)
        {
            Assert.IsTrue(customers.ContainsKey(customerNumber), $"Customer {customerNumber} was not created in the scenario setup.");
            return customers[customerNumber];
        }

        private Account RequireAccount(int accountId)
        {
            foreach (var customer in customers.Values)
            {
                var account = customer.GetAccountById(accountId);
                if (account != null)
                {
                    return account;
                }
            }

            Assert.Fail($"Account {accountId} not found in scenario context.");
            return null;
        }

        private Account CreateAccount(string accountType, int accountId, string name, double balance, double overdraftLimit, double failedFee)
        {
            switch (accountType.Trim().ToLowerInvariant())
            {
                case "everyday":
                    return new EverydayAccount(accountId, name, balance);
                case "investment":
                    return new InvestmentAccount(accountId, name, balance, DefaultInvestmentRate, failedFee);
                case "omni":
                    return new OmniAccount(accountId, name, balance, DefaultOmniRate, overdraftLimit, failedFee);
                default:
                    Assert.Fail($"Unsupported account type '{accountType}'.");
                    return null;
            }
        }

        private BankStaff EnsureStaff(int staffNumber)
        {
            if (staffMembers.TryGetValue(staffNumber, out var staff))
            {
                return staff;
            }

            staff = new BankStaff(staffNumber, $"Staff {staffNumber}", $"staff{staffNumber}@bank.com");
            staffMembers[staffNumber] = staff;
            return staff;
        }

        private static double ParseDouble(string value)
        {
            return double.Parse(value, CultureInfo.InvariantCulture);
        }

        private static int ParseInt(string value)
        {
            return int.Parse(value, CultureInfo.InvariantCulture);
        }

        private void ResetOutcome()
        {
            lastBankingException = null;
            lastTransferSucceeded = false;
            lastWithdrawalSucceeded = false;
        }
    }
}
