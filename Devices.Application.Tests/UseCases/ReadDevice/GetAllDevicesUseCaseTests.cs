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
    public sealed class GetAllDevicesUseCaseTests
    {
        private readonly Mock<IDeviceRepository> _repositoryMock;
        private readonly GetAllDevicesUseCase _useCase;

        public GetAllDevicesUseCaseTests()
        {
            _repositoryMock = new Mock<IDeviceRepository>();
            _useCase = new GetAllDevicesUseCase(_repositoryMock.Object);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnAllDevices_WhenDevicesExist()
        {
            // Arrange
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

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);

            result.Select(d => d.Name)
                  .Should()
                  .Contain(new[] { "Device 1", "Device 2" });

            _repositoryMock.Verify(
                r => r.GetAllAsync(),
                Times.Once
            );
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnEmptyList_WhenNoDevicesExist()
        {
            // Arrange
            _repositoryMock
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(new List<Device>());

            // Act
            var result = await _useCase.ExecuteAsync();

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();

            _repositoryMock.Verify(
                r => r.GetAllAsync(),
                Times.Once
            );
        }
    }
}
