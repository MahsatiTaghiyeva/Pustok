using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PustokMvcApp.Migrations
{
    /// <inheritdoc />
    public partial class CascadeCommentsOnUserDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookComments_AspNetUsers_UserId",
                table: "BookComments");

            migrationBuilder.AddForeignKey(
                name: "FK_BookComments_AspNetUsers_UserId",
                table: "BookComments",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookComments_AspNetUsers_UserId",
                table: "BookComments");

            migrationBuilder.AddForeignKey(
                name: "FK_BookComments_AspNetUsers_UserId",
                table: "BookComments",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
