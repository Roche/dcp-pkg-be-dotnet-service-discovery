namespace OpenDCP.Framework.ServiceDiscovery.Models
{
    /// <summary>
    /// Represents feature toggles for configuring shared infrastructure and middleware services.
    /// </summary>
    public class SharedConfigurationOptions
    {
        /// <summary>
        /// Gets or sets a value indicating whether the message bus integration should be registered.
        /// Defaults to <see langword="false"/>.
        /// </summary>
        public bool AddMessageBus { get; set; } = false;

        /// <summary>
        /// Gets or sets a value indicating whether the secret provider should be registered.
        /// Defaults to <see langword="true"/>.
        /// </summary>
        public bool AddSecretProvider { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether standard HTTP header handling should be enabled.
        /// Defaults to <see langword="true"/>.
        /// </summary>
        public bool AddHeaders { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether in-memory caching should be registered.
        /// Defaults to <see langword="true"/>.
        /// </summary>
        public bool AddMemoryCache { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether Identity Provider (IdP) authentication and configuration should be registered.
        /// Defaults to <see langword="true"/>.
        /// </summary>
        public bool AddIdP { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether support information endpoints or services should be registered.
        /// Defaults to <see langword="false"/>.
        /// </summary>
        public bool AddSupportInfo { get; set; } = false;
    }
}
