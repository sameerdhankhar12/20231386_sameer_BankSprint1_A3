using System;
using System.IO;

namespace BankSprint1.Persistence
{
    /// <summary>
    /// Provides standard file paths used by persistence components.
    /// </summary>
    public static class BankDataFilePaths
    {
        /// <summary>
        /// Builds the default bank data JSON file path.
        /// </summary>
        /// <returns>Default full path for bank-data.json.</returns>
        public static string GetDefaultDataFilePath()
        {
            string baseFolder = AppDomain.CurrentDomain.BaseDirectory;
            string dataFolder = Path.Combine(baseFolder, "Data");
            return Path.Combine(dataFolder, "bank-data.json");
        }
    }
}
