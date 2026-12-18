using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NotesApi.Data;
using NotesApi.Models;

namespace NotesApi.Controllers;

[ApiController]
public class AuthController(
    NotesContext context,
    IPasswordHasher<UserAccount> passwordHasher,
    SigningCredentials signingCredentials) : ControllerBase
{
    public const string TokenIssuer = "NotesApi";
    private const int UniqueConstraintError = 2067;

    [HttpPost("/register")]
    public async Task<IActionResult> Register(LoginRequest request)
    {
        var user = new UserAccount { Email = request.Email.Trim().ToLowerInvariant() };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);
        context.Users.Add(user);

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException error)
            when (error.InnerException is SqliteException { SqliteExtendedErrorCode: UniqueConstraintError })
        {
            return Conflict("Konto z tym adresem e-mail już istnieje.");
        }

        return StatusCode(StatusCodes.Status201Created);
    }

    [HttpPost("/login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await context.Users.SingleOrDefaultAsync(user => user.Email == email);

        if (user is null || passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password)
            == PasswordVerificationResult.Failed)
        {
            return Unauthorized();
        }

        var subject = new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString(CultureInfo.InvariantCulture));
        var token = new JwtSecurityToken(
            issuer: TokenIssuer,
            audience: TokenIssuer,
            claims: [subject],
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: signingCredentials);

        // Testy odczytują token jako string JSON.
        return new JsonResult(new JwtSecurityTokenHandler().WriteToken(token));
    }
}
