using AnimeStream.Core.Entities;
using AnimeStream.Core.Repositories;
using AnimeStream.Dal.Context;

namespace AnimeStream.Dal.Repositories
{
    public class MembershipPlanRepository : Repository<MembershipPlan>, IMembershipPlanRepositories
    {
        public MembershipPlanRepository(AppDbContext context) : base(context)
        {
        }
    }
}
