using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MissionThrive.Arise.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Registration",
                columns: table => new
                {
                    RegistrationId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MobileNumber = table.Column<string>(type: "varchar(20)", nullable: false),
                    WhatsAppNumber = table.Column<string>(type: "varchar(20)", nullable: true),
                    EmailAddress = table.Column<string>(type: "varchar(250)", nullable: false),
                    Occupation = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    OccupationOther = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ReferralSource = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ReferralSourceOther = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ReferralPerson = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ConsentGiven = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Registration", x => x.RegistrationId);
                });

            migrationBuilder.CreateTable(
                name: "RegistrationEngagement",
                columns: table => new
                {
                    RegistrationEngagementId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RegistrationId = table.Column<long>(type: "bigint", nullable: false),
                    EngagementType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EngagementOther = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrationEngagement", x => x.RegistrationEngagementId);
                    table.ForeignKey(
                        name: "FK_RegistrationEngagement_Registration_RegistrationId",
                        column: x => x.RegistrationId,
                        principalTable: "Registration",
                        principalColumn: "RegistrationId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "UQ_Registration_EmailAddress",
                table: "Registration",
                column: "EmailAddress",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_Registration_MobileNumber",
                table: "Registration",
                column: "MobileNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationEngagement_RegistrationId",
                table: "RegistrationEngagement",
                column: "RegistrationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RegistrationEngagement");

            migrationBuilder.DropTable(
                name: "Registration");
        }
    }
}
