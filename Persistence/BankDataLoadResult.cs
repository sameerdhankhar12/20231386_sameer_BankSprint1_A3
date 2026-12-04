using System.Collections.Generic;
using BankSprint1.Persistence.Models;

namespace BankSprint1.Persistence
{
    /// <summary>
    /// Represents possible outcomes when loading persisted banking data.
    /// </summary>
    public enum BankDataLoadStatus
    {
        Success,
        MissingFile,
        CorruptedFileRecovered,
        Failed
    }

    /// <summary>
    /// Carries load status, messages, and loaded customer snapshots.
    /// </summary>
    public class BankDataLoadResult
    {
        /// <summary>
        /// Gets or sets the load status value.
        /// </summary>
        public BankDataLoadStatus Status { get; set; }

        /// <summary>
        /// Gets or sets loaded customer snapshots.
        /// </summary>
        public List<CustomerSnapshot> Customers { get; set; } = new List<CustomerSnapshot>();

        /// <summary>
        /// Gets or sets a user-facing message related to load result.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets backup path when corrupted file recovery occurs.
        /// </summary>
        public string CorruptedBackupPath { get; set; }

        /// <summary>
        /// Indicates whether the loaded state is usable for app startup.
        /// </summary>
        public bool IsLoadUsable
        {
            get
            {
                return Status == BankDataLoadStatus.Success ||
                       Status == BankDataLoadStatus.MissingFile ||
                       Status == BankDataLoadStatus.CorruptedFileRecovered;
            }
        }
    }
}
