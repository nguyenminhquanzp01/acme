using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ACME.Migrations
{
    /// <inheritdoc />
    public partial class authorizationhasidentifier : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Authorizations_Identifiers_IdentifierId",
                table: "Authorizations");

            migrationBuilder.DropForeignKey(
                name: "FK_Identifiers_Orders_OrderId",
                table: "Identifiers");

            migrationBuilder.DropIndex(
                name: "IX_Authorizations_IdentifierId",
                table: "Authorizations");

            migrationBuilder.DropColumn(
                name: "IdentifierId",
                table: "Authorizations");

            migrationBuilder.DropColumn(
                name: "IdentifierType",
                table: "Authorizations");

            migrationBuilder.DropColumn(
                name: "IdentifierValue",
                table: "Authorizations");

            migrationBuilder.AlterColumn<string>(
                name: "OrderId",
                table: "Identifiers",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "AuthorizationId",
                table: "Identifiers",
                type: "varchar(255)",
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Identifiers_AuthorizationId",
                table: "Identifiers",
                column: "AuthorizationId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Identifiers_Authorizations_AuthorizationId",
                table: "Identifiers",
                column: "AuthorizationId",
                principalTable: "Authorizations",
                principalColumn: "AuthorizationId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Identifiers_Orders_OrderId",
                table: "Identifiers",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "OrderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Identifiers_Authorizations_AuthorizationId",
                table: "Identifiers");

            migrationBuilder.DropForeignKey(
                name: "FK_Identifiers_Orders_OrderId",
                table: "Identifiers");

            migrationBuilder.DropIndex(
                name: "IX_Identifiers_AuthorizationId",
                table: "Identifiers");

            migrationBuilder.DropColumn(
                name: "AuthorizationId",
                table: "Identifiers");

            migrationBuilder.UpdateData(
                table: "Identifiers",
                keyColumn: "OrderId",
                keyValue: null,
                column: "OrderId",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "OrderId",
                table: "Identifiers",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "IdentifierId",
                table: "Authorizations",
                type: "varchar(255)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "IdentifierType",
                table: "Authorizations",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "IdentifierValue",
                table: "Authorizations",
                type: "longtext",
                nullable: false)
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

            migrationBuilder.AddForeignKey(
                name: "FK_Identifiers_Orders_OrderId",
                table: "Identifiers",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "OrderId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
