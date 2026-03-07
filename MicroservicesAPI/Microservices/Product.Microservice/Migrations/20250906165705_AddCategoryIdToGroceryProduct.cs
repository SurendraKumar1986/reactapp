using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Customer.Microservice.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryIdToGroceryProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "GroceryProducts",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "GroceryProducts");
        }
    }
}
