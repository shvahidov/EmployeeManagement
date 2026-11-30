using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Contexts.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261127000000_NormalizeEmails")]
public partial class NormalizeEmails : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            "UPDATE \"Employees\" "
            + "SET \"Email\" = lower(trim(\"Email\")) "
            + "WHERE \"Email\" <> lower(trim(\"Email\"));");

        migrationBuilder.Sql(
            "UPDATE \"Users\" "
            + "SET \"Email\" = lower(trim(\"Email\")) "
            + "WHERE \"Email\" <> lower(trim(\"Email\"));");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Приведение email к нижнему регистру необратимо.
    }
}
