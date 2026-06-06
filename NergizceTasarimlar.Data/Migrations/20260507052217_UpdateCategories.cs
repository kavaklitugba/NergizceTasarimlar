using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NergizceTasarimlar.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ColorHex", "Description", "Name", "Slug" },
                values: new object[] { "#C47A8E", "El örgüsü battaniyeler", "Battaniye", "battaniye" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "ColorHex",
                value: "#8E84B2");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ColorHex", "Description", "Name", "Slug" },
                values: new object[] { "#72AFA6", "El yapımı örgü çantalar", "Çanta", "canta" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ColorHex", "Description", "Name", "Slug" },
                values: new object[] { "#C8916A", "El nakışı ürünler", "Nakış", "nakis" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ColorHex", "Description", "Name", "Slug" },
                values: new object[] { "#E85D8A", "El yapımı örgü ürünler", "Örgü Tasarımlar", "orgu-tasarimlar" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "ColorHex",
                value: "#9B59B6");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ColorHex", "Description", "Name", "Slug" },
                values: new object[] { "#3DBDA6", "El nakışı ürünler", "Nakış İşleri", "nakis-isleri" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ColorHex", "Description", "Name", "Slug" },
                values: new object[] { "#F39C12", "El yapımı aksesuarlar", "Aksesuar", "aksesuar" });
        }
    }
}
