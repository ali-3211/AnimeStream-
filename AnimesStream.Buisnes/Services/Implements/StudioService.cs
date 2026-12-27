using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Buisnes.ViewModels.CommonVMs;
using AnimeStream.Core.Entities;
using AnimeStream.Dal.Context;
using Microsoft.EntityFrameworkCore;

namespace AnimeStream.Buisnes.Services.Implements
{
    public class StudioService : IStudioService
    {
        private readonly AppDbContext _context;

        public StudioService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<NameListVM>> GetAllAsync()
        {
            return await _context.Studios
                .OrderBy(x => x.Name)
                .Select(x => new NameListVM
                {
                    Id = x.Id,
                    Name = x.Name,
                    AnimeCount = x.Animes.Count
                })
                .ToListAsync();
        }

        public async Task<Result> CreateAsync(NameFormVM vm)
        {
            var name = vm.Name.Trim();

            if (await _context.Studios.AnyAsync(x => x.Name == name))
                return Result.Fail("Bu studiya artıq var");

            await _context.Studios.AddAsync(new Studio { Name = name });
            await _context.SaveChangesAsync();

            return Result.Ok("Studiya əlavə olundu");
        }

        public async Task<Result> UpdateAsync(NameFormVM vm)
        {
            var name = vm.Name.Trim();
            var studio = await _context.Studios.FirstOrDefaultAsync(x => x.Id == vm.Id);

            if (studio == null)
                return Result.Fail("Studiya tapılmadı");

            if (await _context.Studios.AnyAsync(x => x.Name == name && x.Id != vm.Id))
                return Result.Fail("Bu studiya artıq var");

            studio.Name = name;
            await _context.SaveChangesAsync();

            return Result.Ok("Studiya yeniləndi");
        }

        public async Task<Result> DeleteAsync(int id)
        {
            var studio = await _context.Studios.FirstOrDefaultAsync(x => x.Id == id);

            if (studio == null)
                return Result.Fail("Studiya tapılmadı");

            if (await _context.Animes.AnyAsync(x => x.StudioId == id))
                return Result.Fail("Bu studiyanın animesi var, əvvəl onları başqa studiyaya keçir");

            studio.IsDeleted = true;
            await _context.SaveChangesAsync();

            return Result.Ok("Studiya silindi");
        }
    }
}
