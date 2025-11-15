using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DinamikMenu.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tarifler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Yapilis = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tarifler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Yemekler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    YemekAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Resimlink = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Fiyat = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Yemekler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "YemekTarifler",
                columns: table => new
                {
                    YemekId = table.Column<int>(type: "int", nullable: false),
                    TarifId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YemekTarifler", x => new { x.YemekId, x.TarifId });
                    table.ForeignKey(
                        name: "FK_YemekTarifler_Tarifler_TarifId",
                        column: x => x.TarifId,
                        principalTable: "Tarifler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_YemekTarifler_Yemekler_YemekId",
                        column: x => x.YemekId,
                        principalTable: "Yemekler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Tarifler",
                columns: new[] { "Id", "Yapilis" },
                values: new object[,]
                {
                    { 1, "Kıyma, baharatlar ve ince doğranmış soğanla hazırlanan Adana kebap, şişe geçirilip mangalda pişirilir. Yanında sumaklı soğan, közlenmiş biber ve domatesle servis edilir." },
                    { 2, "Tavuk göğsü, yoğurt, mayonez, sarımsak ve baharatlarla marine edilir. Izgarada pişirilen tavuklar, lavaş ekmeği içinde sebzelerle birlikte sunulur." }
                });

            migrationBuilder.InsertData(
                table: "Yemekler",
                columns: new[] { "Id", "Fiyat", "Resimlink", "YemekAdi" },
                values: new object[] { 1, 180m, "https://www.serafettinkucuktas.com.tr/SadeceHtml/gorsel/adanakebap.png", "Adana Kebap" });

            migrationBuilder.InsertData(
                table: "YemekTarifler",
                columns: new[] { "TarifId", "YemekId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_YemekTarifler_TarifId",
                table: "YemekTarifler",
                column: "TarifId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "YemekTarifler");

            migrationBuilder.DropTable(
                name: "Tarifler");

            migrationBuilder.DropTable(
                name: "Yemekler");
        }
    }
}
