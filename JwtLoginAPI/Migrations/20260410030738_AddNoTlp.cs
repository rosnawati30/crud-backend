using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JwtLoginAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddNoTlp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NoTlp",
                table: "Users",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NoTlp",
                table: "Users");
        }
    }
}
