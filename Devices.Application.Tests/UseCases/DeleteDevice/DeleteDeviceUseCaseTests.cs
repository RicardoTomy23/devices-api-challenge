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
    public sealed class DeleteDeviceUseCaseTests
    {
        private readonly Mock<IDeviceRepository> _repositoryMock;
        private readonly DeleteDeviceUseCase _useCase;

        public DeleteDeviceUseCaseTests()
        {
            _repositoryMock = new Mock<IDeviceRepository>();
            _useCase = new DeleteDeviceUseCase(_repositoryMock.Object);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldDeleteDevice_WhenDeviceExistsAndIsNotInUse()
        {
            // Arrange
            var deviceId = Guid.NewGuid();
            var device = Device.Create("SERIAL-123", "Apple");

            _repositoryMock
                .Setup(r => r.GetByIdAsync(deviceId))
                .ReturnsAsync(device);

            // Act
            var act = async () => await _useCase.ExecuteAsync(deviceId);

            // Assert
            await act.Should().NotThrowAsync();

            _repositoryMock.Verify(
                r => r.DeleteAsync(device),
                Times.Once
            );
        }

        [Fact]
        public async Task ExecuteAsync_ShouldThrowKeyNotFoundException_WhenDeviceDoesNotExist()
        {
            // Arrange
            var deviceId = Guid.NewGuid();

            _repositoryMock
                .Setup(r => r.GetByIdAsync(deviceId))
                .ReturnsAsync((Device?)null);

            // Act
            var act = async () => await _useCase.ExecuteAsync(deviceId);

            // Assert
            await act.Should()
                .ThrowAsync<KeyNotFoundException>()
                .WithMessage("Device not found.");

            _repositoryMock.Verify(
                r => r.DeleteAsync(It.IsAny<Device>()),
                Times.Never
            );
        }

        [Fact]
        public async Task ExecuteAsync_ShouldThrowConflictException_WhenDeviceIsInUse()
        {
            // Arrange
            var deviceId = Guid.NewGuid();
            var device = Device.Create("SERIAL-456", "Samsung");

            SetDeviceState(device, DeviceState.InUse);

            _repositoryMock
                .Setup(r => r.GetByIdAsync(deviceId))
                .ReturnsAsync(device);

            // Act
            var act = async () => await _useCase.ExecuteAsync(deviceId);

            // Assert
            await act.Should()
                .ThrowAsync<ConflictException>()
                .WithMessage("In-use devices cannot be deleted.");

            _repositoryMock.Verify(
                r => r.DeleteAsync(It.IsAny<Device>()),
                Times.Never
            );
        }

        // 🔧 Helper de teste (reflection isolada)
        private static void SetDeviceState(Device device, DeviceState state)
        {
            var property = typeof(Device)
                .GetProperty("State", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

            property.Should().NotBeNull("Device.State precisa existir");

            property!.SetValue(device, state);
        }
    }
}

