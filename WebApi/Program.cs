using Infrastructure;
using Application.Interfaces;
using Infrastructure.Repositories;
using Application.Sifarnici.Queries;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<FakturisanjeContext>();
builder.Services.AddScoped<ISifarniciRepository, SifarniciRepository>();
builder.Services.AddScoped<IIzvestajRepository, IzvestajEfSelectRepository>();
//builder.Services.AddScoped<IIzvestajRepository, IzvestajDapperRepository>();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<GetValuteQuery>());

var app = builder.Build();

using(var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<FakturisanjeContext>();
    PocetniPodaci.Napuni(context);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


app.MapControllers();
app.Run();

