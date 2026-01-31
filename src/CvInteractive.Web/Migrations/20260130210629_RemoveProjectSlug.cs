using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CvInteractive.Web.Migrations
{
    /// <inheritdoc />
    public partial class RemoveProjectSlug : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_projects_slug",
                table: "projects");

            migrationBuilder.DropColumn(
                name: "slug",
                table: "projects");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "slug",
                table: "projects",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_projects_slug",
                table: "projects",
                column: "slug",
                unique: true);
        }
    }
}
