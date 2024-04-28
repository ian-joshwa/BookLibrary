using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Books.DataAccessLayer.Migrations
{
    public partial class BooksChanged : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "Books");

            migrationBuilder.RenameColumn(
                name: "CoverPrice",
                table: "Books",
                newName: "BookQuantity");

            migrationBuilder.AddColumn<string>(
                name: "Author",
                table: "Books",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Author",
                table: "Books");

            migrationBuilder.RenameColumn(
                name: "BookQuantity",
                table: "Books",
                newName: "CoverPrice");

            migrationBuilder.AddColumn<bool>(
                name: "Status",
                table: "Books",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
