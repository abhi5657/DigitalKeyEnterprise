using DigitalKeyEnterprise.Models;

namespace DigitalKeyEnterprise.Data;

public interface IKeyStore
{
    void Save(List<DeviceKey> keys);
    List<DeviceKey> Get(string confirmationNumber);
    bool Delete(string confirmationNumber);
}

public class KeyStore : IKeyStore
{
    private readonly List<DeviceKey> _keys = new();

    public void Save(List<DeviceKey> keys)
    {
        _keys.AddRange(keys);
    }

    public List<DeviceKey> Get(string confirmationNumber)
    {
        return _keys
            .Where(x =>
                x.ConfirmationNumber == confirmationNumber &&
                x.Status == "ACTIVE")
            .ToList();
    }

    public bool Delete(string confirmationNumber)
    {
        var keys = _keys.Where(x => x.ConfirmationNumber == confirmationNumber).ToList();

        foreach (var key in keys)
        {
            key.Status = "REVOKED";
        }

        return true;
    }
}
