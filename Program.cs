using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Web.Tailor.Services.Interfaces;
using WebTailor.Api.Data;
using WebTailor.Api.Entities;
using WebTailor.Api.Services;
using WebTailor.Api.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// ========================================
// Controllers and OpenAPI
// ========================================

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// ========================================
// Database Configuration
// ========================================

var connectionString = builder.Configuration
    .GetConnectionString("WebTailorDb")
    ?? throw new InvalidOperationException(
        "Connection string 'WebTailorDb' is missing.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// ========================================
// ASP.NET Core Identity
// ========================================

builder.Services
    .AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddAuthorization();

// ========================================
// Dependency Injection
// ========================================

builder.Services.AddScoped<
    ITailorService, TailorService>();

builder.Services.AddScoped<
    IOfferService, OfferService>();

builder.Services.AddScoped<
    IOrderService, OrderService>();

builder.Services.AddScoped<
    IMeasurementTemplateService,
    MeasurementTemplateService>();

builder.Services.AddScoped<
    ICustomerMeasurementService,
    CustomerMeasurementService>();

builder.Services.AddScoped<
    ILocalOrderService,
    LocalOrderService>();

builder.Services.AddScoped<
    IReviewService,
    ReviewService>();

builder.Services.AddScoped<
    ITailorDashboardService,
    TailorDashboardService>();

builder.Services.AddScoped<
    IInvoiceService,
    InvoiceService>();

// ========================================
// CORS Configuration
// ========================================

builder.Services.AddCors(options =>
{
    options.AddPolicy("WebTailorFrontend", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5500",
                "http://127.0.0.1:5500")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// ========================================
// Build Application
// ========================================

var app = builder.Build();

// ========================================
// OpenAPI and Scalar Configuration
// ========================================

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference();

    app.MapGet("/", () =>
        Results.Redirect("/scalar/v1"));
}

// ========================================
// Middleware Pipeline
// ========================================

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("WebTailorFrontend");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

// ========================================
// Role Seeding
// ========================================

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    foreach (var roleName in new[]
    {
        "Customer",
        "Tailor",
        "Admin"
    })
    {
        if (await roleManager.RoleExistsAsync(roleName))
        {
            continue;
        }

        var result = await roleManager.CreateAsync(
            new IdentityRole(roleName));

        if (!result.Succeeded)
        {
            var errors = string.Join("; ",
                result.Errors.Select(error =>
                    error.Description));

            throw new InvalidOperationException(
                $"Could not create role '{roleName}': {errors}");
        }
    }
}

// ========================================
// Admin Seeding
// ========================================

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<AppUser>>();

    await AdminSeeder.SeedAsync(
        userManager,
        app.Configuration);
}

// ========================================
// Measurement Template Seeding
// ========================================

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    await MeasurementTemplateSeeder.SeedAsync(db);
}

// ========================================
// Run Application
// ========================================

app.Run();