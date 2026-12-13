using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MYAkademi_IdentityEmailProject.Migrations
{
    /// <inheritdoc />
    public partial class AddTrashFlags : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsTrashedByReceiver",
                table: "Messages",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsTrashedBySender",
                table: "Messages",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsTrashedByReceiver",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "IsTrashedBySender",
                table: "Messages");
        }
    }
}
