using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Devices.Application.Interfaces;
using Devices.Application.UseCases.ReadDevice;
using Devices.Domain.Entities;
using FluentAssertions;
using Moq;
using Xunit;

namespace Devices.Application.Tests.UseCases.ReadDevice
{
    // Unit tests validating GetAllDevicesUseCase behavior
    // Ensures devices are correctly retrieved from repository
    public sealed class GetAllDevicesUseCaseTests
    {
        private readonly Mock<IDeviceRepository> _repositoryMock;
        private readonly GetAllDevicesUseCase _useCase;

        // Initializes mocked dependencies for isolated unit testing
        public GetAllDevicesUseCaseTests()
        {
            _repositoryMock = new Mock<IDeviceRepository>();
            _useCase = new GetAllDevicesUseCase(_repositoryMock.Object);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnAllDevices_WhenDevicesExist()
        {
            // Arrange: repository contains devices
            var devices = new List<Device>
            {
                Device.Create("Device 1", "Brand A"),
                Device.Create("Device 2", "Brand B")
            };

            _repositoryMock
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(devices);

            // Act
            var result = await _useCase.ExecuteAsync();

            // Assert: all devices returned
            result.Should().NotBeNull();
            result.Should().HaveCount(2);

            result.Select(d => d.Name)
                  .Should()
                  .Contain(new[] { "Device 1", "Device 2" });

            // Verify repository access
            _repositoryMock.Verify(
                r => r.GetAllAsync(),
                Times.Once
            );
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnEmptyList_WhenNoDevicesExist()
        {
            // Arrange: repository returns empty collection
            _repositoryMock
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(new List<Device>());

            // Act
            var result = await _useCase.ExecuteAsync();

            // Assert: empty result expected
            result.Should().NotBeNull();
            result.Should().BeEmpty();

            // Verify repository access
            _repositoryMock.Verify(
                r => r.GetAllAsync(),
                Times.Once
            );
        }
    }
}
