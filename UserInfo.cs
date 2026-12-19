using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CodaQue.Connect
{
    /// <summary>Represents the information about a user.</summary>
    public class UserInfo : IValidatableObject
    {
        /// <summary>The name of the user.</summary>
        protected string _name;

        /// <summary>Initializes a user information instance with the specified name.</summary>
        /// <param name="name">The name of the user.</param>
        public UserInfo(string name)
        {
            _name = name;
        }

        /// <summary>Gets the name of the user.</summary>
        public string Name => _name;
        /// <summary>Validates the user information properties.</summary>
        /// <param name="validationContext">The validation context.</param>
        /// <returns>An enumerable of validation results.</returns>
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (string.IsNullOrWhiteSpace(Name))
                yield return new ValidationResult("Empty user name.", new List<string> { nameof(Name) });
        }

        /// <summary>Converts the user name to a <see cref="UserInfo"/> instance.</summary>
        /// <param name="name">The user name.</param>
        /// <returns>The <see cref="UserInfo"/> instance.</returns>
        public static explicit operator UserInfo(string name) => new UserInfo(name);
    }
}