namespace Devices.Api.Contracts.Responses
{
    /// <summary>
    /// Represents the response returned by the health check endpoint.
    /// Contains the overall status of the application and an optional message.
    /// </summary>
    public sealed class HealthResponse
    {
        /// <summary>
        /// Gets the health status of the application (e.g., "Healthy", "Unhealthy").
        /// </summary>
        public string Status { get; init; } = default!;

        /// <summary>
        /// Gets an optional message providing additional details about the health check.
        /// </summary>
        public string Message { get; init; } = default!;
    }
}
