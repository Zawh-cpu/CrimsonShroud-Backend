using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gateway.Migrations
{
    /// <inheritdoc />
    public partial class api_tokens : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Keys_ServerId",
                table: "Keys");

            migrationBuilder.AlterColumn<string>(
                name: "Ipv4Address",
                table: "LoginHistories",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(15)",
                oldMaxLength: 15,
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "ApiTokens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Token = table.Column<byte[]>(type: "bytea", maxLength: 64, nullable: false),
                    Rights = table.Column<decimal>(type: "numeric(20,0)", nullable: false),
                    Issued = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Expires = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsRevoked = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApiTokens", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Keys_ServerId_Protocol",
                table: "Keys",
                columns: new[] { "ServerId", "Protocol" });

            migrationBuilder.AddForeignKey(
                name: "FK_Keys_ProtocolsSettings_ServerId_Protocol",
                table: "Keys",
                columns: new[] { "ServerId", "Protocol" },
                principalTable: "ProtocolsSettings",
                principalColumns: new[] { "ServerId", "Protocol" },
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Keys_ProtocolsSettings_ServerId_Protocol",
                table: "Keys");

            migrationBuilder.DropTable(
                name: "ApiTokens");

            migrationBuilder.DropIndex(
                name: "IX_Keys_ServerId_Protocol",
                table: "Keys");

            migrationBuilder.AlterColumn<string>(
                name: "Ipv4Address",
                table: "LoginHistories",
                type: "character varying(15)",
                maxLength: 15,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(64)",
                oldMaxLength: 64,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Keys_ServerId",
                table: "Keys",
                column: "ServerId");
        }
    }
}
