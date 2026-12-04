using AsesoriasAPI.Data;
using AsesoriasAPI.Repositories;
using AsesoriasAPI.Services;
using AsesoriasCore.Validators;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// 1. Corregido para que coincida con el appsettings.json
var connectionString = builder.Configuration.GetConnectionString("conexion");

builder.Services.AddDbContext<PlataformaAsesoriasContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddScoped<AlumnoRepository>();
builder.Services.AddScoped<AsesoriaRepository>();
builder.Services.AddScoped<SolicitudRepository>();
builder.Services.AddScoped<RefreshTokenRepository>();


builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<AsesoriaService>();
builder.Services.AddScoped<SolicitudService>();

builder.Services.AddTransient<RegistroValidator>();
builder.Services.AddTransient<LoginValidator>();
builder.Services.AddTransient<AsesoriaCreateValidator>();
builder.Services.AddTransient<AsesoriaUpdateValidator>();
builder.Services.AddTransient<SolicitudCreateValidator>();

var jwt = builder.Configuration.GetSection("JwtSettings");
var key = Encoding.UTF8.GetBytes(jwt["SecretKey"]!);

builder.Services
.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(o => o.TokenValidationParameters = new()
{
    ValidateIssuer = true,
    ValidateAudience = true,
    ValidateLifetime = true,
    ValidateIssuerSigningKey = true,
    ValidIssuer = jwt["Issuer"],
    ValidAudience = jwt["Audience"],
    IssuerSigningKey = new SymmetricSecurityKey(key),
    ClockSkew = TimeSpan.FromSeconds(0)
});

var app = builder.Build();

// 2. Se eliminó el EnsureCreated()

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();