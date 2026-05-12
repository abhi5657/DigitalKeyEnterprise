using DigitalKeyEnterprise.Services.Interfaces;
using DigitalKeyEnterprise.Services.Implementations;
using DigitalKeyEnterprise.Data;
using DigitalKeyEnterprise.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IDeviceStore, DeviceStore>();
builder.Services.AddSingleton<IReservationStore, ReservationStore>();
builder.Services.AddSingleton<IKeyStore, KeyStore>();

builder.Services.AddScoped<IKeyManagerService, KeyManagerService>();
builder.Services.AddScoped<IDeviceManagerService, DeviceManagerService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseMiddleware<ExceptionMiddleware>();

app.MapControllers();

app.Run();
