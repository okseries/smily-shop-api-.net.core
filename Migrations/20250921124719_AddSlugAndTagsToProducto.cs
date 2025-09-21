using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace tienda_linea.Migrations
{
    /// <inheritdoc />
    public partial class AddSlugAndTagsToProducto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Productos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Tags",
                table: "Productos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "Tags",
                table: "Productos");
        }
    }
}
