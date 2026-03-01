using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Devices.Application.Interfaces;
using Devices.Application.UseCases.ReadDevice;
using Devices.Domain.Entities;
using Devices.Domain.Enums;
using FluentAssertions;
using Moq;
using Xunit;

namespace Devices.Application.Tests.UseCases.ReadDevice
{
    public sealed class GetDevicesByStateUseCaseTests
    {
        private readonly Mock<IDeviceRepository> _repositoryMock;
        private readonly GetDevicesByStateUseCase _useCase;

        public GetDevicesByStateUseCaseTests()
        {
            _repositoryMock = new Mock<IDeviceRepository>();
            _useCase = new GetDevicesByStateUseCase(_repositoryMock.Object);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnDevices_WhenStateExists()
        {
            // Arrange
            var state = DeviceState.Available;

            var devices = new List<Device>
            {
                Device.Create("iPhone", "Apple"),
                Device.Create("Galaxy S23", "Samsung")
            };

            _repositoryMock
                .Setup(r => r.GetByStateAsync(state))
                .ReturnsAsync(devices);

            // Act
            var result = await _useCase.ExecuteAsync(state);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);

            result.All(d => d.State == state).Should().BeTrue();

            _repositoryMock.Verify(
                r => r.GetByStateAsync(state),
                Times.Once
            );
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnEmptyList_WhenNoDevicesMatchState()
        {
            // Arrange
            var state = DeviceState.Inactive;

            _repositoryMock
                .Setup(r => r.GetByStateAsync(state))
                .ReturnsAsync(new List<Device>());

            // Act
            var result = await _useCase.ExecuteAsync(state);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();

            _repositoryMock.Verify(
                r => r.GetByStateAsync(state),
                Times.Once
            );
        }
    }
}
