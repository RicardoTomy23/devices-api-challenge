using System;
using System.Reflection;
using Devices.Application.DTOs;
using Devices.Application.Interfaces;
using Devices.Application.UseCases.UpdateDevice;
using Devices.Domain.Entities;
using Devices.Domain.Enums;
using Devices.Domain.Exceptions;
using FluentAssertions;
using Moq;
using Xunit;

namespace Devices.Application.Tests.UseCases.UpdateDevice
{
    public sealed class UpdateDeviceUseCaseTests
    {
        private readonly Mock<IDeviceRepository> _repositoryMock;
        private readonly UpdateDeviceUseCase _useCase;

        public UpdateDeviceUseCaseTests()
        {
            _repositoryMock = new Mock<IDeviceRepository>();
            _useCase = new UpdateDeviceUseCase(_repositoryMock.Object);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldUpdateDevice_WhenCommandIsValid()
        {
            // Arrange
            var deviceId = Guid.NewGuid();
            var device = Device.Create("Old Name", "Old Brand");

            var command = new UpdateDeviceCommand(
                Id: deviceId,
                Name: "New Name",
                Brand: "New Brand",
                State: DeviceState.Available
            );

            _repositoryMock
                .Setup(r => r.GetByIdAsync(deviceId))
                .ReturnsAsync(device);

            // Act
            var result = await _useCase.ExecuteAsync(command);

            // Assert
            result.Should().NotBeNull();
            result.Name.Should().Be("New Name");
            result.Brand.Should().Be("New Brand");
            result.State.Should().Be(DeviceState.Available);

            _repositoryMock.Verify(
                r => r.UpdateAsync(device),
                Times.Once
            );
        }

        [Fact]
        public async Task ExecuteAsync_ShouldThrowDomainException_WhenDeviceDoesNotExist()
        {
            // Arrange
            var command = new UpdateDeviceCommand(
                Id: Guid.NewGuid(),
                Name: "Name",
                Brand: "Brand",
                State: DeviceState.Available
            );

            _repositoryMock
                .Setup(r => r.GetByIdAsync(command.Id))
                .ReturnsAsync((Device?)null);

            // Act
            var act = async () => await _useCase.ExecuteAsync(command);

            // Assert
            await act.Should()
                .ThrowAsync<DomainException>()
                .WithMessage("Device not found.");

            _repositoryMock.Verify(
                r => r.UpdateAsync(It.IsAny<Device>()),
                Times.Never
            );
        }

        [Fact]
        public async Task ExecuteAsync_ShouldThrowDomainException_WhenNameIsNull()
        {
            // Arrange
            var deviceId = Guid.NewGuid();
            var device = Device.Create("Name", "Brand");

            var command = new UpdateDeviceCommand(
                Id: deviceId,
                Name: null,
                Brand: "Brand",
                State: DeviceState.Available
            );

            _repositoryMock
                .Setup(r => r.GetByIdAsync(deviceId))
                .ReturnsAsync(device);

            // Act
            var act = async () => await _useCase.ExecuteAsync(command);

            // Assert
            await act.Should()
                .ThrowAsync<DomainException>()
                .WithMessage("Name is required.");

            _repositoryMock.Verify(
                r => r.UpdateAsync(It.IsAny<Device>()),
                Times.Never
            );
        }

        [Fact]
        public async Task ExecuteAsync_ShouldThrowDomainException_WhenBrandIsNull()
        {
            // Arrange
            var deviceId = Guid.NewGuid();
            var device = Device.Create("Name", "Brand");

            var command = new UpdateDeviceCommand(
                Id: deviceId,
                Name: "Name",
                Brand: null,
                State: DeviceState.Available
            );

            _repositoryMock
                .Setup(r => r.GetByIdAsync(deviceId))
                .ReturnsAsync(device);

            // Act
            var act = async () => await _useCase.ExecuteAsync(command);

            // Assert
            await act.Should()
                .ThrowAsync<DomainException>()
                .WithMessage("Brand is required.");

            _repositoryMock.Verify(
                r => r.UpdateAsync(It.IsAny<Device>()),
                Times.Never
            );
        }

        [Fact]
        public async Task ExecuteAsync_ShouldThrowDomainException_WhenStateIsNull()
        {
            // Arrange
            var deviceId = Guid.NewGuid();
            var device = Device.Create("Name", "Brand");

            var command = new UpdateDeviceCommand(
                Id: deviceId,
                Name: "Name",
                Brand: "Brand",
                State: null
            );

            _repositoryMock
                .Setup(r => r.GetByIdAsync(deviceId))
                .ReturnsAsync(device);

            // Act
            var act = async () => await _useCase.ExecuteAsync(command);

            // Assert
            await act.Should()
                .ThrowAsync<DomainException>()
                .WithMessage("State is required.");

            _repositoryMock.Verify(
                r => r.UpdateAsync(It.IsAny<Device>()),
                Times.Never
            );
        }
    }
}
