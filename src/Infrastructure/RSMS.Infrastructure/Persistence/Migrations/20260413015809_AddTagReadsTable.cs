using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RSMS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTagReadsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TagReads",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EPC = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ReaderId = table.Column<int>(type: "int", nullable: true),
                    TagId = table.Column<int>(type: "int", nullable: true),
                    ReaderSerialNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AntennaPort = table.Column<int>(type: "int", nullable: true),
                    RSSI = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    ScannedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TagReads", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TagReads_RfidReaders_ReaderId",
                        column: x => x.ReaderId,
                        principalTable: "RfidReaders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_TagReads_RfidTags_TagId",
                        column: x => x.TagId,
                        principalTable: "RfidTags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TagReads_EPC",
                table: "TagReads",
                column: "EPC");

            migrationBuilder.CreateIndex(
                name: "IX_TagReads_ReaderId",
                table: "TagReads",
                column: "ReaderId");

            migrationBuilder.CreateIndex(
                name: "IX_TagReads_ScannedAt",
                table: "TagReads",
                column: "ScannedAt");

            migrationBuilder.CreateIndex(
                name: "IX_TagReads_TagId",
                table: "TagReads",
                column: "TagId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TagReads");
        }
    }
}
