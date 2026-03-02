using System;

namespace Devices.Domain.Exceptions
{
    /// <summary>
    /// Represents an exception that occurs when a business rule conflict happens.
    /// This exception is typically thrown when an operation cannot be completed
    /// due to the current state of a resource.
    /// </summary>
    public class ConflictException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ConflictException"/> class
        /// with a specified error message.
        /// </summary>
        /// <param name="message">
        /// The message that describes the conflict error.
        /// </param>
        public ConflictException(string message) : base(message)
        {
        }
    }
}
