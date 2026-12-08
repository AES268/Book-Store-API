using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Book_Store_API.Migrations
{
    /// <inheritdoc />
    public partial class AddedDemoBookData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Business" },
                    { 2, "Kids" },
                    { 3, "Art" },
                    { 4, "History" }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "CategoryId", "Description", "ImageUrl", "IsBestSeller", "IsRecommended", "OldPrice", "Price", "Rating", "ReviewsCount", "Stock", "Title", "Year" },
                values: new object[,]
                {
                    { 1, "Robert T. Kiyosaki", 1, "What the rich teach their kids about money.", "images/book1.png", true, true, 45m, 30m, 4.2000000000000002, 180, 4, "Rich Dad Poor Dad", 1997 },
                    { 2, "Morgan Housel", 1, "Timeless lessons on wealth and happiness.", "images/book2.png", true, false, null, 25m, 4.5999999999999996, 310, 20, "The Psychology of Money", 2020 },
                    { 3, "E. B. White", 2, "A pig, a spider and a friendship.", "images/book3.png", false, true, 18m, 12m, 4.7000000000000002, 95, 15, "Charlotte's Web", 1952 },
                    { 4, "Antoine de Saint-Exupery", 2, "A pilot meets a boy from another planet.", "images/book4.png", true, false, null, 15m, 4.7999999999999998, 420, 30, "The Little Prince", 1943 },
                    { 5, "E. H. Gombrich", 3, "The classic history of art for everyone.", "images/book5.png", false, true, null, 40m, 4.5, 60, 8, "The Story of Art", 1950 },
                    { 6, "Yuval Noah Harari", 4, "A brief history of humankind.", "images/book6.png", true, false, 50m, 35m, 4.4000000000000004, 520, 12, "Sapiens", 2011 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
