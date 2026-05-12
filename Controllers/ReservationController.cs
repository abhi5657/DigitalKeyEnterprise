using Microsoft.AspNetCore.Mvc;
using DigitalKeyEnterprise.Data;

[ApiController]
[Route("reservations")]
public class ReservationController : ControllerBase
{
    private readonly IReservationStore _store;

    public ReservationController(IReservationStore store)
    {
        _store = store;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_store.GetAll());
    }

    [HttpGet("{confirmationNumber}")]
    public IActionResult Get(string confirmationNumber)
    {
        var reservation = _store.Get(confirmationNumber);

        if (reservation == null)
        {
            return NotFound(new { message = "Reservation not found" });
        }

        return Ok(reservation);
    }
}
