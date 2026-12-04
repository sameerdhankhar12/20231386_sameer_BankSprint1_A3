using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using BankSprint1.Persistence.Models;

namespace BankSprint1.Persistence
{
    /// <summary>
    /// Saves and loads banking data using JSON files.
    /// </summary>
    public class JsonBankDataStore : IBankDataStore
    {
        private readonly JsonSerializerOptions serializerOptions;

        /// <summary>
        /// Creates a JSON data store with a target file path.
        /// </summary>
        /// <param name="dataFilePath">Full file path for persisted JSON data.</param>
        public JsonBankDataStore(string dataFilePath)
        {
            if (string.IsNullOrWhiteSpace(dataFilePath))
            {
                throw new ArgumentException("Data file path is required.", nameof(dataFilePath));
            }

            DataFilePath = dataFilePath;
            serializerOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };
        }

        /// <summary>
        /// Gets the full file path used by this data store.
        /// </summary>
        public string DataFilePath { get; private set; }

        /// <summary>
        /// Loads customer snapshots from disk.
        /// </summary>
        /// <returns>Load result containing status, messages, and snapshots.</returns>
        public BankDataLoadResult LoadCustomers()
        {
            var result = new BankDataLoadResult();

            if (!File.Exists(DataFilePath))
            {
                result.Status = BankDataLoadStatus.MissingFile;
                result.Message = "Data file not found. Starting with empty data.";
                return result;
            }

            try
            {
                string json = File.ReadAllText(DataFilePath);
                var customers = JsonSerializer.Deserialize<List<CustomerSnapshot>>(json, serializerOptions)
                                ?? new List<CustomerSnapshot>();

                result.Status = BankDataLoadStatus.Success;
                result.Customers = customers;
                result.Message = "Data loaded successfully.";
                return result;
            }
            catch (JsonException ex)
            {
                string backupPath = CreateCorruptionBackup();
                result.Status = BankDataLoadStatus.CorruptedFileRecovered;
                result.Customers = new List<CustomerSnapshot>();
                result.CorruptedBackupPath = backupPath;
                result.Message = "Data file was corrupted and backed up before recovery. " + ex.Message;
                return result;
            }
            catch (Exception ex)
            {
                result.Status = BankDataLoadStatus.Failed;
                result.Customers = new List<CustomerSnapshot>();
                result.Message = "Failed to load data file. " + ex.Message;
                return result;
            }
        }

        /// <summary>
        /// Saves customer snapshots to disk.
        /// </summary>
        /// <param name="customers">Snapshot list to save.</param>
        public void SaveCustomers(List<CustomerSnapshot> customers)
        {
            if (customers == null)
            {
                customers = new List<CustomerSnapshot>();
            }

            string directory = Path.GetDirectoryName(DataFilePath);
            if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string tempPath = DataFilePath + ".tmp";
            string json = JsonSerializer.Serialize(customers, serializerOptions);
            File.WriteAllText(tempPath, json);

            if (File.Exists(DataFilePath))
            {
                File.Delete(DataFilePath);
            }

            File.Move(tempPath, DataFilePath);
        }

        /// <summary>
        /// Creates a backup copy of a corrupted data file.
        /// </summary>
        /// <returns>Full path to the backup file.</returns>
        private string CreateCorruptionBackup()
        {
            string directory = Path.GetDirectoryName(DataFilePath);
            if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string backupPath = DataFilePath + ".corrupt." + DateTime.Now.ToString("yyyyMMddHHmmss") + ".bak";
            File.Copy(DataFilePath, backupPath, true);

            try
            {
                File.Delete(DataFilePath);
            }
            catch
            {
                // Non-fatal; backup already exists.
            }

            return backupPath;
        }
    }
}
