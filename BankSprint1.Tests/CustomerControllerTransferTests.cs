using System;
using BankSprint1;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BankSprint1.Tests
{
    [TestClass]
    public class CustomerControllerTransferTests
    {
        [TestMethod]
        public void TransferBetweenCustomerAccounts_SameCustomer_TransfersSuccessfully()
        {
            var controller = new CustomerController();
            var customer = new Customer(1, "Alex", "alex@email.com");
            var source = new EverydayAccount(101, "Source", 500);
            var target = new EverydayAccount(102, "Target", 100);

            customer.AddAccount(source);
            customer.AddAccount(target);
            controller.AddCustomer(customer);

            controller.TransferBetweenCustomerAccounts(1, 101, 102, 150);

            Assert.AreEqual(350, source.Balance, 0.0001);
            Assert.AreEqual(250, target.Balance, 0.0001);
        }

        [TestMethod]
        public void TransferBetweenCustomerAccounts_DifferentCustomerTarget_Throws()
        {
            var controller = new CustomerController();
            var customer1 = new Customer(1, "Alex", "alex@email.com");
            var customer2 = new Customer(2, "Sam", "sam@email.com");

            var source = new EverydayAccount(101, "Source", 500);
            var otherCustomerTarget = new EverydayAccount(201, "OtherTarget", 100);

            customer1.AddAccount(source);
            customer2.AddAccount(otherCustomerTarget);
            controller.AddCustomer(customer1);
            controller.AddCustomer(customer2);

            Assert.ThrowsException<BankingException>(() =>
                controller.TransferBetweenCustomerAccounts(1, 101, 201, 50));

            Assert.AreEqual(500, source.Balance, 0.0001);
            Assert.AreEqual(100, otherCustomerTarget.Balance, 0.0001);
        }

        [TestMethod]
        public void TransferBetweenCustomerAccounts_EverydayInsufficientFunds_Throws()
        {
            var controller = new CustomerController();
            var customer = new Customer(1, "Alex", "alex@email.com");
            var source = new EverydayAccount(101, "Source", 100);
            var target = new EverydayAccount(102, "Target", 100);

            customer.AddAccount(source);
            customer.AddAccount(target);
            controller.AddCustomer(customer);

            Assert.ThrowsException<BankingException>(() =>
                controller.TransferBetweenCustomerAccounts(1, 101, 102, 150));

            Assert.AreEqual(100, source.Balance, 0.0001);
            Assert.AreEqual(100, target.Balance, 0.0001);
        }

        [TestMethod]
        public void TransferBetweenCustomerAccounts_OmniOverLimit_WithoutStaff_AppliesFullFailedFee()
        {
            var controller = new CustomerController();
            var customer = new Customer(1, "Alex", "alex@email.com");
            var source = new OmniAccount(101, "Omni", 100, 0.03, 50, 20);
            var target = new EverydayAccount(102, "Target", 100);

            customer.AddAccount(source);
            customer.AddAccount(target);
            controller.AddCustomer(customer);

            Assert.ThrowsException<BankingException>(() =>
                controller.TransferBetweenCustomerAccounts(1, 101, 102, 200));

            Assert.AreEqual(80, source.Balance, 0.0001, "Failed fee should be full $20 when no staff initiator is provided.");
            Assert.AreEqual(100, target.Balance, 0.0001);
        }

        [TestMethod]
        public void TransferBetweenCustomerAccounts_OmniWithinOverdraft_AllowsTransfer()
        {
            var controller = new CustomerController();
            var customer = new Customer(1, "Alex", "alex@email.com");
            var source = new OmniAccount(101, "Omni", 100, 0.03, 200, 20);
            var target = new EverydayAccount(102, "Target", 100);

            customer.AddAccount(source);
            customer.AddAccount(target);
            controller.AddCustomer(customer);

            controller.TransferBetweenCustomerAccounts(1, 101, 102, 250);

            Assert.AreEqual(-150, source.Balance, 0.0001);
            Assert.AreEqual(350, target.Balance, 0.0001);
        }

        [TestMethod]
        public void TransferBetweenCustomerAccounts_OmniOverLimit_WithStaff_AppliesDiscountedFee()
        {
            var controller = new CustomerController();
            var customer = new Customer(1, "Alex", "alex@email.com");
            var source = new OmniAccount(101, "Omni", 100, 0.03, 50, 20);
            var target = new EverydayAccount(102, "Target", 100);
            var staff = new BankStaff(9001, "Staff", "staff@bank.com");

            customer.AddAccount(source);
            customer.AddAccount(target);
            controller.AddCustomer(customer);

            Assert.ThrowsException<BankingException>(() =>
                controller.TransferBetweenCustomerAccounts(1, 101, 102, 200, staff));

            Assert.AreEqual(90, source.Balance, 0.0001, "Failed fee should be discounted from $20 to $10.");
            Assert.AreEqual(100, target.Balance, 0.0001);
        }

        [TestMethod]
        public void TransferBetweenCustomerAccounts_InvestmentInsufficient_WithStaff_AppliesDiscountedFee()
        {
            var controller = new CustomerController();
            var customer = new Customer(1, "Alex", "alex@email.com");
            var source = new InvestmentAccount(101, "Investment", 100, 0.05, 10);
            var target = new EverydayAccount(102, "Target", 100);
            var staff = new BankStaff(9001, "Staff", "staff@bank.com");

            customer.AddAccount(source);
            customer.AddAccount(target);
            controller.AddCustomer(customer);

            Assert.ThrowsException<BankingException>(() =>
                controller.TransferBetweenCustomerAccounts(1, 101, 102, 200, staff));

            Assert.AreEqual(95, source.Balance, 0.0001, "Failed fee should be discounted from $10 to $5.");
            Assert.AreEqual(100, target.Balance, 0.0001);
        }

        [TestMethod]
        public void AddCustomer_DuplicateCustomerNumber_Throws()
        {
            var controller = new CustomerController();
            controller.AddCustomer(new Customer(1, "Alex", "alex@email.com"));

            Assert.ThrowsException<BankingException>(() =>
                controller.AddCustomer(new Customer(1, "Alex2", "alex2@email.com")));
        }

        [TestMethod]
        public void TransferBetweenCustomerAccounts_DepositFailure_ReversesSourceWithdrawal()
        {
            var controller = new CustomerController();
            var customer = new Customer(1, "Alex", "alex@email.com");
            var source = new EverydayAccount(101, "Source", 500);
            var target = new ThrowOnDepositAccount(102, "FailingTarget", 100);

            customer.AddAccount(source);
            customer.AddAccount(target);
            controller.AddCustomer(customer);

            Assert.ThrowsException<BankingException>(() =>
                controller.TransferBetweenCustomerAccounts(1, 101, 102, 150));

            Assert.AreEqual(500, source.Balance, 0.0001, "Source balance should be restored if destination deposit fails.");
            Assert.AreEqual(100, target.Balance, 0.0001);
        }

        private class ThrowOnDepositAccount : Account
        {
            public ThrowOnDepositAccount(int id, string name, double initialBalance)
                : base(id, name, initialBalance)
            {
            }

            public override void Deposit(double amount)
            {
                throw new InvalidOperationException("Simulated destination deposit failure.");
            }

            public override void CalculateInterest()
            {
                AddTransactionStatus("No interest for test account.");
            }
        }
    }
}
