using AnimeStream.Buisnes.DTOs.CommonDtos;
using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Core.Entities;
using AnimeStream.Core.Repositories;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AnimeStream.Buisnes.Services.Implements
{
    public class GenreService : IGenreService
    {
        private readonly IGenreRepositories _genreRepository;
        private readonly IAnimeGenreRepositories _animeGenreRepository;
        private readonly IMapper _mapper;

        public GenreService(IGenreRepositories genreRepository, IAnimeGenreRepositories animeGenreRepository, IMapper mapper)
        {
            _genreRepository = genreRepository;
            _animeGenreRepository = animeGenreRepository;
            _mapper = mapper;
        }

        public async Task<List<NameListDto>> GetAllAsync()
        {
            var genres = _genreRepository.GetAll().OrderBy(x => x.Name);
            return await _mapper.ProjectTo<NameListDto>(genres).ToListAsync();
        }

        public async Task<Result> CreateAsync(NameFormDto dto)
        {
            var genre = _mapper.Map<Genre>(dto);

            if (await _genreRepository.AnyAsync(x => x.Name == genre.Name))
                return Result.Fail("Bu janr artıq var");

            await _genreRepository.AddAsync(genre);
            await _genreRepository.SaveAsync();

            return Result.Ok("Janr əlavə olundu");
        }

        public async Task<Result> UpdateAsync(NameFormDto dto)
        {
            var genre = await _genreRepository.GetAsync(x => x.Id == dto.Id);
            if (genre == null)
                return Result.Fail("Janr tapılmadı");

            _mapper.Map(dto, genre);

            if (await _genreRepository.AnyAsync(x => x.Name == genre.Name && x.Id != genre.Id))
                return Result.Fail("Bu janr artıq var");

            await _genreRepository.SaveAsync();

            return Result.Ok("Janr yeniləndi");
        }

        public async Task<Result> DeleteAsync(int id)
        {
            var genre = await _genreRepository.GetAsync(x => x.Id == id);
            if (genre == null)
                return Result.Fail("Janr tapılmadı");

            if (await _animeGenreRepository.AnyAsync(x => x.GenreId == id))
                return Result.Fail("Bu janrda anime var, əvvəl onları başqa janra keçir");

            _genreRepository.Delete(genre);
            await _genreRepository.SaveAsync();

            return Result.Ok("Janr silindi");
        }
    }
}
