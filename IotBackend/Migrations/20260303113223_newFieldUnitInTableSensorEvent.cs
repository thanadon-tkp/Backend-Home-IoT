using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IotBackend.Migrations
{
    /// <inheritdoc />
    public partial class newFieldUnitInTableSensorEvent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "unit",
                table: "sensor_event",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "unit",
                table: "sensor_event");
        }
    }
}
