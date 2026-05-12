namespace DigitalKeyEnterprise.Models;

public class Reservation
{
    public required string ConfirmationNumber { get; set; }
    public required string HotelCode { get; set; }
    public required string RoomNumber { get; set; }
    public required string PropertyId { get; set; }
    public required string MgmId { get; set; }
}