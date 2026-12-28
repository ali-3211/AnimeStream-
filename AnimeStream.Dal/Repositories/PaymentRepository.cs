using AnimeStream.Core.Entities;
using AnimeStream.Core.Repositories;
using AnimeStream.Dal.Context;

namespace AnimeStream.Dal.Repositories
{
    public class PaymentRepository : Repository<Payment>, IPaymentRepositories
    {
        public PaymentRepository(AppDbContext context) : base(context)
        {
        }
    }
}
