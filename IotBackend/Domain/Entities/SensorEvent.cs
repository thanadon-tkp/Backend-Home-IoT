namespace IotBackend.Domain.Entities;

public class SensorEvent
{
    public Guid Id { get; set; }

    public string DeviceId { get; set; } = default!;

    public string SensorType { get; set; } = default!;

    public string Value { get; set; } = default!; // JSON

    public string Unit { get; set; } = default!;

    public DateTime OccurredAt { get; set; }

    public DateTime CreatedAt { get; set; }
}