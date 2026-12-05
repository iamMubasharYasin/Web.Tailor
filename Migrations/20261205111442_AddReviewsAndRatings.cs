using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Web.Tailor.Migrations
{
    /// <inheritdoc />
    public partial class AddReviewsAndRatings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_MeasurementTemplate_Ownership",
                table: "tbl_MeasurementTemplate");

            migrationBuilder.CreateTable(
                name: "tbl_Review",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    CustomerId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TailorProfileId = table.Column<int>(type: "int", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Review", x => x.Id);
                    table.CheckConstraint("CK_Review_Rating", "[Rating] >= 1 AND [Rating] <= 5");
                    table.ForeignKey(
                        name: "FK_tbl_Review_AspNetUsers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_Review_tbl_Order_OrderId",
                        column: x => x.OrderId,
                        principalTable: "tbl_Order",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_Review_tbl_TailorProfile_TailorProfileId",
                        column: x => x.TailorProfileId,
                        principalTable: "tbl_TailorProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_MeasurementTemplate_Ownership",
                table: "tbl_MeasurementTemplate",
                sql: "([IsSystemTemplate] = 1\r\n                   AND [TailorProfileId] IS NULL)\r\n                  OR\r\n                  ([IsSystemTemplate] = 0\r\n                   AND [TailorProfileId] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Review_CustomerId",
                table: "tbl_Review",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Review_OrderId",
                table: "tbl_Review",
                column: "OrderId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Review_TailorProfileId",
                table: "tbl_Review",
                column: "TailorProfileId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tbl_Review");

            migrationBuilder.DropCheckConstraint(
                name: "CK_MeasurementTemplate_Ownership",
                table: "tbl_MeasurementTemplate");

            migrationBuilder.AddCheckConstraint(
                name: "CK_MeasurementTemplate_Ownership",
                table: "tbl_MeasurementTemplate",
                sql: "([IsSystemTemplate] = 1 AND [TailorProfileId] IS NULL)\r\n        OR\r\n        ([IsSystemTemplate] = 0 AND [TailorProfileId] IS NOT NULL)");
        }
    }
}
