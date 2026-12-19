using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CodaQue.Connect.Config
{
    /// <summary>Represents the information about a schema.</summary>
    public class SchemaInfo : IValidatableObject, IJsonOnDeserialized
    {
        /// <summary>The name of the schema.</summary>
        protected string _name;
        /// <summary>The database which the schema is a part of.</summary>
        protected DatabaseInfo? _database;

        /// <summary>Initializes a database schema information instance with the specified name.</summary>
        /// <param name="name">The name of the schema.</param>
        /// <param name="database">The database which the schema is a part of.</param>
        public SchemaInfo(string name, DatabaseInfo? database = null)
        {
            _name = name;
            _database = database;
        }

        /// <summary>Gets or sets the name of the schema.</summary>
        public string Name
        {
            get => _name;
            set => _name = value;
        }

        /// <summary>Gets or sets the database information.</summary>
        public DatabaseInfo? Database
        {
            get => _database;
            set => _database = value;
        }

        /// <summary>Validates the schema information properties.</summary>
        /// <param name="validationContext">The validation context.</param>
        /// <returns>An enumerable of validation results.</returns>
        public virtual IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (string.IsNullOrWhiteSpace(Name))
                yield return new ValidationResult("Empty schema name.", new List<string> { nameof(Name) });

            if (!(Database is null))
            {
                foreach (var result in Database.Validate(validationContext))
                    yield return result;
            }
            //else
            //{
            //    yield return new ValidationResult("No database info.", new List<string> { nameof(Database) });
            //}
        }

        /// <summary>Called when the object is deserialized from JSON.</summary>
        public virtual void OnDeserialized() { }
    }
}
