using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Web.Tailor.Migrations
{
    /// <inheritdoc />
    public partial class AddMeasurementManagementSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tbl_CustomerMeasurementProfile",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TailorProfileId = table.Column<int>(type: "int", nullable: false),
                    CustomerId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ProfileName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GarmentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_CustomerMeasurementProfile", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tbl_CustomerMeasurementProfile_AspNetUsers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_CustomerMeasurementProfile_tbl_TailorProfile_TailorProfileId",
                        column: x => x.TailorProfileId,
                        principalTable: "tbl_TailorProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tbl_GarmentMeasurement",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderGarmentId = table.Column<int>(type: "int", nullable: false),
                    MeasurementName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MeasurementValue = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_GarmentMeasurement", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tbl_GarmentMeasurement_tbl_OrderGarment_OrderGarmentId",
                        column: x => x.OrderGarmentId,
                        principalTable: "tbl_OrderGarment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tbl_MeasurementTemplate",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TailorProfileId = table.Column<int>(type: "int", nullable: true),
                    TemplateName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GarmentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsSystemTemplate = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_MeasurementTemplate", x => x.Id);
                    table.CheckConstraint("CK_MeasurementTemplate_Ownership", "([IsSystemTemplate] = 1 AND [TailorProfileId] IS NULL)\r\n        OR\r\n        ([IsSystemTemplate] = 0 AND [TailorProfileId] IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_tbl_MeasurementTemplate_tbl_TailorProfile_TailorProfileId",
                        column: x => x.TailorProfileId,
                        principalTable: "tbl_TailorProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tbl_CustomerMeasurementValue",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerMeasurementProfileId = table.Column<int>(type: "int", nullable: false),
                    MeasurementName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MeasurementValue = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_CustomerMeasurementValue", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tbl_CustomerMeasurementValue_tbl_CustomerMeasurementProfile_CustomerMeasurementProfileId",
                        column: x => x.CustomerMeasurementProfileId,
                        principalTable: "tbl_CustomerMeasurementProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tbl_MeasurementTemplateField",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MeasurementTemplateId = table.Column<int>(type: "int", nullable: false),
                    FieldName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_MeasurementTemplateField", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tbl_MeasurementTemplateField_tbl_MeasurementTemplate_MeasurementTemplateId",
                        column: x => x.MeasurementTemplateId,
                        principalTable: "tbl_MeasurementTemplate",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tbl_CustomerMeasurementProfile_CustomerId",
                table: "tbl_CustomerMeasurementProfile",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_CustomerMeasurementProfile_TailorProfileId_CustomerId_GarmentType",
                table: "tbl_CustomerMeasurementProfile",
                columns: new[] { "TailorProfileId", "CustomerId", "GarmentType" },
                unique: true,
                filter: "[CustomerId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_CustomerMeasurementValue_CustomerMeasurementProfileId_MeasurementName",
                table: "tbl_CustomerMeasurementValue",
                columns: new[] { "CustomerMeasurementProfileId", "MeasurementName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tbl_GarmentMeasurement_OrderGarmentId_MeasurementName",
                table: "tbl_GarmentMeasurement",
                columns: new[] { "OrderGarmentId", "MeasurementName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tbl_MeasurementTemplate_TailorProfileId",
                table: "tbl_MeasurementTemplate",
                column: "TailorProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_MeasurementTemplateField_MeasurementTemplateId_FieldName",
                table: "tbl_MeasurementTemplateField",
                columns: new[] { "MeasurementTemplateId", "FieldName" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tbl_CustomerMeasurementValue");

            migrationBuilder.DropTable(
                name: "tbl_GarmentMeasurement");

            migrationBuilder.DropTable(
                name: "tbl_MeasurementTemplateField");

            migrationBuilder.DropTable(
                name: "tbl_CustomerMeasurementProfile");

            migrationBuilder.DropTable(
                name: "tbl_MeasurementTemplate");
        }
    }
}
