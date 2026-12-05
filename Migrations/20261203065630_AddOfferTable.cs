using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Web.Tailor.Migrations
{
    /// <inheritdoc />
    public partial class AddOfferTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tbl_Offer",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UrgentRequestId = table.Column<int>(type: "int", nullable: false),
                    TailorProfileId = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    EstimatedDelivery = table.Column<DateOnly>(type: "date", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Offer", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tbl_Offer_tbl_TailorProfile_TailorProfileId",
                        column: x => x.TailorProfileId,
                        principalTable: "tbl_TailorProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_Offer_tbl_UrgentRequest_UrgentRequestId",
                        column: x => x.UrgentRequestId,
                        principalTable: "tbl_UrgentRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Offer_TailorProfileId",
                table: "tbl_Offer",
                column: "TailorProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Offer_UrgentRequestId_TailorProfileId",
                table: "tbl_Offer",
                columns: new[] { "UrgentRequestId", "TailorProfileId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tbl_Offer");
        }
    }
}
