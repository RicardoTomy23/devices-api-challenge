using System;
using Devices.Application.DTOs;
using Devices.Application.Interfaces;
using Devices.Application.UseCases.ReadDevice;
using Devices.Domain.Entities;
using Devices.Domain.Exceptions;
using FluentAssertions;
using Moq;
using Xunit;

namespace Devices.Application.Tests.UseCases.ReadDevice
{
    public sealed class GetDeviceByIdUseCaseTests
    {
        private readonly Mock<IDeviceRepository> _repositoryMock;
        private readonly GetDeviceByIdUseCase _useCase;

        public GetDeviceByIdUseCaseTests()
        {
            _repositoryMock = new Mock<IDeviceRepository>();
            _useCase = new GetDeviceByIdUseCase(_repositoryMock.Object);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnDevice_WhenDeviceExists()
        {
            // Arrange
            var deviceId = Guid.NewGuid();
            var device = Device.Create("Device Name", "Device Brand");

            _repositoryMock
                .Setup(r => r.GetByIdAsync(deviceId))
                .ReturnsAsync(device);

            // Act
            var result = await _useCase.ExecuteAsync(deviceId);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(device.Id);
            result.Name.Should().Be("Device Name");
            result.Brand.Should().Be("Device Brand");

            _repositoryMock.Verify(
                r => r.GetByIdAsync(deviceId),
                Times.Once
            );
        }

        [Fact]
        public async Task ExecuteAsync_ShouldThrowDomainException_WhenDeviceDoesNotExist()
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
                .ThrowAsync<DomainException>()
                .WithMessage("Device not found.");

            _repositoryMock.Verify(
                r => r.GetByIdAsync(deviceId),
                Times.Once
            );
        }
    }
}
