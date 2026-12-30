using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MOM.Migrations;

/// <inheritdoc />
public partial class _20261230180343_Link_Contribution_Account_Id : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "Account",
            table: "Contributions",
            newName: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_Contributions_AccountId",
            table: "Contributions",
            column: "AccountId");

        migrationBuilder.AddForeignKey(
            name: "FK_Contributions_ContributionAccounts_AccountId",
            table: "Contributions",
            column: "AccountId",
            principalTable: "ContributionAccounts",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Contributions_ContributionAccounts_AccountId",
            table: "Contributions");

        migrationBuilder.DropIndex(
            name: "IX_Contributions_AccountId",
            table: "Contributions");

        migrationBuilder.RenameColumn(
            name: "AccountId",
            table: "Contributions",
            newName: "Account");
    }
}
