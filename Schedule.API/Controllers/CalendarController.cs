using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Schedule.API.Services;

namespace Schedule.API.Controllers;

[ApiController]
[Route("[controller]")]
public class CalendarController(
    FilterService filter,
    CalendarService calendar) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "text/calendar",
        Description = "Schedule as an iCalendar file (schedule.ics)")]
    [ProducesResponseType(typeof(void), StatusCodes.Status429TooManyRequests)]
    [EnableRateLimiting("calendar")]
    public async Task<IActionResult> Get([FromQuery] Dictionary<string, string> query)
    {
        var res = await filter.FilterLessons(query);
        var ical = calendar.GetIcal(res);

        return File(Encoding.UTF8.GetBytes(ical), "text/calendar", "schedule.ics");
    }
}
