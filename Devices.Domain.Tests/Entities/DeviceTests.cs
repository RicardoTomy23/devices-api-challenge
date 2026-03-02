using System;
using Devices.Domain.Entities;
using Devices.Domain.Enums;
using Devices.Domain.Exceptions;
using FluentAssertions;
using Xunit;

namespace Devices.Domain.Tests.Entities
{
    /// <summary>
    /// Unit tests responsible for validating all business rules
    /// related to the <see cref="Device"/> aggregate.
    /// </summary>
    public sealed class DeviceTests
    {
        #region Create

        /// <summary>
        /// Ensures that a device is successfully created
        /// when valid name and brand are provided.
        /// </summary>
        [Fact]
        public void Create_ShouldCreateDevice_WithValidData()
        {
            // Act - Creates a new device
            var device = Device.Create("iPhone 15", "Apple");

            // Assert - Validates entity initialization
            device.Should().NotBeNull();
            device.Id.Should().NotBeEmpty();
            device.Name.Should().Be("iPhone 15");
            device.Brand.Should().Be("Apple");
            device.State.Should().Be(DeviceState.Available);

            // CreatedAt should be close to current UTC time
            device.CreatedAt.Should()
                .BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(2));
        }

        /// <summary>
        /// Ensures that device creation fails when
        /// the name is null, empty or whitespace.
        /// </summary>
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

        /// <summary>
        /// Ensures that device creation fails when
        /// the brand is null, empty or whitespace.
        /// </summary>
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

        /// <summary>
        /// Ensures PATCH updates only provided fields
        /// without modifying other properties.
        /// </summary>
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

        /// <summary>
        /// Ensures name or brand cannot be modified
        /// when device state is InUse.
        /// </summary>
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

        /// <summary>
        /// Ensures state transitions are allowed even when
        /// the device is currently in use.
        /// </summary>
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

        /// <summary>
        /// Ensures full update replaces all mutable fields
        /// while preserving immutable properties.
        /// </summary>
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

            // CreatedAt must remain unchanged
            device.CreatedAt.Should().Be(createdAt);
        }

        /// <summary>
        /// Ensures that changing name or brand
        /// is forbidden when device is in use.
        /// </summary>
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

        /// <summary>
        /// Ensures deletion validation passes
        /// when the device is not in use.
        /// </summary>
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

        /// <summary>
        /// Ensures deletion is blocked when
        /// the device is currently in use.
        /// </summary>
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
