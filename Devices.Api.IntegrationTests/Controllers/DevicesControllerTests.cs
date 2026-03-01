using System.Net;
using System.Net.Http.Json;
using Devices.Application.DTOs;
using Devices.Api.IntegrationTests.Infrastructure;
using Devices.Domain.Enums;
using FluentAssertions;
using Xunit;
using Xunit.Abstractions;

namespace Devices.Api.IntegrationTests.Controllers
{
    public sealed class DevicesControllerTests
        : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;
        private readonly ITestOutputHelper _output;

        public DevicesControllerTests(
            CustomWebApplicationFactory factory,
            ITestOutputHelper output)
        {
            _client = factory.CreateClient();
            _output = output;
        }

        #region CREATE

        [Fact]
        public async Task POST_Create_ShouldReturn201AndDevice()
        {
            var request = new CreateDeviceCommandDto
            {
                Name = "iPhone 15",
                Brand = "Apple"
            };

            var response = await _client.PostAsJsonAsync("/api/devices", request);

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

        [Fact]
        public async Task GET_ById_ShouldReturnDevice_WhenExists()
        {
            var created = await CreateDeviceAsync();

            var response =
                await _client.GetAsync($"/api/devices/{created.Id}");

            await LogResponse(response);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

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

        [Fact]
        public async Task DELETE_ShouldReturn404_WhenDeviceNotExists()
        {
            var response =
                await _client.DeleteAsync(
                    $"/api/devices/{Guid.NewGuid()}");

            await LogResponse(response);

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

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
