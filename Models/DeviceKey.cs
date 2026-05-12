namespace DigitalKeyEnterprise.Models;

public class DeviceKey
{
    public required string KeyId { get; set; }
    public required string ConfirmationNumber { get; set; }
    public required string MgmId { get; set; }
    public required string VendorId { get; set; }
    public required string DeviceToken { get; set; }
    public required string RoomNumber { get; set; }
    public required string Status { get; set; }
    public DateTime CreatedAt { get; set; }
}
