using CodaQue.Connect.Config;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CodaQue.Connect
{
    /// <summary>Represents the information about database connection.</summary>
    public class ConnectionInfo : IValidatableObject
    {
        /// <summary>Initializes a database connection information instance with the specified connection string.</summary>
        /// <param name="connectionString">The connection string.</param>
        public ConnectionInfo(string connectionString)
        {
            ConnectionString = connectionString;
        }

        /// <summary>Gets or sets the connection string.</summary>
        public string ConnectionString { get; set; }

        /// <summary>Gets or sets the database information of <see cref="DatabaseInfo"/> type.</summary>
        public DatabaseInfo? Database { get; set; }

        /// <summary>Gets or sets the user information of <see cref="UserInfo"/> type.</summary>
        public UserInfo? User { get; set; }

        /// <summary>Validates the connection information properties.</summary>
        /// <param name="validationContext">The validation context.</param>
        /// <returns>An enumerable of validation results.</returns>
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (string.IsNullOrWhiteSpace(ConnectionString))
                yield return new ValidationResult("Empty connection string.", new List<string> { nameof(ConnectionString) });

            if (!(Database is null))
            {
                foreach (var result in Database.Validate(validationContext))
                    yield return result;
            }
            //else
            //{
            //    yield return new ValidationResult("No database info.", new List<string> { nameof(Database) });
            //}

            if (!(User is null))
            {
                foreach (var result in User.Validate(validationContext))
                    yield return result;
            }
            //else
            //{
            //    yield return new ValidationResult("No user info.", new List<string> { nameof(User) });
            //}
        }

        /// <summary>Converts the connection string to a <see cref="ConnectionInfo"/> instance.</summary>
        /// <param name="connectionString">The connection string.</param>
        /// <returns>The <see cref="ConnectionInfo"/> instance.</returns>
        public static implicit operator ConnectionInfo(string connectionString) =>
            new ConnectionInfo(connectionString);
    }
}
