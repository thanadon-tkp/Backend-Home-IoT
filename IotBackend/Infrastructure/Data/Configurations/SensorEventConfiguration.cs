using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IotBackend.Domain.Entities;

namespace IotBackend.Infrastructure.Data.Configurations;

public class SensorEventConfiguration : IEntityTypeConfiguration<SensorEvent>
{
    public void Configure(EntityTypeBuilder<SensorEvent> builder)
    {
        builder.ToTable("sensor_event");

        builder.HasKey(x => x.Id).HasName("id");
        
        builder.Property(x => x.DeviceId).HasColumnName("device_id").IsRequired();
        
        builder.Property(x => x.SensorType).HasColumnName("sensor_type").IsRequired();

        builder.Property(x => x.Value).HasColumnName("value").HasColumnType("jsonb").IsRequired();
        
        builder.Property(x => x.Unit).HasColumnName("unit").IsRequired();
        
        builder.Property(x => x.OccurredAt).HasColumnName("occurred_at").IsRequired();

        builder.HasIndex(x => x.CreatedAt);
    }
}