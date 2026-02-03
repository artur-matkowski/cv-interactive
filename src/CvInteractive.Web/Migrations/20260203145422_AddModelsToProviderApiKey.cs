using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CvInteractive.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddModelsToProviderApiKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "models_fetched_at",
                table: "provider_api_keys",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "models_json",
                table: "provider_api_keys",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "models_fetched_at",
                table: "provider_api_keys");

            migrationBuilder.DropColumn(
                name: "models_json",
                table: "provider_api_keys");
        }
    }
}
