using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CodaQue.Connect.Config
{
    /// <summary>Represents the information about a database.</summary>
    public class DatabaseInfo : IValidatableObject, IJsonOnDeserialized
    {
        /// <summary>The database schemas.</summary>
        private readonly Dictionary<string, SchemaInfo> _schemas = new Dictionary<string, SchemaInfo>();
        /// <summary>The cached read-only view of the database schemas.</summary>
        private ReadOnlyDictionary<string, SchemaInfo>? _readOnlySchemas;
        /// <summary>The name of the database default schema.</summary>
        private string? _defaultSchemaName;

        /// <summary>Initializes a database information instance with the specified name.</summary>
        /// <param name="name">The name of the database.</param>
        /// <param name="schemas">A dictionary of the database schemas.</param>
        public DatabaseInfo(string name, IDictionary<string, SchemaInfo>? schemas = null)
        {
            Name = name;

            if (!(schemas is null))
            {
                _schemas = new Dictionary<string, SchemaInfo>(schemas);
            }
        }

        /// <summary>Gets or sets the name of the database.</summary>
        public string Name { get; set; }

        /// <summary>Gets the schemas of the database.</summary>
        public IReadOnlyDictionary<string, SchemaInfo> Schemas
        {
            get => _readOnlySchemas ??= new ReadOnlyDictionary<string, SchemaInfo>(_schemas);
        }

        /// <summary>Gets or sets the name of the database default schema.</summary>
        public string? DefaultSchemaName
        {
            get => DefaultSchema?.Name ?? _defaultSchemaName;
            set => _defaultSchemaName = value;
        }
        /// <summary>Gets or sets the default schema of the database.</summary>
        public SchemaInfo? DefaultSchema { get; set; }

        /// <summary>Gets or sets the database server information.</summary>
        public ServerInfo? Server { get; protected internal set; }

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
