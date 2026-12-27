using AnimeStream.Core.Enums;

namespace AnimeStream.Buisnes.Helpers
{
    public static class DisplayHelper
    {
        public static string ToText(this AnimeStatus status)
        {
            switch (status)
            {
                case AnimeStatus.Ongoing:
                    return "Davam edir";
                case AnimeStatus.Completed:
                    return "Tamamlanıb";
                case AnimeStatus.Upcoming:
                    return "Tezliklə";
                default:
                    return "";
            }
        }

        public static string ToText(this PaymentStatus status)
        {
            switch (status)
            {
                case PaymentStatus.Paid:
                    return "Ödənilib";
                case PaymentStatus.Canceled:
                    return "Ləğv edilib";
                default:
                    return "Gözləyir";
            }
        }

        public static string ToDuration(this int seconds)
        {
            var time = TimeSpan.FromSeconds(seconds);
            return time.TotalHours >= 1 ? time.ToString(@"h\:mm\:ss") : time.ToString(@"m\:ss");
        }

        public static string ToTimeAgo(this DateTime date)
        {
            var diff = DateTime.UtcNow - date;

            if (diff.TotalMinutes < 1)
                return "indicə";
            if (diff.TotalHours < 1)
                return $"{(int)diff.TotalMinutes} dəqiqə əvvəl";
            if (diff.TotalDays < 1)
                return $"{(int)diff.TotalHours} saat əvvəl";
            if (diff.TotalDays < 30)
                return $"{(int)diff.TotalDays} gün əvvəl";

            return date.ToString("dd.MM.yyyy");
        }

        public static string ToShortNumber(this int number)
        {
            if (number >= 1000000)
                return (number / 1000000.0).ToString("0.#") + " mln";
            if (number >= 1000)
                return (number / 1000.0).ToString("0.#") + " min";

            return number.ToString();
        }
    }
}
