using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MissionThrive.Arise.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddReferralPersonMobile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ReferralPersonMobile",
                table: "Registration",
                type: "varchar(20)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReferralPersonMobile",
                table: "Registration");
        }
    }
}
