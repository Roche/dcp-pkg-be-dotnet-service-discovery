using OpenDCP.Framework.Configuration.Model.Entities.ModuleSettings;
using System.Collections.Generic;
using System.Text.Json;

namespace OpenDCP.Framework.ServiceDiscovery.Models
{
    /// <summary>
    /// Represents metadata associated with a registered module in service discovery.
    /// </summary>
    public class ModuleMetaData
    {
        /// <summary>
        /// Gets or sets the unique name of the module.
        /// </summary>
        public string ModuleName { get; set; }

        /// <summary>
        /// Gets or sets the list of calculation node libraries provided by the module.
        /// </summary>
        public List<string> CalculationNodeLibraries { get; set; } = new List<string>();

        /// <summary>
        /// Gets or sets the data type configurations supported or required by the module.
        /// </summary>
        public List<ModuleDataTypeConfigurationDTO> DataTypes { get; set; } = new List<ModuleDataTypeConfigurationDTO>();

        /// <summary>
        /// Gets or sets the UI or API resources exposed by the module.
        /// </summary>
        public List<ModuleResourceDTO> Resources { get; set; } = new List<ModuleResourceDTO>();

        /// <summary>
        /// Gets or sets the list of permissions required or defined by the module.
        /// </summary>
        public List<string> Permissions { get; set; } = new List<string>();

        /// <summary>
        /// Gets or sets a value indicating whether the module is globally available across contexts.
        /// </summary>
        public bool IsGlobal { get; set; }

        /// <summary>
        /// Serializes the module metadata properties into a key-value dictionary suitable for Consul service registration.
        /// </summary>
        /// <returns>
        /// A <see cref="Dictionary{TKey, TValue}"/> containing non-empty metadata fields serialized as strings or JSON payloads.
        /// </returns>
        public Dictionary<string, string> ToMetaDataDictionary()
        {
            var metaData = new Dictionary<string, string>();

            if (!string.IsNullOrEmpty(ModuleName))
            {
                metaData.Add("ModuleName", ModuleName);
            }

            // Convert RPackages to a single JSON string and add to dictionary
            if (CalculationNodeLibraries != null && CalculationNodeLibraries.Count > 0)
            {
                metaData.Add("CalculationNodeLibraries", JsonSerializer.Serialize(CalculationNodeLibraries));
            }

            // Convert DataTypes to a JSON string and add to dictionary
            if (DataTypes != null && DataTypes.Count > 0)
            {
                metaData.Add("DataTypes", JsonSerializer.Serialize(DataTypes));
            }

            // Convert Resources to a JSON string and add to dictionary
            if (Resources != null && Resources.Count > 0)
            {
                metaData.Add("Resources", JsonSerializer.Serialize(Resources));
            }

            // Convert Permissions to a single JSON string and add to dictionary
            if (Permissions != null && Permissions.Count > 0)
            {
                metaData.Add("Permissions", JsonSerializer.Serialize(Permissions));
            }

            if (IsGlobal)
            {
                metaData.Add("IsGlobal", IsGlobal.ToString());
            }

            return metaData;
        }
    }
}
