using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnkelBummel.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTokenKind : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Kind",
                table: "PublishTokens",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Kind",
                table: "PublishTokens");
        }
    }
}
