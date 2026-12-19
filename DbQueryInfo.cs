using CodaQue.Request;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CodaQue.Connect
{
    /// <inheritdoc/>
    public class DbQueryInfo : QueryInfo, IValidatableObject
    {
        /// <summary>Initializes a new database query information instance.</summary>
        /// <param name="connectionInfo">The connection information associated with the database query.</param>
        /// <param name="text">The text of the database query.</param>
        public DbQueryInfo(
            ConnectionInfo? connectionInfo = null,
            string? text = null)
            : base(text ?? "")
        {
            if (!(connectionInfo is null))
            {
                ConnectionInfo = connectionInfo;
            }
        }

        /// <summary>Initializes a new database query information instance with specified text.</summary>
        /// <param name="text">The text of the database query.</param>
        public DbQueryInfo(string text) : base(text) { }

        /// <summary>Gets or sets the connection information.</summary>
        public ConnectionInfo? ConnectionInfo { get; set; }

        /// <inheritdoc/>
        public override IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            foreach (var validationResult in base.Validate(validationContext))
            {
                yield return validationResult;
            }

            if (ConnectionInfo == null)
            {
                yield return new ValidationResult("No connection info.", new List<string> { nameof(ConnectionInfo) });
            }
            else
            {
                foreach (var validationResult in ConnectionInfo.Validate(validationContext))
                {
                    yield return validationResult;
                }
            }
        }
    }
}