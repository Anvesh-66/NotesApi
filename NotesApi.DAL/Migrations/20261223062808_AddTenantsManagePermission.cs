using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NotesApi.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddTenantsManagePermission : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[] { 7, "Create companies and their admins", "tenants.manage" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7);
        }
    }
}
