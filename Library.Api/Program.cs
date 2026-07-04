using System.Text;
using Library.Api.Data;
using Library.Api.Data.Entities;
using Library.Api.Interfaces;
using Library.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(p =>
{
    var connect = builder.Configuration.GetConnectionString("DefaultConnection");
    p.UseNpgsql(connect);
});

builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IPasswordHasher<User>,  PasswordHasher<User>>();
builder.Services.AddScoped<IAuthService, AuthService>();


// jwt

var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new Exception("Нету");
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? throw new Exception("Нету");
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? throw new Exception("Нету");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(p =>
{
    p.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        ClockSkew = TimeSpan.Zero,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});


//cors

builder.Services.AddCors(p =>
{
    p.AddPolicy("AllowBlazor", e =>
    {
        e.AllowAnyOrigin();
        e.AllowAnyMethod();
        e.AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors("AllowBlazor");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();