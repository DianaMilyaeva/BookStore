using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookStore.Migrations;

/// <inheritdoc />
public partial class _20261217132036_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Authors",
            columns: table => new
            {
                AuthorID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                AuthorName = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Authors", x => x.AuthorID);
            });

        migrationBuilder.CreateTable(
            name: "Genres",
            columns: table => new
            {
                GenreID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                GenreName = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Genres", x => x.GenreID);
            });

        migrationBuilder.CreateTable(
            name: "Publishers",
            columns: table => new
            {
                PublisherID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PublisherName = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Publishers", x => x.PublisherID);
            });

        migrationBuilder.CreateTable(
            name: "Roles",
            columns: table => new
            {
                RoleID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RoleName = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Roles", x => x.RoleID);
            });

        migrationBuilder.CreateTable(
            name: "Books",
            columns: table => new
            {
                BookID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                PublisherID = table.Column<int>(type: "int", nullable: false),
                PublicationYear = table.Column<int>(type: "int", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                DateAdded = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Books", x => x.BookID);
                table.ForeignKey(
                    name: "FK_Books_Publishers_PublisherID",
                    column: x => x.PublisherID,
                    principalTable: "Publishers",
                    principalColumn: "PublisherID",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                UserID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                RoleID = table.Column<int>(type: "int", nullable: false),
                RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                AccountStatus = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.UserID);
                table.ForeignKey(
                    name: "FK_Users_Roles_RoleID",
                    column: x => x.RoleID,
                    principalTable: "Roles",
                    principalColumn: "RoleID",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "BookAuthors",
            columns: table => new
            {
                BookID = table.Column<int>(type: "int", nullable: false),
                AuthorID = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BookAuthors", x => new { x.BookID, x.AuthorID });
                table.ForeignKey(
                    name: "FK_BookAuthors_Authors_AuthorID",
                    column: x => x.AuthorID,
                    principalTable: "Authors",
                    principalColumn: "AuthorID",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_BookAuthors_Books_BookID",
                    column: x => x.BookID,
                    principalTable: "Books",
                    principalColumn: "BookID",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "BookGenres",
            columns: table => new
            {
                BookID = table.Column<int>(type: "int", nullable: false),
                GenreID = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BookGenres", x => new { x.BookID, x.GenreID });
                table.ForeignKey(
                    name: "FK_BookGenres_Books_BookID",
                    column: x => x.BookID,
                    principalTable: "Books",
                    principalColumn: "BookID",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_BookGenres_Genres_GenreID",
                    column: x => x.GenreID,
                    principalTable: "Genres",
                    principalColumn: "GenreID",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Orders",
            columns: table => new
            {
                OrderID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                UserID = table.Column<int>(type: "int", nullable: false),
                TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                OrderStatus = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Orders", x => x.OrderID);
                table.ForeignKey(
                    name: "FK_Orders_Users_UserID",
                    column: x => x.UserID,
                    principalTable: "Users",
                    principalColumn: "UserID",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ReadingAccesses",
            columns: table => new
            {
                AccessID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserID = table.Column<int>(type: "int", nullable: false),
                BookID = table.Column<int>(type: "int", nullable: false),
                AccessStatus = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ReadingAccesses", x => x.AccessID);
                table.ForeignKey(
                    name: "FK_ReadingAccesses_Books_BookID",
                    column: x => x.BookID,
                    principalTable: "Books",
                    principalColumn: "BookID",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ReadingAccesses_Users_UserID",
                    column: x => x.UserID,
                    principalTable: "Users",
                    principalColumn: "UserID",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Reviews",
            columns: table => new
            {
                ReviewID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserID = table.Column<int>(type: "int", nullable: false),
                BookID = table.Column<int>(type: "int", nullable: false),
                Rating = table.Column<int>(type: "int", nullable: false),
                ReviewText = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Reviews", x => x.ReviewID);
                table.ForeignKey(
                    name: "FK_Reviews_Books_BookID",
                    column: x => x.BookID,
                    principalTable: "Books",
                    principalColumn: "BookID",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Reviews_Users_UserID",
                    column: x => x.UserID,
                    principalTable: "Users",
                    principalColumn: "UserID",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "OrderItems",
            columns: table => new
            {
                OrderItemID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                OrderID = table.Column<int>(type: "int", nullable: false),
                BookID = table.Column<int>(type: "int", nullable: false),
                PriceAtPurchase = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrderItems", x => x.OrderItemID);
                table.ForeignKey(
                    name: "FK_OrderItems_Books_BookID",
                    column: x => x.BookID,
                    principalTable: "Books",
                    principalColumn: "BookID",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_OrderItems_Orders_OrderID",
                    column: x => x.OrderID,
                    principalTable: "Orders",
                    principalColumn: "OrderID",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Payments",
            columns: table => new
            {
                PaymentID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                OrderID = table.Column<int>(type: "int", nullable: false),
                PaymentMethod = table.Column<string>(type: "nvarchar(max)", nullable: false),
                PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                PaymentStatus = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Payments", x => x.PaymentID);
                table.ForeignKey(
                    name: "FK_Payments_Orders_OrderID",
                    column: x => x.OrderID,
                    principalTable: "Orders",
                    principalColumn: "OrderID",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_BookAuthors_AuthorID",
            table: "BookAuthors",
            column: "AuthorID");

        migrationBuilder.CreateIndex(
            name: "IX_BookGenres_GenreID",
            table: "BookGenres",
            column: "GenreID");

        migrationBuilder.CreateIndex(
            name: "IX_Books_PublisherID",
            table: "Books",
            column: "PublisherID");

        migrationBuilder.CreateIndex(
            name: "IX_OrderItems_BookID",
            table: "OrderItems",
            column: "BookID");

        migrationBuilder.CreateIndex(
            name: "IX_OrderItems_OrderID",
            table: "OrderItems",
            column: "OrderID");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_UserID",
            table: "Orders",
            column: "UserID");

        migrationBuilder.CreateIndex(
            name: "IX_Payments_OrderID",
            table: "Payments",
            column: "OrderID");

        migrationBuilder.CreateIndex(
            name: "IX_ReadingAccesses_BookID",
            table: "ReadingAccesses",
            column: "BookID");

        migrationBuilder.CreateIndex(
            name: "IX_ReadingAccesses_UserID",
            table: "ReadingAccesses",
            column: "UserID");

        migrationBuilder.CreateIndex(
            name: "IX_Reviews_BookID",
            table: "Reviews",
            column: "BookID");

        migrationBuilder.CreateIndex(
            name: "IX_Reviews_UserID",
            table: "Reviews",
            column: "UserID");

        migrationBuilder.CreateIndex(
            name: "IX_Users_RoleID",
            table: "Users",
            column: "RoleID");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "BookAuthors");

        migrationBuilder.DropTable(
            name: "BookGenres");

        migrationBuilder.DropTable(
            name: "OrderItems");

        migrationBuilder.DropTable(
            name: "Payments");

        migrationBuilder.DropTable(
            name: "ReadingAccesses");

        migrationBuilder.DropTable(
            name: "Reviews");

        migrationBuilder.DropTable(
            name: "Authors");

        migrationBuilder.DropTable(
            name: "Genres");

        migrationBuilder.DropTable(
            name: "Orders");

        migrationBuilder.DropTable(
            name: "Books");

        migrationBuilder.DropTable(
            name: "Users");

        migrationBuilder.DropTable(
            name: "Publishers");

        migrationBuilder.DropTable(
            name: "Roles");
    }
}
