using DigitalKeyEnterprise.Models;

namespace DigitalKeyEnterprise.Services.Interfaces;

public interface IKeyManagerService
{
    List<DeviceKey> CreateKeys(string confirmationNumber, string vendorId);
    List<DeviceKey> GetKeys(string confirmationNumber);
    bool DeleteKeys(string confirmationNumber);
}
