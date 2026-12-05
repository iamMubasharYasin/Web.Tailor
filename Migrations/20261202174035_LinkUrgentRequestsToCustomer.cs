using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Web.Tailor.Migrations
{
    /// <inheritdoc />
    public partial class LinkUrgentRequestsToCustomer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CustomerId",
                table: "tbl_UrgentRequest",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_tbl_UrgentRequest_CustomerId",
                table: "tbl_UrgentRequest",
                column: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_UrgentRequest_AspNetUsers_CustomerId",
                table: "tbl_UrgentRequest",
                column: "CustomerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tbl_UrgentRequest_AspNetUsers_CustomerId",
                table: "tbl_UrgentRequest");

            migrationBuilder.DropIndex(
                name: "IX_tbl_UrgentRequest_CustomerId",
                table: "tbl_UrgentRequest");

            migrationBuilder.DropColumn(
                name: "CustomerId",
                table: "tbl_UrgentRequest");
        }
    }
}
