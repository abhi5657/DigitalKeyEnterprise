using DigitalKeyEnterprise.Models;
using DigitalKeyEnterprise.Services.Interfaces;
using DigitalKeyEnterprise.Data;

namespace DigitalKeyEnterprise.Services.Implementations;

public class DeviceManagerService : IDeviceManagerService
{
    private readonly IDeviceStore _store;

    public DeviceManagerService(IDeviceStore store)
    {
        _store = store;
    }

    public Device RegisterDevice(string mgmId, Device device)
    {
        device.MgmId = mgmId;
        _store.Save(device);
        return device;
    }
}