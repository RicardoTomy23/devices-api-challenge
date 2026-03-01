namespace Devices.Api.Contracts.Responses
{
    public sealed class HealthResponse
    {
        public string Status { get; init; } = default!;
        public string Message { get; init; } = default!;
    }
}
