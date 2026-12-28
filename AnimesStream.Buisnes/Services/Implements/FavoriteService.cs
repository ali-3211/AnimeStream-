using AnimeStream.Buisnes.DTOs.AnimeDtos;
using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Core.Entities;
using AnimeStream.Core.Repositories;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AnimeStream.Buisnes.Services.Implements
{
    public class FavoriteService : IFavoriteService
    {
        private readonly IFavoriteRepositories _favoriteRepository;
        private readonly IAnimeRepositories _animeRepository;
        private readonly IMapper _mapper;

        public FavoriteService(IFavoriteRepositories favoriteRepository, IAnimeRepositories animeRepository, IMapper mapper)
        {
            _favoriteRepository = favoriteRepository;
            _animeRepository = animeRepository;
            _mapper = mapper;
        }

        public async Task<List<AnimeCardDto>> GetAllAsync(string userId)
        {
            var animes = _favoriteRepository.GetAll(x => x.AppUserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => x.Anime);

            return await _mapper.ProjectTo<AnimeCardDto>(animes).ToListAsync();
        }

        public async Task<bool?> ToggleAsync(int animeId, string userId)
        {
            if (!await _animeRepository.AnyAsync(x => x.Id == animeId))
                return null;

            var favorite = await _favoriteRepository.GetAsync(x => x.AnimeId == animeId && x.AppUserId == userId);

            if (favorite == null)
                await _favoriteRepository.AddAsync(new Favorite { AnimeId = animeId, AppUserId = userId });
            else
                _favoriteRepository.Delete(favorite);

            try
            {
                await _favoriteRepository.SaveAsync();
            }
            catch (DbUpdateException)
            {
                return favorite == null;
            }

            return favorite == null;
        }
    }
}
