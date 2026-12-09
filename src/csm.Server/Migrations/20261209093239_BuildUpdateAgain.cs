using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace csm.Server.Migrations
{
    /// <inheritdoc />
    public partial class BuildUpdateAgain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Builds_ChampionId_Tier_Position_Item0_Item1_Item2_Spell1_Spell2_PrimaryStyle_Perk1_Perk2_Perk3_Perk4_SecondaryStyle_SubPerk1~",
                table: "Builds");

            migrationBuilder.CreateIndex(
                name: "IX_Builds_ChampionId_Tier_Position_Item0_Item1_Item2_Item3_Item4_Item5_Item6_Spell1_Spell2_PrimaryStyle_Perk1_Perk2_Perk3_Perk4~",
                table: "Builds",
                columns: new[] { "ChampionId", "Tier", "Position", "Item0", "Item1", "Item2", "Item3", "Item4", "Item5", "Item6", "Spell1", "Spell2", "PrimaryStyle", "Perk1", "Perk2", "Perk3", "Perk4", "SecondaryStyle", "SubPerk1", "SubPerk2", "Defense", "Flex", "Offense" },
                unique: true,
                filter: "[Tier] IS NOT NULL AND [Position] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Builds_ChampionId_Tier_Position_Item0_Item1_Item2_Item3_Item4_Item5_Item6_Spell1_Spell2_PrimaryStyle_Perk1_Perk2_Perk3_Perk4~",
                table: "Builds");

            migrationBuilder.CreateIndex(
                name: "IX_Builds_ChampionId_Tier_Position_Item0_Item1_Item2_Spell1_Spell2_PrimaryStyle_Perk1_Perk2_Perk3_Perk4_SecondaryStyle_SubPerk1~",
                table: "Builds",
                columns: new[] { "ChampionId", "Tier", "Position", "Item0", "Item1", "Item2", "Spell1", "Spell2", "PrimaryStyle", "Perk1", "Perk2", "Perk3", "Perk4", "SecondaryStyle", "SubPerk1", "SubPerk2", "Defense", "Flex", "Offense" },
                unique: true,
                filter: "[Tier] IS NOT NULL AND [Position] IS NOT NULL");
        }
    }
}
