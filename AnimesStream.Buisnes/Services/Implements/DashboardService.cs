using AnimeStream.Buisnes.DTOs.AnimeDtos;
using AnimeStream.Buisnes.DTOs.DashboardDtos;
using AnimeStream.Buisnes.DTOs.MembershipDtos;
using AnimeStream.Buisnes.DTOs.UserDtos;
using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Core.Enums;
using AnimeStream.Core.Repositories;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AnimeStream.Buisnes.Services.Implements
{
    public class DashboardService : IDashboardService
    {
        private readonly IUserRepositories _userRepository;
        private readonly IAnimeRepositories _animeRepository;
        private readonly IEpisodeRepositories _episodeRepository;
        private readonly ICommentRepositories _commentRepository;
        private readonly IPaymentRepositories _paymentRepository;
        private readonly IMapper _mapper;

        public DashboardService(
            IUserRepositories userRepository,
            IAnimeRepositories animeRepository,
            IEpisodeRepositories episodeRepository,
            ICommentRepositories commentRepository,
            IPaymentRepositories paymentRepository,
            IMapper mapper)
        {
            _userRepository = userRepository;
            _animeRepository = animeRepository;
            _episodeRepository = episodeRepository;
            _commentRepository = commentRepository;
            _paymentRepository = paymentRepository;
            _mapper = mapper;
        }

        public async Task<DashboardDto> GetAsync()
        {
            var now = DateTime.UtcNow;
            var monthStart = new DateTime(now.Year, now.Month, 1);

            var lastUsers = _userRepository.GetAll().OrderByDescending(x => x.CreatedAt).Take(5);
            var lastPayments = _paymentRepository.GetAll().OrderByDescending(x => x.CreatedAt).Take(5);
            var topAnimes = _animeRepository.GetAll().OrderByDescending(x => x.ViewCount).Take(5);

            return new DashboardDto
            {
                UserCount = await _userRepository.GetAll().CountAsync(),
                PremiumCount = await _userRepository.GetAll().CountAsync(x => x.PremiumUntil > now),
                AnimeCount = await _animeRepository.CountAsync(),
                EpisodeCount = await _episodeRepository.CountAsync(),
                CommentCount = await _commentRepository.CountAsync(),
                MonthlyIncome = await _paymentRepository
                    .GetAll(x => x.Status == PaymentStatus.Paid && x.PaidAt >= monthStart)
                    .SumAsync(x => x.Amount),
                LastUsers = await _mapper.ProjectTo<UserListDto>(lastUsers).ToListAsync(),
                LastPayments = await _mapper.ProjectTo<PaymentDto>(lastPayments).ToListAsync(),
                TopAnimes = await _mapper.ProjectTo<AnimeListDto>(topAnimes).ToListAsync()
            };
        }
    }
}
