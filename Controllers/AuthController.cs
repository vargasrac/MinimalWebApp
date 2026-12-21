using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using MinimalWebApp.Services;
using System.Text;

namespace MinimalWebApp.Controllers;

[ApiController]
[Route("auth")]
public class AuthController(
    SignInManager<IdentityUser> signInManager,
    UserManager<IdentityUser> userManager,
    IEmailSenderService emailSender) : ControllerBase
{
    [HttpGet("me")]
    [AllowAnonymous]
    public IActionResult Me()
    {
        return User.Identity?.IsAuthenticated == true
            ? Ok(new { Email = User.Identity.Name })
            : Unauthorized();
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (request.Password != request.ConfirmPassword)
        {
            return BadRequest(new { Error = "A két jelszó nem egyezik." });
        }

        var user = new IdentityUser
        {
            UserName = request.Email,
            Email = request.Email
        };
        var result = await userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            return BadRequest(new
            {
                Errors = result.Errors.Select(error => error.Description)
            });
        }

        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        var confirmationLink = Url.ActionLink(
            nameof(ConfirmEmail),
            values: new
            {
                userId = user.Id,
                token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token))
            });

        try
        {
            await emailSender.SendConfirmationEmailAsync(user.Email!, confirmationLink!);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Error = "Hiba történt a megerősítő e-mail küldése közben.", Details = ex.Message });
        }
        return Ok(new { Message = "A megerősítő linket elküldtük az e-mail címedre." });
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] Credentials credentials)
    {
        var result = await signInManager.PasswordSignInAsync(
            credentials.Email,
            credentials.Password,
            isPersistent: false,
            lockoutOnFailure: false);

        return result.Succeeded
            ? Ok(new { Email = credentials.Email })
            : Unauthorized(new { Error = result.IsNotAllowed
                ? "A bejelentkezéshez előbb erősítsd meg az e-mail címedet."
                : "Helytelen e-mail cím vagy jelszó." });
    }

    [HttpGet("confirm-email")]
    [AllowAnonymous]
    public async Task<IActionResult> ConfirmEmail(string userId, string token)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return BadRequest("Érvénytelen megerősítő link.");
        }

        var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
        var result = await userManager.ConfirmEmailAsync(user, decodedToken);
        return result.Succeeded
            ? Content("Az e-mail cím megerősítése sikeres. Most már bejelentkezhetsz.", "text/plain", Encoding.UTF8)
            : BadRequest("Érvénytelen vagy lejárt megerősítő link.");
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return NoContent();
    }

    public sealed record Credentials(string Email, string Password);
    public sealed record RegisterRequest(string Email, string Password, string ConfirmPassword);
}
