
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TradeManager.API.Errors;
using TradeManager.Application.Interfaces.Authentication;
using TradeManager.Application.Models.Authentication;
using TradeManager.Infrastructure.Identity;

namespace TradeManager.API.Controllers;

public class AuthController : BaseApiController
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenService _refreshTokenService;

    public AuthController(
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        ITokenService tokenService,
        IRefreshTokenService refreshTokenService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
        _refreshTokenService = refreshTokenService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto model)
    {
        var existingUser = await _userManager.FindByEmailAsync(model.Email);

        if (existingUser is not null)
        {
            return BadRequest(new ApiResponse(
                StatusCodes.Status400BadRequest,
                "This email is already registered."));
        }

        var user = new AppUser
        {
            UserName = model.Email,
            Email = model.Email,
            DisplayName = model.DisplayName,
            IsActive = true
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (!result.Succeeded)
        {
            var response = new ApiValidationErrorResponse
            {
                Errors = result.Errors
                    .Select(error => error.Description)
                    .ToArray()
            };

            return BadRequest(response);
        }

        return Ok(new ApiResponse(
            StatusCodes.Status200OK,
            "Account registered successfully."));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email);

        if (user is null)
        {
            return Unauthorized(new ApiResponse(
                StatusCodes.Status401Unauthorized,
                "Invalid email or password."));
        }

        if (!user.IsActive)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                new ApiResponse(
                    StatusCodes.Status403Forbidden,
                    "This account is inactive."));
        }

        var result = await _signInManager.CheckPasswordSignInAsync(
            user,
            model.Password,
            lockoutOnFailure: true);

        if (result.IsLockedOut)
        {
            return StatusCode(
                StatusCodes.Status423Locked,
                new ApiResponse(
                    StatusCodes.Status423Locked,
                    "Account is temporarily locked. Try again later."));
        }

        if (!result.Succeeded)
        {
            return Unauthorized(new ApiResponse(
                StatusCodes.Status401Unauthorized,
                "Invalid email or password."));
        }

        var roles = await _userManager.GetRolesAsync(user);

        var accessToken = await _tokenService.CreateTokenAsync(
            new TokenUserData
            {
                UserId = user.Id,
                Email = user.Email!,
                DisplayName = user.DisplayName,
                Roles = roles
            });

        var refreshToken = await _refreshTokenService.CreateAsync(user.Id);

        return Ok(new TokenResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken
        });
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken(
    RefreshTokenRequestDto model,
    CancellationToken cancellationToken)
    {
        // 1. Validate and rotate the refresh token
        var refreshResult = await _refreshTokenService.RotateAsync(
            model.RefreshToken,
            cancellationToken);

        if (refreshResult is null)
        {
            return Unauthorized(
                new ApiResponse(
                    StatusCodes.Status401Unauthorized,
                    "Invalid or expired refresh token."));
        }

        // 2. Get the user
        var user = await _userManager.FindByIdAsync(refreshResult.UserId);

        if (user is null || !user.IsActive)
        {
            await _refreshTokenService.RevokeAsync(
                refreshResult.RefreshToken,
                cancellationToken);

            return Unauthorized(
                new ApiResponse(
                    StatusCodes.Status401Unauthorized,
                    "User account is unavailable."));
        }

        // 3. Get user roles
        var roles = await _userManager.GetRolesAsync(user);

        // 4. Generate a new access token
        var accessToken = await _tokenService.CreateTokenAsync(
            new TokenUserData
            {
                UserId = user.Id,
                Email = user.Email!,
                DisplayName = user.DisplayName,
                Roles = roles
            });

        // 5. Return both new tokens
        return Ok(new TokenResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshResult.RefreshToken
        });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(
    RefreshTokenRequestDto model,
    CancellationToken cancellationToken)
    {
        await _refreshTokenService.RevokeAsync(
            model.RefreshToken,
            cancellationToken);

        return Ok(
            new ApiResponse(
                StatusCodes.Status200OK,
                "Logged out successfully."));
    }



    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user is null || !user.IsActive)
        {
            return Unauthorized(
                new ApiResponse(
                    StatusCodes.Status401Unauthorized,
                    "User account is unavailable."));
        }

        var roles = await _userManager.GetRolesAsync(user);

        var response = new CurrentUserDto
        {
            Id = user.Id,
            Email = user.Email!,
            DisplayName = user.DisplayName,
            Roles = roles
        };

        return Ok(response);
    }



    [Authorize(Roles = "Owner,Admin")]
    [HttpPost("create-user")]
    public async Task<IActionResult> CreateUser(CreateUserDto model)
    {
        // Determine allowed roles based on the current user's role
        var isOwner = User.IsInRole("Owner");

        var allowedRoles = isOwner
            ? new[] { "Admin", "OperationsClerk" }
            : new[] { "OperationsClerk" };

        // Validate requested role
        if (!allowedRoles.Contains(model.Role))
        {
            return BadRequest(
                new ApiResponse(
                    StatusCodes.Status400BadRequest,
                    "You are not allowed to assign this role."));
        }

        // Validate requested role
        if (!allowedRoles.Contains(model.Role))
        {
            return BadRequest(
                new ApiResponse(
                    StatusCodes.Status400BadRequest,
                    "You are not allowed to assign this role."));
        }

        // Check if email already exists
        var existingUser = await _userManager.FindByEmailAsync(model.Email);

        if (existingUser is not null)
        {
            return BadRequest(
                new ApiResponse(
                    StatusCodes.Status400BadRequest,
                    "This email is already registered."));
        }

        // Create user
        var user = new AppUser
        {
            UserName = model.Email,
            Email = model.Email,
            DisplayName = model.DisplayName,
            IsActive = true
        };

        var createResult = await _userManager.CreateAsync(
            user,
            model.Password);

        if (!createResult.Succeeded)
        {
            return BadRequest(
                new ApiValidationErrorResponse
                {
                    Errors = createResult.Errors
                        .Select(error => error.Description)
                        .ToArray()
                });
        }

        // Assign role
        var roleResult = await _userManager.AddToRoleAsync(
            user,
            model.Role);

        if (!roleResult.Succeeded)
        {
            // Rollback user creation if role assignment fails
            await _userManager.DeleteAsync(user);

            return BadRequest(
                new ApiValidationErrorResponse
                {
                    Errors = roleResult.Errors
                        .Select(error => error.Description)
                        .ToArray()
                });
        }

        return Ok(
            new ApiResponse(
                StatusCodes.Status200OK,
                "User created successfully."));
    }


    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(
    ChangePasswordDto model,
    CancellationToken cancellationToken)
    {
        var user = await _userManager.GetUserAsync(User);

        if (user is null || !user.IsActive)
        {
            return Unauthorized(
                new ApiResponse(
                    StatusCodes.Status401Unauthorized,
                    "User account is unavailable."));
        }

        var result = await _userManager.ChangePasswordAsync(
            user,
            model.CurrentPassword,
            model.NewPassword);

        if (!result.Succeeded)
        {
            return BadRequest(
                new ApiValidationErrorResponse
                {
                    Errors = result.Errors
                        .Select(error => error.Description)
                        .ToArray()
                });
        }

        await _refreshTokenService.RevokeAllAsync(
            user.Id,
            cancellationToken);

        return Ok(
            new ApiResponse(
                StatusCodes.Status200OK,
                "Password changed successfully. Please log in again."));
    }
}
