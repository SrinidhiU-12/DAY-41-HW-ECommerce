
using System.Text;
using ECommerce.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Data.Sqlite; 
using Microsoft.Extensions.Hosting; 
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;


public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection =
        new("Data Source=:memory:");

    public CustomWebApplicationFactory()
    {
        _connection.Open();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((context, configuration) =>
        {
            var settings = new Dictionary<string, string?>
            {
                ["Jwt:Key"] = Convert.ToBase64String(
                    Encoding.UTF8.GetBytes(
                        "NexaMartIntegrationTestSecretKey2026!")),
                ["Jwt:Issuer"] = "NexaMart.API",
                ["Jwt:Audience"] = "NexaMart.Angular",
                ["Jwt:ExpiryInMinutes"] = "60",
                ["Admin:Name"] = "",
["Admin:Email"] = "",
["Admin:Password"] = ""
            };

            configuration.AddInMemoryCollection(settings);
        });

     builder.ConfigureServices(services =>
{
    services.RemoveAll<AppDbContext>();
    services.RemoveAll<DbContextOptions<AppDbContext>>();
    services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();

    services.AddDbContext<AppDbContext>(options =>
        options.UseSqlite(_connection));

    services.PostConfigure<JwtBearerOptions>(
    JwtBearerDefaults.AuthenticationScheme,
    options =>
    {
        var testKey = Convert.ToBase64String(
            Encoding.UTF8.GetBytes(
                "NexaMartIntegrationTestSecretKey2026!"));

        options.TokenValidationParameters.IssuerSigningKey =
            new SymmetricSecurityKey(
                Convert.FromBase64String(testKey));
    });
}); 


    } 

    protected override IHost CreateHost(IHostBuilder builder)
{
    var host = base.CreateHost(builder);

    using var scope = host.Services.CreateScope();

    var dbContext =
        scope.ServiceProvider.GetRequiredService<AppDbContext>();

    dbContext.Database.EnsureCreated();

    return host;
}

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _connection.Dispose();
        }

        base.Dispose(disposing);
    }
}

