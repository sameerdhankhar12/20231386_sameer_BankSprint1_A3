using System;
using System.Windows.Forms;
using BankSprint1.Persistence;

namespace BankSprint1
{
    internal class Program
    {
        [STAThread]
        static void Main()
        {
            var controller = new CustomerController();
            var dataStore = new JsonBankDataStore(BankDataFilePaths.GetDefaultDataFilePath());

            bool allowAutoSave = true;
            var loadResult = dataStore.LoadCustomers();

            try
            {
                if (loadResult.Status == BankDataLoadStatus.Success ||
                    loadResult.Status == BankDataLoadStatus.CorruptedFileRecovered)
                {
                    controller.ReplaceCustomersFromSnapshots(loadResult.Customers);
                }

                if (loadResult.Status == BankDataLoadStatus.CorruptedFileRecovered)
                {
                    MessageBox.Show(
                        "Data file was corrupted and has been backed up. A clean data file will be used going forward.\n\n" +
                        "Backup: " + loadResult.CorruptedBackupPath,
                        "Data Recovery",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                allowAutoSave = false;
                MessageBox.Show(
                    "Saved data could not be loaded safely. Auto-save is disabled for this session to prevent overwriting existing valid data.\n\n" +
                    ex.Message,
                    "Load Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            if (loadResult.Status == BankDataLoadStatus.Failed)
            {
                allowAutoSave = false;
                MessageBox.Show(
                    "Data load failed. Auto-save is disabled for this session to prevent overwriting existing valid data.\n\n" +
                    loadResult.Message,
                    "Load Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var mainForm = new Form1(controller);

            mainForm.FormClosing += (sender, args) =>
            {
                if (!allowAutoSave)
                {
                    return;
                }

                try
                {
                    dataStore.SaveCustomers(controller.ExportCustomerSnapshots());
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Failed to save customer data.\n\n" + ex.Message,
                        "Save Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    args.Cancel = true;
                }
            };

            Application.Run(mainForm);
        }
    }
}
