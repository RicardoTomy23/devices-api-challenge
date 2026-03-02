using System;
using System.Reflection;
using Devices.Application.Interfaces;
using Devices.Application.UseCases.DeleteDevice;
using Devices.Domain.Entities;
using Devices.Domain.Enums;
using Devices.Domain.Exceptions;
using FluentAssertions;
using Moq;
using Xunit;

namespace Devices.Application.Tests.UseCases.DeleteDevice
{
    // Unit tests validating DeleteDeviceUseCase behavior
    // Ensures correct orchestration, rule enforcement, and repository interaction
    public sealed class DeleteDeviceUseCaseTests
    {
        private readonly Mock<IDeviceRepository> _repositoryMock;
        private readonly DeleteDeviceUseCase _useCase;

        // Initializes mocked dependencies for isolated unit testing
        public DeleteDeviceUseCaseTests()
        {
            _repositoryMock = new Mock<IDeviceRepository>();
            _useCase = new DeleteDeviceUseCase(_repositoryMock.Object);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldDeleteDevice_WhenDeviceExistsAndIsNotInUse()
        {
            // Arrange: existing device eligible for deletion
            var deviceId = Guid.NewGuid();
            var device = Device.Create("SERIAL-123", "Apple");

            _repositoryMock
                .Setup(r => r.GetByIdAsync(deviceId))
                .ReturnsAsync(device);

            // Act
            var act = async () => await _useCase.ExecuteAsync(deviceId);

            // Assert: operation succeeds without exceptions
            await act.Should().NotThrowAsync();

            // Verify deletion was executed
            _repositoryMock.Verify(
                r => r.DeleteAsync(device),
                Times.Once
            );
        }

        [Fact]
        public async Task ExecuteAsync_ShouldThrowKeyNotFoundException_WhenDeviceDoesNotExist()
        {
            // Arrange: repository returns no device
            var deviceId = Guid.NewGuid();

            _repositoryMock
                .Setup(r => r.GetByIdAsync(deviceId))
                .ReturnsAsync((Device?)null);

            // Act
            var act = async () => await _useCase.ExecuteAsync(deviceId);

            // Assert: not found scenario
            await act.Should()
                .ThrowAsync<KeyNotFoundException>()
                .WithMessage("Device not found.");

            // Ensure deletion was never attempted
            _repositoryMock.Verify(
                r => r.DeleteAsync(It.IsAny<Device>()),
                Times.Never
            );
        }

        [Fact]
        public async Task ExecuteAsync_ShouldThrowConflictException_WhenDeviceIsInUse()
        {
            // Arrange: device currently in use
            var deviceId = Guid.NewGuid();
            var device = Device.Create("SERIAL-456", "Samsung");

            SetDeviceState(device, DeviceState.InUse);

            _repositoryMock
                .Setup(r => r.GetByIdAsync(deviceId))
                .ReturnsAsync(device);

            // Act
            var act = async () => await _useCase.ExecuteAsync(deviceId);

            // Assert: business rule violation
            await act.Should()
                .ThrowAsync<ConflictException>()
                .WithMessage("In-use devices cannot be deleted.");

            // Ensure deletion was never executed
            _repositoryMock.Verify(
                r => r.DeleteAsync(It.IsAny<Device>()),
                Times.Never
            );
        }

        // Test helper used to modify entity state via reflection
        // Allows simulation of domain scenarios without breaking encapsulation
        private static void SetDeviceState(Device device, DeviceState state)
        {
            var property = typeof(Device)
                .GetProperty("State", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

            property.Should().NotBeNull("Device.State must exist");

            property!.SetValue(device, state);
        }
    }
}
