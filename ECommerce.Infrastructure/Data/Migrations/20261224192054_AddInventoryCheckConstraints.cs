// using Microsoft.EntityFrameworkCore.Migrations;

// #nullable disable

// namespace ECommerce.Infrastructure.Data.Migrations
// {
//     /// <inheritdoc />
//     public partial class AddInventoryCheckConstraints : Migration
//     {
//         /// <inheritdoc />
//         protected override void Up(MigrationBuilder migrationBuilder)
//         {
//             migrationBuilder.AddCheckConstraint(
//                 name: "CK_Inventories_AvailableStock",
//                 table: "Inventories",
//                 sql: "[AvailableStock] >= 0");

//             migrationBuilder.AddCheckConstraint(
//                 name: "CK_Inventories_ReorderLevel",
//                 table: "Inventories",
//                 sql: "[ReorderLevel] >= 0");
//         }

//         /// <inheritdoc />
//         protected override void Down(MigrationBuilder migrationBuilder)
//         {
//             migrationBuilder.DropCheckConstraint(
//                 name: "CK_Inventories_AvailableStock",
//                 table: "Inventories");

//             migrationBuilder.DropCheckConstraint(
//                 name: "CK_Inventories_ReorderLevel",
//                 table: "Inventories");
//         }
//     }
// }




using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddInventoryCheckConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF NOT EXISTS (
                    SELECT 1
                    FROM sys.check_constraints
                    WHERE name = 'CK_Inventories_AvailableStock'
                      AND parent_object_id = OBJECT_ID('dbo.Inventories')
                )
                BEGIN
                    ALTER TABLE dbo.Inventories WITH CHECK
                    ADD CONSTRAINT CK_Inventories_AvailableStock
                    CHECK ([AvailableStock] >= 0);
                END;

                IF NOT EXISTS (
                    SELECT 1
                    FROM sys.check_constraints
                    WHERE name = 'CK_Inventories_ReorderLevel'
                      AND parent_object_id = OBJECT_ID('dbo.Inventories')
                )
                BEGIN
                    ALTER TABLE dbo.Inventories WITH CHECK
                    ADD CONSTRAINT CK_Inventories_ReorderLevel
                    CHECK ([ReorderLevel] >= 0);
                END;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Intentionally left empty.
            // The constraints may have existed before this migration.
        }
    }
}
