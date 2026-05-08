using System.Text;
using MesterX.Application.Services;
using MesterX.Application.Services.Mall;
using MesterX.Application.Services.Phase2;
using MesterX.Application.Services.Phase3;
using MesterX.Application.Services.Phase4;
using MesterX.Application.Services.Phase5;
using MesterX.Hubs;
using MesterX.Infrastructure.BackgroundJobs;
using MesterX.Infrastructure.Data;
using MesterX.Domain.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

// ─── DATABASE ─────────────────────────────────────────────────────────────
builder.Services.AddDbContext<MesterXDbContext>(opt =>
    opt.UseNpgsql(config.GetConnectionString("DefaultConnection") ?? "Host=localhost;Database=mallx;Username=postgres;Password=postgres"));

// ─── REDIS ────────────────────────────────────────────────────────────────
var redisConn = config.GetConnectionString("Redis") ?? "localhost:6379";
builder.Services.AddSingleton<ICacheService, MesterX.Infrastructure.Caching.RedisCacheService>();

// SignalR
builder.Services.AddSignalR();

// ─── JWT AUTH ─────────────────────────────────────────────────────────────
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Secret"] ?? "a-very-long-secret-key-for-development-purposes-only"))
        };
    });

builder.Services.AddAuthorization();

// ─── SERVICES ─────────────────────────────────────────────────────────────
builder.Services.AddScoped<IMallCustomerAuthService, MallCustomerAuthService>();
builder.Services.AddScoped<CartService>();
builder.Services.AddScoped<MallOrderService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<MesterX.Domain.Interfaces.ILoyaltyService, MesterX.Application.Services.Phase4.LoyaltyService>();
builder.Services.AddScoped<IHubNotifier, HubNotifier>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<OrderTrackingHub>("/hubs/order-tracking");

app.Run();
