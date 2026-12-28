using AnimeStream.Buisnes.DTOs.CommonDtos;
using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Core.Entities;
using AnimeStream.Core.Repositories;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AnimeStream.Buisnes.Services.Implements
{
    public class StudioService : IStudioService
    {
        private readonly IStudioRepositories _studioRepository;
        private readonly IAnimeRepositories _animeRepository;
        private readonly IMapper _mapper;

        public StudioService(IStudioRepositories studioRepository, IAnimeRepositories animeRepository, IMapper mapper)
        {
            _studioRepository = studioRepository;
            _animeRepository = animeRepository;
            _mapper = mapper;
        }

        public async Task<List<NameListDto>> GetAllAsync()
        {
            var studios = _studioRepository.GetAll().OrderBy(x => x.Name);
            return await _mapper.ProjectTo<NameListDto>(studios).ToListAsync();
        }

        public async Task<Result> CreateAsync(NameFormDto dto)
        {
            var studio = _mapper.Map<Studio>(dto);

            if (await _studioRepository.AnyAsync(x => x.Name == studio.Name))
                return Result.Fail("Bu studiya artıq var");

            await _studioRepository.AddAsync(studio);
            await _studioRepository.SaveAsync();

            return Result.Ok("Studiya əlavə olundu");
        }

        public async Task<Result> UpdateAsync(NameFormDto dto)
        {
            var studio = await _studioRepository.GetAsync(x => x.Id == dto.Id);
            if (studio == null)
                return Result.Fail("Studiya tapılmadı");

            _mapper.Map(dto, studio);

            if (await _studioRepository.AnyAsync(x => x.Name == studio.Name && x.Id != studio.Id))
                return Result.Fail("Bu studiya artıq var");

            await _studioRepository.SaveAsync();

            return Result.Ok("Studiya yeniləndi");
        }

        public async Task<Result> DeleteAsync(int id)
        {
            var studio = await _studioRepository.GetAsync(x => x.Id == id);
            if (studio == null)
                return Result.Fail("Studiya tapılmadı");

            if (await _animeRepository.AnyAsync(x => x.StudioId == id))
                return Result.Fail("Bu studiyanın animesi var, əvvəl onları başqa studiyaya keçir");

            _studioRepository.Delete(studio);
            await _studioRepository.SaveAsync();

            return Result.Ok("Studiya silindi");
        }
    }
}
