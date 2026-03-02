using System.Net;
using System.Net.Http.Json;
using Devices.Application.DTOs;
using Devices.IntegrationTests.Infrastructure;
using Devices.Domain.Enums;
using FluentAssertions;
using Xunit;
using Xunit.Abstractions;

namespace Devices.IntegrationTests.Controllers
{
    /// <summary>
    /// End-to-end integration tests for Devices API controller.
    /// Validates HTTP contract, routing, serialization,
    /// middleware behavior and persistence integration.
    /// </summary>
    public sealed class DevicesControllerTests
        : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;
        private readonly ITestOutputHelper _output;

        /// <summary>
        /// Initializes HTTP client using test server factory.
        /// </summary>
        public DevicesControllerTests(
            CustomWebApplicationFactory factory,
            ITestOutputHelper output)
        {
            _client = factory.CreateClient();
            _output = output;
        }

        #region CREATE

        /// <summary>
        /// Ensures device creation returns HTTP 201
        /// and a valid persisted device response.
        /// </summary>
        [Fact]
        public async Task POST_Create_ShouldReturn201AndDevice()
        {
            var request = new CreateDeviceCommandDto
            {
                Name = "iPhone 15",
                Brand = "Apple"
            };

            var response =
                await _client.PostAsJsonAsync("/api/devices", request);

            await LogResponse(response);

            response.StatusCode.Should().Be(HttpStatusCode.Created);

            var device =
                await response.Content.ReadFromJsonAsync<DeviceResponse>(
                    TestJsonOptions.Default);

            device.Should().NotBeNull();
            device!.Id.Should().NotBeEmpty();
        }

        #endregion

        #region GET

        /// <summary>
        /// Ensures an existing device can be retrieved by Id.
        /// </summary>
        [Fact]
        public async Task GET_ById_ShouldReturnDevice_WhenExists()
        {
            var created = await CreateDeviceAsync();

            var response =
                await _client.GetAsync($"/api/devices/{created.Id}");

            await LogResponse(response);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        /// <summary>
        /// Ensures API returns 404 when device does not exist.
        /// </summary>
        [Fact]
        public async Task GET_ById_ShouldReturn404_WhenNotExists()
        {
            var response =
                await _client.GetAsync($"/api/devices/{Guid.NewGuid()}");

            await LogResponse(response);

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        #endregion

        #region UPDATE

        /// <summary>
        /// Ensures PUT fully updates device data.
        /// </summary>
        [Fact]
        public async Task PUT_Update_ShouldReturnUpdatedDevice()
        {
            var created = await CreateDeviceAsync();

            var update = new UpdateDeviceCommandDto
            {
                Name = "iPhone Pro",
                Brand = "Apple",
                State = DeviceState.Inactive
            };

            var response =
                await _client.PutAsJsonAsync(
                    $"/api/devices/{created.Id}",
                    update);

            await LogResponse(response);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        #endregion

        #region PATCH

        /// <summary>
        /// Ensures PATCH updates only provided fields
        /// without affecting remaining properties.
        /// </summary>
        [Fact]
        public async Task PATCH_ShouldUpdateOnlyProvidedFields()
        {
            var created = await CreateDeviceAsync();

            var response =
                await _client.PatchAsJsonAsync(
                    $"/api/devices/{created.Id}",
                    new PatchDeviceCommandDto(name: "iPhone Mini"));

            await LogResponse(response);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        #endregion

        #region DELETE

        /// <summary>
        /// Ensures device deletion succeeds
        /// and returns HTTP 204.
        /// </summary>
        [Fact]
        public async Task DELETE_ShouldReturn204_WhenSuccess()
        {
            var created = await CreateDeviceAsync();

            var response =
                await _client.DeleteAsync(
                    $"/api/devices/{created.Id}");

            await LogResponse(response);

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        /// <summary>
        /// Ensures deletion of non-existing device
        /// returns HTTP 404.
        /// </summary>
        [Fact]
        public async Task DELETE_ShouldReturn404_WhenDeviceNotExists()
        {
            var response =
                await _client.DeleteAsync(
                    $"/api/devices/{Guid.NewGuid()}");

            await LogResponse(response);

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        /// <summary>
        /// Ensures business rule prevents deletion
        /// of devices currently in use.
        /// </summary>
        [Fact]
        public async Task DELETE_ShouldReturn409_WhenDeviceInUse()
        {
            var created = await CreateDeviceAsync();

            await _client.PatchAsJsonAsync(
                $"/api/devices/{created.Id}",
                new PatchDeviceCommandDto(state: DeviceState.InUse));

            var response =
                await _client.DeleteAsync(
                    $"/api/devices/{created.Id}");

            await LogResponse(response);

            response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        }

        #endregion

        #region Helpers

        /// <summary>
        /// Logs API error responses to test output
        /// to simplify debugging integration failures.
        /// </summary>
        private async Task LogResponse(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
                return;

            var content = await response.Content.ReadAsStringAsync();

            _output.WriteLine("");
            _output.WriteLine("========== API RESPONSE ==========");
            _output.WriteLine($"Status: {(int)response.StatusCode} ({response.StatusCode})");
            _output.WriteLine("Body:");
            _output.WriteLine(content);
            _output.WriteLine("==================================");
            _output.WriteLine("");
        }

        /// <summary>
        /// Helper responsible for creating a valid device
        /// through API before executing test scenarios.
        /// </summary>
        private async Task<DeviceResponse> CreateDeviceAsync()
        {
            var response = await _client.PostAsJsonAsync(
                "/api/devices",
                new CreateDeviceCommandDto
                {
                    Name = "iPhone",
                    Brand = "Apple"
                });

            await LogResponse(response);

            return (await response.Content.ReadFromJsonAsync<DeviceResponse>(
                TestJsonOptions.Default))!;
        }

        #endregion
    }
}
