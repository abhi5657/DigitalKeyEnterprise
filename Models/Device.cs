namespace DigitalKeyEnterprise.Models;

public class Device
{
    public required string MgmId { get; set; }
    public required string VendorId { get; set; }
    public required string DeviceToken { get; set; }
    public required string Model { get; set; }
}