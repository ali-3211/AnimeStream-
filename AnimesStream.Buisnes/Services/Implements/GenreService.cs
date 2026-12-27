using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Buisnes.ViewModels.CommonVMs;
using AnimeStream.Core.Entities;
using AnimeStream.Dal.Context;
using Microsoft.EntityFrameworkCore;

namespace AnimeStream.Buisnes.Services.Implements
{
    public class GenreService : IGenreService
    {
        private readonly AppDbContext _context;

        public GenreService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<NameListVM>> GetAllAsync()
        {
            return await _context.Genres
                .OrderBy(x => x.Name)
                .Select(x => new NameListVM
                {
                    Id = x.Id,
                    Name = x.Name,
                    AnimeCount = x.AnimeGenres.Count
                })
                .ToListAsync();
        }

        public async Task<Result> CreateAsync(NameFormVM vm)
        {
            var name = vm.Name.Trim();

            if (await _context.Genres.AnyAsync(x => x.Name == name))
                return Result.Fail("Bu janr artıq var");

            await _context.Genres.AddAsync(new Genre { Name = name });
            await _context.SaveChangesAsync();

            return Result.Ok("Janr əlavə olundu");
        }

        public async Task<Result> UpdateAsync(NameFormVM vm)
        {
            var name = vm.Name.Trim();
            var genre = await _context.Genres.FirstOrDefaultAsync(x => x.Id == vm.Id);

            if (genre == null)
                return Result.Fail("Janr tapılmadı");

            if (await _context.Genres.AnyAsync(x => x.Name == name && x.Id != vm.Id))
                return Result.Fail("Bu janr artıq var");

            genre.Name = name;
            await _context.SaveChangesAsync();

            return Result.Ok("Janr yeniləndi");
        }

        public async Task<Result> DeleteAsync(int id)
        {
            var genre = await _context.Genres.FirstOrDefaultAsync(x => x.Id == id);

            if (genre == null)
                return Result.Fail("Janr tapılmadı");

            if (await _context.AnimeGenres.AnyAsync(x => x.GenreId == id))
                return Result.Fail("Bu janrda anime var, əvvəl onları başqa janra keçir");

            genre.IsDeleted = true;
            await _context.SaveChangesAsync();

            return Result.Ok("Janr silindi");
        }
    }
}
