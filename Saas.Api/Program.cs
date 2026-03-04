using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Models;
using Saas.Api.Middlewares;
using Saas.Application.Interfaces;
using Saas.Application.Services;
using Saas.Domain.Entities;
using Saas.Infrastructure.Data;
using Saas.Infrastructure.MultiTenancy;
using Saas.Infrastructure.Repositories;
using Stripe;
using System.Text;

var builder = WebApplication.CreateBuilder(args);


// ================= SERVICES =================

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<TenantProvider>();


// ---------- Database ----------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));


// ---------- Repository Layer ----------
builder.Services.AddScoped<IInvoiceRepository, InvoiceRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddScoped<ITenantRepository, TenantRepository>();
builder.Services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
builder.Services.AddScoped<IProcessedEventRepository, ProcessedEventRepository>();


// ---------- Services ----------
builder.Services.AddScoped<Saas.Application.Services.CustomerService>();
builder.Services.AddScoped<Saas.Application.Services.InvoiceService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<StripeService>();
builder.Services.AddScoped<SubscriptionService>();
// ================= JWT =================

var jwtKey =
    builder.Configuration["Jwt:Key"]
    ?? "SuperSecretKey123!";

builder.Services
.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters =
        new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            IssuerSigningKey =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey))
        };
});
// ================= Authprization Policies =================


builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("SuperAdminOnly", policy =>
        policy.RequireClaim("Role", "SuperAdmin"));

    options.AddPolicy("TenantAdminOrSuperAdmin", policy =>
        policy.RequireAssertion(context =>
            context.User.HasClaim("Role", "SuperAdmin") ||
            context.User.HasClaim("Role", "TenantAdmin")
        ));
});

// ================= Controllers =================

builder.Services.AddControllers();


// ================= Swagger =================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1",
        new OpenApiInfo
        {
            Title = "SaaS API",
            Version = "v1"
        });

    // JWT
    c.AddSecurityDefinition("Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header
        });

    c.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference =
                        new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                },
                Array.Empty<string>()
            }
        });

    // Tenant Header
    c.AddSecurityDefinition("X-Tenant-Id",
        new OpenApiSecurityScheme
        {
            Name = "X-Tenant-Id",
            Type = SecuritySchemeType.ApiKey,
            In = ParameterLocation.Header
        });
});


// ================= CORS =================

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactPolicy",
        policy =>
            policy.AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowAnyOrigin());
});


var app = builder.Build();


// ================= PIPELINE =================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();

app.UseRouting();

app.UseCors("ReactPolicy");

app.UseMiddleware<ExceptionMiddleware>();

// IMPORTANT ORDER
app.UseAuthentication();
app.UseMiddleware<TenantMiddleware>();
app.UseAuthorization();


// ================= DATABASE SEED =================

using (var scope = app.Services.CreateScope())
{
    var db =
        scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    await DbSeeder.SeedAsync(db);
}


// ================= ENDPOINTS =================

app.MapControllers();

app.Run();