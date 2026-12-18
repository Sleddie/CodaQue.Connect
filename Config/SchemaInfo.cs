using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CodaQue.Connect.Config
{
    /// <summary>Represents the information about a schema.</summary>
    public class SchemaInfo : IValidatableObject, IJsonOnDeserialized
    {
        /// <summary>Initializes a database schema information instance with the specified name.</summary>
        /// <param name="name">The name of the schema.</param>
        public SchemaInfo(string name)
        {
            Name = name;
        }

        /// <summary>Gets or sets the name of the schema.</summary>
        public string Name { get; set; }

        /// <summary>Gets or sets the database information.</summary>
        public DatabaseInfo? Database { get; protected internal set; }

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
