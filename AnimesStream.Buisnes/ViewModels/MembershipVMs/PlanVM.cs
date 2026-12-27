namespace AnimeStream.Buisnes.ViewModels.MembershipVMs
{
    public class PlanVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public int DurationDays { get; set; }

        public decimal MonthlyPrice => Math.Round(Price / DurationDays * 30, 2);
    }
}
