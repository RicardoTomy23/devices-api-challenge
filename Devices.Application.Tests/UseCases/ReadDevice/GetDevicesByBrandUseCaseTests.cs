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
    public sealed class GetDevicesByBrandUseCaseTests
    {
        private readonly Mock<IDeviceRepository> _repositoryMock;
        private readonly GetDevicesByBrandUseCase _useCase;

        public GetDevicesByBrandUseCaseTests()
        {
            _repositoryMock = new Mock<IDeviceRepository>();
            _useCase = new GetDevicesByBrandUseCase(_repositoryMock.Object);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnDevices_WhenBrandExists()
        {
            // Arrange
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

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);

            result.All(d => d.Brand == brand).Should().BeTrue();

            _repositoryMock.Verify(
                r => r.GetByBrandAsync(brand),
                Times.Once
            );
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnEmptyList_WhenBrandDoesNotExist()
        {
            // Arrange
            var brand = "NonExistingBrand";

            _repositoryMock
                .Setup(r => r.GetByBrandAsync(brand))
                .ReturnsAsync(new List<Device>());

            // Act
            var result = await _useCase.ExecuteAsync(brand);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();

            _repositoryMock.Verify(
                r => r.GetByBrandAsync(brand),
                Times.Once
            );
        }
    }
}
