using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TicketSystem.Data.Migrations
{
    /// <inheritdoc />
    public partial class TicketCategoryDepartmentRelation_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_TicketCategories_CategoryId",
                table: "Tickets");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "TicketCategories",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "TicketCategories",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TicketCategories_DepartmentId",
                table: "TicketCategories",
                column: "DepartmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_TicketCategories_Departments_DepartmentId",
                table: "TicketCategories",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_TicketCategories_CategoryId",
                table: "Tickets",
                column: "CategoryId",
                principalTable: "TicketCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TicketCategories_Departments_DepartmentId",
                table: "TicketCategories");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_TicketCategories_CategoryId",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_TicketCategories_DepartmentId",
                table: "TicketCategories");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "TicketCategories");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "TicketCategories",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_TicketCategories_CategoryId",
                table: "Tickets",
                column: "CategoryId",
                principalTable: "TicketCategories",
                principalColumn: "Id");
        }
    }
}
