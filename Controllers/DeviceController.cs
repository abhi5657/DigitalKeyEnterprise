using Microsoft.AspNetCore.Mvc;
using DigitalKeyEnterprise.Models;
using DigitalKeyEnterprise.Services.Interfaces;

namespace DigitalKeyEnterprise.Controllers;

[ApiController]
[Route("devices")]
public class DeviceController : ControllerBase
{
    private readonly IDeviceManagerService _service;

    public DeviceController(IDeviceManagerService service)
    {
        _service = service;
    }

    [HttpPost("{mgmId}")]
    public IActionResult Register(string mgmId, [FromBody] Device device)
    {
        var result = _service.RegisterDevice(mgmId, device);
        return Ok(result);
    }
}