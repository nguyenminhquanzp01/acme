using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ACME.Migrations
{
    /// <inheritdoc />
    public partial class addminorfix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IdentifierId",
                table: "Authorizations",
                type: "varchar(255)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Authorizations_IdentifierId",
                table: "Authorizations",
                column: "IdentifierId");

            migrationBuilder.AddForeignKey(
                name: "FK_Authorizations_Identifiers_IdentifierId",
                table: "Authorizations",
                column: "IdentifierId",
                principalTable: "Identifiers",
                principalColumn: "IdentifierId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Authorizations_Identifiers_IdentifierId",
                table: "Authorizations");

            migrationBuilder.DropIndex(
                name: "IX_Authorizations_IdentifierId",
                table: "Authorizations");

            migrationBuilder.DropColumn(
                name: "IdentifierId",
                table: "Authorizations");
        }
    }
}
