namespace Devices.Domain.Enums
{
    // Represents the operational lifecycle state of a device
    // Used to control business rules and allowed operations
    public enum DeviceState
    {
        // Device is available and can be assigned or modified
        Available = 0,

        // Device is currently allocated or actively being used
        // Restricts updates and deletion operations
        InUse = 1,

        // Device is inactive and unavailable for usage
        // Typically represents retired, disabled, or maintenance state
        Inactive = 2
    }
}
