using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace CodaQue.Connect.Config
{
    /// <summary>Represents the information about a server.</summary>
    public class ServerInfo : IValidatableObject, IJsonOnDeserialized
    {
        /// <summary>The name of the servver.</summary>
        protected string? _name;
        /// <summary>The server host name or ip-address.</summary>
        protected string _host;
        /// <summary>The port number.</summary>
        protected int? _port;
        /// <summary>The server databases.</summary>
        protected Dictionary<string, DatabaseInfo> _databases = new Dictionary<string, DatabaseInfo>();
        /// <summary>The server service database.</summary>
        protected DatabaseInfo? _serviceDatabase;
        /// <summary>The name of the server service database.</summary>
        protected string? _serviceDatabaseName;

        /// <summary>Initializes a database information instance with the specified name.</summary>
        /// <param name="host">The server host name or ip-address.</param>
        /// <param name="port">The server port number.</param>
        /// <param name="databases">A dictionary of the server databases.</param>
        public ServerInfo(string host, int? port = null, IDictionary<string, DatabaseInfo>? databases = null)
        {
            _host = host;

            if (!(port is null))
            {
                _port = port;
            }

            if (!(databases is null))
            {
                _databases = new Dictionary<string, DatabaseInfo>(databases);
            }
        }

        /// <summary>Gets or sets the name of the server.</summary>
        public string Name
        {
            get => _name ??= HostPort;
            set => _name = value;
        }

        /// <summary>Gets or sets the host name or ip-address of the server.</summary>
        public string Host
        {
            get => _host;
            set => _host = value;
        }
        /// <summary>Gets or sets the port of the server.</summary>
        public int? Port
        {
            get => _port;
            set => _port = value;
        }
        /// <summary>Gets the <see cref="Host"/> and <see cref="Port"/> as a string in the format "host:port".</summary>
        public string HostPort => Port is null
            ? $"{Host}"
            : $"{Host}:{Port}";

        /// <summary>Gets the databases of the server.</summary>
        public IDictionary<string, DatabaseInfo> Databases
        {
            get => _databases;
            set => _databases = value is null
                ? new Dictionary<string, DatabaseInfo>()
                : new Dictionary<string, DatabaseInfo>(value);
        }

        /// <summary>Gets or sets the service database of the server.</summary>
        public DatabaseInfo? ServiceDatabase
        {
            get => _serviceDatabase;
            set => _serviceDatabase = value;
        }
        /// <summary>Gets or sets the name of the service database.</summary>
        public string? ServiceDatabaseName
        {
            get => ServiceDatabase?.Name ?? _serviceDatabaseName;
            set => _serviceDatabaseName = value;
        }

        /// <summary>Returns a string that represents the server.</summary>
        public override string ToString() =>
            Name.Equals(HostPort) ? HostPort : $"{Name} ({HostPort})";

        /// <summary>Validates the server information properties.</summary>
        /// <param name="validationContext">The validation context.</param>
        /// <returns>An enumerable of validation results.</returns>
        public virtual IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            string props = "";
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(Host))
            {
                props = "ip-address (or host name)";
                isValid = false;
            }

            if (!(Port is int))
            {
                if (props != "")
                {
                    props += " and ";
                }

                props += "port";
                isValid = false;
            }

            if (!isValid)
                yield return new ValidationResult($"Not specified server {props}.", new List<string> { nameof(Host), nameof(Port) });

            if (Databases.Count == 0 && string.IsNullOrWhiteSpace(ServiceDatabaseName))
                yield return new ValidationResult("No databases.", new List<string> { nameof(Databases), nameof(ServiceDatabaseName) });
        }

        /// <summary>Called when the object is deserialized from JSON.</summary>
        public virtual void OnDeserialized()
        {
            foreach (DatabaseInfo database in Databases.Values)
            {
                database.Server = this;
            }

            if (string.IsNullOrWhiteSpace(ServiceDatabaseName))
                return;

            ServiceDatabase ??= Databases[ServiceDatabaseName];
        }
    }

    /// <summary>Compares two <see cref="ServerInfo"/> objects for equality.</summary>
    public class ServerInfoComparer : IEqualityComparer<ServerInfo>
    {
        /// <summary>Determines whether the specified <see cref="ServerInfo"/> objects are equal.</summary>
        public bool Equals(ServerInfo? x, ServerInfo? y) =>
            string.Equals(x?.ToString(), y?.ToString(), StringComparison.OrdinalIgnoreCase);

        /// <summary>Returns a hash code for the specified <see cref="ServerInfo"/> object.</summary>
        public int GetHashCode([DisallowNull] ServerInfo obj) =>
            obj.ToString().GetHashCode();
    }
}
