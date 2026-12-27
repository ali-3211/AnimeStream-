using AnimeStream.Core.Entities;
using AnimeStream.Core.Enums;
using AnimeStream.Dal.Context;
using Microsoft.EntityFrameworkCore;

namespace AnimeStream.Dal.Seed
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            if (!await context.MembershipPlans.AnyAsync())
            {
                await context.MembershipPlans.AddRangeAsync(
                    new MembershipPlan { Name = "1 aylıq", Description = "Bütün premium bölümlər 30 gün açıqdır", Price = 4.99m, DurationDays = 30 },
                    new MembershipPlan { Name = "3 aylıq", Description = "Bir mövsümü sona qədər izləmək üçün", Price = 12.99m, DurationDays = 90 },
                    new MembershipPlan { Name = "İllik", Description = "Bütün il, ən ucuz aylıq qiymətlə", Price = 39.99m, DurationDays = 365 });
                await context.SaveChangesAsync();
            }

            if (await context.Animes.IgnoreQueryFilters().AnyAsync())
                return;

            var action = new Genre { Name = "Döyüş" };
            var adventure = new Genre { Name = "Macəra" };
            var drama = new Genre { Name = "Dram" };
            var fantasy = new Genre { Name = "Fantastika" };
            var sciFi = new Genre { Name = "Elmi fantastika" };
            var mystery = new Genre { Name = "Sirr" };
            var comedy = new Genre { Name = "Komediya" };
            var romance = new Genre { Name = "Romantika" };

            var nar = new Studio { Name = "Nar Studio" };
            var goyQapi = new Studio { Name = "Göy Qapı" };
            var qutu = new Studio { Name = "Qutu Animation" };

            var animes = new List<Anime>
            {
                CreateAnime("qis-radiosu", "Qış Radiosu",
                    "Dağdakı köhnə radio qülləsində işləyən Yuna hər gecə eyni saatda naməlum bir səsdən mahnı sifarişi alır. Qar yolları bağlayanda o səsin sahibini tapmağa qərar verir.",
                    2027, 0, 0, AnimeStatus.Upcoming, false, nar, new[] { drama, romance }),

                CreateAnime("robotun-yuxusu", "Robotun Yuxusu",
                    "Müharibədən sonra tərk edilmiş nəhəng robot bir gecə yuxu görməyə başlayır. Onu təmir edən mexanik qız yuxuların əslində kiminsə xatirələri olduğunu anlayır.",
                    2025, 8.4, 5310, AnimeStatus.Completed, false, qutu, new[] { sciFi, action },
                    new[] { "Paslı ürək", "İlk yuxu", "Mexanikin sirri", "Köhnə cəbhə", "Oyanış" }),

                CreateAnime("tulku-maskasi", "Tülkü Maskası",
                    "Meşədəki məbədə girən hər kəs bir maska seçməlidir. Ren tülkü maskasını taxır və artıq onu çıxara bilmir.",
                    2024, 8.1, 4120, AnimeStatus.Completed, false, goyQapi, new[] { mystery, fantasy },
                    new[] { "Məbəd yolu", "Maska", "Meşənin adı", "İkinci üz" }),

                CreateAnime("buludlarin-ustunde", "Buludların Üstündə",
                    "Adaların göydə üzdüyü dünyada poçtalyon Kai heç bir xəritədə olmayan ünvana məktub çatdırmalıdır.",
                    2025, 8.7, 7640, AnimeStatus.Ongoing, true, goyQapi, new[] { adventure, fantasy },
                    new[] { "Göndərəni bilinməyən məktub", "Külək stansiyası", "Üzən bazar", "Xəritədəki boşluq", "Tufan gözü" },
                    new[] { "Yeni marşrut", "Aşağıdakı dünya", "Qayıdış" }),

                CreateAnime("kosmik-cayxana", "Kosmik Çayxana",
                    "Qalaktikanın ucqar stansiyasında yeganə çayxananı işlədən Tofiq dayı hər müştərinin dərdinə uyğun çay dəmləyir.",
                    2026, 8.9, 8890, AnimeStatus.Ongoing, true, qutu, new[] { comedy, sciFi },
                    new[] { "Birinci stəkan", "Mürəbbə böhranı", "Qara dəlik növbəsi", "Səssiz müştəri" }),

                CreateAnime("derin-mavi", "Dərin Mavi",
                    "Okeanın dibində yaşayan son şəhərin işıqları bir-bir sönür. Dalğıc Mira səbəbi tapmaq üçün balinanın ardınca heç kimin enmədiyi dərinliyə gedir.",
                    2024, 8.3, 4980, AnimeStatus.Completed, false, nar, new[] { adventure, sciFi },
                    new[] { "Sönən küçə", "Balina", "Təzyiq", "Dibdəki işıq" }),

                CreateAnime("qirmizi-fener", "Qırmızı Fənər",
                    "Köhnə məhəllədə hər il bir gecə qırmızı fənərlər öz-özünə yanır. O gecə küçəyə çıxanlar səhər fərqli adla oyanır.",
                    2023, 7.9, 3560, AnimeStatus.Completed, false, goyQapi, new[] { mystery, drama },
                    new[] { "Fənər gecəsi", "Dəyişən adlar", "Yağış", "Sonuncu qapı" }),

                CreateAnime("firtina-mektebi", "Fırtına Məktəbi",
                    "Şimşəyi idarə etməyi öyrədən məktəbə ildə cəmi on şagird qəbul olunur. Bu il on birincisi də gəlib.",
                    2026, 8.2, 6720, AnimeStatus.Ongoing, false, qutu, new[] { action, fantasy },
                    new[] { "On birinci şagird", "İlk şimşək", "Dam döyüşü", "Qadağan olunmuş mərtəbə", "İmtahan" }),

                CreateAnime("ay-bagbani", "Ay Bağbanı",
                    "Ayın səthində tək başına çiçək əkən bağban bir gün Yerdən gələn uşaqla tanış olur.",
                    2025, 8.6, 4430, AnimeStatus.Completed, false, nar, new[] { fantasy, drama },
                    new[] { "Ağ torpaq", "Qonaq", "Su haqqında", "Çiçək açanda" }),

                CreateAnime("son-qatar", "Son Qatar",
                    "Dənizin üstü ilə gedən qatar gecə yarısı yola düşür və hər dayanacaqda bir sərnişinin xatirəsi minir. Bilet yoxlayan Haru öz dayanacağını xatırlamır.",
                    2026, 9.1, 9870, AnimeStatus.Ongoing, true, nar, new[] { drama, fantasy },
                    new[] { "Biletsiz sərnişin", "Su üstündə dayanacaq", "Yaz stansiyası", "Boş vaqon", "Haru" },
                    new[] { "Qış cədvəli", "Əks istiqamət" }),

                CreateAnime("xezer-2099", "Xəzər 2099",
                    "Suyu geri çəkilmiş Xəzərin sahilində qurulan meqaşəhərdə kuryer Aylin səhvən bütün şəhərin axtardığı çantanı daşıyır.",
                    2026, 8.8, 9240, AnimeStatus.Ongoing, true, qutu, new[] { sciFi, action },
                    new[] { "Çanta", "Alov qüllələri", "Alt qat", "Duz yolu", "Gilavar" }),

                CreateAnime("neon-sahil", "Neon Sahil",
                    "Gecə yarışları ilə məşhur sahil şəhərində Mina atasından qalan köhnə maşını yığır. Son yarışa qırx gecə qalıb.",
                    2026, 9.0, 11250, AnimeStatus.Ongoing, true, goyQapi, new[] { action, drama },
                    new[] { "Qaraj", "İlk dönəmə", "Palmalar arasında", "Rəqib", "Yağışlı trek", "Qırxıncı gecə" })
            };

            foreach (var anime in animes)
            {
                await context.Animes.AddAsync(anime);
                await context.SaveChangesAsync();
            }
        }

        private static Anime CreateAnime(string slug, string title, string description, int year, double rating, int views,
            AnimeStatus status, bool isFeatured, Studio studio, Genre[] genres, params string[][] seasons)
        {
            var anime = new Anime
            {
                Title = title,
                Description = description,
                PosterUrl = $"/images/anime/{slug}-poster.webp",
                BannerUrl = $"/images/anime/{slug}-banner.webp",
                ReleaseYear = year,
                Rating = rating,
                ViewCount = views,
                Status = status,
                IsFeatured = isFeatured,
                Studio = studio,
                AnimeGenres = genres.Select(x => new AnimeGenre { Genre = x }).ToList()
            };

            for (int i = 0; i < seasons.Length; i++)
            {
                var season = new Season { SeasonNumber = i + 1 };

                for (int j = 0; j < seasons[i].Length; j++)
                {
                    season.Episodes.Add(new Episode
                    {
                        EpisodeNumber = j + 1,
                        Title = seasons[i][j],
                        VideoUrl = $"demo-{slug}.mp4",
                        ThumbnailUrl = $"/images/anime/{slug}-{(i * 2 + j) % 4 + 1}.webp",
                        DurationSeconds = 20,
                        IsPremium = j >= 3,
                        ViewCount = views / (seasons.Sum(x => x.Length) + j)
                    });
                }

                anime.Seasons.Add(season);
            }

            return anime;
        }
    }
}
