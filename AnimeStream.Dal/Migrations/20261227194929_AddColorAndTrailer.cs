using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AnimeStream.Dal.Migrations
{
    /// <inheritdoc />
    public partial class AddColorAndTrailer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "YouTubeId",
                table: "Episodes",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VideoSecond",
                table: "Comments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Color",
                table: "Animes",
                type: "nvarchar(7)",
                maxLength: 7,
                nullable: false,
                defaultValue: "#ff2b4e");

            migrationBuilder.AddColumn<string>(
                name: "TrailerId",
                table: "Animes",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.Sql("DELETE FROM Animes WHERE PosterUrl LIKE '/images/anime/%'");
            migrationBuilder.Sql("DELETE FROM Studios WHERE Name IN (N'Nar Studio', N'Göy Qapı', N'Qutu Animation') AND NOT EXISTS (SELECT 1 FROM Animes WHERE Animes.StudioId = Studios.Id)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "YouTubeId",
                table: "Episodes");

            migrationBuilder.DropColumn(
                name: "VideoSecond",
                table: "Comments");

            migrationBuilder.DropColumn(
                name: "Color",
                table: "Animes");

            migrationBuilder.DropColumn(
                name: "TrailerId",
                table: "Animes");
        }
    }
}
