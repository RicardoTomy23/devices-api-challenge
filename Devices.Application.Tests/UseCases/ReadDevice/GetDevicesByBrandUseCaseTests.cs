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
    // Unit tests validating GetDevicesByBrandUseCase behavior
    // Ensures devices are filtered correctly by brand
    public sealed class GetDevicesByBrandUseCaseTests
    {
        private readonly Mock<IDeviceRepository> _repositoryMock;
        private readonly GetDevicesByBrandUseCase _useCase;

        // Initializes mocked dependencies for isolated unit testing
        public GetDevicesByBrandUseCaseTests()
        {
            _repositoryMock = new Mock<IDeviceRepository>();
            _useCase = new GetDevicesByBrandUseCase(_repositoryMock.Object);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnDevices_WhenBrandExists()
        {
            // Arrange: repository contains devices for requested brand
            var brand = "Apple";

            var devices = new List<Device>
            {
                Device.Create("iPhone", brand),
                Device.Create("iPad", brand)
            };

            _repositoryMock
                .Setup(r => r.GetByBrandAsync(brand))
                .ReturnsAsync(devices);

            // Act
            var result = await _useCase.ExecuteAsync(brand);

            // Assert: filtered devices returned
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result.All(d => d.Brand == brand).Should().BeTrue();

            // Verify repository access
            _repositoryMock.Verify(
                r => r.GetByBrandAsync(brand),
                Times.Once
            );
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnEmptyList_WhenBrandDoesNotExist()
        {
            // Arrange: repository returns no devices
            var brand = "NonExistingBrand";

            _repositoryMock
                .Setup(r => r.GetByBrandAsync(brand))
                .ReturnsAsync(new List<Device>());

            // Act
            var result = await _useCase.ExecuteAsync(brand);

            // Assert: empty result expected
            result.Should().NotBeNull();
            result.Should().BeEmpty();

            // Verify repository access
            _repositoryMock.Verify(
                r => r.GetByBrandAsync(brand),
                Times.Once
            );
        }
    }
}
