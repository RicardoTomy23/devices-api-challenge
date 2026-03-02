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
    // Unit tests validating GetDevicesByStateUseCase behavior
    // Ensures devices are filtered correctly by state
    public sealed class GetDevicesByStateUseCaseTests
    {
        private readonly Mock<IDeviceRepository> _repositoryMock;
        private readonly GetDevicesByStateUseCase _useCase;

        // Initializes mocked dependencies for isolated unit testing
        public GetDevicesByStateUseCaseTests()
        {
            _repositoryMock = new Mock<IDeviceRepository>();
            _useCase = new GetDevicesByStateUseCase(_repositoryMock.Object);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnDevices_WhenStateExists()
        {
            // Arrange: repository contains devices with requested state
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

            // Assert: filtered devices returned
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result.All(d => d.State == state).Should().BeTrue();

            // Verify repository access
            _repositoryMock.Verify(
                r => r.GetByStateAsync(state),
                Times.Once
            );
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnEmptyList_WhenNoDevicesMatchState()
        {
            // Arrange: repository returns no matching devices
            var state = DeviceState.Inactive;

            _repositoryMock
                .Setup(r => r.GetByStateAsync(state))
                .ReturnsAsync(new List<Device>());

            // Act
            var result = await _useCase.ExecuteAsync(state);

            // Assert: empty result expected
            result.Should().NotBeNull();
            result.Should().BeEmpty();

            // Verify repository access
            _repositoryMock.Verify(
                r => r.GetByStateAsync(state),
                Times.Once
            );
        }
    }
}
