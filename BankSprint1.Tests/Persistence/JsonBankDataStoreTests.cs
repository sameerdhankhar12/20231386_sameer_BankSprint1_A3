using System;
using System.Collections.Generic;
using System.IO;
using BankSprint1.Persistence;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BankSprint1.Tests.Persistence
{
    [TestClass]
    public class JsonBankDataStoreTests
    {
        private string testRoot;

        [TestInitialize]
        public void Setup()
        {
            testRoot = Path.Combine(Path.GetTempPath(), "BankSprint1.Tests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(testRoot);
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (Directory.Exists(testRoot))
            {
                Directory.Delete(testRoot, true);
            }
        }

        [TestMethod]
        public void SaveAndLoad_AllAccountTypes_RoundTripsCorrectly()
        {
            var sourceController = BuildControllerWithMixedAccounts();
            string path = Path.Combine(testRoot, "bank-data.json");
            var store = new JsonBankDataStore(path);

            store.SaveCustomers(sourceController.ExportCustomerSnapshots());
            BankDataLoadResult loadResult = store.LoadCustomers();

            Assert.AreEqual(BankDataLoadStatus.Success, loadResult.Status);
            Assert.AreEqual(2, loadResult.Customers.Count);

            var targetController = new CustomerController();
            targetController.ReplaceCustomersFromSnapshots(loadResult.Customers);

            Customer firstCustomer = targetController.GetCustomerByNumber(1001);
            Assert.IsNotNull(firstCustomer);
            Assert.AreEqual(3, firstCustomer.GetAccounts().Count);
            Assert.IsInstanceOfType(firstCustomer.GetAccountById(101), typeof(EverydayAccount));
            Assert.IsInstanceOfType(firstCustomer.GetAccountById(102), typeof(InvestmentAccount));
            Assert.IsInstanceOfType(firstCustomer.GetAccountById(103), typeof(OmniAccount));

            var investment = (InvestmentAccount)firstCustomer.GetAccountById(102);
            Assert.AreEqual(0.05, investment.InterestRate, 0.0001);
            Assert.AreEqual(10.0, investment.FailedTransactionFee, 0.0001);

            var omni = (OmniAccount)firstCustomer.GetAccountById(103);
            Assert.AreEqual(0.03, omni.InterestRate, 0.0001);
            Assert.AreEqual(500.0, omni.OverdraftLimit, 0.0001);
            Assert.AreEqual(15.0, omni.FailedTransactionFee, 0.0001);
        }

        [TestMethod]
        public void LoadCustomers_MissingFile_ReturnsMissingFileStatus()
        {
            string path = Path.Combine(testRoot, "missing-data.json");
            var store = new JsonBankDataStore(path);

            BankDataLoadResult result = store.LoadCustomers();

            Assert.AreEqual(BankDataLoadStatus.MissingFile, result.Status);
            Assert.AreEqual(0, result.Customers.Count);
        }

        [TestMethod]
        public void LoadCustomers_CorruptedFile_CreatesBackupAndRecovers()
        {
            string path = Path.Combine(testRoot, "corrupted.json");
            File.WriteAllText(path, "{ this is not valid json");

            var store = new JsonBankDataStore(path);
            BankDataLoadResult result = store.LoadCustomers();

            Assert.AreEqual(BankDataLoadStatus.CorruptedFileRecovered, result.Status);
            Assert.IsFalse(string.IsNullOrWhiteSpace(result.CorruptedBackupPath));
            Assert.IsTrue(File.Exists(result.CorruptedBackupPath));
            Assert.AreEqual(0, result.Customers.Count);
        }

        [TestMethod]
        public void SaveAndLoad_MultipleCustomersWithMultipleAccounts_PreservesAssociations()
        {
            var controller = BuildControllerWithMixedAccounts();
            string path = Path.Combine(testRoot, "multi.json");
            var store = new JsonBankDataStore(path);

            store.SaveCustomers(controller.ExportCustomerSnapshots());
            var loaded = store.LoadCustomers();

            var restoredController = new CustomerController();
            restoredController.ReplaceCustomersFromSnapshots(loaded.Customers);

            var customer1Accounts = restoredController.GetAccountsForCustomer(1001);
            var customer2Accounts = restoredController.GetAccountsForCustomer(1002);

            Assert.AreEqual(3, customer1Accounts.Count);
            Assert.AreEqual(2, customer2Accounts.Count);
            Assert.IsNotNull(restoredController.GetCustomerByNumber(1001).GetAccountById(103));
            Assert.IsNotNull(restoredController.GetCustomerByNumber(1002).GetAccountById(202));
        }

        [TestMethod]
        public void TransferAfterLoadingSavedData_StillWorks()
        {
            var sourceController = BuildControllerWithMixedAccounts();
            string path = Path.Combine(testRoot, "transfer.json");
            var store = new JsonBankDataStore(path);

            store.SaveCustomers(sourceController.ExportCustomerSnapshots());
            var loaded = store.LoadCustomers();

            var restoredController = new CustomerController();
            restoredController.ReplaceCustomersFromSnapshots(loaded.Customers);

            restoredController.TransferBetweenCustomerAccounts(1001, 101, 102, 50.0);

            var sourceAccount = restoredController.GetCustomerByNumber(1001).GetAccountById(101);
            var targetAccount = restoredController.GetCustomerByNumber(1001).GetAccountById(102);

            Assert.AreEqual(450.0, sourceAccount.Balance, 0.0001);
            Assert.AreEqual(2050.0, targetAccount.Balance, 0.0001);
        }

        private static CustomerController BuildControllerWithMixedAccounts()
        {
            var controller = new CustomerController();

            var customer1 = new Customer(1001, "John Doe", "john@example.com");
            customer1.AddAccount(new EverydayAccount(101, "Everyday", 500.0));
            customer1.AddAccount(new InvestmentAccount(102, "Investment", 2000.0, 0.05, 10.0));
            customer1.AddAccount(new OmniAccount(103, "Omni", 1500.0, 0.03, 500.0, 15.0));

            var customer2 = new Customer(1002, "Jane Smith", "jane@example.com");
            customer2.AddAccount(new EverydayAccount(201, "Everyday", 800.0));
            customer2.AddAccount(new OmniAccount(202, "Omni", 1200.0, 0.03, 300.0, 12.0));

            controller.AddCustomer(customer1);
            controller.AddCustomer(customer2);
            return controller;
        }
    }
}
