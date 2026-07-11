using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitRoute.Migrations
{
    /// <inheritdoc />
    public partial class AddMedicalConditionsField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MedicalConditions",
                table: "Users",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MedicalConditions",
                table: "Users");
        }
    }
}
