using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace csm.Server.Migrations
{
    /// <inheritdoc />
    public partial class BuildUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Builds_ChampionId_Position_Item0_Item1_Item2_Spell1_Spell2_PrimaryStyle_Perk1_Perk2_Perk3_Perk4_SecondaryStyle_SubPerk1_SubP~",
                table: "Builds");

            migrationBuilder.AlterColumn<string>(
                name: "Tier",
                table: "Builds",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Builds_ChampionId_Tier_Position_Item0_Item1_Item2_Spell1_Spell2_PrimaryStyle_Perk1_Perk2_Perk3_Perk4_SecondaryStyle_SubPerk1~",
                table: "Builds",
                columns: new[] { "ChampionId", "Tier", "Position", "Item0", "Item1", "Item2", "Spell1", "Spell2", "PrimaryStyle", "Perk1", "Perk2", "Perk3", "Perk4", "SecondaryStyle", "SubPerk1", "SubPerk2", "Defense", "Flex", "Offense" },
                unique: true,
                filter: "[Tier] IS NOT NULL AND [Position] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Builds_ChampionId_Tier_Position_Item0_Item1_Item2_Spell1_Spell2_PrimaryStyle_Perk1_Perk2_Perk3_Perk4_SecondaryStyle_SubPerk1~",
                table: "Builds");

            migrationBuilder.AlterColumn<string>(
                name: "Tier",
                table: "Builds",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Builds_ChampionId_Position_Item0_Item1_Item2_Spell1_Spell2_PrimaryStyle_Perk1_Perk2_Perk3_Perk4_SecondaryStyle_SubPerk1_SubP~",
                table: "Builds",
                columns: new[] { "ChampionId", "Position", "Item0", "Item1", "Item2", "Spell1", "Spell2", "PrimaryStyle", "Perk1", "Perk2", "Perk3", "Perk4", "SecondaryStyle", "SubPerk1", "SubPerk2", "Defense", "Flex", "Offense" },
                unique: true,
                filter: "[Position] IS NOT NULL");
        }
    }
}
