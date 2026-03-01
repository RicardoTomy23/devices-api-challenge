using System.Net;
using System.Net.Http.Json;
using Devices.Api.Contracts.Responses;
using Devices.Api.IntegrationTests.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Devices.Api.IntegrationTests.Controllers
{
    public sealed class HealthControllerTests
        : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public HealthControllerTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GET_Health_ShouldReturn200AndMessage()
        {
            // Act
            var response = await _client.GetAsync("/health");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var content =
                await response.Content.ReadFromJsonAsync<HealthResponse>();

            content.Should().NotBeNull();
            content!.Status.Should().Be("Healthy");
            content.Message.Should().Be("API is running");
        }
    }
}
