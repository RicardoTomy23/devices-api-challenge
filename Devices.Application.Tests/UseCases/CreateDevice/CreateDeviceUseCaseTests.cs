using System;
using Devices.Application.DTOs;
using Devices.Application.Interfaces;
using Devices.Application.UseCases.CreateDevice;
using Devices.Domain.Entities;
using Devices.Domain.Enums;
using FluentAssertions;
using Moq;
using Xunit;

namespace Devices.Application.Tests.UseCases.CreateDevice
{
    // Unit tests for CreateDeviceUseCase
    // Validates behavior and interaction with repository dependency
    public sealed class CreateDeviceUseCaseTests
    {
        private readonly Mock<IDeviceRepository> _repositoryMock;
        private readonly CreateDeviceUseCase _useCase;

        // Initializes test dependencies using mocked repository
        public CreateDeviceUseCaseTests()
        {
            _repositoryMock = new Mock<IDeviceRepository>();
            _useCase = new CreateDeviceUseCase(_repositoryMock.Object);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldCreateDeviceAndPersist_WhenCommandIsValid()
        {
            // Arrange: valid command representing device creation request
            var command = new CreateDeviceCommand(
                Name: "iPhone 15",
                Brand: "Apple"
            );

            // Act: execute use case
            var result = await _useCase.ExecuteAsync(command);

            // Assert: verify returned response data
            result.Should().NotBeNull();
            result.Id.Should().NotBe(Guid.Empty);
            result.Name.Should().Be(command.Name);
            result.Brand.Should().Be(command.Brand);
            result.State.Should().Be(DeviceState.Available);

            // Assert: verify repository persistence was invoked correctly
            _repositoryMock.Verify(
                r => r.AddAsync(It.Is<Device>(d =>
                    d.Name == command.Name &&
                    d.Brand == command.Brand &&
                    d.State == DeviceState.Available
                )),
                Times.Once
            );
        }
    }
}
