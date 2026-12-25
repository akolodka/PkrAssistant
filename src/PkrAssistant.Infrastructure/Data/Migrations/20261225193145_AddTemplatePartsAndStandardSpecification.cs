using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PkrAssistant.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTemplatePartsAndStandardSpecification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "footer_template_parts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FileName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    FileContent = table.Column<byte[]>(type: "bytea", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_footer_template_parts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "header_template_parts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FileName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    FileContent = table.Column<byte[]>(type: "bytea", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_header_template_parts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "metrological_inspection_parts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FileName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    FileContent = table.Column<byte[]>(type: "bytea", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_metrological_inspection_parts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "neck_template_parts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FileName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    FileContent = table.Column<byte[]>(type: "bytea", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    MeasuringInstrumentId = table.Column<Guid>(type: "uuid", nullable: false),
                    HeaderTemplatePartId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_neck_template_parts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "preliminary_inspection_parts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FileName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    FileContent = table.Column<byte[]>(type: "bytea", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_preliminary_inspection_parts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "template_standard_specifications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    NeckTemplatePartId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitRankCombinationId = table.Column<Guid>(type: "uuid", nullable: false),
                    PreferredStandardId = table.Column<Guid>(type: "uuid", nullable: true),
                    OrderIndex = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_template_standard_specifications", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "footer_template_parts");

            migrationBuilder.DropTable(
                name: "header_template_parts");

            migrationBuilder.DropTable(
                name: "metrological_inspection_parts");

            migrationBuilder.DropTable(
                name: "neck_template_parts");

            migrationBuilder.DropTable(
                name: "preliminary_inspection_parts");

            migrationBuilder.DropTable(
                name: "template_standard_specifications");
        }
    }
}
