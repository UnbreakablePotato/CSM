using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace csm.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddLadderTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Ladders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Server = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    Tier = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    Queue = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    FetchedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ladders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LadderEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LadderId = table.Column<int>(type: "int", nullable: false),
                    GameName = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    TagLine = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true),
                    Puuid = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LeaguePoints = table.Column<int>(type: "int", nullable: false),
                    Wins = table.Column<int>(type: "int", nullable: false),
                    Losses = table.Column<int>(type: "int", nullable: false),
                    HotStreak = table.Column<bool>(type: "bit", nullable: false),
                    Veteran = table.Column<bool>(type: "bit", nullable: false),
                    FreshBlood = table.Column<bool>(type: "bit", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    ProfileIconId = table.Column<int>(type: "int", nullable: false),
                    FetchedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LadderEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LadderEntries_Ladders_LadderId",
                        column: x => x.LadderId,
                        principalTable: "Ladders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LadderEntries_LadderId_LeaguePoints",
                table: "LadderEntries",
                columns: new[] { "LadderId", "LeaguePoints" });

            migrationBuilder.CreateIndex(
                name: "IX_Ladders_FetchedAt",
                table: "Ladders",
                column: "FetchedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Ladders_Server_FetchedAt",
                table: "Ladders",
                columns: new[] { "Server", "FetchedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LadderEntries");

            migrationBuilder.DropTable(
                name: "Ladders");
        }
    }
}
