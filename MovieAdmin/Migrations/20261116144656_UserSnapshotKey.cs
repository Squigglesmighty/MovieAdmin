using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovieAdmin.Migrations
{
    /// <inheritdoc />
    public partial class UserSnapshotKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_UserSnapshot",
                table: "UserSnapshot");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "UserSnapshot");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "UserSnapshot",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserSnapshot",
                table: "UserSnapshot",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_UserSnapshot",
                table: "UserSnapshot");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "UserSnapshot");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "UserSnapshot",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserSnapshot",
                table: "UserSnapshot",
                column: "Id");
        }
    }
}
