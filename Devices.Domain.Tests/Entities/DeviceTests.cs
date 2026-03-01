using System;
using Devices.Domain.Entities;
using Devices.Domain.Enums;
using Devices.Domain.Exceptions;
using FluentAssertions;
using Xunit;

namespace Devices.Domain.Tests.Entities
{
    public sealed class DeviceTests
    {
        #region Create

        [Fact]
        public void Create_ShouldCreateDevice_WithValidData()
        {
            // Act
            var device = Device.Create("iPhone 15", "Apple");

            // Assert
            device.Should().NotBeNull();
            device.Id.Should().NotBeEmpty();
            device.Name.Should().Be("iPhone 15");
            device.Brand.Should().Be("Apple");
            device.State.Should().Be(DeviceState.Available);
            device.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(2));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Create_ShouldThrowDomainException_WhenNameIsInvalid(string? name)
        {
            // Act
            var act = () => Device.Create(name!, "Apple");

            // Assert
            act.Should()
                .Throw<DomainException>()
                .WithMessage("Device name cannot be empty.");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Create_ShouldThrowDomainException_WhenBrandIsInvalid(string? brand)
        {
            // Act
            var act = () => Device.Create("iPhone", brand!);

            // Assert
            act.Should()
                .Throw<DomainException>()
                .WithMessage("Device brand cannot be empty.");
        }

        #endregion

        #region Patch

        [Fact]
        public void Patch_ShouldUpdateOnlyProvidedFields()
        {
            // Arrange
            var device = Device.Create("iPhone", "Apple");

            // Act
            device.Patch(name: "iPhone Pro");

            // Assert
            device.Name.Should().Be("iPhone Pro");
            device.Brand.Should().Be("Apple");
        }

        [Fact]
        public void Patch_ShouldThrow_WhenUpdatingNameOrBrand_WhileInUse()
        {
            // Arrange
            var device = Device.Create("iPhone", "Apple");
            device.Patch(state: DeviceState.InUse);

            // Act
            var act = () => device.Patch(name: "New Name");

            // Assert
            act.Should()
                .Throw<DomainException>()
                .WithMessage("Name and brand cannot be updated when the device is in use.");
        }

        [Fact]
        public void Patch_ShouldAllowStateChange_WhenInUse()
        {
            // Arrange
            var device = Device.Create("iPhone", "Apple");
            device.Patch(state: DeviceState.InUse);

            // Act
            device.Patch(state: DeviceState.Inactive);

            // Assert
            device.State.Should().Be(DeviceState.Inactive);
        }

        #endregion

        #region Update

        [Fact]
        public void Update_ShouldUpdateAllFields_WhenNotInUse()
        {
            // Arrange
            var device = Device.Create("iPhone", "Apple");
            var createdAt = device.CreatedAt;

            // Act
            device.Update("Galaxy", "Samsung", DeviceState.Inactive);

            // Assert
            device.Name.Should().Be("Galaxy");
            device.Brand.Should().Be("Samsung");
            device.State.Should().Be(DeviceState.Inactive);
            device.CreatedAt.Should().Be(createdAt);
        }

        [Fact]
        public void Update_ShouldThrow_WhenChangingNameOrBrand_WhileInUse()
        {
            // Arrange
            var device = Device.Create("iPhone", "Apple");
            device.Patch(state: DeviceState.InUse);

            // Act
            var act = () =>
                device.Update("New Name", "New Brand", DeviceState.InUse);

            // Assert
            act.Should()
                .Throw<DomainException>()
                .WithMessage("Name and brand cannot be updated when the device is in use.");
        }

        #endregion

        #region Delete

        [Fact]
        public void EnsureCanBeDeleted_ShouldNotThrow_WhenDeviceIsNotInUse()
        {
            // Arrange
            var device = Device.Create("iPhone", "Apple");

            // Act
            var act = () => device.EnsureCanBeDeleted();

            // Assert
            act.Should().NotThrow();
        }

        [Fact]
        public void EnsureCanBeDeleted_ShouldThrow_WhenDeviceIsInUse()
        {
            // Arrange
            var device = Device.Create("iPhone", "Apple");
            device.Patch(state: DeviceState.InUse);

            // Act
            var act = () => device.EnsureCanBeDeleted();

            // Assert
            act.Should()
                .Throw<DomainException>()
                .WithMessage("In-use devices cannot be deleted.");
        }

        #endregion
    }
}
