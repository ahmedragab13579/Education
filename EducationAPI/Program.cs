using Application.Auth.Commands.RegisterUser;
using Application.Auth.Interfaces;
using Application.Common.Behaviors;
using Application.Services.Interfaces;
using Application.Services.Settings;
using Domain.Entities;
using FluentValidation;
using Infrastructure.Authentication;
using Infrastructure.Authentication.Settings;
using Infrastructure.Middlewares;
using Infrastructure.Persistence;
using Infrastructure.Services.Implementation;
using Infrastructure.Services.Implementation.Cloudinary;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// 1. Controllers & Options
builder.Services.AddControllers();

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(JwtSettings.SectionName));
builder.Services.Configure<CloudinarySettings>(builder.Configuration.GetSection("CloudinarySettings"));

// OpenAPI / Swagger Generation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Education Platform API",
        Version = "v1",
        Description = "RESTful API documentation for the Online Learning & Education Platform (v1). Covers Authentication, Catalog, Shopping Cart, Orders/Checkout, and Course Enrollments.",
        Contact = new OpenApiContact
        {
            Name = "Education Platform Engineering",
            Email = "support@educationapi.com"
        }
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT Bearer token"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// 2. DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

// 3. ASP.NET Core Identity
builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// 4. JWT Authentication
var jwtSettings = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>();
var secretKey = !string.IsNullOrWhiteSpace(jwtSettings?.Secret) 
    ? jwtSettings.Secret 
    : "Wi6-f9#Q8Ln_Wj6-f9#Q8Ln_Wj6-f9#Q8Ln_Wj6-f9#Q8Ln_Wj6-f9#Q8Ln_Wj";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings?.Issuer ?? "education-app",
        ValidAudience = jwtSettings?.Audience ?? "education-app",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
    };
});

// 5. Rate Limiting Policy
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;
    options.AddFixedWindowLimiter("auth-policy", opt =>
    {
        opt.PermitLimit = builder.Environment.IsEnvironment("Testing") ? 100000 : 5;
        opt.Window = TimeSpan.FromMinutes(1);
        opt.QueueLimit = 0;
    });
});

// 6. MediatR & FluentValidation Pipeline
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(RegisterUserCommand).Assembly));
builder.Services.AddValidatorsFromAssembly(typeof(RegisterUserCommandValidator).Assembly);
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationPipelineBehavior<,>));

// 7. Application & Infrastructure Services
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IJwtProvider, JwtProvider>();
builder.Services.AddScoped<ICurrentUserServices, CurrentUserService>();
builder.Services.AddScoped<ICloudinaryService, CloudinaryService>();
builder.Services.AddScoped<IEmailService, EmailService>();

var app = builder.Build();

//// Seed Roles, Courses, and Users
//using (var scope = app.Services.CreateScope())
//{
//    try
//    {
//        await DbInitializer.SeedRolesAsync(scope.ServiceProvider);
//        await DbInitializer.SeedCoursesAsync(scope.ServiceProvider);
//        await DbInitializer.SeedUsersAsync(scope.ServiceProvider);
//    }
//    catch
//    {
//        // Seeding will run during DB migration startup
//    }
//}

app.UseMiddleware<ExceptionHandlingMiddleware>();

// Enable Swagger / OpenAPI endpoint dynamically at /api/v1/docs.json
app.UseSwagger(c =>
{
    c.RouteTemplate = "api/{documentName}/docs.json";
    c.PreSerializeFilters.Add((swagger, httpReq) =>
    {
        swagger.Servers = new List<OpenApiServer>
        {
            new OpenApiServer
            {
                Url = "https://localhost:7123",
                Description = "Local Development Server (HTTPS)"
            },
            new OpenApiServer
            {
                Url = "http://localhost:5123",
                Description = "Local Development Server (HTTP)"
            }
        };
    });
});

app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/api/v1/docs.json", "Education API v1");
    c.RoutePrefix = "swagger";
});

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }