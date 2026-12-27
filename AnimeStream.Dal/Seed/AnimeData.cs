namespace AnimeStream.Dal.Seed
{
    public static class AnimeData
    {
        public static List<SeedAnime> GetAll()
        {
            return new List<SeedAnime>
            {
                new SeedAnime
                {
                    Title = "Jujutsu Kaisen",
                    Description = "Yuji Itadori dostlarını qurtarmaq üçün lənətlənmiş bir barmağı udur və içində lənətlərin kralı oyanır. İndi o, cadugər məktəbində həm lənətlərlə, həm də özü ilə döyüşür.",
                    Year = 2020,
                    Rating = 8.4,
                    Views = 25308,
                    IsOngoing = false,
                    IsFeatured = true,
                    Studio = "MAPPA",
                    Genres = new[] { "Döyüş", "Dram", "Fövqəltəbii" },
                    Color = "#e45d5d",
                    Poster = "cover/large/bx113415-LHBAeoZDIsnF.jpg",
                    Banner = "banner/113415-jQBSkxWAAk83.jpg",
                    TrailerId = "RIyb52EMx8c",
                    Episodes = new[]
                    {
                        new[] { "Ryomen Sukuna", "https://img1.ak.crunchyroll.com/i/spire3-tmb/1ef057fb7fd088de798cc4a6571cc4a21605858787_full.jpg", "RIyb52EMx8c" },
                        new[] { "Özüm üçün", "https://img1.ak.crunchyroll.com/i/spire4-tmb/4d53a19f3832834b5eeb58494362672f1606459212_full.jpg", "2docezZl574" },
                        new[] { "Polad qız", "https://img1.ak.crunchyroll.com/i/spire3-tmb/16220c7eddb784fbaace05b1e570e3f41607083878_full.jpg", "O6qVieflwqs" },
                        new[] { "Lənətli bətn ölməlidir", "https://img1.ak.crunchyroll.com/i/spire4-tmb/dbce9a0bc0e84830bad8048ba7f7f0d11607697009_full.jpg", "VEjVqXiiUNY" },
                        new[] { "Lənətli bətn ölməlidir 2", "https://img1.ak.crunchyroll.com/i/spire3-tmb/fc26d630619ec4865f1cc481e7452de31608308347_full.jpg", "ruX3rIj3--w" }
                    }
                },
                new SeedAnime
                {
                    Title = "Attack on Titan",
                    Description = "Bəşəriyyət nəhəng divarların arxasında titanlardan gizlənir. Divar yıxılan gün Eren bütün titanları məhv etməyə and içir.",
                    Year = 2013,
                    Rating = 8.5,
                    Views = 27365,
                    IsOngoing = false,
                    IsFeatured = true,
                    Studio = "Wit Studio",
                    Genres = new[] { "Döyüş", "Dram", "Fantastika", "Sirr" },
                    Color = "#f1a143",
                    Poster = "cover/large/bx16498-buvcRTBx4NSm.jpg",
                    Banner = "banner/16498-8jpFCOcDmneX.jpg",
                    TrailerId = "LHtdKWJdif4",
                    Episodes = new[]
                    {
                        new[] { "2000 il sonrakı sənə", "https://img1.ak.crunchyroll.com/i/spire1-tmb/b199406edeebc19a7f4e4412d6e1dfcc1365964779_full.jpg", "LHtdKWJdif4" },
                        new[] { "Həmin gün", "https://img1.ak.crunchyroll.com/i/spire3-tmb/b9fbee83c6c9a6353383a36b81d861211365965650_full.jpg", "M2XXbgIu4PU" },
                        new[] { "Ümidsizlikdə zəif işıq", "https://img1.ak.crunchyroll.com/i/spire3-tmb/c7b6627f8880562f34268096f9c55c051366564160_full.jpg", "zLaVP8IhIuc" },
                        new[] { "Buraxılış gecəsi", "https://img1.ak.crunchyroll.com/i/spire2-tmb/941f10ee007bd7a2704d00dfb460c8fa1367145015_full.jpg", "kmoyUF_rCBE" },
                        new[] { "İlk döyüş", "https://img1.ak.crunchyroll.com/i/spire2-tmb/cc56e86eb68f3afde55d62e008fddb441367805554_full.jpg", "EHzBhrncmac" }
                    }
                },
                new SeedAnime
                {
                    Title = "Naruto",
                    Description = "Kəndin kənarlaşdırdığı oğlan içində doqquzquyruqlu tülkünü daşıyır. Naruto hamının tanıdığı Hokage olmaq üçün heç vaxt təslim olmur.",
                    Year = 2002,
                    Rating = 8.0,
                    Views = 18796,
                    IsOngoing = false,
                    IsFeatured = true,
                    Studio = "Studio Pierrot",
                    Genres = new[] { "Döyüş", "Macəra", "Komediya", "Dram" },
                    Color = "#e47850",
                    Poster = "cover/large/bx20-dE6UHbFFg1A5.jpg",
                    Banner = "banner/20-HHxhPj5JD13a.jpg",
                    TrailerId = "-G9BqkgZXRA",
                    Episodes = new[]
                    {
                        new[] { "Naruto Uzumaki gəlir!", "https://img1.ak.crunchyroll.com/i/spire4-tmb/ea976df50bf201db97c78c2e2ed72f641233900918_full.jpg", "-G9BqkgZXRA" },
                        new[] { "Mənim adım Konohamaru!", "https://img1.ak.crunchyroll.com/i/spire1-tmb/1e6648f8636de8fd224e3aa9b1901f3e1233899665_full.jpg", "p2mXWbW9YZI" },
                        new[] { "Dost, yoxsa düşmən?", "https://img1.ak.crunchyroll.com/i/spire1-tmb/732076f3b53c9eecc4e21002c1668a1f1233902304_full.jpg", "4EiTuiYlvgo" },
                        new[] { "Sağ qalma imtahanı", "https://img1.ak.crunchyroll.com/i/spire4-tmb/628eda0744f33b26eb2109ee7d86217b1233903583_full.jpg", "THXFAVKRs18" },
                        new[] { "Kakashinin son qərarı", "https://img1.ak.crunchyroll.com/i/spire4-tmb/beaa9dbd3c851e7edb34f888840fdb541233901039_full.jpg", "OkI3ZCEbx_E" }
                    }
                },
                new SeedAnime
                {
                    Title = "Demon Slayer",
                    Description = "Ailəsini iblislər öldürən Tanjiro bacısı Nezukonu yenidən insana çevirmək üçün iblis ovçusu olur.",
                    Year = 2019,
                    Rating = 8.2,
                    Views = 25704,
                    IsOngoing = false,
                    IsFeatured = true,
                    Studio = "Ufotable",
                    Genres = new[] { "Döyüş", "Macəra", "Dram", "Fantastika" },
                    Color = "#f1c9ae",
                    Poster = "cover/large/bx101922-WBsBl0ClmgYL.jpg",
                    Banner = "banner/101922-33MtJGsUSxga.jpg",
                    TrailerId = "6vMuWuWlW4I",
                    Episodes = new[]
                    {
                        new[] { "Qəddarlıq", "https://img1.ak.crunchyroll.com/i/spire1-tmb/db617c3bb6a6097394baf707239ff1091554542829_full.jpg", "6vMuWuWlW4I" },
                        new[] { "Ustad Sakonji Urokodaki", "https://img1.ak.crunchyroll.com/i/spire4-tmb/086240450f344f53dbc50765c0ba80cc1555138178_full.jpg", "23riEOmDOgM" },
                        new[] { "Sabito və Makomo", "https://img1.ak.crunchyroll.com/i/spire1-tmb/249734bc86fa3b6c96697b4c0fb623671555745937_full.jpg", "XoJCOAU_72U" },
                        new[] { "Son seçim", "https://img1.ak.crunchyroll.com/i/spire2-tmb/4558b0fe17cec9f89c4e49142be8841a1556355701_full.jpg", "6vMuWuWlW4I" },
                        new[] { "Mənim poladım", "https://img1.ak.crunchyroll.com/i/spire3-tmb/ef38749be1f8c847f6cf3c543f731d861556965651_full.jpg", "23riEOmDOgM" }
                    }
                },
                new SeedAnime
                {
                    Title = "One Piece",
                    Description = "Həsir papaqlı Luffy dostları ilə dənizə çıxır. Məqsəd əfsanəvi xəzinəni tapıb Korsanlar Kralı olmaqdır.",
                    Year = 1999,
                    Rating = 8.7,
                    Views = 19516,
                    IsOngoing = true,
                    IsFeatured = true,
                    Studio = "Toei Animation",
                    Genres = new[] { "Döyüş", "Macəra", "Komediya", "Dram" },
                    Color = "#e49335",
                    Poster = "cover/large/bx21-ELSYx3yMPcKM.jpg",
                    Banner = "banner/21-wf37VakJmZqs.jpg",
                    TrailerId = "3n58UPvcD7I",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/3n58UPvcD7I/hqdefault.jpg", "3n58UPvcD7I" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/1gGt1Mg_zSo/hqdefault.jpg", "1gGt1Mg_zSo" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/_shEgcWHC2U/hqdefault.jpg", "_shEgcWHC2U" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/XcWmgU7X-Is/hqdefault.jpg", "XcWmgU7X-Is" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/S8_YwFLCh4U/hqdefault.jpg", "S8_YwFLCh4U" }
                    }
                },
                new SeedAnime
                {
                    Title = "Death Note",
                    Description = "Light adını yazdığı hər kəsi öldürən bir dəftər tapır. Dünyanı təmizləmək istəyir, amma dahi dedektiv L artıq onun izindədir.",
                    Year = 2006,
                    Rating = 8.4,
                    Views = 24929,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Madhouse",
                    Genres = new[] { "Sirr", "Psixoloji", "Fövqəltəbii", "Triller" },
                    Color = "#d11a2a",
                    Poster = "cover/large/bx1535-kUgkcrfOrkUM.jpg",
                    Banner = "banner/1535.jpg",
                    TrailerId = "NlJZ-YgAt-c",
                    Episodes = new[]
                    {
                        new[] { "Yenidən doğuluş", "https://img1.ak.crunchyroll.com/i/spire1-tmb/01cd4172aee96c4add1272b59923f3c71576113307_full.jpg", "NlJZ-YgAt-c" },
                        new[] { "Qarşıdurma", "https://img1.ak.crunchyroll.com/i/spire2-tmb/cc1a91dec6f3da04d5a98db6ce9450561576113252_full.jpg", "oc0i0F_Q0go" },
                        new[] { "Sövdələşmə", "https://img1.ak.crunchyroll.com/i/spire2-tmb/7f74ab1a7365e7c5f4a25221fd3740da1576113447_full.jpg", "9BxbETVKSLk" },
                        new[] { "Təqib", "https://img1.ak.crunchyroll.com/i/spire1-tmb/d0a45fd9884a86ca9ecc6254e54ed5af1576113673_full.jpg", "NlJZ-YgAt-c" },
                        new[] { "Taktika", "https://img1.ak.crunchyroll.com/i/spire3-tmb/8bd8cb42853da5926af07a92f8c25e931576113789_full.jpg", "oc0i0F_Q0go" }
                    }
                },
                new SeedAnime
                {
                    Title = "Chainsaw Man",
                    Description = "Borc içində yaşayan Denji iblis iti Pochita ilə birləşib mişar adama çevrilir və iblis ovçularına qoşulur.",
                    Year = 2022,
                    Rating = 8.3,
                    Views = 16659,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "MAPPA",
                    Genres = new[] { "Döyüş", "Dram", "Dəhşət", "Fövqəltəbii" },
                    Color = "#6b1a1a",
                    Poster = "cover/large/bx127230-DdP4vAdssLoz.png",
                    Banner = "banner/127230-o8IRwCGVr9KW.jpg",
                    TrailerId = "v4yLeNt-kCU",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/v4yLeNt-kCU/hqdefault.jpg", "v4yLeNt-kCU" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/pv8A7eubPQQ/hqdefault.jpg", "pv8A7eubPQQ" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/FN42T38Ok4k/hqdefault.jpg", "FN42T38Ok4k" }
                    }
                },
                new SeedAnime
                {
                    Title = "Tokyo Ghoul",
                    Description = "Tələbə Kaneki bir görüşdən sonra yarı insan, yarı ghoul kimi oyanır. İndi iki dünya arasında yaşamağı öyrənməlidir.",
                    Year = 2014,
                    Rating = 7.6,
                    Views = 19123,
                    IsOngoing = false,
                    IsFeatured = true,
                    Studio = "Studio Pierrot",
                    Genres = new[] { "Döyüş", "Dram", "Dəhşət", "Sirr" },
                    Color = "#ff6b35",
                    Poster = "cover/medium/b20605-k665mVkSug8D.jpg",
                    Banner = "banner/20605-RCJ7M71zLmrh.jpg",
                    TrailerId = "POKCMT3b2_I",
                    Episodes = new[]
                    {
                        new[] { "Faciə", "https://img1.ak.crunchyroll.com/i/spire3-tmb/04fce0b6f8885e85cb78a65d22ba0ea91644482778_full.jpg", "POKCMT3b2_I" },
                        new[] { "İnkubasiya", "https://img1.ak.crunchyroll.com/i/spire3-tmb/4c17647e9271ed6386dff371673b46841644482770_full.jpg", "M2DObpz2174" },
                        new[] { "Göyərçin", "https://img1.ak.crunchyroll.com/i/spire2-tmb/b80742e07649090dab8a9cf77913390c1644482790_full.jpg", "pg278L_T62k" },
                        new[] { "Şam yeməyi", "https://img1.ak.crunchyroll.com/i/spire3-tmb/cb12c395032e4ac6e5cf8e9245d21b9e1644482818_full.jpg", "dZ36ToJLHtA" },
                        new[] { "Çapıqlar", "https://img1.ak.crunchyroll.com/i/spire4-tmb/983d63d94ff02c4bd9738e14a6011d401644482892_full.jpg", "POKCMT3b2_I" }
                    }
                },
                new SeedAnime
                {
                    Title = "Spy x Family",
                    Description = "Casus, muzdlu qatil və fikir oxuyan balaca qız saxta bir ailə qurur. Hamının sirrini isə yalnız Anya bilir.",
                    Year = 2022,
                    Rating = 8.3,
                    Views = 14822,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "CloverWorks",
                    Genres = new[] { "Döyüş", "Komediya", "Gündəlik həyat", "Fövqəltəbii" },
                    Color = "#c9f1f1",
                    Poster = "cover/large/bx140960-Kb6R5nYQfjmP.jpg",
                    Banner = "banner/140960-Z7xSvkRxHKfj.jpg",
                    TrailerId = "_VRxEEBa1XU",
                    Episodes = new[]
                    {
                        new[] { "Striks əməliyyatı", "https://img1.ak.crunchyroll.com/i/spire2-tmb/912c6649b95f7303fc999994388fc3c71649497099_full.jpg", "_VRxEEBa1XU" },
                        new[] { "Həyat yoldaşı tap", "https://img1.ak.crunchyroll.com/i/spire3-tmb/7141119e1b642e1359d1b715d727e86e1650742646_full.jpg", "Dv3ZhzxtbQY" },
                        new[] { "Müsahibəyə hazırlaş", "https://img1.ak.crunchyroll.com/i/spire2-tmb/d31792385e10b79c5e8f1b7d233ada231650711717_full.jpg", "W2tMsaAVjD0" },
                        new[] { "Nüfuzlu məktəbin müsahibəsi", "https://img1.ak.crunchyroll.com/i/spire4-tmb/44b97514760c0116a45fa88abceb68a31651950538_full.jpg", "_VRxEEBa1XU" },
                        new[] { "Keçəcəklər, yoxsa qalacaqlar?", "https://img1.ak.crunchyroll.com/i/spire3-tmb/e54fb846366568ad2001719ac5fa0e981652545937_full.jpg", "Dv3ZhzxtbQY" }
                    }
                },
                new SeedAnime
                {
                    Title = "My Hero Academia",
                    Description = "Hamının fövqəlgücü olduğu dünyada gücsüz doğulan Izuku bir nömrəli qəhrəmanın diqqətini çəkir və qəhrəmanlar məktəbinə yol alır.",
                    Year = 2016,
                    Rating = 7.7,
                    Views = 22540,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Bones",
                    Genres = new[] { "Döyüş", "Macəra", "Komediya" },
                    Color = "#f1d643",
                    Poster = "cover/large/bx21459-nYh85uj2Fuwr.jpg",
                    Banner = "banner/21459-yeVkolGKdGUV.jpg",
                    TrailerId = "AhqVltWDqFA",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/AhqVltWDqFA/hqdefault.jpg", "AhqVltWDqFA" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/tEPneR3KFK8/hqdefault.jpg", "tEPneR3KFK8" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/qDKb6Rqwi0k/hqdefault.jpg", "qDKb6Rqwi0k" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/JezE6iZUWxo/hqdefault.jpg", "JezE6iZUWxo" }
                    }
                },
                new SeedAnime
                {
                    Title = "Hunter x Hunter",
                    Description = "Gon illərdir görmədiyi atasını tapmaq üçün dünyanın ən çətin sınağına, Ovçu imtahanına girir.",
                    Year = 2011,
                    Rating = 8.9,
                    Views = 21730,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Madhouse",
                    Genres = new[] { "Döyüş", "Macəra", "Fantastika" },
                    Color = "#f1d65d",
                    Poster = "cover/large/bx11061-y5gsT1hoHuHw.png",
                    Banner = "banner/11061-8WkkTZ6duKpq.jpg",
                    TrailerId = "d6kBeJjTGnY",
                    Episodes = new[]
                    {
                        new[] { "Yola çıxış və dostlar", "https://img1.ak.crunchyroll.com/i/spire3-tmb/337eb80fe71c9e580908d08278e4e89d1317068418_full.jpg", "d6kBeJjTGnY" },
                        new[] { "Sınaqların sınağı", "https://img1.ak.crunchyroll.com/i/spire4-tmb/f89ea9d5b9d5a1d4c263f1cb57e9c6011317346148_full.jpg", "HUUHxCSqcvU" },
                        new[] { "Rəqiblər", "https://img1.ak.crunchyroll.com/i/spire1-tmb/e4ccb5a62ebb8ccda1e2c113b785919a1317929321_full.jpg", "d6kBeJjTGnY" },
                        new[] { "Ümid və iddia", "https://img1.ak.crunchyroll.com/i/spire3-tmb/d2ecd700adab356914e0b1115a79b21a1318970940_full.jpg", "HUUHxCSqcvU" },
                        new[] { "Hisoka hiyləgərdir", "https://img1.ak.crunchyroll.com/i/spire3-tmb/987b531aaed516b8d043b127580cbd711319132525_full.jpg", "d6kBeJjTGnY" }
                    }
                },
                new SeedAnime
                {
                    Title = "Frieren",
                    Description = "Qəhrəmanlar iblis kralını məğlub edib evə qayıdır. Min il yaşayan elf Frieren isə insanları tanımaq üçün yola təzədən çıxır.",
                    Year = 2023,
                    Rating = 9.0,
                    Views = 12787,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Madhouse",
                    Genres = new[] { "Macəra", "Dram", "Fantastika" },
                    Color = "#bbf1a1",
                    Poster = "cover/large/bx154587-qQTzQnEJJ3oB.jpg",
                    Banner = "banner/154587-ivXNJ23SM1xB.jpg",
                    TrailerId = "tR8YH0G67Rk",
                    Episodes = new[]
                    {
                        new[] { "Səyahətin sonu", "https://img1.ak.crunchyroll.com/i/spire1-tmb/0a540e01e5d00a998a241d1ea23181ad1695991424_full.jpg", "tR8YH0G67Rk" },
                        new[] { "Sehr olmasa da olardı", "https://img1.ak.crunchyroll.com/i/spire1-tmb/747ed837208f39c176f3bf2b21e619cf1695997330_full.jpg", "X3Y9esqDspY" },
                        new[] { "Öldürən sehr", "https://img1.ak.crunchyroll.com/i/spire1-tmb/f5297f95ee0122d9fa2338bc02e2f0841695997426_full.jpg", "VNGnINmsrF8" },
                        new[] { "Ruhların dincəldiyi torpaq", "https://img1.ak.crunchyroll.com/i/spire2-tmb/be41aa39b17e6af8505008be17704fc21695997457_full.jpg", "RH-FcW94z00" },
                        new[] { "Ölülərin kabusu", "https://img1.ak.crunchyroll.com/i/spire4-tmb/5511652dd902e2c68713a059d79524681696586792_full.jpg", "WTUkzIG8ZeE" }
                    }
                },
                new SeedAnime
                {
                    Title = "Solo Leveling",
                    Description = "Ən zəif ovçu Jinwoo ölümcül zindandan sağ çıxır və tək özünün gördüyü bir sistemlə güclənməyə başlayır.",
                    Year = 2024,
                    Rating = 8.0,
                    Views = 11852,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "A-1 Pictures",
                    Genres = new[] { "Döyüş", "Macəra", "Fantastika" },
                    Color = "#35bbf1",
                    Poster = "cover/large/bx151807-it355ZgzquUd.png",
                    Banner = "banner/151807-37yfQA3ym8PA.jpg",
                    TrailerId = "HkIKAnwLZCw",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/HkIKAnwLZCw/hqdefault.jpg", "HkIKAnwLZCw" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/BIBXA1Tpp8U/hqdefault.jpg", "BIBXA1Tpp8U" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/byJ7pxxhaDY/hqdefault.jpg", "byJ7pxxhaDY" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/k7OooFaXW5Q/hqdefault.jpg", "k7OooFaXW5Q" }
                    }
                },
                new SeedAnime
                {
                    Title = "Blue Lock",
                    Description = "Üç yüz gənc hücumçu bir binaya qapadılır. Oradan yalnız biri dünyanın ən yaxşı forvardı kimi çıxacaq.",
                    Year = 2022,
                    Rating = 7.9,
                    Views = 8533,
                    IsOngoing = false,
                    IsFeatured = true,
                    Studio = "8bit",
                    Genres = new[] { "Döyüş", "Dram", "İdman" },
                    Color = "#286be4",
                    Poster = "cover/large/bx137822-U8naszP96vzC.png",
                    Banner = "banner/137822-oevspckMGLuY.jpg",
                    TrailerId = "5YBL7fx94RU",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/5YBL7fx94RU/hqdefault.jpg", "5YBL7fx94RU" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/g9gB5OCtIT4/hqdefault.jpg", "g9gB5OCtIT4" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/PcPQzks4m3A/hqdefault.jpg", "PcPQzks4m3A" }
                    }
                },
                new SeedAnime
                {
                    Title = "Fullmetal Alchemist: Brotherhood",
                    Description = "Qadağan olunmuş kimya iki qardaşın bədənini əlindən alır. Edward və Alphonse itirdiklərini qaytarmaq üçün Fəlsəfə daşını axtarır.",
                    Year = 2009,
                    Rating = 9.0,
                    Views = 18858,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Bones",
                    Genres = new[] { "Döyüş", "Macəra", "Dram", "Fantastika" },
                    Color = "#e4c993",
                    Poster = "cover/large/bx5114-nSWCgQlmOMtj.jpg",
                    Banner = "banner/5114-q0V5URebphSG.jpg",
                    TrailerId = "1ac3_YdSSy0",
                    Episodes = new[]
                    {
                        new[] { "Polad kimyagər", "https://img1.ak.crunchyroll.com/i/spire2-tmb/bba713cd933d6eadd690fcf477cfb2c21471054462_full.jpg", "1ac3_YdSSy0" },
                        new[] { "İlk gün", "https://img1.ak.crunchyroll.com/i/spire1-tmb/ddf59534e12f0ce000c42b163132071f1471781407_full.jpg", "9iJpoSNoAv4" },
                        new[] { "Bidət şəhəri", "https://img1.ak.crunchyroll.com/i/spire4-tmb/f132b5b37031a79cb9dad9c6826a14ad1471053084_full.jpg", "1ac3_YdSSy0" },
                        new[] { "Kimyagərin iztirabı", "https://img1.ak.crunchyroll.com/i/spire2-tmb/3f276f5812009f0eceb394917a4d28041471054353_full.jpg", "9iJpoSNoAv4" },
                        new[] { "Kədər yağışı", "https://img1.ak.crunchyroll.com/i/spire3-tmb/6837dd1a4853c5d8a556dd40301260f51471049493_full.jpg", "1ac3_YdSSy0" }
                    }
                },
                new SeedAnime
                {
                    Title = "One Punch Man",
                    Description = "Saitama hər düşməni bir yumruqla yenir. Problemi də elə budur: artıq heç bir döyüş ona maraqlı deyil.",
                    Year = 2015,
                    Rating = 8.2,
                    Views = 19733,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Madhouse",
                    Genres = new[] { "Döyüş", "Komediya", "Elmi fantastika", "Fövqəltəbii" },
                    Color = "#e4ae5d",
                    Poster = "cover/large/bx21087-B5DHjqZ3kW4b.jpg",
                    Banner = "banner/21087-sHb9zUZFsHe1.jpg",
                    TrailerId = "RzmFKUDOUgw",
                    Episodes = new[]
                    {
                        new[] { "Ən güclü adam", "https://img1.ak.crunchyroll.com/i/spire4-tmb/f6e652a05c944ef5a4df2f343868b6211558480512_full.jpg", "RzmFKUDOUgw" },
                        new[] { "Tənha kiborq", "https://img1.ak.crunchyroll.com/i/spire2-tmb/bc8a832dc242d852af39a6d7bf87786f1558480870_full.jpg", "NezvLw2gRAY" },
                        new[] { "Vasvası alim", "https://img1.ak.crunchyroll.com/i/spire2-tmb/d1e3243500923d6dc3b5e6c65c2ae8171558480999_full.jpg", "_YTSMopxyqY" },
                        new[] { "Müasir ninca", "https://img1.ak.crunchyroll.com/i/spire1-tmb/d011fbf6561f12e1dde8e87a1ffa3da11558481287_full.jpg", "RzmFKUDOUgw" },
                        new[] { "Ən böyük ustad", "https://img1.ak.crunchyroll.com/i/spire4-tmb/c1ed29b536d5ee93654d09f66ba01e4c1558481480_full.jpg", "NezvLw2gRAY" }
                    }
                },
                new SeedAnime
                {
                    Title = "Bleach",
                    Description = "Ruhları görən Ichigo bir gecədə ruh biçəninə çevrilir və şəhərini qaranlıq varlıqlardan qorumağa başlayır.",
                    Year = 2004,
                    Rating = 7.9,
                    Views = 13670,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Studio Pierrot",
                    Genres = new[] { "Döyüş", "Macəra", "Fövqəltəbii" },
                    Color = "#f1a150",
                    Poster = "cover/large/bx269-d2GmRkJbMopq.png",
                    Banner = "banner/269-08ar2HJOUAuL.jpg",
                    TrailerId = "7wwHPzRX-6s",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/7wwHPzRX-6s/hqdefault.jpg", "7wwHPzRX-6s" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/fzR82oXbjnY/hqdefault.jpg", "fzR82oXbjnY" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/53_QT4NSB48/hqdefault.jpg", "53_QT4NSB48" }
                    }
                },
                new SeedAnime
                {
                    Title = "Vinland Saga",
                    Description = "Atasının qisasını almaq istəyən Thorfinn vikinqlərin arasında böyüyür və əsl döyüşçünün kim olduğunu axtarır.",
                    Year = 2019,
                    Rating = 8.7,
                    Views = 14260,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Wit Studio",
                    Genres = new[] { "Döyüş", "Macəra", "Dram" },
                    Color = "#f16b5d",
                    Poster = "cover/large/bx101348-2fhDFPCuMNiz.jpg",
                    Banner = "banner/101348-pivKKffCAwAY.jpg",
                    TrailerId = "5xqEp7R9SYM",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/5xqEp7R9SYM/hqdefault.jpg", "5xqEp7R9SYM" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/6pX93dXfH9s/hqdefault.jpg", "6pX93dXfH9s" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/HSwWYEUhIYc/hqdefault.jpg", "HSwWYEUhIYc" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/GUlTTqc4peM/hqdefault.jpg", "GUlTTqc4peM" }
                    }
                },
                new SeedAnime
                {
                    Title = "Dan Da Dan",
                    Description = "Momo ruhlara, Okarun isə yadplanetlilərə inanır. Bir gecədə hər ikisinin haqlı olduğu üzə çıxır.",
                    Year = 2024,
                    Rating = 8.3,
                    Views = 10218,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Science SARU",
                    Genres = new[] { "Döyüş", "Komediya", "Dram", "Romantika" },
                    Color = "#e47850",
                    Poster = "cover/large/bx171018-60q1B6GK2Ghb.jpg",
                    Banner = "banner/171018-SpwPNAduszXl.jpg",
                    TrailerId = "rJo1MnsuxyY",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/rJo1MnsuxyY/hqdefault.jpg", "rJo1MnsuxyY" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/F2utpez5t3g/hqdefault.jpg", "F2utpez5t3g" }
                    }
                },
                new SeedAnime
                {
                    Title = "Tokyo Revengers",
                    Description = "Takemichi keçmişə qayıdıb sevdiyi qızı xilas etmək üçün gələcəyin ən təhlükəli dəstəsinə qoşulur.",
                    Year = 2021,
                    Rating = 7.7,
                    Views = 11526,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "LIDENFILMS",
                    Genres = new[] { "Döyüş", "Dram", "Romantika", "Fövqəltəbii" },
                    Color = "#f1865d",
                    Poster = "cover/large/bx120120-cWDmnmeEntSe.jpg",
                    Banner = "banner/120120-UDYgoHA69peT.jpg",
                    TrailerId = "nYQUVwwD-H4",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/nYQUVwwD-H4/hqdefault.jpg", "nYQUVwwD-H4" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/wXvnmUg8I0M/hqdefault.jpg", "wXvnmUg8I0M" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/OTlNyYfkM1s/hqdefault.jpg", "OTlNyYfkM1s" }
                    }
                },
                new SeedAnime
                {
                    Title = "Sword Art Online",
                    Description = "On min oyunçu virtual dünyada qapalı qalır. Çıxış tək yolla olur: yüzüncü mərtəbəyə çatmaq, oyunda ölən isə həqiqətən ölür.",
                    Year = 2012,
                    Rating = 7.0,
                    Views = 18571,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "A-1 Pictures",
                    Genres = new[] { "Döyüş", "Macəra", "Fantastika", "Romantika" },
                    Color = "#e4bb5d",
                    Poster = "cover/large/bx11757-SxYDUzdr9rh2.jpg",
                    Banner = "banner/11757-TlEEV9weG4Ag.jpg",
                    TrailerId = "C8Jl_-b7ju0",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/C8Jl_-b7ju0/hqdefault.jpg", "C8Jl_-b7ju0" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/K0Ghr_rbJmQ/hqdefault.jpg", "K0Ghr_rbJmQ" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/32FLqOWjUfI/hqdefault.jpg", "32FLqOWjUfI" }
                    }
                },
                new SeedAnime
                {
                    Title = "Your Name",
                    Description = "Tokioda yaşayan oğlan və dağ kəndindəki qız səhərlər bir-birinin bədənində oyanır.",
                    Year = 2016,
                    Rating = 8.6,
                    Views = 18474,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "CoMix Wave",
                    Genres = new[] { "Dram", "Romantika", "Fövqəltəbii" },
                    Color = "#0da1e4",
                    Poster = "cover/large/bx21519-SUo3ZQuCbYhJ.png",
                    Banner = "banner/21519-1ayMXgNlmByb.jpg",
                    TrailerId = "k4xGqY5IDBE",
                    Episodes = new[]
                    {
                        new[] { "Film", "https://i.ytimg.com/vi/k4xGqY5IDBE/hqdefault.jpg", "k4xGqY5IDBE" }
                    }
                },
                new SeedAnime
                {
                    Title = "Mob Psycho 100",
                    Description = "Dünyanın ən güclü ekstrasensi olan Mob sadəcə adi məktəbli kimi yaşamaq istəyir.",
                    Year = 2016,
                    Rating = 8.4,
                    Views = 16201,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Bones",
                    Genres = new[] { "Döyüş", "Komediya", "Dram", "Psixoloji" },
                    Color = "#d65d1a",
                    Poster = "cover/large/bx21507-6YUSbh2m0N1p.jpg",
                    Banner = "banner/21507-Qx8bGsLXUgLo.jpg",
                    TrailerId = "mV39saBlBLI",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/mV39saBlBLI/hqdefault.jpg", "mV39saBlBLI" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/Pr43Sayk37s/hqdefault.jpg", "Pr43Sayk37s" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/Ah7lTT-NKMw/hqdefault.jpg", "Ah7lTT-NKMw" }
                    }
                },
                new SeedAnime
                {
                    Title = "Code Geass",
                    Description = "Sürgün edilmiş şahzadə Lelouch insanlara əmr vermək gücü qazanır və maska altında imperiyaya qarşı üsyan qaldırır.",
                    Year = 2006,
                    Rating = 8.5,
                    Views = 13062,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Sunrise",
                    Genres = new[] { "Döyüş", "Dram", "Elmi fantastika", "Triller" },
                    Color = "#c9d678",
                    Poster = "cover/large/bx1575-hsmWM2ydNm1m.jpg",
                    Banner = "banner/1575.jpg",
                    TrailerId = "XEnsmqxJr-I",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/XEnsmqxJr-I/hqdefault.jpg", "XEnsmqxJr-I" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/Vi_0ytFK7NY/hqdefault.jpg", "Vi_0ytFK7NY" }
                    }
                },
                new SeedAnime
                {
                    Title = "Dr. Stone",
                    Description = "Bütün insanlar daşa dönür. Minlərlə il sonra oyanan Senku elmin köməyi ilə sivilizasiyanı sıfırdan qurur.",
                    Year = 2019,
                    Rating = 8.1,
                    Views = 14331,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "TMS Entertainment",
                    Genres = new[] { "Döyüş", "Macəra", "Komediya", "Elmi fantastika" },
                    Color = "#c9d678",
                    Poster = "cover/large/bx105333-GybuoSoOZfpH.jpg",
                    Banner = "banner/105333-KWKGvBM8Hyga.jpg",
                    TrailerId = "pon9R5n5dMk",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/pon9R5n5dMk/hqdefault.jpg", "pon9R5n5dMk" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/QqgqrrFbw3g/hqdefault.jpg", "QqgqrrFbw3g" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/xR0mAOlclHg/hqdefault.jpg", "xR0mAOlclHg" }
                    }
                },
                new SeedAnime
                {
                    Title = "Kaguya-sama: Love is War",
                    Description = "İki dahi bir-birini sevir, amma heç biri birinci etiraf etmək istəmir. Beləcə sevgi savaşa çevrilir.",
                    Year = 2019,
                    Rating = 8.3,
                    Views = 14455,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "A-1 Pictures",
                    Genres = new[] { "Komediya", "Psixoloji", "Romantika", "Gündəlik həyat" },
                    Color = "#e45086",
                    Poster = "cover/large/bx101921-ufrjLzhSz7L1.jpg",
                    Banner = "banner/101921-GgvvFhlNhzlF.jpg",
                    TrailerId = "IwpJJiQkZzI",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/IwpJJiQkZzI/hqdefault.jpg", "IwpJJiQkZzI" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/_NkxM_uLUpw/hqdefault.jpg", "_NkxM_uLUpw" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/RN4FFgHpAZo/hqdefault.jpg", "RN4FFgHpAZo" }
                    }
                },
                new SeedAnime
                {
                    Title = "A Silent Voice",
                    Description = "Uşaqlıqda eşitməyən qıza zülm edən Shoya illər sonra onu tapıb üzr istəmək qərarına gəlir.",
                    Year = 2016,
                    Rating = 8.8,
                    Views = 18612,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Kyoto Animation",
                    Genres = new[] { "Dram", "Romantika", "Gündəlik həyat" },
                    Color = "#5dbbe4",
                    Poster = "cover/large/bx20954-sYRfE5jQRtSB.jpg",
                    Banner = "banner/20954-f30bHMXa5Qoe.jpg",
                    TrailerId = "Sy4bPCuzfiQ",
                    Episodes = new[]
                    {
                        new[] { "Film", "https://i.ytimg.com/vi/Sy4bPCuzfiQ/hqdefault.jpg", "Sy4bPCuzfiQ" }
                    }
                },
                new SeedAnime
                {
                    Title = "Oshi no Ko",
                    Description = "Məşhur aydolun uşağı kimi yenidən doğulan həkim şou-biznesin qaranlıq tərəfini öyrənir.",
                    Year = 2023,
                    Rating = 8.4,
                    Views = 8608,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Doga Kobo",
                    Genres = new[] { "Dram", "Sirr", "Psixoloji", "Fövqəltəbii" },
                    Color = "#ff35c9",
                    Poster = "cover/large/bx150672-WqmmwZ4nMzAy.png",
                    Banner = "banner/150672-ISwoA0eS722H.jpg",
                    TrailerId = "gKWEUJ4r5do",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/gKWEUJ4r5do/hqdefault.jpg", "gKWEUJ4r5do" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/QMuajQlx64c/hqdefault.jpg", "QMuajQlx64c" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/JGYY6Pui5Kc/hqdefault.jpg", "JGYY6Pui5Kc" }
                    }
                },
                new SeedAnime
                {
                    Title = "Fairy Tail",
                    Description = "Gənc sehrbaz Lucy ən səs-küylü gildiyaya, əjdaha ovçusu Natsunun yanına qoşulur.",
                    Year = 2009,
                    Rating = 7.2,
                    Views = 9798,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Satelight",
                    Genres = new[] { "Döyüş", "Macəra", "Komediya", "Fantastika" },
                    Color = "#e45d50",
                    Poster = "cover/medium/b6702-KI4qgSMyI8Pm.png",
                    Banner = "banner/6702-VSHyctSAeUBS.jpg",
                    TrailerId = "SKp0okAo-fA",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/SKp0okAo-fA/hqdefault.jpg", "SKp0okAo-fA" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/usaOd9A00U0/hqdefault.jpg", "usaOd9A00U0" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/3AhiXydytVc/hqdefault.jpg", "3AhiXydytVc" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/DDXd4o_XBeE/hqdefault.jpg", "DDXd4o_XBeE" }
                    }
                },
                new SeedAnime
                {
                    Title = "Neon Genesis Evangelion",
                    Description = "On dörd yaşlı Shinji bəşəriyyəti qoruyan nəhəng Evaya minməyə məcbur olur.",
                    Year = 1995,
                    Rating = 8.3,
                    Views = 12839,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "GAINAX",
                    Genres = new[] { "Döyüş", "Dram", "Sirr", "Psixoloji" },
                    Color = "#f17843",
                    Poster = "cover/large/bx30-AI1zr74Dh4ye.jpg",
                    Banner = "banner/30-gEMoHHIqxDgN.jpg",
                    TrailerId = "kOH2_8MkgZY",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/kOH2_8MkgZY/hqdefault.jpg", "kOH2_8MkgZY" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/v1pWyWIu8x4/hqdefault.jpg", "v1pWyWIu8x4" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/gVp9DEbrygE/hqdefault.jpg", "gVp9DEbrygE" }
                    }
                },
                new SeedAnime
                {
                    Title = "The Apothecary Diaries",
                    Description = "Saraya satılan əczaçı qız Maomao zəhərlər haqqında biliyi ilə saray sirlərini açır.",
                    Year = 2023,
                    Rating = 8.7,
                    Views = 8914,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "OLM",
                    Genres = new[] { "Dram", "Sirr" },
                    Color = "#f1865d",
                    Poster = "cover/large/bx161645-QLbzHXiYRgV2.jpg",
                    Banner = "banner/161645-oqzTZYIvviWI.jpg",
                    TrailerId = "oyHqh8ue4zw",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/oyHqh8ue4zw/hqdefault.jpg", "oyHqh8ue4zw" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/iVAWwYzAlVs/hqdefault.jpg", "iVAWwYzAlVs" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/3BYutu3Pf_0/hqdefault.jpg", "3BYutu3Pf_0" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/NjaNa4lO6a4/hqdefault.jpg", "NjaNa4lO6a4" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/YvNvvUeCztE/hqdefault.jpg", "YvNvvUeCztE" }
                    }
                },
                new SeedAnime
                {
                    Title = "Re:Zero",
                    Description = "Başqa dünyaya düşən Subaru hər öləndə müəyyən ana qayıdır. Sevdiklərini qurtarmaq üçün bu ağrını təkrar-təkrar yaşayır.",
                    Year = 2016,
                    Rating = 8.1,
                    Views = 16212,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "White Fox",
                    Genres = new[] { "Döyüş", "Macəra", "Dram", "Fantastika" },
                    Color = "#f150ae",
                    Poster = "cover/large/bx21355-wRVUrGxpvIQQ.jpg",
                    Banner = "banner/21355-f9SjOfEJMk5P.jpg",
                    TrailerId = "vFfXjuVA1Jk",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/vFfXjuVA1Jk/hqdefault.jpg", "vFfXjuVA1Jk" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/HI3JBI5pENg/hqdefault.jpg", "HI3JBI5pENg" }
                    }
                },
                new SeedAnime
                {
                    Title = "The Promised Neverland",
                    Description = "Xoşbəxt uşaq evinin uşaqları bura niyə saxlandıqlarını öyrənir və qaçış planı qurur.",
                    Year = 2019,
                    Rating = 8.3,
                    Views = 16262,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "CloverWorks",
                    Genres = new[] { "Dram", "Fantastika", "Dəhşət", "Sirr" },
                    Color = "#e4ae50",
                    Poster = "cover/large/bx101759-8UR7r9MNVpz2.jpg",
                    Banner = "banner/101759-MhlCoeqnODso.jpg",
                    TrailerId = "ApLudqucq-s",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/ApLudqucq-s/hqdefault.jpg", "ApLudqucq-s" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/DXNXOsZqc28/hqdefault.jpg", "DXNXOsZqc28" }
                    }
                },
                new SeedAnime
                {
                    Title = "Violet Evergarden",
                    Description = "Müharibədən sonra başqaları üçün məktub yazan Violet \"səni sevirəm\" sözünün mənasını axtarır.",
                    Year = 2018,
                    Rating = 8.5,
                    Views = 14131,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Kyoto Animation",
                    Genres = new[] { "Dram", "Fantastika", "Gündəlik həyat" },
                    Color = "#3586e4",
                    Poster = "cover/large/bx21827-ubzq619ZA2E9.png",
                    Banner = "banner/21827-ROucgYiiiSpR.jpg",
                    TrailerId = "_grmduuECm4",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/_grmduuECm4/hqdefault.jpg", "_grmduuECm4" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/T6TqdAkREJk/hqdefault.jpg", "T6TqdAkREJk" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/CcJvT_aiKMA/hqdefault.jpg", "CcJvT_aiKMA" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/BUfSen2rYQs/hqdefault.jpg", "BUfSen2rYQs" }
                    }
                },
                new SeedAnime
                {
                    Title = "Spirited Away",
                    Description = "Ruhlar dünyasına düşən Chihiro valideynlərini qurtarmaq üçün cadugərin hamamında işləməyə başlayır.",
                    Year = 2001,
                    Rating = 8.6,
                    Views = 12398,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Studio Ghibli",
                    Genres = new[] { "Macəra", "Dram", "Fantastika", "Fövqəltəbii" },
                    Color = "#e45d5d",
                    Poster = "cover/large/bx199-sWefXJvXkDOb.jpg",
                    Banner = "banner/199-Sm2RU5PSqw7T.jpg",
                    TrailerId = "ByXuk9QqQkk",
                    Episodes = new[]
                    {
                        new[] { "Film", "https://i.ytimg.com/vi/ByXuk9QqQkk/hqdefault.jpg", "ByXuk9QqQkk" }
                    }
                },
                new SeedAnime
                {
                    Title = "Assassination Classroom",
                    Description = "Ayı partladan sarı məxluq bir sinfə müəllim olur. Şagirdlərin tapşırığı isə il bitməmiş onu öldürməkdir.",
                    Year = 2015,
                    Rating = 7.9,
                    Views = 16170,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Lerche",
                    Genres = new[] { "Döyüş", "Komediya", "Dram", "Fövqəltəbii" },
                    Color = "#f1e45d",
                    Poster = "cover/large/bx20755-dWrhs569YGUO.jpg",
                    Banner = "banner/20755-D4ipww9U8YkC.jpg",
                    TrailerId = "vAuTJFzjNLs",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/vAuTJFzjNLs/hqdefault.jpg", "vAuTJFzjNLs" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/CQZR3XNqDwo/hqdefault.jpg", "CQZR3XNqDwo" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/AVss5CGbNPA/hqdefault.jpg", "AVss5CGbNPA" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/Mbc1i7QZW9E/hqdefault.jpg", "Mbc1i7QZW9E" }
                    }
                },
                new SeedAnime
                {
                    Title = "Parasyte",
                    Description = "Yad parazit Shinichinin beyni əvəzinə sağ əlini ələ keçirir. İndi ikisi birlikdə sağ qalmalıdır.",
                    Year = 2014,
                    Rating = 8.1,
                    Views = 12891,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Madhouse",
                    Genres = new[] { "Döyüş", "Dram", "Dəhşət", "Psixoloji" },
                    Color = "#285086",
                    Poster = "cover/large/bx20623-dUARfggnNDOe.jpg",
                    Banner = "banner/20623-xb9PPf8rGOsG.jpg",
                    TrailerId = "2ilVWE9uw88",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/2ilVWE9uw88/hqdefault.jpg", "2ilVWE9uw88" }
                    }
                },
                new SeedAnime
                {
                    Title = "Fire Force",
                    Description = "İnsanların birdən alovlandığı Tokioda ayaqlarından od çıxan Shinra xüsusi yanğınsöndürənlərə qoşulur.",
                    Year = 2019,
                    Rating = 7.6,
                    Views = 12518,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "david production",
                    Genres = new[] { "Döyüş", "Dram", "Elmi fantastika", "Fövqəltəbii" },
                    Color = "#f1bb28",
                    Poster = "cover/large/bx105310-2PKUvoaA6fTn.jpg",
                    Banner = "banner/105310-ygGL9yweZM2Q.jpg",
                    TrailerId = "Dpae4acLLeA",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/Dpae4acLLeA/hqdefault.jpg", "Dpae4acLLeA" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/JQc2JWkPgQo/hqdefault.jpg", "JQc2JWkPgQo" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/nz-VCl7yUAw/hqdefault.jpg", "nz-VCl7yUAw" }
                    }
                },
                new SeedAnime
                {
                    Title = "KonoSuba",
                    Description = "Gülünc şəkildə ölən Kazuma fantastik dünyaya köhnəlmiş bir ilahə ilə gedir və oradakı komandası heç nəyə yaramır.",
                    Year = 2016,
                    Rating = 7.9,
                    Views = 13397,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Studio DEEN",
                    Genres = new[] { "Macəra", "Komediya", "Fantastika" },
                    Color = "#5daee4",
                    Poster = "cover/large/bx21202-mPOr80AEjUcZ.png",
                    Banner = "banner/21202-UWijdV7RMnXo.jpg",
                    TrailerId = "NU87y-38glA",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/NU87y-38glA/hqdefault.jpg", "NU87y-38glA" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/8PxRJB3NPRQ/hqdefault.jpg", "8PxRJB3NPRQ" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/9jVxMt845AY/hqdefault.jpg", "9jVxMt845AY" }
                    }
                },
                new SeedAnime
                {
                    Title = "Your Lie in April",
                    Description = "Pianonun səsini artıq eşitməyən Kosei azad ruhlu skripkaçı Kaori ilə tanış olur və yenidən səhnəyə qayıdır.",
                    Year = 2014,
                    Rating = 8.4,
                    Views = 15838,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "A-1 Pictures",
                    Genres = new[] { "Dram", "Romantika", "Gündəlik həyat" },
                    Color = "#e4bb50",
                    Poster = "cover/large/bx20665-TLgkL8T8IRFd.png",
                    Banner = "banner/20665-j4kSsfhfkM24.jpg",
                    TrailerId = "3aL0gDZtFbE",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/3aL0gDZtFbE/hqdefault.jpg", "3aL0gDZtFbE" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/PcMRAe-6zds/hqdefault.jpg", "PcMRAe-6zds" }
                    }
                },
                new SeedAnime
                {
                    Title = "Hell's Paradise",
                    Description = "Edama məhkum ninca Gabimaru azadlıq üçün heç kimin sağ qayıtmadığı adada ölümsüzlük iksirini axtarır.",
                    Year = 2023,
                    Rating = 8.0,
                    Views = 9544,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "MAPPA",
                    Genres = new[] { "Döyüş", "Macəra", "Sirr", "Fövqəltəbii" },
                    Color = "#e4bb35",
                    Poster = "cover/large/bx128893-Gc2t8b8M0mVu.jpg",
                    Banner = "banner/128893-pAA7PjY8l7dy.jpg",
                    TrailerId = "t1Sqcxti0Ls",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/t1Sqcxti0Ls/hqdefault.jpg", "t1Sqcxti0Ls" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/JLe_NUnAZVs/hqdefault.jpg", "JLe_NUnAZVs" }
                    }
                },
                new SeedAnime
                {
                    Title = "Steins;Gate",
                    Description = "Özünü dəli alim adlandıran Okabe təsadüfən keçmişə mesaj göndərməyin yolunu tapır.",
                    Year = 2011,
                    Rating = 8.9,
                    Views = 15386,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "White Fox",
                    Genres = new[] { "Dram", "Psixoloji", "Elmi fantastika", "Triller" },
                    Color = "#ffd6ae",
                    Poster = "cover/large/bx9253-tIUXF2gfU8Sg.jpg",
                    Banner = "banner/n9253-JIhmKgBKsWUN.jpg",
                    TrailerId = "27OZc-ku6is",
                    Episodes = new[]
                    {
                        new[] { "Başlanğıcın və sonun proloqu", "https://img1.ak.crunchyroll.com/i/spire1-tmb/5b45600ea630f84863be018ed4f441681301790416_full.jpg", "27OZc-ku6is" },
                        new[] { "Zaman səyahəti paranoyası", "https://img1.ak.crunchyroll.com/i/spire1-tmb/10e9c80b4198f1a929960ca7f0a217b61302629556_full.jpg", "rDsCNz3pWUg" },
                        new[] { "Paralel proses paranoyası", "https://img1.ak.crunchyroll.com/i/spire2-tmb/77905f6d15c138a40287b53762a3c1241303159026_full.jpg", "27OZc-ku6is" },
                        new[] { "Tərcüməçi ilə görüş", "https://img1.ak.crunchyroll.com/i/spire1-tmb/0bf71acbf6c9391ad608ac83c8c75cb81303525699_full.jpg", "rDsCNz3pWUg" },
                        new[] { "Ulduz görüşü", "https://img1.ak.crunchyroll.com/i/spire3-tmb/a03f7f1e881e475a71ebb89514e3dd491303761175_full.jpg", "27OZc-ku6is" }
                    }
                },
                new SeedAnime
                {
                    Title = "Haikyuu!!",
                    Description = "Boyu balaca Hinata voleybolda ən yüksəyə tullanmaq istəyir. Komandada isə köhnə rəqibi Kageyama onu gözləyir.",
                    Year = 2014,
                    Rating = 8.3,
                    Views = 15019,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Production I.G",
                    Genres = new[] { "Komediya", "Dram", "İdman" },
                    Color = "#e48635",
                    Poster = "cover/large/bx20464-ooZUyBe4ptp9.png",
                    Banner = "banner/20464-PpYjO9cPN1gs.jpg",
                    TrailerId = "9kLRkH9zC5k",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/9kLRkH9zC5k/hqdefault.jpg", "9kLRkH9zC5k" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/-O1um6NXC5M/hqdefault.jpg", "-O1um6NXC5M" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/qK_ASmBoiz0/hqdefault.jpg", "qK_ASmBoiz0" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/kJfU5boNUIE/hqdefault.jpg", "kJfU5boNUIE" }
                    }
                },
                new SeedAnime
                {
                    Title = "Black Clover",
                    Description = "Sehrin hər şey olduğu dünyada Asta sehrsiz doğulub. Buna baxmayaraq Sehr Kralı olmaq istəyir.",
                    Year = 2017,
                    Rating = 7.9,
                    Views = 15421,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Studio Pierrot",
                    Genres = new[] { "Döyüş", "Macəra", "Komediya", "Fantastika" },
                    Color = "#d6c96b",
                    Poster = "cover/large/bx97940-fyh8o7gNbha0.png",
                    Banner = "banner/97940-1URQdQ4U1a0b.jpg",
                    TrailerId = "vUjAxk1qYzQ",
                    Episodes = new[]
                    {
                        new[] { "Asta və Yuno", "https://img1.ak.crunchyroll.com/i/spire4-tmb/8a285ca29aadb33852da5f78d661afc91507016863_full.jpg", "vUjAxk1qYzQ" },
                        new[] { "Oğlanların vədi", "https://img1.ak.crunchyroll.com/i/spire3-tmb/78d57c928cf2fdda64fe3c3bf5d3aef21507583255_full.jpg", "u0cu-T7C9bU" },
                        new[] { "Yonca krallığının paytaxtına", "https://img1.ak.crunchyroll.com/i/spire4-tmb/dca8e525f3374bbcab5ddf6a066e25a61508198365_full.jpg", "4MYo8FfiXMA" },
                        new[] { "Sehrli cəngavər imtahanı", "https://img1.ak.crunchyroll.com/i/spire4-tmb/6cfebb94f6ae960c88c71e101a8f0d841508803254_full.jpg", "eyI4mP7OVIA" },
                        new[] { "Sehr kralına gedən yol", "https://img1.ak.crunchyroll.com/i/spire1-tmb/045e27466e72533d77ab57b1242159fa1509404722_full.jpg", "vUjAxk1qYzQ" }
                    }
                },
                new SeedAnime
                {
                    Title = "That Time I Got Reincarnated as a Slime",
                    Description = "Adi ofis işçisi başqa dünyada selik kimi doğulur və dostları ilə öz ölkəsini qurur.",
                    Year = 2018,
                    Rating = 8.0,
                    Views = 12087,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "8bit",
                    Genres = new[] { "Döyüş", "Macəra", "Komediya", "Fantastika" },
                    Color = "#5daef1",
                    Poster = "cover/large/bx101280-tDxCVJm714nt.jpg",
                    Banner = "banner/101280-9t7J3774n955.jpg",
                    TrailerId = "QsS7AzXCwKA",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/QsS7AzXCwKA/hqdefault.jpg", "QsS7AzXCwKA" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/hNOrKMH9vCQ/hqdefault.jpg", "hNOrKMH9vCQ" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/xhGFvATX-cE/hqdefault.jpg", "xhGFvATX-cE" }
                    }
                },
                new SeedAnime
                {
                    Title = "Bungo Stray Dogs",
                    Description = "Uşaq evindən qovulan Atsushi fövqəlgüclü dedektivlərin agentliyinə düşür.",
                    Year = 2016,
                    Rating = 7.7,
                    Views = 10828,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Bones",
                    Genres = new[] { "Döyüş", "Komediya", "Sirr", "Fövqəltəbii" },
                    Color = "#e4bb50",
                    Poster = "cover/large/bx21311-hAXyT8Yoh6G9.jpg",
                    Banner = "banner/21311-oVJYXoU38Lm5.jpg",
                    TrailerId = "GGsohezPRXU",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/GGsohezPRXU/hqdefault.jpg", "GGsohezPRXU" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/aeX94e7V0_w/hqdefault.jpg", "aeX94e7V0_w" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/6ySfGSAbNc0/hqdefault.jpg", "6ySfGSAbNc0" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/Bro64355Kws/hqdefault.jpg", "Bro64355Kws" }
                    }
                },
                new SeedAnime
                {
                    Title = "Soul Eater",
                    Description = "Ölüm məktəbinin şagirdləri silaha çevrilən dostları ilə pis ruhları ovlayır.",
                    Year = 2008,
                    Rating = 7.7,
                    Views = 10198,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Bones",
                    Genres = new[] { "Döyüş", "Macəra", "Komediya", "Fantastika" },
                    Color = "#e4bb5d",
                    Poster = "cover/large/bx3588-fSMggQoFSbUI.png",
                    Banner = "banner/3588-rpnVOMaLD3is.jpg",
                    TrailerId = "pcAigv_MQAo",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/pcAigv_MQAo/hqdefault.jpg", "pcAigv_MQAo" }
                    }
                },
                new SeedAnime
                {
                    Title = "Horimiya",
                    Description = "Məktəbdə bir cür, evdə başqa cür görünən Hori və Miyamura bir-birinin sirrini öyrənir.",
                    Year = 2021,
                    Rating = 8.1,
                    Views = 14151,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "CloverWorks",
                    Genres = new[] { "Komediya", "Romantika", "Gündəlik həyat" },
                    Color = "#5dc9f1",
                    Poster = "cover/large/bx124080-3i22mRVPBS0T.jpg",
                    Banner = "banner/124080-ARyLAHHgikRq.jpg",
                    TrailerId = "tryurXgGqkI",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/tryurXgGqkI/hqdefault.jpg", "tryurXgGqkI" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/sZNb0jxVmF4/hqdefault.jpg", "sZNb0jxVmF4" }
                    }
                },
                new SeedAnime
                {
                    Title = "Cowboy Bebop",
                    Description = "2071-ci ildə kosmosda mükafat ovçuluğu edən Spike və heyəti pul dalınca qaçır, keçmiş isə onların dalınca.",
                    Year = 1998,
                    Rating = 8.6,
                    Views = 12063,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Sunrise",
                    Genres = new[] { "Döyüş", "Macəra", "Dram", "Elmi fantastika" },
                    Color = "#f16b50",
                    Poster = "cover/large/bx1-GCsPm7waJ4kS.png",
                    Banner = "banner/1-OquNCNB6srGe.jpg",
                    TrailerId = "OhNwckCLzis",
                    Episodes = new[]
                    {
                        new[] { "Asteroid bluzu", "https://img1.ak.crunchyroll.com/i/spire2-tmb/e3a45e86c597fe16f02d29efcadedcd81473268732_full.jpg", "OhNwckCLzis" },
                        new[] { "Avara it", "https://img1.ak.crunchyroll.com/i/spire3-tmb/0eea0ce5c2a92b72fd633e5cbabd17b81473277532_full.jpg", "OhNwckCLzis" },
                        new[] { "Honki-tonk qadınları", "https://img1.ak.crunchyroll.com/i/spire4-tmb/f007ab7cb899b5ca83b8e8d07a1067d51473125168_full.jpg", "OhNwckCLzis" },
                        new[] { "Qapı qarışıqlığı", "https://img1.ak.crunchyroll.com/i/spire4-tmb/8395f1edb9b86ec69777bdd84a9bf7921473115214_full.jpg", "OhNwckCLzis" },
                        new[] { "Düşmüş mələklərin balladası", "https://img1.ak.crunchyroll.com/i/spire3-tmb/180d486bb9c563491f417eea1985c1de1473112114_full.jpg", "OhNwckCLzis" }
                    }
                },
                new SeedAnime
                {
                    Title = "Erased",
                    Description = "Satoru faciədən bir neçə dəqiqə əvvələ qayıda bilir. Bu dəfə isə on səkkiz il əvvələ, sinif yoldaşının itdiyi qışa düşür.",
                    Year = 2016,
                    Rating = 8.1,
                    Views = 15600,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "A-1 Pictures",
                    Genres = new[] { "Dram", "Sirr", "Psixoloji", "Fövqəltəbii" },
                    Color = "#f1a150",
                    Poster = "cover/large/bx21234-XmqW39aQ9o7O.jpg",
                    Banner = "banner/21234-7lfSSPoMmwr2.jpg",
                    TrailerId = "TZzMOC-4k6M",
                    Episodes = new[]
                    {
                        new[] { "Gözümün önündən keçənlər", "https://img1.ak.crunchyroll.com/i/spire4-tmb/f5c1ffdbc113193c3082fcfa8cdd9d251452164264_full.jpg", "TZzMOC-4k6M" },
                        new[] { "Ovuc içi", "https://img1.ak.crunchyroll.com/i/spire1-tmb/40ae5ed9d4e711d7ffdc1ad4a00865f31452769271_full.jpg", "DwmxEAWjTQQ" },
                        new[] { "Xal", "https://img1.ak.crunchyroll.com/i/spire4-tmb/1df27c87bb4e4159c8fe6645f2b9b89a1453370144_full.jpg", "dky7my5xd2c" },
                        new[] { "Nailiyyət", "https://img1.ak.crunchyroll.com/i/spire1-tmb/63aa17aa9963cc3ef551ab69c9da92241453857861_full.jpg", "TZzMOC-4k6M" },
                        new[] { "Qaçış", "https://img1.ak.crunchyroll.com/i/spire2-tmb/40894538e882a8804214f621a8f600a51454356517_full.jpg", "DwmxEAWjTQQ" }
                    }
                },
                new SeedAnime
                {
                    Title = "The Seven Deadly Sins",
                    Description = "Şahzadə Elizabeth krallığı xilas etmək üçün xain sayılan yeddi əfsanəvi cəngavəri axtarır.",
                    Year = 2014,
                    Rating = 7.3,
                    Views = 13623,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "A-1 Pictures",
                    Genres = new[] { "Döyüş", "Macəra", "Komediya", "Fantastika" },
                    Color = "#e4861a",
                    Poster = "cover/large/bx20789-Ma5ouSYPkru9.jpg",
                    Banner = "banner/20789-qwG9GcxIrmVE.jpg",
                    TrailerId = "wxcvbL6o55M",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/wxcvbL6o55M/hqdefault.jpg", "wxcvbL6o55M" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/31r9IUcVcuk/hqdefault.jpg", "31r9IUcVcuk" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/ULP_6faadB4/hqdefault.jpg", "ULP_6faadB4" }
                    }
                },
                new SeedAnime
                {
                    Title = "86",
                    Description = "Pilotsuz sayılan döyüş maşınlarının içində əslində insanlar var. Lena onların səsini eşidən tək zabitdir.",
                    Year = 2021,
                    Rating = 8.3,
                    Views = 8554,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "A-1 Pictures",
                    Genres = new[] { "Döyüş", "Dram", "Elmi fantastika" },
                    Color = "#bbd6f1",
                    Poster = "cover/large/bx116589-KawXHB6sApFt.jpg",
                    Banner = "banner/116589-SqwYWzaZCdD5.jpg",
                    TrailerId = "VSdS29SDvn4",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/VSdS29SDvn4/hqdefault.jpg", "VSdS29SDvn4" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/Y6OE1TBLtJs/hqdefault.jpg", "Y6OE1TBLtJs" }
                    }
                },
                new SeedAnime
                {
                    Title = "Noragami",
                    Description = "Məbədi belə olmayan tanrı Yato beş yenə istənilən işi görür və günlərin birində Hiyori ilə qarşılaşır.",
                    Year = 2014,
                    Rating = 7.8,
                    Views = 13813,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Bones",
                    Genres = new[] { "Döyüş", "Macəra", "Komediya", "Fövqəltəbii" },
                    Color = "#bbe4f1",
                    Poster = "cover/large/bx20447-EoQXeygHaVCK.jpg",
                    Banner = "banner/20447-nlgQQzcgWbgw.jpg",
                    TrailerId = "IQnnwUXd_0U",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/IQnnwUXd_0U/hqdefault.jpg", "IQnnwUXd_0U" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/nI_2PqGZb-c/hqdefault.jpg", "nI_2PqGZb-c" }
                    }
                },
                new SeedAnime
                {
                    Title = "Psycho-Pass",
                    Description = "İnsanların cinayət ehtimalını ölçən sistem şəhəri idarə edir. Yeni müfəttiş Akane bu ədalətə şübhə etməyə başlayır.",
                    Year = 2012,
                    Rating = 8.1,
                    Views = 9152,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Production I.G",
                    Genres = new[] { "Döyüş", "Psixoloji", "Elmi fantastika", "Triller" },
                    Color = "#288686",
                    Poster = "cover/large/bx13601-i42VFuHpqEOJ.jpg",
                    Banner = "banner/13601-YrCmS1oY4uBZ.jpg",
                    TrailerId = "b_A_wsT5WQE",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/b_A_wsT5WQE/hqdefault.jpg", "b_A_wsT5WQE" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/CfQipxKwPbo/hqdefault.jpg", "CfQipxKwPbo" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/f1mMt1RUP8s/hqdefault.jpg", "f1mMt1RUP8s" }
                    }
                },
                new SeedAnime
                {
                    Title = "Classroom of the Elite",
                    Description = "Elit məktəbdə hər şey xalla ölçülür. Ən aşağı sinifdəki sakit Ayanokoji isə əsl gücünü gizlədir.",
                    Year = 2017,
                    Rating = 7.6,
                    Views = 11624,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Lerche",
                    Genres = new[] { "Dram", "Psixoloji" },
                    Color = "#bbf1a1",
                    Poster = "cover/large/bx98659-WNyPLIZDpGGY.jpg",
                    Banner = "banner/98659-u46B5RCNl9il.jpg",
                    TrailerId = "iYsx6w5PNno",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/iYsx6w5PNno/hqdefault.jpg", "iYsx6w5PNno" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/0mM3lQytac4/hqdefault.jpg", "0mM3lQytac4" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/Z11Ozjk0ufY/hqdefault.jpg", "Z11Ozjk0ufY" }
                    }
                },
                new SeedAnime
                {
                    Title = "Howl's Moving Castle",
                    Description = "Lənətlənib qarıya çevrilən Sophie sehrbaz Howlun gəzən qalasında sığınacaq tapır.",
                    Year = 2004,
                    Rating = 8.5,
                    Views = 9388,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Studio Ghibli",
                    Genres = new[] { "Macəra", "Dram", "Fantastika", "Romantika" },
                    Color = "#0daee4",
                    Poster = "cover/large/bx431-o8Lj3XkjHm2k.jpg",
                    Banner = "banner/431-fLBlvTgdqLCz.jpg",
                    TrailerId = "iwROgK94zcM",
                    Episodes = new[]
                    {
                        new[] { "Film", "https://i.ytimg.com/vi/iwROgK94zcM/hqdefault.jpg", "iwROgK94zcM" }
                    }
                },
                new SeedAnime
                {
                    Title = "The Rising of the Shield Hero",
                    Description = "Qalxan qəhrəmanı Naofumi böhtana düşüb hər şeyini itirir və güvənini yenidən qazanmaq üçün yola çıxır.",
                    Year = 2019,
                    Rating = 7.6,
                    Views = 11908,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Kinema Citrus",
                    Genres = new[] { "Döyüş", "Macəra", "Fantastika" },
                    Color = "#5dc9e4",
                    Poster = "cover/large/bx99263-LcazQwdlWzMy.jpg",
                    Banner = "banner/99263-IwkmdCTsDY1t.jpg",
                    TrailerId = "VKYmpq-V3Rs",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/VKYmpq-V3Rs/hqdefault.jpg", "VKYmpq-V3Rs" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/gMZDGyihTyc/hqdefault.jpg", "gMZDGyihTyc" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/Tj_5PZOlkpw/hqdefault.jpg", "Tj_5PZOlkpw" }
                    }
                },
                new SeedAnime
                {
                    Title = "Death Parade",
                    Description = "Ölən iki nəfər sirli bara düşür. Oynadıqları oyun ruhlarının hara gedəcəyini həll edir.",
                    Year = 2015,
                    Rating = 8.0,
                    Views = 11977,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "Madhouse",
                    Genres = new[] { "Dram", "Sirr", "Psixoloji", "Fövqəltəbii" },
                    Color = "#35a1f1",
                    Poster = "cover/large/nx20931-bktYqOcxPERi.jpg",
                    Banner = "banner/20931-xDhiTPZmtS3u.jpg",
                    TrailerId = "n9lr8jqI-24",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/n9lr8jqI-24/hqdefault.jpg", "n9lr8jqI-24" }
                    }
                },
                new SeedAnime
                {
                    Title = "Blue Exorcist",
                    Description = "Şeytanın oğlu olduğunu öyrənən Rin atasına qarşı çıxmaq üçün cin qovan olmağa qərar verir.",
                    Year = 2011,
                    Rating = 7.2,
                    Views = 11813,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "A-1 Pictures",
                    Genres = new[] { "Döyüş", "Fantastika", "Fövqəltəbii" },
                    Color = "#aed6f1",
                    Poster = "cover/large/bx9919-nXS7JOZrWHfS.jpg",
                    Banner = "banner/9919-S5idQm3GbZ80.jpg",
                    TrailerId = "0HHNeeXrysA",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/0HHNeeXrysA/hqdefault.jpg", "0HHNeeXrysA" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/0O7b4nTRy2A/hqdefault.jpg", "0O7b4nTRy2A" },
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/iOlSC4du5XU/hqdefault.jpg", "iOlSC4du5XU" }
                    }
                },
                new SeedAnime
                {
                    Title = "Toradora!",
                    Description = "Qorxunc baxışlı Ryuji və kiçik, amma hirsli Taiga bir-birinə sevdiklərini qazanmaqda kömək edir.",
                    Year = 2008,
                    Rating = 7.7,
                    Views = 13962,
                    IsOngoing = false,
                    IsFeatured = false,
                    Studio = "J.C.STAFF",
                    Genres = new[] { "Komediya", "Dram", "Romantika", "Gündəlik həyat" },
                    Color = "#e45d78",
                    Poster = "cover/large/bx4224-PXVMBLNwy2aF.jpg",
                    Banner = "banner/4224-iPUOHdMde27j.jpg",
                    TrailerId = "ya570uUgQNc",
                    Episodes = new[]
                    {
                        new[] { "Rəsmi treyler", "https://i.ytimg.com/vi/ya570uUgQNc/hqdefault.jpg", "ya570uUgQNc" }
                    }
                }
            };
        }
    }
}
