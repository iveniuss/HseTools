using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Client.API.DTOs;
using Client.API.Models;

namespace Client.API.Controllers;

[ApiController]
[Route("[controller]")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[Authorize]
public class ProfileController(AppDbContext dbContext, ILogger<ProfileController> logger) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<ProfileResponse>(StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        return Ok(new ProfileResponse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            User.Identity?.Name));
    }

    [HttpPost("[action]")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SelectGroup(string groupId, int subgroup = 0)
    {
        var user = await dbContext.Users.FindAsync(
            User.FindFirstValue(ClaimTypes.NameIdentifier));

        if (user == null)
            return Unauthorized();

        if (user.MainGroupId == groupId)
            return BadRequest(ProblemDetailsFactory.CreateProblemDetails(
                HttpContext,
                StatusCodes.Status400BadRequest,
                title: "Group already selected",
                detail: "The selected group is already the user's main group."));

        if (await dbContext.MainGroups.FindAsync(groupId) == null)
            return BadRequest();

        user.MainGroupId = groupId;
        user.MainSubGroup = subgroup;

        try
        {
            var res = await dbContext.SaveChangesAsync();
            return res > 0 ? Ok() : StatusCode(StatusCodes.Status500InternalServerError);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error while selecting group");
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    [HttpPut("[action]")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SetMainSubgroup(int subgroup)
    {
        var user = await dbContext.Users.FindAsync(
            User.FindFirstValue(ClaimTypes.NameIdentifier));

        if (user == null)
            return Unauthorized();

        if (user.MainGroupId == null)
            return BadRequest(ProblemDetailsFactory.CreateProblemDetails(
                HttpContext,
                StatusCodes.Status400BadRequest,
                title: "Main group not selected",
                detail: "Select a main group before setting its subgroup."));

        user.MainSubGroup = subgroup;

        try
        {
            var res = await dbContext.SaveChangesAsync();
            return res > 0 ? Ok() : StatusCode(StatusCodes.Status500InternalServerError);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error while setting main subgroup for user {UserId}", user.Id);
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    [HttpPost("[action]")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AddOptGroup(string optGroupId, int subgroup = 0)
    {
        var user = await dbContext.Users.FindAsync(
            User.FindFirstValue(ClaimTypes.NameIdentifier));

        if (user == null)
            return Unauthorized();

        await dbContext.UserOpts.AddAsync(new UserOpt { UserId = user.Id, OptGroupId = optGroupId, Subgroup = subgroup });

        try
        {
            var res = await dbContext.SaveChangesAsync();
            return res > 0 ? Ok() : StatusCode(StatusCodes.Status500InternalServerError);
        }
        catch (DbUpdateException e)
        {
            logger.LogWarning(e, "Error while adding optional group {OptGroupId} for user {UserId}", optGroupId, user.Id);
            return Conflict(ProblemDetailsFactory.CreateProblemDetails(
                HttpContext,
                StatusCodes.Status409Conflict,
                title: "Optional group already selected",
                detail: "The user is already subscribed to this optional group."));
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error while adding optional group {OptGroupId} for user {UserId}", optGroupId, user.Id);
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    [HttpPut("[action]")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SetOptSubgroup(string optGroupId, int subgroup)
    {
        var user = await dbContext.Users
            .Include(u => u.UserOpts)
            .FirstOrDefaultAsync(u => u.Id == User.FindFirstValue(ClaimTypes.NameIdentifier));

        if (user == null)
            return Unauthorized();

        var userOpt = user.UserOpts.FirstOrDefault(opt => opt.OptGroupId == optGroupId);
        if (userOpt == null)
            return NotFound(ProblemDetailsFactory.CreateProblemDetails(
                HttpContext,
                StatusCodes.Status404NotFound,
                title: "Optional group not found",
                detail: "The user is not subscribed to this optional group."));

        userOpt.Subgroup = subgroup;

        try
        {
            var res = await dbContext.SaveChangesAsync();
            return res > 0 ? Ok() : StatusCode(StatusCodes.Status500InternalServerError);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error while setting subgroup for optional group {OptGroupId} and user {UserId}", optGroupId, user.Id);
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    [HttpDelete("[action]")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RemoveOptGroup(string optGroupId)
    {
        var user = await dbContext.Users.FindAsync(
            User.FindFirstValue(ClaimTypes.NameIdentifier));

        if (user == null)
            return Unauthorized();

        var userOpt = await dbContext.UserOpts.FindAsync(user.Id, optGroupId);
        if (userOpt == null)
            return NotFound(ProblemDetailsFactory.CreateProblemDetails(
                HttpContext,
                StatusCodes.Status404NotFound,
                title: "Optional group not found",
                detail: "The user is not subscribed to this optional group."));

        dbContext.UserOpts.Remove(userOpt);

        try
        {
            var res = await dbContext.SaveChangesAsync();
            return res > 0 ? Ok() : StatusCode(StatusCodes.Status500InternalServerError);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error while removing optional group {OptGroupId} for user {UserId}", optGroupId, user.Id);
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    [HttpPut("[action]")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SetDeadlinesInfo([FromBody] DeadlinesInfoRequest request)
    {
        var user = await dbContext.Users.FindAsync(
            User.FindFirstValue(ClaimTypes.NameIdentifier));

        if (user == null)
            return Unauthorized();

        user.DeadlinesUserId = request.userId;
        user.DeadlinesAuthToken = request.authToken;

        try
        {
            var res = await dbContext.SaveChangesAsync();
            return Ok();
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error while setting deadlines info for user {UserId}", user.Id);
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }
}
