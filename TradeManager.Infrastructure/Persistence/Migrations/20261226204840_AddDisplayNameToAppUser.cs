using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradeManager.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDisplayNameToAppUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DisplyName",
                table: "AspNetUsers",
                newName: "DisplayName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DisplayName",
                table: "AspNetUsers",
                newName: "DisplyName");
        }
    }
}
