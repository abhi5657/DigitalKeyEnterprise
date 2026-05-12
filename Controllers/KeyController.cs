using Microsoft.AspNetCore.Mvc;
using DigitalKeyEnterprise.Services.Interfaces;

[ApiController]
[Route("keys")]
public class KeyController : ControllerBase
{
    private readonly IKeyManagerService _service;

    public KeyController(IKeyManagerService service)
    {
        _service = service;
    }

    [HttpPost("{confirmationNumber}")]
    public IActionResult Create(string confirmationNumber, [FromQuery] string vendorId)
    {
        try
        {
            var result = _service.CreateKeys(confirmationNumber, vendorId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{confirmationNumber}")]
    public IActionResult Get(string confirmationNumber)
    {
        return Ok(_service.GetKeys(confirmationNumber));
    }

    [HttpDelete("{confirmationNumber}")]
    public IActionResult Delete(string confirmationNumber)
    {
        return Ok(new { success = _service.DeleteKeys(confirmationNumber) });
    }
}
