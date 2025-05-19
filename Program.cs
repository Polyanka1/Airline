using AirlineAPI.Repositories;
using AirlineAPI.Services;
using AirlineAPI.Interfaces.Repositories;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using AirlineAPI.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


// Добавление контроллеров
builder.Services.AddControllers();

//// Регистрация репозиториев
//builder.Services.AddSingleton<IAirportRepository, AirportRepositoryTest>();
//builder.Services.AddSingleton<IAirplaneRepository, AirplaneRepositoryTest>();
//builder.Services.AddSingleton<IFlightRepository, FlightRepositoryTest>();
//builder.Services.AddSingleton<IPassengerRepository, PassengerRepositoryTest>();
//builder.Services.AddSingleton<ITicketRepository, TicketRepositoryTest>();

builder.Services.AddScoped<IAirportRepository, AirportRepository>();
builder.Services.AddScoped<IAirplaneRepository, AirplaneRepository>();
builder.Services.AddScoped<IFlightRepository, FlightRepository>();
builder.Services.AddScoped<IPassengerRepository, PassengerRepository>();
builder.Services.AddScoped<ITicketRepository, TicketRepository>();


// Регистрация сервисов
     builder.Services.AddScoped<IAirplaneService, AirplaneService>();
builder.Services.AddScoped<IFlightService, FlightService>();
builder.Services.AddScoped<IPassengerService, PassengerService>();
builder.Services.AddScoped<ITicketService, TicketService>();

// Добавление Swagger (опционально)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Использование Swagger в разработке
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
