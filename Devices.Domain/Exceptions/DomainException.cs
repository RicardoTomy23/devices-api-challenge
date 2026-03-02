using System;

namespace Devices.Domain.Exceptions
{
    /// <summary>
    /// Represents an exception related to domain business rule violations.
    /// Thrown when an operation breaks invariant rules defined
    /// within the domain model.
    /// </summary>
    public class DomainException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DomainException"/> class
        /// with a specified business rule validation message.
        /// </summary>
        /// <param name="message">
        /// The message describing the domain rule violation.
        /// </param>
        public DomainException(string message) : base(message)
        {
        }
    }
}
