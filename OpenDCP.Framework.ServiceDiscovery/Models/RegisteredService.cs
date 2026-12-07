using System.Collections.Generic;

namespace OpenDCP.Framework.ServiceDiscovery.Models
{
    /// <summary>
    /// Represents a service instance discovered from the service registry.
    /// </summary>
    public class RegisteredService
    {
        /// <summary>
        /// Gets or sets the unique instance identifier of the registered service.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the logical name of the registered service.
        /// </summary>
        public string ServiceName { get; set; }

        /// <summary>
        /// Gets or sets the network port on which the service is listening.
        /// </summary>
        public int Port { get; set; }

        /// <summary>
        /// Gets or sets the host address or IP of the registered service.
        /// </summary>
        public string Host { get; set; }

        /// <summary>
        /// Gets or sets the list of tags associated with the registered service.
        /// </summary>
        public List<string> Tags { get; set; }

        /// <summary>
        /// Gets or sets the module metadata associated with the registered service.
        /// </summary>
        public ModuleMetaData MetaData { get; set; } = new ModuleMetaData();
    }
}
