namespace OpenDCP.Framework.ServiceDiscovery.Models
{
    /// <summary>
    /// Represents a resource endpoint or UI route exposed by a registered module.
    /// </summary>
    public class ModuleResourceDTO
    {
        /// <summary>
        /// Gets or sets the numeric identifier specifying the type of the module resource.
        /// </summary>
        public byte Type { get; set; }

        /// <summary>
        /// Gets or sets the relative or absolute URL path of the module resource.
        /// </summary>
        public string ResourceURL { get; set; }
    }
}
