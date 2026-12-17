using Alp.Tenant.Domain.Entities;
using Alp.Tenant.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var connectionString = builder.Configuration.GetConnectionString("TenantDb")
    ?? "Host=localhost;Port=5432;Database=alp_tenant;Username=alp;Password=alp";

builder.Services.AddDbContext<TenantDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "tenant" }));

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TenantDbContext>();
    db.Database.Migrate();
}

app.Run();