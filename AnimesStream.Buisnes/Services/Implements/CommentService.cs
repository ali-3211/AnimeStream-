using AnimeStream.Buisnes.DTOs.CommentDtos;
using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Core.Entities;
using AnimeStream.Core.Repositories;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AnimeStream.Buisnes.Services.Implements
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepositories _commentRepository;
        private readonly IEpisodeRepositories _episodeRepository;
        private readonly IMapper _mapper;

        public CommentService(ICommentRepositories commentRepository, IEpisodeRepositories episodeRepository, IMapper mapper)
        {
            _commentRepository = commentRepository;
            _episodeRepository = episodeRepository;
            _mapper = mapper;
        }

        public async Task<List<CommentDto>> GetAllAsync(int episodeId, string? userId, bool isAdmin)
        {
            var query = _commentRepository.GetAll(x => x.EpisodeId == episodeId).OrderBy(x => x.CreatedAt);
            var comments = await _mapper.ProjectTo<CommentDto>(query).ToListAsync();

            foreach (var comment in comments)
            {
                comment.CanDelete = isAdmin || comment.UserId == userId;
                comment.Replies = comments.Where(x => x.ParentCommentId == comment.Id).ToList();
            }

            return comments
                .Where(x => x.ParentCommentId == null)
                .OrderByDescending(x => x.CreatedAt)
                .ToList();
        }

        public async Task<CommentDto?> CreateAsync(CommentCreateDto dto, string userId)
        {
            if (!await _episodeRepository.AnyAsync(x => x.Id == dto.EpisodeId))
                return null;

            var comment = _mapper.Map<Comment>(dto);
            comment.AppUserId = userId;

            if (dto.ParentCommentId != null)
            {
                var parent = await _commentRepository.GetAsync(x => x.Id == dto.ParentCommentId && x.EpisodeId == dto.EpisodeId);
                if (parent == null)
                    return null;

                comment.ParentCommentId = parent.ParentCommentId ?? parent.Id;
            }

            await _commentRepository.AddAsync(comment);
            await _commentRepository.SaveAsync();

            var newComment = await _commentRepository.GetAsync(x => x.Id == comment.Id, "AppUser");
            var result = _mapper.Map<CommentDto>(newComment);
            result.CanDelete = true;

            return result;
        }

        public async Task<Result> DeleteAsync(int id, string userId, bool isAdmin)
        {
            var comment = await _commentRepository.GetAsync(x => x.Id == id, "Replies");
            if (comment == null)
                return Result.Fail("Şərh tapılmadı");

            if (comment.AppUserId != userId && !isAdmin)
                return Result.Fail("Bu şərhi silə bilməzsən");

            foreach (var reply in comment.Replies)
                _commentRepository.Delete(reply);

            _commentRepository.Delete(comment);
            await _commentRepository.SaveAsync();

            return Result.Ok("Şərh silindi");
        }
    }
}
