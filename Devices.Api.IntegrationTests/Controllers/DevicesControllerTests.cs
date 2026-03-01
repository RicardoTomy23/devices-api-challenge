using System.Net;
using System.Net.Http.Json;
using Devices.Application.DTOs;
using Devices.Api.IntegrationTests.Infrastructure;
using Devices.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace Devices.Api.IntegrationTests.Controllers
{
    public sealed class DevicesControllerTests
        : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public DevicesControllerTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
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

            response.StatusCode.Should().Be(HttpStatusCode.Created);

            var device = await response.Content.ReadFromJsonAsync<DeviceResponse>();
            device.Should().NotBeNull();
            device!.Id.Should().NotBeEmpty();
            device.Name.Should().Be("iPhone 15");
            device.Brand.Should().Be("Apple");
            device.State.Should().Be(DeviceState.Available);
        }

        [Fact]
        public async Task POST_Create_ShouldReturn400_WhenNameIsEmpty()
        {
            var request = new CreateDeviceCommandDto { Name = "", Brand = "Apple" };
            var response = await _client.PostAsJsonAsync("/api/devices", request);
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task POST_Create_ShouldReturn400_WhenBrandIsEmpty()
        {
            var request = new CreateDeviceCommandDto { Name = "iPhone", Brand = "" };
            var response = await _client.PostAsJsonAsync("/api/devices", request);
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        #endregion

        #region GET

        [Fact]
        public async Task GET_ById_ShouldReturnDevice_WhenExists()
        {
            var created = await CreateDeviceAsync();

            var response = await _client.GetAsync($"/api/devices/{created.Id}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var device = await response.Content.ReadFromJsonAsync<DeviceResponse>();
            device!.Name.Should().Be(created.Name);
        }

        [Fact]
        public async Task GET_ById_ShouldReturn404_WhenNotExists()
        {
            var response = await _client.GetAsync($"/api/devices/{Guid.NewGuid()}");
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task GET_All_ShouldReturnList()
        {
            var response = await _client.GetAsync("/api/devices");
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var devices = await response.Content.ReadFromJsonAsync<List<DeviceResponse>>();
            devices.Should().NotBeNull();
        }

        [Fact]
        public async Task GET_ByBrand_ShouldReturnFilteredDevices()
        {
            await _client.PostAsJsonAsync("/api/devices", new CreateDeviceCommandDto { Name = "iPhone", Brand = "Apple" });

            var response = await _client.GetAsync("/api/devices/brand/Apple");
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var devices = await response.Content.ReadFromJsonAsync<List<DeviceResponse>>();
            devices.Should().OnlyContain(d => d.Brand == "Apple");
        }

        [Fact]
        public async Task GET_ByState_ShouldReturnFilteredDevices()
        {
            var response = await _client.GetAsync("/api/devices/state/Available");
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        #endregion

        #region UPDATE (PUT)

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

            var response = await _client.PutAsJsonAsync($"/api/devices/{created.Id}", update);

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var updated = await response.Content.ReadFromJsonAsync<DeviceResponse>();
            updated!.Name.Should().Be("iPhone Pro");
            updated.State.Should().Be(DeviceState.Inactive);
        }

        [Fact]
        public async Task PUT_Update_ShouldReturn404_WhenDeviceNotExists()
        {
            var update = new UpdateDeviceCommandDto
            {
                Name = "Any",
                Brand = "Brand",
                State = DeviceState.Available
            };

            var response = await _client.PutAsJsonAsync($"/api/devices/{Guid.NewGuid()}", update);
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task PUT_Update_ShouldReturn400Or409_WhenDeviceInUse()
        {
            var created = await CreateDeviceAsync();
            // Patch to InUse state
            await _client.PatchAsJsonAsync($"/api/devices/{created.Id}", new PatchDeviceCommandDto(state: DeviceState.InUse));

            var update = new UpdateDeviceCommandDto
            {
                Name = "Updated",
                Brand = "UpdatedBrand",
                State = DeviceState.Available
            };

            var response = await _client.PutAsJsonAsync($"/api/devices/{created.Id}", update);
            response.StatusCode.Should().BeOneOf(HttpStatusCode.BadRequest, HttpStatusCode.Conflict);
        }

        #endregion

        #region PATCH

        [Fact]
        public async Task PATCH_ShouldUpdateOnlyProvidedFields()
        {
            var created = await CreateDeviceAsync();
            var patch = new PatchDeviceCommandDto(name: "iPhone Mini");

            var response = await _client.PatchAsJsonAsync($"/api/devices/{created.Id}", patch);

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var updated = await response.Content.ReadFromJsonAsync<DeviceResponse>();
            updated!.Name.Should().Be("iPhone Mini");
            updated.Brand.Should().Be(created.Brand);
        }

        [Fact]
        public async Task PATCH_ShouldReturn400_WhenBodyIsNull()
        {
            var created = await CreateDeviceAsync();
            var response = await _client.PatchAsync($"/api/devices/{created.Id}", null);
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task PATCH_ShouldReturn400_WhenChangingNameWhileInUse()
        {
            var created = await CreateDeviceAsync();
            await _client.PatchAsJsonAsync($"/api/devices/{created.Id}", new PatchDeviceCommandDto(state: DeviceState.InUse));

            var patch = new PatchDeviceCommandDto(name: "NewName");
            var response = await _client.PatchAsJsonAsync($"/api/devices/{created.Id}", patch);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        #endregion

        #region DELETE

        [Fact]
        public async Task DELETE_ShouldReturn204_WhenSuccess()
        {
            var created = await CreateDeviceAsync();

            var response = await _client.DeleteAsync($"/api/devices/{created.Id}");

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task DELETE_ShouldReturn404_WhenDeviceNotExists()
        {
            var response = await _client.DeleteAsync($"/api/devices/{Guid.NewGuid()}");
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task DELETE_ShouldReturn409_WhenDeviceInUse()
        {
            var created = await CreateDeviceAsync();
            await _client.PatchAsJsonAsync($"/api/devices/{created.Id}", new PatchDeviceCommandDto(state: DeviceState.InUse));

            var response = await _client.DeleteAsync($"/api/devices/{created.Id}");
            response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        }

        #endregion

        #region Helpers

        private async Task<DeviceResponse> CreateDeviceAsync()
        {
            var response = await _client.PostAsJsonAsync(
                "/api/devices",
                new CreateDeviceCommandDto
                {
                    Name = "iPhone",
                    Brand = "Apple"
                });

            return (await response.Content.ReadFromJsonAsync<DeviceResponse>())!;
        }

        #endregion
    }
}
