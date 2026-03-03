using IotBackend;
using IotBackend.Application.Services;
using IotBackend.Infrastructure.Data;
using IotBackend.Infrastructure.Mqtt;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<SensorService>();

builder.Services.AddHostedService<MqttWorker>();

var host = builder.Build();
host.Run();