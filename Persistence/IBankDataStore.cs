using System.Collections.Generic;
using BankSprint1.Persistence.Models;

namespace BankSprint1.Persistence
{
    /// <summary>
    /// Defines persistence operations for loading and saving banking data.
    /// </summary>
    public interface IBankDataStore
    {
        /// <summary>
        /// Gets the full file path for persisted data.
        /// </summary>
        string DataFilePath { get; }

        /// <summary>
        /// Loads customer snapshots from storage.
        /// </summary>
        /// <returns>Load result containing status and snapshot data.</returns>
        BankDataLoadResult LoadCustomers();

        /// <summary>
        /// Saves customer snapshots to storage.
        /// </summary>
        /// <param name="customers">Customer snapshot list to save.</param>
        void SaveCustomers(List<CustomerSnapshot> customers);
    }
}
