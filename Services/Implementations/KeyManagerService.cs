using DigitalKeyEnterprise.Models;
using DigitalKeyEnterprise.Services.Interfaces;
using DigitalKeyEnterprise.Data;

namespace DigitalKeyEnterprise.Services.Implementations;

public class KeyManagerService : IKeyManagerService
{
    private readonly IReservationStore _reservationStore;
    private readonly IDeviceStore _deviceStore;
    private readonly IKeyStore _keyStore;

    public KeyManagerService(IReservationStore reservationStore, IDeviceStore deviceStore, IKeyStore keyStore)
    {
        _reservationStore = reservationStore;
        _deviceStore = deviceStore;
        _keyStore = keyStore;
    }

    public List<DeviceKey> CreateKeys(string confirmationNumber, string vendorId)
    {
        var reservation = _reservationStore.Get(confirmationNumber);

        if (reservation == null)
            throw new Exception("Reservation not found");

        var devices = _deviceStore.GetByMgmId(reservation.MgmId)
            .Where(x => x.VendorId == vendorId)
            .ToList();

        if (!devices.Any())
            throw new Exception("No registered devices found");

        var keys = devices.Select(device => new DeviceKey
        {
            KeyId = Guid.NewGuid().ToString(),
            ConfirmationNumber = confirmationNumber,
            MgmId = reservation.MgmId,
            VendorId = device.VendorId,
            DeviceToken = device.DeviceToken,
            RoomNumber = reservation.RoomNumber,
            Status = "ACTIVE",
            CreatedAt = DateTime.UtcNow
        }).ToList();

        _keyStore.Save(keys);

        return keys;
    }

    public List<DeviceKey> GetKeys(string confirmationNumber)
    {
        return _keyStore.Get(confirmationNumber);
    }

    public bool DeleteKeys(string confirmationNumber)
    {
        return _keyStore.Delete(confirmationNumber);
    }
}
