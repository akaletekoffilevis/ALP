using Alp.Identity.Domain.Entities;
using Alp.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Alp.Identity.Tests;

public class AuthTests
{
    private IdentityDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<IdentityDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new IdentityDbContext(options);
        // Seed roles
        db.Roles.Add(new Role { Name = "Viewer", Description = "Viewer" });
        db.SaveChanges();
        return db;
    }

    [Fact]
    public async Task Register_CreatesUser_WithViewerRole()
    {
        using var db = CreateDb();
        var user = new User
        {
            Email = "test@alp.local",
            DisplayName = "Test User",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Test123!")
        };
        var viewerRole = await db.Roles.FirstAsync(r => r.Name == "Viewer");
        user.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = viewerRole.Id });

        db.Users.Add(user);
        await db.SaveChangesAsync();

        var saved = await db.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role).FirstAsync();
        Assert.Equal("test@alp.local", saved.Email);
        Assert.Single(saved.UserRoles);
        Assert.Equal("Viewer", saved.UserRoles.First().Role.Name);
    }

    [Fact]
    public async Task Password_Verification_Works()
    {
        var hash = BCrypt.Net.BCrypt.HashPassword("Secret123!");
        Assert.True(BCrypt.Net.BCrypt.Verify("Secret123!", hash));
        Assert.False(BCrypt.Net.BCrypt.Verify("WrongPassword", hash));
    }

    [Fact]
    public async Task DuplicateEmail_ShouldBeDetected()
    {
        using var db = CreateDb();
        db.Users.Add(new User { Email = "dup@alp.local", PasswordHash = "hash" });
        await db.SaveChangesAsync();

        var exists = await db.Users.AnyAsync(u => u.Email == "dup@alp.local");
        Assert.True(exists);
    }
}