using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

#pragma warning disable CA1814 

namespace GamerStore2.Migrations
{
    public partial class InitialEuroStore : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "longtext", nullable: false),
                    Category = table.Column<string>(type: "longtext", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Description = table.Column<string>(type: "longtext", nullable: true),
                    ImageUrl = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_products", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.InsertData(
                table: "products",
                columns: new[] { "Id", "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "Мишки", "Ултра лека геймърска мишка, 25600 DPI", "/images/mouse.jpg", "Logitech G Pro X Superlight", 148.27m },
                    { 2, "Клавиатури", "Оптична геймърска клавиатура с червени суичове", "https://unsplash.com", "Razer Huntsman V2", 178.95m },
                    { 3, "Слушалки", "Геймърски слушалки със 7.1 виртуален съраунд звук", "https://unsplash.com", "HyperX Cloud II", 81.80m },
                    { 4, "Мишки", "Ергономична безжична мишка, 30000 DPI Focus Pro сензор", "/images/mouse1.jpg", "Razer DeathAdder V3 Pro", 163.61m },
                    { 5, "Мишки", "Водоустойчива олекотена мишка с дупки тип пчелна пита", "https://unsplash.com", "SteelSeries Aerox 3 Wireless", 102.25m },
                    { 6, "Мишки", "Геймърска мишка със сменяеми суичове и RGB подсветка", "https://unsplash.com", "ASUS ROG Gladius III", 92.03m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "products");
        }
    }
}
