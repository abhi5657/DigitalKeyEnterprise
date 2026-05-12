using DigitalKeyEnterprise.Models;

namespace DigitalKeyEnterprise.Services.Interfaces;

public interface IDeviceManagerService
{
    Device RegisterDevice(string mgmId, Device device);
}