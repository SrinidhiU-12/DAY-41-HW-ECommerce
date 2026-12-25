
//////using ECommerce.Infrastructure.Data;
//////using Microsoft.EntityFrameworkCore;
//////using Scalar.AspNetCore;
//////using ECommerce.Application.Interfaces.Repositories;
//////using ECommerce.Application.Interfaces.Services;
//////using ECommerce.Application.Services;
//////using ECommerce.Infrastructure.Repositories;

//////var builder = WebApplication.CreateBuilder(args);

//////builder.Services.AddControllers();

//////// OpenAPI
//////builder.Services.AddOpenApi();

//////// Database
//////builder.Services.AddDbContext<AppDbContext>(options =>
//////    options.UseSqlServer(
//////        builder.Configuration.GetConnectionString("DefaultConnection")));

//////// CORS
//////builder.Services.AddCors(options =>
//////{
//////    options.AddPolicy("AllowAngular", policy =>
//////    {
//////        policy.WithOrigins("http://localhost:4200")
//////              .AllowAnyHeader()
//////              .AllowAnyMethod();
//////    });
//////});

//////// Repository registrations
//////builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
//////builder.Services.AddScoped<IProductRepository, ProductRepository>();

//////// Service registrations
//////builder.Services.AddScoped<ICategoryService, CategoryService>();
//////builder.Services.AddScoped<IProductService, ProductService>();

//////// Build application
//////var app = builder.Build();

//////app.UseCors("AllowAngular");

//////if (app.Environment.IsDevelopment())
//////{
//////    app.MapOpenApi();
//////    app.MapScalarApiReference();

//////    app.UseSwaggerUI(options =>
//////    {
//////        options.SwaggerEndpoint("/openapi/v1.json", "ECommerce API V1");
//////        options.RoutePrefix = "swagger";
//////    });
//////}

////////app.UseHttpsRedirection();
//////app.UseAuthorization();
//////app.MapControllers();

//////app.Run();

////using ECommerce.Domain.Entities;
////using ECommerce.Infrastructure.Data;
////using ECommerce.Infrastructure.Authentication;
////using ECommerce.Infrastructure.Security;
////using ECommerce.Infrastructure.Repositories;
////using ECommerce.Application.Interfaces.Repositories;
////using ECommerce.Application.Interfaces.Services;
////using ECommerce.Application.Services;
////using Microsoft.EntityFrameworkCore;
////using Microsoft.AspNetCore.Authentication.JwtBearer;
////using Microsoft.IdentityModel.Tokens;
////using System.Security.Claims;
////using System.Text;
////using Scalar.AspNetCore;

////var builder = WebApplication.CreateBuilder(args);

////builder.Services.AddControllers();

////// OpenAPI
////builder.Services.AddOpenApi();

////// Database
////builder.Services.AddDbContext<AppDbContext>(options =>
////    options.UseSqlServer(
////        builder.Configuration.GetConnectionString("DefaultConnection")));


////// CORS
////builder.Services.AddCors(options =>
////{
////    options.AddPolicy("AllowAngular", policy =>
////    {
////        //    policy.WithOrigins("http://localhost:4200")
////        //          .AllowAnyHeader()
////        //          .AllowAnyMethod();
////        policy.AllowAnyOrigin()
////          .AllowAnyHeader()
////          .AllowAnyMethod();
////    });
////});


////// Repository registrations
////builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
////builder.Services.AddScoped<IProductRepository, ProductRepository>();
////builder.Services.AddScoped<IUserRepository, UserRepository>();
////builder.Services.AddScoped<IWishlistRepository, WishlistRepository>();
////builder.Services.AddScoped<ICartRepository, CartRepository>();
////builder.Services.AddScoped<IOrderRepository, OrderRepository>();


////// Service registrations
////builder.Services.AddScoped<ICategoryService, CategoryService>();
////builder.Services.AddScoped<IProductService, ProductService>();
////builder.Services.AddScoped<IWishlistService, WishlistService>();
////builder.Services.AddScoped<ICartService, CartService>();
////builder.Services.AddScoped<IOrderService, OrderService>();

////builder.Services.AddScoped<IAuthService, AuthService>();
////builder.Services.AddScoped<IPasswordHashService, PasswordHashService>();
////builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

////// JWT Authentication
////var jwtKey = builder.Configuration["Jwt:Key"]
////    ?? throw new InvalidOperationException("JWT key is missing.");

////var signingKey = new SymmetricSecurityKey(
////    Convert.FromBase64String(jwtKey));

////builder.Services.AddAuthentication(
////    JwtBearerDefaults.AuthenticationScheme)
////    .AddJwtBearer(options =>
////    {
////        options.TokenValidationParameters = new TokenValidationParameters
////        {
////            ValidateIssuer = true,
////            ValidIssuer = builder.Configuration["Jwt:Issuer"],

////            ValidateAudience = true,
////            ValidAudience = builder.Configuration["Jwt:Audience"],

////            ValidateLifetime = true,
////            ValidateIssuerSigningKey = true,
////            IssuerSigningKey = signingKey,

////            RoleClaimType = ClaimTypes.Role,
////            NameClaimType = ClaimTypes.Name,

////            ClockSkew = TimeSpan.Zero
////        };
////    });

////builder.Services.AddAuthorization();

////// Build application
////var app = builder.Build();

////// Temporary Admin Account Seeding
////using (var scope = app.Services.CreateScope())
////{
////    var configuration = scope.ServiceProvider
////        .GetRequiredService<IConfiguration>();

////    var adminName = configuration["Admin:Name"];
////    var adminEmail = configuration["Admin:Email"];
////    var adminPassword = configuration["Admin:Password"];

////    if (!string.IsNullOrWhiteSpace(adminName) &&
////        !string.IsNullOrWhiteSpace(adminEmail) &&
////        !string.IsNullOrWhiteSpace(adminPassword))
////    {
////        var userRepository = scope.ServiceProvider
////            .GetRequiredService<IUserRepository>();

////        var passwordHashService = scope.ServiceProvider
////            .GetRequiredService<IPasswordHashService>();

////        var normalizedEmail = adminEmail.Trim().ToLowerInvariant();

////        var existingAdmin = await userRepository
////            .GetByEmailAsync(normalizedEmail);

////        if (existingAdmin == null)
////        {
////            var admin = new User
////            {
////                Name = adminName.Trim(),
////                Email = normalizedEmail,
////                PasswordHash = passwordHashService
////                    .HashPassword(adminPassword),
////                Role = "Admin",
////                IsActive = true
////            };

////            await userRepository.CreateAsync(admin);

////            Console.WriteLine("Admin account created successfully.");
////        }
////        else
////        {
////            Console.WriteLine("Admin account already exists.");
////        }
////    }
////}

////app.UseCors("AllowAngular");

////if (app.Environment.IsDevelopment())
////{
////    app.MapOpenApi();
////    app.MapScalarApiReference();

////    app.UseSwaggerUI(options =>
////    {
////        options.SwaggerEndpoint("/openapi/v1.json", "ECommerce API V1");
////        options.RoutePrefix = "swagger";
////    });
////}

//////app.UseHttpsRedirection();

////app.UseAuthentication();
////app.UseAuthorization();

////app.MapControllers();

////app.Run();    



//using ECommerce.Domain.Entities;
//using ECommerce.Infrastructure.Data;
//using ECommerce.Infrastructure.Authentication;
//using ECommerce.Infrastructure.Security;
//using ECommerce.Infrastructure.Repositories;
//using ECommerce.Application.Interfaces.Repositories;
//using ECommerce.Application.Interfaces.Services;
//using ECommerce.Application.Services;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.IdentityModel.Tokens;
//using System.Security.Claims;
//using System.Text;
//using Scalar.AspNetCore;

//var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddControllers();

//// OpenAPI
//builder.Services.AddOpenApi();

//// Database
//builder.Services.AddDbContext<AppDbContext>(options =>
//    options.UseSqlServer(
//        builder.Configuration.GetConnectionString("DefaultConnection")));

//// CORS
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowAngular", policy =>
//    {
//        policy.AllowAnyOrigin()
//              .AllowAnyHeader()
//              .AllowAnyMethod();
//    });
//});

//// Repository registrations
//builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
//builder.Services.AddScoped<IProductRepository, ProductRepository>();
//builder.Services.AddScoped<IUserRepository, UserRepository>();
//builder.Services.AddScoped<IWishlistRepository, WishlistRepository>();
//builder.Services.AddScoped<ICartRepository, CartRepository>();
//builder.Services.AddScoped<IOrderRepository, OrderRepository>();
//builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();

//// Service registrations
//builder.Services.AddScoped<ICategoryService, CategoryService>();
//builder.Services.AddScoped<IProductService, ProductService>();
//builder.Services.AddScoped<IWishlistService, WishlistService>();
//builder.Services.AddScoped<ICartService, CartService>();
//builder.Services.AddScoped<IOrderService, OrderService>();
//builder.Services.AddScoped<IInventoryService, InventoryService>();

//builder.Services.AddScoped<IAuthService, AuthService>();
//builder.Services.AddScoped<IPasswordHashService, PasswordHashService>();
//builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

//// JWT Authentication
//var jwtKey = builder.Configuration["Jwt:Key"]
//    ?? throw new InvalidOperationException("JWT key is missing.");

//var signingKey = new SymmetricSecurityKey(
//    Convert.FromBase64String(jwtKey));

//builder.Services.AddAuthentication(
//    JwtBearerDefaults.AuthenticationScheme)
//    .AddJwtBearer(options =>
//    {
//        options.TokenValidationParameters = new TokenValidationParameters
//        {
//            ValidateIssuer = true,
//            ValidIssuer = builder.Configuration["Jwt:Issuer"],

//            ValidateAudience = true,
//            ValidAudience = builder.Configuration["Jwt:Audience"],

//            ValidateLifetime = true,
//            ValidateIssuerSigningKey = true,
//            IssuerSigningKey = signingKey,

//            RoleClaimType = ClaimTypes.Role,
//            NameClaimType = ClaimTypes.Name,

//            ClockSkew = TimeSpan.Zero
//        };
//    });

//builder.Services.AddAuthorization();

//// Build application
//var app = builder.Build();

//// Temporary Admin Account Seeding
//using (var scope = app.Services.CreateScope())
//{
//    var configuration = scope.ServiceProvider
//        .GetRequiredService<IConfiguration>();

//    var adminName = configuration["Admin:Name"];
//    var adminEmail = configuration["Admin:Email"];
//    var adminPassword = configuration["Admin:Password"];

//    if (!string.IsNullOrWhiteSpace(adminName) &&
//        !string.IsNullOrWhiteSpace(adminEmail) &&
//        !string.IsNullOrWhiteSpace(adminPassword))
//    {
//        var userRepository = scope.ServiceProvider
//            .GetRequiredService<IUserRepository>();

//        var passwordHashService = scope.ServiceProvider
//            .GetRequiredService<IPasswordHashService>();

//        var normalizedEmail = adminEmail.Trim().ToLowerInvariant();

//        var existingAdmin = await userRepository
//            .GetByEmailAsync(normalizedEmail);

//        if (existingAdmin == null)
//        {
//            var admin = new User
//            {
//                Name = adminName.Trim(),
//                Email = normalizedEmail,
//                PasswordHash = passwordHashService
//                    .HashPassword(adminPassword),
//                Role = "Admin",
//                IsActive = true
//            };

//            await userRepository.CreateAsync(admin);

//            Console.WriteLine("Admin account created successfully.");
//        }
//        else
//        {
//            Console.WriteLine("Admin account already exists.");
//        }
//    }
//}

//app.UseCors("AllowAngular");

//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//    app.MapScalarApiReference();

//    app.UseSwaggerUI(options =>
//    {
//        options.SwaggerEndpoint("/openapi/v1.json", "ECommerce API V1");
//        options.RoutePrefix = "swagger";
//    });
//}

////app.UseHttpsRedirection();

//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllers();

//app.Run();   




using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using ECommerce.Infrastructure.Authentication;
using ECommerce.Infrastructure.Security;
using ECommerce.Infrastructure.Repositories;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Interfaces.Services;
using ECommerce.Application.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();

// OpenAPI
builder.Services.AddOpenApi();

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
// Repository registrations
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IWishlistRepository, WishlistRepository>();
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();
builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();

// Service registrations
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IWishlistService, WishlistService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPasswordHashService, PasswordHashService>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

// JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT key is missing.");

var signingKey = new SymmetricSecurityKey(
    Convert.FromBase64String(jwtKey));

builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],

            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],

            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,

            RoleClaimType = ClaimTypes.Role,
            NameClaimType = ClaimTypes.Name,

            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// Build application
var app = builder.Build();
app.UseExceptionHandler(); 

var logger = app.Services.GetRequiredService<ILogger<Program>>();

// Temporary Admin Account Seeding
using (var scope = app.Services.CreateScope())
{
    var configuration = scope.ServiceProvider
        .GetRequiredService<IConfiguration>();

    var adminName = configuration["Admin:Name"];
    var adminEmail = configuration["Admin:Email"];
    var adminPassword = configuration["Admin:Password"];

    if (!string.IsNullOrWhiteSpace(adminName) &&
        !string.IsNullOrWhiteSpace(adminEmail) &&
        !string.IsNullOrWhiteSpace(adminPassword))
    {
        var userRepository = scope.ServiceProvider
            .GetRequiredService<IUserRepository>();

        var passwordHashService = scope.ServiceProvider
            .GetRequiredService<IPasswordHashService>();

        var normalizedEmail = adminEmail.Trim().ToLowerInvariant();

        var existingAdmin = await userRepository
            .GetByEmailAsync(normalizedEmail);

        if (existingAdmin == null)
        {
            var admin = new User
            {
                Name = adminName.Trim(),
                Email = normalizedEmail,
                PasswordHash = passwordHashService
                    .HashPassword(adminPassword),
                Role = "Admin",
                IsActive = true
            };

            await userRepository.CreateAsync(admin);

            // Console.WriteLine("Admin account created successfully."); 
            logger.LogInformation("Admin account created successfully.");
        }
        else
        {
            // Console.WriteLine("Admin account already exists.");
            logger.LogWarning("Admin account already exists.");
        }
    }
}

app.UseCors("AllowAngular");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "ECommerce API V1");
        options.RoutePrefix = "swagger";
    });
}

//app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }



