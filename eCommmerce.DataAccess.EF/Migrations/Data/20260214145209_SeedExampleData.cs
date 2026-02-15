using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace eCommmerce.DataAccess.EF.Migrations.Data
{
    public partial class SeedExampleData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                INSERT INTO ""Categories"" (""Id"", ""Name"", ""Description"", ""IsActive"", ""SortOrder"", ""CreatedAt"", ""UpdatedAt"")
                SELECT gen_random_uuid(), 'Books', 'Digital and physical books', true, 4, NOW(), NOW()
                WHERE NOT EXISTS (SELECT 1 FROM ""Categories"" WHERE ""Name"" = 'Books');
            ");

            migrationBuilder.Sql(@"
                INSERT INTO ""Categories"" (""Id"", ""Name"", ""Description"", ""IsActive"", ""SortOrder"", ""CreatedAt"", ""UpdatedAt"")
                SELECT gen_random_uuid(), 'Clothing', 'Apparel and fashion items', true, 5, NOW(), NOW()
                WHERE NOT EXISTS (SELECT 1 FROM ""Categories"" WHERE ""Name"" = 'Clothing');
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DELETE FROM ""Categories"" WHERE ""Name"" IN ('Books', 'Clothing');");
        }
    }
}
