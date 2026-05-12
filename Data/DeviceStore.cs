using DigitalKeyEnterprise.Models;

namespace DigitalKeyEnterprise.Data;

public interface IDeviceStore
{
    void Save(Device device);
    List<Device> GetByMgmId(string mgmId);
}

public class DeviceStore : IDeviceStore
{
    private readonly List<Device> _devices = new();

    public void Save(Device device)
    {
        _devices.Add(device);
    }

    public List<Device> GetByMgmId(string mgmId)
    {
        return _devices.Where(x => x.MgmId == mgmId).ToList();
    }
}
