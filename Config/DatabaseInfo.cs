using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CodaQue.Connect.Config
{
    /// <summary>Represents the information about a database.</summary>
    public class DatabaseInfo : IValidatableObject, IJsonOnDeserialized
    {
        /// <summary>The name of the database.</summary>
        protected string _name;
        /// <summary>The database server information.</summary>
        protected ServerInfo? _server;
        /// <summary>The database schemas.</summary>
        protected Dictionary<string, SchemaInfo> _schemas = new Dictionary<string, SchemaInfo>();
        /// <summary>The database default schema.</summary>
        protected SchemaInfo? _defaultSchema;
        /// <summary>The name of the database default schema.</summary>
        protected string? _defaultSchemaName;

        /// <summary>Initializes a database information instance with the specified name.</summary>
        /// <param name="name">The name of the database.</param>
        /// <param name="server">The database server information.</param>
        /// <param name="schemas">A dictionary of the database schemas.</param>
        public DatabaseInfo(
            string name,
            ServerInfo? server = null,
            IDictionary<string, SchemaInfo>? schemas = null)
        {
            _name = name;
            _server = server;

            if (!(schemas is null))
            {
                _schemas = new Dictionary<string, SchemaInfo>(schemas);
            }
        }

        /// <summary>Gets or sets the name of the database.</summary>
        public string Name
        {
            get => _name;
            set => _name = value;
        }

        /// <summary>Gets or sets the database server information.</summary>
        public ServerInfo? Server
        {
            get => _server;
            set => _server = value;
        }

        /// <summary>Gets the schemas of the database.</summary>
        public IDictionary<string, SchemaInfo> Schemas
        {
            get => _schemas;
            set => _schemas = value is null
                ? new Dictionary<string, SchemaInfo>()
                : new Dictionary<string, SchemaInfo>(value);
        }

        /// <summary>Gets or sets the default schema of the database.</summary>
        public SchemaInfo? DefaultSchema
        {
            get => _defaultSchema;
            set => _defaultSchema = value;
        }
        /// <summary>Gets or sets the name of the database default schema.</summary>
        public string? DefaultSchemaName
        {
            get => DefaultSchema?.Name ?? _defaultSchemaName;
            set => _defaultSchemaName = value;
        }

        /// <summary>Validates the database information properties.</summary>
        /// <param name="validationContext">The validation context.</param>
        /// <returns>An enumerable of validation results.</returns>
        public virtual IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (string.IsNullOrWhiteSpace(Name))
                yield return new ValidationResult("Empty database name.", new List<string> { nameof(Name) });

            if (Schemas.Count == 0 && string.IsNullOrWhiteSpace(DefaultSchemaName))
                yield return new ValidationResult("No schemas.", new List<string> { nameof(Schemas), nameof(DefaultSchemaName) });

            if (!(Server is null))
            {
                foreach (var result in Server.Validate(validationContext))
                    yield return result;
            }
            //else
            //{
            //    yield return new ValidationResult("No server info.", new List<string> { nameof(Server) });
            //}
        }

        /// <summary>Called when the object is deserialized from JSON.</summary>
        public virtual void OnDeserialized()
        {
            foreach (SchemaInfo schema in Schemas.Values)
            {
                schema.Database = this;
            }

            if (string.IsNullOrWhiteSpace(DefaultSchemaName))
                return;

            DefaultSchema ??= Schemas[DefaultSchemaName];
        }
    }
}
