using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CvInteractive.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddApiKeyToLlmConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApiKey",
                table: "llm_configurations",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApiKey",
                table: "llm_configurations");
        }
    }
}
