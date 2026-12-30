using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Contexts.Migrations
{
    /// <inheritdoc />
    public partial class CleanupLegacyEmployeesAndAddConstraints : Migration
    {
        private static readonly string[] DepartmentStatusColumns =
            ["DepartmentId", "Status"];
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // На случай, если окружение не выполнило перенос данных
            // в MergeEmployeesIntoUsers и legacy-таблица осталась.
            migrationBuilder.Sql("DROP TABLE IF EXISTS \"Employees\";");

            migrationBuilder.DropIndex(
                name: "IX_Users_DepartmentId",
                table: "Users");

            migrationBuilder.CreateIndex(
                name: "IX_Users_DepartmentId_Status",
                table: "Users",
                columns: DepartmentStatusColumns);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Status",
                table: "Users",
                column: "Status");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Users_Role",
                table: "Users",
                sql: "\"Role\" IN ('Admin', 'User')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_DepartmentId_Status",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_Status",
                table: "Users");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Users_Role",
                table: "Users");

            migrationBuilder.CreateIndex(
                name: "IX_Users_DepartmentId",
                table: "Users",
                column: "DepartmentId");
        }
    }
}
