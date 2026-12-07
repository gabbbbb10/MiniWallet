using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniWallet.Dto.Users;
using MiniWallet.Users.Bll;
using MiniWallet.Users.BLL.Interface;
using System.Security.Cryptography.Xml;
using System.Text.Json;

namespace MiniWallet.Users.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class UsersController : ControllerBase
{
    private readonly IPlayerProfileService _profileService;
    private readonly IValidator<UserProfileRequestDto> _profileValidator;

    public UsersController(IPlayerProfileService profileService, IValidator<UserProfileRequestDto> profileValidator)
    {
        _profileService = profileService;
        _profileValidator = profileValidator;
    }

    [HttpPost]
    [Route("createProfile")]
    [Authorize(Policy = "PortalAccess")]
    public async Task<ActionResult<UserProfileResponseDto>> CreateProfileAsync([FromBody] UserProfileRequestDto request, CancellationToken cancellationToken)
    {
        var issuer = User.FindFirst("iss")?.Value;
        var subject = User.FindFirst("sub")?.Value;
        var hasVerifiedEmail = bool.TryParse(User.FindFirst("email_verified")?.Value, out var verified) && verified;

        if (string.IsNullOrWhiteSpace(issuer) || issuer.Length > 512 ||
            string.IsNullOrWhiteSpace(subject) || subject.Length > 255 ||
            !hasVerifiedEmail)
        {
            return Forbid();
        }

        var validation = await _profileValidator.ValidateAsync(request, cancellationToken);

        if (!validation.IsValid)
        {
            foreach (var error in validation.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }

            return ValidationProblem(ModelState);
        }

        var displayName = request.displayName!.Trim();
        var provisionWallet = !User.IsInRole("admin");
        var profile = await _profileService.CreateProfileAsync(issuer, subject, displayName, provisionWallet, cancellationToken);

        return Ok(new UserProfileResponseDto
        {
            playerId = profile.PlayerId,
            displayName = profile.DisplayName
        });
    }

    [HttpGet]
    [Route("getByIdentity")]
    [Authorize(Policy = "PortalAccess")]
    public async Task<ActionResult<UserProfileResponseDto>> GetByIdentityAsync(CancellationToken cancellationToken)
    {
        var issuer = User.FindFirst("iss")?.Value;
        var subject = User.FindFirst("sub")?.Value;
        var hasVerifiedEmail = bool.TryParse(User.FindFirst("email_verified")?.Value, out var verified) && verified;

        if (string.IsNullOrWhiteSpace(issuer) || issuer.Length > 512 ||
            string.IsNullOrWhiteSpace(subject) || subject.Length > 255 ||
            !hasVerifiedEmail)
        {
            return Forbid();
        }

        var profile = await _profileService.GetByIdentityAsync(issuer, subject, cancellationToken);

        if (profile is null)
        {
            return NotFound();
        }

        return Ok(new UserProfileResponseDto
        {
            playerId = profile.PlayerId,
            displayName = profile.DisplayName
        });
    }

    [HttpPatch]
    [Route("updateDisplayName")]
    [Authorize(Policy = "PortalAccess")]
    public async Task<ActionResult<UserProfileResponseDto>> UpdateDisplayNameAsync([FromBody] UserProfileRequestDto request, CancellationToken cancellationToken)
    {
        var issuer = User.FindFirst("iss")?.Value;
        var subject = User.FindFirst("sub")?.Value;
        var hasVerifiedEmail = bool.TryParse(User.FindFirst("email_verified")?.Value, out var verified) && verified;

        if (string.IsNullOrWhiteSpace(issuer) || issuer.Length > 512 ||
            string.IsNullOrWhiteSpace(subject) || subject.Length > 255 ||
            !hasVerifiedEmail)
        {
            return Forbid();
        }

        var validation = await _profileValidator.ValidateAsync(request, cancellationToken);

        if (!validation.IsValid)
        {
            foreach (var error in validation.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }

            return ValidationProblem(ModelState);
        }

        var displayName = request.displayName!.Trim();

        var profile = await _profileService.UpdateDisplayNameAsync(issuer, subject, displayName, cancellationToken);

        if (profile is null)
        {
            return NotFound();
        }

        return Ok(new UserProfileResponseDto
        {
            playerId = profile.PlayerId,
            displayName = profile.DisplayName
        });
    }

    [HttpPost]
    [Route("getById")]
    [Authorize(Policy = "PortalAccess")]
    public async Task<ActionResult<UserProfileResponseDto>> GetByIdAsync(UserProfileRequestDto request, CancellationToken cancellationToken)
    {

        var profile = await _profileService.GetByIdAsync(request.playerId, cancellationToken);

        if (profile is null)
            return NotFound();

        return Ok(new UserProfileResponseDto
        {
            playerId = profile.PlayerId,
            displayName = profile.DisplayName
        });
    }

    [HttpPost]
    [Route("getProfileByDisplayName")]
    [Authorize(Policy = "PortalAccess")]
    public async Task<ActionResult<UserProfileResponseDto>> GetProfileByDisplayNameAsync(UserProfileRequestDto request, CancellationToken cancellationToken)
    {

        var profile = await _profileService.GetProfileByDisplayNameAsync(request.displayName, cancellationToken);

        if (profile is null)
            return NotFound();

        return Ok(new UserProfileResponseDto
        {
            playerId = profile.PlayerId,
            displayName = profile.DisplayName
        });
    }
}