using IotBackend.Domain.Entities;
using IotBackend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace IotBackend.Application.Services;

public class SensorService
{
    private readonly AppDbContext _db;
    private readonly ILogger<SensorService> _logger;

    public SensorService(AppDbContext db, ILogger<SensorService> logger)
    {
        _db = db;
        _logger = logger;
    }

    // public async Task SaveAsync(SensorData data, CancellationToken cancellationToken)
    // {
    //     _db.SensorData.Add(data);
    //     await _db.SaveChangesAsync(cancellationToken);
    //
    //     _logger.LogInformation("Sensor data saved to database.");
    // }
}