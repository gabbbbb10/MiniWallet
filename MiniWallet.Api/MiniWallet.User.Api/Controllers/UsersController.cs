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
    public async Task<ActionResult<UserProfileResponseDto>> CreateProfileAsync([FromBody] UserProfileRequestDto request, CancellationToken cancellationToken)
    {
        var issuer = User.FindFirst("iss")?.Value;
        var subject = User.FindFirst("sub")?.Value;
        var hasVerifiedEmail = bool.TryParse(User.FindFirst("email_verified")?.Value, out var verified) && verified;

        if (string.IsNullOrWhiteSpace(issuer) || issuer.Length > 512 ||
            string.IsNullOrWhiteSpace(subject) || subject.Length > 255 ||
            !hasVerifiedEmail || !HasPlayerRole())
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

        var profile = await _profileService.CreateProfileAsync(issuer, subject, displayName, cancellationToken);

        return Ok(new UserProfileResponseDto
        {
            playerId = profile.PlayerId,
            displayName = profile.DisplayName
        });
    }

    [HttpGet]
    [Route("getByIdentity")]
    public async Task<ActionResult<UserProfileResponseDto>> GetByIdentityAsync(CancellationToken cancellationToken)
    {
        var issuer = User.FindFirst("iss")?.Value;
        var subject = User.FindFirst("sub")?.Value;
        var hasVerifiedEmail = bool.TryParse(User.FindFirst("email_verified")?.Value, out var verified) && verified;

        if (string.IsNullOrWhiteSpace(issuer) || issuer.Length > 512 ||
            string.IsNullOrWhiteSpace(subject) || subject.Length > 255 ||
            !hasVerifiedEmail || !HasPlayerRole())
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
    public async Task<ActionResult<UserProfileResponseDto>> UpdateDisplayNameAsync([FromBody] UserProfileRequestDto request, CancellationToken cancellationToken)
    {
        var issuer = User.FindFirst("iss")?.Value;
        var subject = User.FindFirst("sub")?.Value;
        var hasVerifiedEmail = bool.TryParse(User.FindFirst("email_verified")?.Value, out var verified) && verified;

        if (string.IsNullOrWhiteSpace(issuer) || issuer.Length > 512 ||
            string.IsNullOrWhiteSpace(subject) || subject.Length > 255 ||
            !hasVerifiedEmail || !HasPlayerRole())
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
    [Route("getByIdAsync")]
    public async Task<ActionResult<UserProfileResponseDto>> GetByIdAsync(UserProfileRequestDto request, CancellationToken cancellationToken)
    {
        if (!HasRealmRole("admin") && !HasRealmRole("player"))
            return Forbid();

        var profile = await _profileService.GetByIdAsync(request.playerId, cancellationToken);

        if (profile is null)
            return NotFound();

        return Ok(new UserProfileResponseDto
        {
            playerId = profile.PlayerId,
            displayName = profile.DisplayName
        });
    }

    [HttpPatch("{playerId:int:min(1)}")]
    public async Task<ActionResult<UserProfileResponseDto>> UpdateByIdAsync([FromBody] UserProfileRequestDto request, int playerId, CancellationToken cancellationToken)
    {
        if (!HasRealmRole("admin"))
            return Forbid();

        var displayName = request.displayName?.Trim();

        if (string.IsNullOrEmpty(displayName) || displayName.Length > 100)
            return BadRequest(new { error = "Display name must contain 1 to 100 characters." });

        var profile = await _profileService.UpdateDisplayNameByIdAsync(playerId, displayName, cancellationToken);

        if (profile is null)
            return NotFound();

        return Ok(new UserProfileResponseDto
        {
            playerId = profile.PlayerId,
            displayName = profile.DisplayName
        });
    }

    private bool HasPlayerRole()
    {
        var realmAccess = User.FindFirst("realm_access")?.Value;

        if (string.IsNullOrWhiteSpace(realmAccess))
        {
            return false;
        }

        try
        {
            using var document = JsonDocument.Parse(realmAccess);
            var root = document.RootElement;

            return root.ValueKind == JsonValueKind.Object &&
                root.TryGetProperty("roles", out var roles) &&
                roles.ValueKind == JsonValueKind.Array &&
                roles.EnumerateArray().Any(role =>
                    role.ValueKind == JsonValueKind.String &&
                    role.GetString() == "player");
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private bool HasRealmRole(string roleName)
    {
        var realmAccess = User.FindFirst("realm_access")?.Value;

        if (string.IsNullOrWhiteSpace(realmAccess))
        {
            return false;
        }

        try
        {
            using var document = JsonDocument.Parse(realmAccess);
            var root = document.RootElement;

            return root.ValueKind == JsonValueKind.Object &&
                root.TryGetProperty("roles", out var roles) &&
                roles.ValueKind == JsonValueKind.Array &&
                roles.EnumerateArray().Any(role =>
                    role.ValueKind == JsonValueKind.String &&
                    role.GetString() == roleName);
        }
        catch (JsonException)
        {
            return false;
        }
    }
}