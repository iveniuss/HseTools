using System.Security.Claims;
using Client.API.Models;
using Client.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Client.API.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize]
public class ScheduleController(AppDbContext dbContext, ScheduleApiService apiService) : ControllerBase
{
    [HttpGet("[action]")]
    [ProducesResponseType<List<LessonDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetSchedule()
    {
        var user = await dbContext.Users
            .Include(u => u.MainGroup)
            .Include(u => u.UserOpts)
            .FirstOrDefaultAsync(u => u.Id == User.FindFirstValue(ClaimTypes.NameIdentifier));

        if (user == null)
            return Unauthorized();

        var mainGroup = user.MainGroup;
        var userOpts = user.UserOpts;

        if (mainGroup == null)
            return NotFound(ProblemDetailsFactory.CreateProblemDetails(
                HttpContext,
                StatusCodes.Status404NotFound,
                "Main group not found",
                detail: "Main group should be specified"));
        
        var filterParams = new Dictionary<string, string>();
        filterParams.Add("groupname", mainGroup.Name);
        filterParams.Add("default", user.MainSubGroup.ToString());
        
        foreach(var opt in userOpts)
            filterParams.Add(opt.OptGroupId, opt.Subgroup.ToString());
        
        return Ok(await apiService.GetSchedule(filterParams));
    }
}
