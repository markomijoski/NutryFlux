using Microsoft.AspNetCore.Mvc;
using NutryFlux.Web.Mappers;
using NutryFlux.Web.Request;

namespace NutryFlux.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserProfileController : ControllerBase
{
    private readonly UserProfileMapper _userProfileMapper;

    public UserProfileController(UserProfileMapper userProfileMapper)
    {
        _userProfileMapper = userProfileMapper;
    }

    [HttpGet("{userId:guid}")]
    public async Task<IActionResult> GetProfile(Guid userId)
    {
        var result = await _userProfileMapper.GetProfileAsync(userId);

        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPut("{userId:guid}")]
    public async Task<IActionResult> UpdateProfile(Guid userId, [FromBody] UserProfileRequest request)
    {
        var result = await _userProfileMapper.UpdateProfileAsync(userId, request);
        return Ok(result);
    }

    [HttpPost("{userId:guid}/refresh-tdee")]
    public async Task<IActionResult> RefreshTdee(Guid userId)
    {
        var result = await _userProfileMapper.RefreshTdeeAsync(userId);
        return Ok(result);
    }
}