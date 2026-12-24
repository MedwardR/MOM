using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MOM.Migrations;

/// <inheritdoc />
public partial class _20261223162201_Add_Envelope_Number : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "EnvelopeNumber",
            table: "Households",
            type: "text",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "EnvelopeNumber",
            table: "Households");
    }
}
