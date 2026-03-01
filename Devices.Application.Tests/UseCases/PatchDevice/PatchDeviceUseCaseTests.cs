using System;
using System.Reflection;
using Devices.Application.DTOs;
using Devices.Application.Interfaces;
using Devices.Application.UseCases.PatchDevice;
using Devices.Domain.Entities;
using Devices.Domain.Enums;
using Devices.Domain.Exceptions;
using FluentAssertions;
using Moq;
using Xunit;

namespace Devices.Application.Tests.UseCases.PatchDevice
{
    public sealed class PatchDeviceUseCaseTests
    {
        private readonly Mock<IDeviceRepository> _repositoryMock;
        private readonly PatchDeviceUseCase _useCase;

        public PatchDeviceUseCaseTests()
        {
            _repositoryMock = new Mock<IDeviceRepository>();
            _useCase = new PatchDeviceUseCase(_repositoryMock.Object);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldPatchName_WhenOnlyNameIsProvided()
        {
            // Arrange
            var deviceId = Guid.NewGuid();
            var device = Device.Create("Old Name", "Old Brand");

            var command = new PatchDeviceCommand
            {
                Id = deviceId,
                Name = "New Name"
            };

            _repositoryMock
                .Setup(r => r.GetByIdAsync(deviceId))
                .ReturnsAsync(device);

            // Act
            var result = await _useCase.ExecuteAsync(command);

            // Assert
            result.Name.Should().Be("New Name");
            result.Brand.Should().Be("Old Brand");

            _repositoryMock.Verify(
                r => r.UpdateAsync(device),
                Times.Once
            );
        }

        [Fact]
        public async Task ExecuteAsync_ShouldPatchBrand_WhenOnlyBrandIsProvided()
        {
            // Arrange
            var deviceId = Guid.NewGuid();
            var device = Device.Create("Name", "Old Brand");

            var command = new PatchDeviceCommand
            {
                Id = deviceId,
                Brand = "New Brand"
            };

            _repositoryMock
                .Setup(r => r.GetByIdAsync(deviceId))
                .ReturnsAsync(device);

            // Act
            var result = await _useCase.ExecuteAsync(command);

            // Assert
            result.Name.Should().Be("Name");
            result.Brand.Should().Be("New Brand");

            _repositoryMock.Verify(
                r => r.UpdateAsync(device),
                Times.Once
            );
        }

        [Fact]
        public async Task ExecuteAsync_ShouldPatchState_WhenOnlyStateIsProvided()
        {
            // Arrange
            var deviceId = Guid.NewGuid();
            var device = Device.Create("Name", "Brand");

            var command = new PatchDeviceCommand
            {
                Id = deviceId,
                State = DeviceState.Inactive
            };

            _repositoryMock
                .Setup(r => r.GetByIdAsync(deviceId))
                .ReturnsAsync(device);

            // Act
            var result = await _useCase.ExecuteAsync(command);

            // Assert
            result.State.Should().Be(DeviceState.Inactive);

            _repositoryMock.Verify(
                r => r.UpdateAsync(device),
                Times.Once
            );
        }

        [Fact]
        public async Task ExecuteAsync_ShouldPatchNameAndBrand_WhenBothAreProvided()
        {
            // Arrange
            var deviceId = Guid.NewGuid();
            var device = Device.Create("Old Name", "Old Brand");

            var command = new PatchDeviceCommand
            {
                Id = deviceId,
                Name = "New Name",
                Brand = "New Brand"
            };

            _repositoryMock
                .Setup(r => r.GetByIdAsync(deviceId))
                .ReturnsAsync(device);

            // Act
            var result = await _useCase.ExecuteAsync(command);

            // Assert
            result.Name.Should().Be("New Name");
            result.Brand.Should().Be("New Brand");

            _repositoryMock.Verify(
                r => r.UpdateAsync(device),
                Times.Once
            );
        }

        [Fact]
        public async Task ExecuteAsync_ShouldThrowDomainException_WhenDeviceDoesNotExist()
        {
            // Arrange
            var command = new PatchDeviceCommand
            {
                Id = Guid.NewGuid(),
                Name = "Name"
            };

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
    }
}
