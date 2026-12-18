using Application.Fakture.Commands;
using Application.Interfaces;
using Application.Sifarnici.Queries;
using Domain;
using FluentValidation;
using Infrastructure;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using WebApi;
using WebApi.ErrorHandling;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<FakturisanjeContext>();
builder.Services.AddScoped<ISifarniciRepository, SifarniciRepository>();
//builder.Services.AddScoped<IIzvestajRepository, IzvestajEfIncludeRepository>();
builder.Services.AddScoped<IIzvestajRepository, IzvestajEfSelectRepository>();
//builder.Services.AddScoped<IIzvestajRepository, IzvestajDapperRepository>();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<GetValuteQuery>());
builder.Services.AddScoped<IFakturaRepository, FakturaRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateFakturaCommand>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddScoped<IJwtService, JwtTokenService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new()
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = false,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtTokenService.TajniKljuc))
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddIdentityCore<Korisnik>(c =>
{
    c.Password.RequireDigit = false;
    c.Password.RequireNonAlphanumeric = false;
    c.Password.RequireUppercase = false;
}).AddRoles<IdentityRole>()
  .AddEntityFrameworkStores<FakturisanjeContext>();
var app = builder.Build();

using(var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<FakturisanjeContext>();
    PocetniPodaci.Napuni(context);
    await IdentitySeeder.NapuniAsync(scope.ServiceProvider);
}
app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();
app.Run();

