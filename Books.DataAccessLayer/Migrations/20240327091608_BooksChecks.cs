using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Books.DataAccessLayer.Migrations
{
    public partial class BooksChecks : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BooksChecks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookId = table.Column<int>(type: "int", nullable: false),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CheckedInDate = table.Column<int>(type: "int", nullable: false),
                    ExpectedCheckoutDate = table.Column<int>(type: "int", nullable: false),
                    ActualCheckoutDate = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BooksChecks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BooksChecks_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BooksChecks_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "BookId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BooksChecks_ApplicationUserId",
                table: "BooksChecks",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_BooksChecks_BookId",
                table: "BooksChecks",
                column: "BookId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BooksChecks");
        }
    }
}
