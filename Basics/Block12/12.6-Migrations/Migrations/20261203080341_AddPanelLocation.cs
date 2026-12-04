using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Basics.Block12._12._6Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AddPanelLocation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "Panels",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Location",
                table: "Panels");
        }
    }
}
