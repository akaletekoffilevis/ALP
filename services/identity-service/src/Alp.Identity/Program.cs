using Alp.Identity.Domain.Entities;
using Alp.Identity.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var connectionString = builder.Configuration.GetConnectionString("IdentityDb")
    ?? "Host=localhost;Port=5432;Database=alp_identity;Username=alp;Password=alp";

builder.Services.AddDbContext<IdentityDbContext>(options =>
    options.UseNpgsql(connectionString));

var jwtKey = builder.Configuration["Jwt:Key"] ?? "dev-secret-key-change-in-production-min-32-chars!!";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "alp-identity";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "alp";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "identity" }));

// Auto-migrate on startup (dev only)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
    db.Database.Migrate();

    if (!db.Roles.Any())
    {
        var roles = new[] { "Platform Super Admin", "Organization Owner", "Organization Admin", "Security Auditor", "Project Admin", "Developer", "Viewer" };
        foreach (var r in roles)
            db.Roles.Add(new Alp.Identity.Domain.Entities.Role { Name = r, Description = r });
        db.SaveChanges();
    }

    // Seed default admin user
    if (!db.Users.Any(u => u.Email == "admin@alp.local"))
    {
        var adminRole = db.Roles.FirstOrDefault(r => r.Name == "Platform Super Admin");
        var admin = new Alp.Identity.Domain.Entities.User
        {
            Email = "admin@alp.local",
            DisplayName = "Admin ALP",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            Status = "ACTIVE",
            EmailVerified = true
        };
        if (adminRole is not null)
            admin.UserRoles.Add(new Alp.Identity.Domain.Entities.UserRole { UserId = admin.Id, RoleId = adminRole.Id });
        db.Users.Add(admin);
        db.SaveChanges();
    }
}

app.Run();