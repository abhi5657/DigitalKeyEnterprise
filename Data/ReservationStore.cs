using DigitalKeyEnterprise.Models;

namespace DigitalKeyEnterprise.Data;

public interface IReservationStore
{
    Reservation? Get(string confirmationNumber);
    List<Reservation> GetAll();
}

public class ReservationStore : IReservationStore
{
    private readonly List<Reservation> _data = new()
    {
        new() { ConfirmationNumber = "CONF1001", HotelCode = "ARIA", RoomNumber = "101", PropertyId = "LAS01", MgmId = "MGM001" },
        new() { ConfirmationNumber = "CONF1002", HotelCode = "BELLAGIO", RoomNumber = "1205", PropertyId = "LAS02", MgmId = "MGM002" },
        new() { ConfirmationNumber = "CONF1003", HotelCode = "MGMGRAND", RoomNumber = "908", PropertyId = "LAS03", MgmId = "MGM003" },
        new() { ConfirmationNumber = "CONF1004", HotelCode = "VDARA", RoomNumber = "1502", PropertyId = "LAS04", MgmId = "MGM004" },
        new() { ConfirmationNumber = "CONF1005", HotelCode = "COSMOPOLITAN", RoomNumber = "702", PropertyId = "LAS05", MgmId = "MGM005" },
        new() { ConfirmationNumber = "CONF1006", HotelCode = "PARKMGM", RoomNumber = "402", PropertyId = "LAS06", MgmId = "MGM006" },
        new() { ConfirmationNumber = "CONF1007", HotelCode = "MANDALAYBAY", RoomNumber = "1701", PropertyId = "LAS07", MgmId = "MGM007" },
        new() { ConfirmationNumber = "CONF1008", HotelCode = "LUXOR", RoomNumber = "220", PropertyId = "LAS08", MgmId = "MGM008" },
        new() { ConfirmationNumber = "CONF1009", HotelCode = "EXCALIBUR", RoomNumber = "1110", PropertyId = "LAS09", MgmId = "MGM009" },
        new() { ConfirmationNumber = "CONF1010", HotelCode = "NEWYORKNEWYORK", RoomNumber = "603", PropertyId = "LAS10", MgmId = "MGM010" }
    };

    public Reservation? Get(string confirmationNumber)
    {
        return _data.FirstOrDefault(x => x.ConfirmationNumber == confirmationNumber);
    }

    public List<Reservation> GetAll()
    {
        return _data;
    }
}
