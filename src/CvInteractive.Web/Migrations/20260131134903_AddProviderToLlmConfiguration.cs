using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CvInteractive.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddProviderToLlmConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Provider",
                table: "llm_configurations",
                type: "text",
                nullable: false,
                defaultValue: "groq");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Provider",
                table: "llm_configurations");
        }
    }
}
