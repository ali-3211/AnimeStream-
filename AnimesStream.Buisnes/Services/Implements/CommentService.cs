using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Buisnes.ViewModels.CommentVMs;
using AnimeStream.Core.Entities;
using AnimeStream.Dal.Context;
using Microsoft.EntityFrameworkCore;

namespace AnimeStream.Buisnes.Services.Implements
{
    public class CommentService : ICommentService
    {
        private readonly AppDbContext _context;

        public CommentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CommentVM>> GetAllAsync(int episodeId, string? userId, bool isAdmin)
        {
            var comments = await _context.Comments
                .Where(x => x.EpisodeId == episodeId)
                .OrderBy(x => x.CreatedAt)
                .Select(x => new CommentVM
                {
                    Id = x.Id,
                    ParentCommentId = x.ParentCommentId,
                    Content = x.Content,
                    VideoSecond = x.VideoSecond,
                    UserId = x.AppUserId,
                    UserName = x.AppUser.UserName!,
                    AvatarUrl = x.AppUser.AvatarUrl,
                    CreatedAt = x.CreatedAt,
                    CanDelete = isAdmin || x.AppUserId == userId
                })
                .ToListAsync();

            var parents = comments.Where(x => x.ParentCommentId == null).OrderByDescending(x => x.CreatedAt).ToList();

            foreach (var parent in parents)
                parent.Replies = comments.Where(x => x.ParentCommentId == parent.Id).ToList();

            return parents;
        }

        public async Task<CommentVM?> CreateAsync(CommentCreateVM vm, string userId)
        {
            if (!await _context.Episodes.AnyAsync(x => x.Id == vm.EpisodeId))
                return null;

            var comment = new Comment
            {
                Content = vm.Content.Trim(),
                VideoSecond = vm.VideoSecond,
                EpisodeId = vm.EpisodeId,
                AppUserId = userId
            };

            if (vm.ParentCommentId != null)
            {
                var parent = await _context.Comments
                    .FirstOrDefaultAsync(x => x.Id == vm.ParentCommentId && x.EpisodeId == vm.EpisodeId);

                if (parent == null)
                    return null;

                comment.ParentCommentId = parent.ParentCommentId ?? parent.Id;
            }

            await _context.Comments.AddAsync(comment);
            await _context.SaveChangesAsync();

            var user = await _context.Users.FirstAsync(x => x.Id == userId);

            return new CommentVM
            {
                Id = comment.Id,
                ParentCommentId = comment.ParentCommentId,
                Content = comment.Content,
                VideoSecond = comment.VideoSecond,
                UserId = userId,
                UserName = user.UserName!,
                AvatarUrl = user.AvatarUrl,
                CreatedAt = comment.CreatedAt,
                CanDelete = true
            };
        }

        public async Task<Result> DeleteAsync(int id, string userId, bool isAdmin)
        {
            var comment = await _context.Comments.Include(x => x.Replies).FirstOrDefaultAsync(x => x.Id == id);

            if (comment == null)
                return Result.Fail("Şərh tapılmadı");

            if (comment.AppUserId != userId && !isAdmin)
                return Result.Fail("Bu şərhi silə bilməzsən");

            comment.IsDeleted = true;

            foreach (var reply in comment.Replies)
                reply.IsDeleted = true;

            await _context.SaveChangesAsync();
            return Result.Ok("Şərh silindi");
        }
    }
}
