using System.Net;
using System.Net.Http.Json;
using Devices.Api.Contracts.Responses;
using Devices.IntegrationTests.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Devices.IntegrationTests.Controllers
{
    /// <summary>
    /// Integration tests validating Health endpoint availability.
    /// Ensures API startup, routing and serialization are working.
    /// </summary>
    public sealed class HealthControllerTests
        : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        /// <summary>
        /// Initializes HTTP client from test server factory.
        /// </summary>
        public HealthControllerTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        /// <summary>
        /// Ensures health endpoint responds with HTTP 200
        /// and expected service status payload.
        /// </summary>
        [Fact]
        public async Task GET_Health_ShouldReturn200AndMessage()
        {
            // Act: call health check endpoint
            var response = await _client.GetAsync("/health");

            // Assert: API is reachable
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            // Deserialize response body
            var content =
                await response.Content.ReadFromJsonAsync<HealthResponse>();

            // Validate returned health information
            content.Should().NotBeNull();
            content!.Status.Should().Be("Healthy");
            content.Message.Should().Be("API is running");
        }
    }
}
