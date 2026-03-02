using System;
using Devices.Application.Interfaces;
using Devices.Application.UseCases.ReadDevice;
using Devices.Domain.Entities;
using Devices.Domain.Exceptions;
using FluentAssertions;
using Moq;
using Xunit;

namespace Devices.Application.Tests.UseCases.ReadDevice
{
    // Unit tests validating GetDeviceByIdUseCase behavior
    // Ensures device retrieval and not-found handling
    public sealed class GetDeviceByIdUseCaseTests
    {
        private readonly Mock<IDeviceRepository> _repositoryMock;
        private readonly GetDeviceByIdUseCase _useCase;

        // Initializes mocked dependencies for isolated unit testing
        public GetDeviceByIdUseCaseTests()
        {
            _repositoryMock = new Mock<IDeviceRepository>();
            _useCase = new GetDeviceByIdUseCase(_repositoryMock.Object);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnDevice_WhenDeviceExists()
        {
            // Arrange: existing device in repository
            var deviceId = Guid.NewGuid();
            var device = Device.Create("Device Name", "Device Brand");

            _repositoryMock
                .Setup(r => r.GetByIdAsync(deviceId))
                .ReturnsAsync(device);

            // Act
            var result = await _useCase.ExecuteAsync(deviceId);

            // Assert: device successfully returned
            result.Should().NotBeNull();
            result.Id.Should().Be(device.Id);
            result.Name.Should().Be("Device Name");
            result.Brand.Should().Be("Device Brand");

            // Verify repository access
            _repositoryMock.Verify(
                r => r.GetByIdAsync(deviceId),
                Times.Once
            );
        }

        [Fact]
        public async Task ExecuteAsync_ShouldThrowDomainException_WhenDeviceDoesNotExist()
        {
            // Arrange: repository returns null device
            var deviceId = Guid.NewGuid();

            _repositoryMock
                .Setup(r => r.GetByIdAsync(deviceId))
                .ReturnsAsync((Device?)null);

            // Act
            var act = async () => await _useCase.ExecuteAsync(deviceId);

            // Assert: not found scenario
            await act.Should()
                .ThrowAsync<DomainException>()
                .WithMessage("Device not found.");

            // Verify repository was queried
            _repositoryMock.Verify(
                r => r.GetByIdAsync(deviceId),
                Times.Once
            );
        }
    }
}
