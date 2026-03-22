using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Xpertus.TallerEF.API.Migrations
{
    /// <inheritdoc />
    public partial class AddDniColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Dni",
                table: "Alumnos",
                type: "character varying(9)",
                maxLength: 9,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Dni",
                table: "Alumnos");
        }
    }
}
