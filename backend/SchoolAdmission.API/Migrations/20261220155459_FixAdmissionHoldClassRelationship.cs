using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolAdmission.API.Migrations
{
    /// <inheritdoc />
    public partial class FixAdmissionHoldClassRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdmissionHolds_SchoolClasses_SchoolClassId",
                table: "AdmissionHolds");

            migrationBuilder.DropIndex(
                name: "IX_AdmissionHolds_SchoolClassId",
                table: "AdmissionHolds");

            migrationBuilder.DropColumn(
                name: "SchoolClassId",
                table: "AdmissionHolds");

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionHolds_ClassId",
                table: "AdmissionHolds",
                column: "ClassId");

            migrationBuilder.AddForeignKey(
                name: "FK_AdmissionHolds_SchoolClasses_ClassId",
                table: "AdmissionHolds",
                column: "ClassId",
                principalTable: "SchoolClasses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdmissionHolds_SchoolClasses_ClassId",
                table: "AdmissionHolds");

            migrationBuilder.DropIndex(
                name: "IX_AdmissionHolds_ClassId",
                table: "AdmissionHolds");

            migrationBuilder.AddColumn<Guid>(
                name: "SchoolClassId",
                table: "AdmissionHolds",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionHolds_SchoolClassId",
                table: "AdmissionHolds",
                column: "SchoolClassId");

            migrationBuilder.AddForeignKey(
                name: "FK_AdmissionHolds_SchoolClasses_SchoolClassId",
                table: "AdmissionHolds",
                column: "SchoolClassId",
                principalTable: "SchoolClasses",
                principalColumn: "Id");
        }
    }
}
