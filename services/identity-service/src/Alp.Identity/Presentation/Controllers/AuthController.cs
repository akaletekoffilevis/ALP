using Alp.Identity.Domain.Entities;
using Alp.Identity.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Alp.Identity.Presentation.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IdentityDbContext _db;
    private readonly IConfiguration _config;

    public AuthController(IdentityDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest req)
    {
        if (await _db.Users.AnyAsync(u => u.Email == req.Email))
            return Conflict(new { message = "Email already registered." });

        var user = new User
        {
            Email = req.Email,
            DisplayName = req.DisplayName ?? req.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password)
        };

        // Assign default Viewer role if exists
        var viewerRole = await _db.Roles.FirstOrDefaultAsync(r => r.Name == "Viewer");
        if (viewerRole is not null)
            user.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = viewerRole.Id });

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return Created($"/api/v1/users/{user.Id}", new { user.Id, user.Email, user.DisplayName });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        var user = await _db.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Email == req.Email);

        if (user is null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            return Unauthorized(new { message = "Invalid credentials." });

        var token = GenerateToken(user);
        return Ok(new { accessToken = token, userId = user.Id, email = user.Email });
    }

    private string GenerateToken(User user)
    {
        var key = _config["Jwt:Key"] ?? "dev-secret-key-change-in-production-min-32-chars!!";
        var issuer = _config["Jwt:Issuer"] ?? "alp-identity";
        var audience = _config["Jwt:Audience"] ?? "alp";

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email),
            new("displayName", user.DisplayName)
        };
        foreach (var ur in user.UserRoles)
            claims.Add(new Claim(ClaimTypes.Role, ur.Role.Name));

        var creds = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

public record RegisterRequest(string Email, string Password, string? DisplayName);
public record LoginRequest(string Email, string Password);