using AnimeStream.Buisnes.DTOs.CommonDtos;
using AnimeStream.Buisnes.DTOs.UserDtos;
using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Core.Entities;
using AnimeStream.Core.Enums;
using AnimeStream.Core.Repositories;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AnimeStream.Buisnes.Services.Implements
{
    public class UserService : IUserService
    {
        private const int PageSize = 15;

        private readonly IUserRepositories _userRepository;
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;

        public UserService(IUserRepositories userRepository, IFileService fileService, IMapper mapper)
        {
            _userRepository = userRepository;
            _fileService = fileService;
            _mapper = mapper;
        }

        public async Task<List<string>> RegisterAsync(RegisterDto dto)
        {
            var user = _mapper.Map<AppUser>(dto);

            var result = await _userRepository.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                return result.Errors.Select(x => x.Description).ToList();

            await _userRepository.AddToRoleAsync(user, nameof(UserRole.Member));
            await _userRepository.SignInAsync(user, false);

            return new List<string>();
        }

        public async Task<Result> LoginAsync(LoginDto dto)
        {
            var user = await _userRepository.GetByNameAsync(dto.UserNameOrEmail);

            if (user == null)
                user = await _userRepository.GetByEmailAsync(dto.UserNameOrEmail);

            if (user == null)
                return Result.Fail("Email, istifadəçi adı və ya şifrə yanlışdır");

            var result = await _userRepository.CheckPasswordSignInAsync(user, dto.Password);

            if (result.IsLockedOut)
                return Result.Fail("Çox sayda səhv cəhd oldu, 5 dəqiqə sonra yenidən yoxla");

            if (!result.Succeeded)
                return Result.Fail("Email, istifadəçi adı və ya şifrə yanlışdır");

            if (user.IsBanned)
                return Result.Fail("Hesabın admin tərəfindən bağlanıb");

            await _userRepository.SignInAsync(user, dto.RememberMe);
            return Result.Ok();
        }

        public async Task LogoutAsync()
        {
            await _userRepository.SignOutAsync();
        }

        public async Task<ProfileDto?> GetProfileAsync(string userId)
        {
            var user = _userRepository.GetAll().Where(x => x.Id == userId);
            var dto = await _mapper.ProjectTo<ProfileDto>(user).FirstOrDefaultAsync();

            if (dto == null)
                return null;

            dto.Update.FullName = dto.FullName;
            return dto;
        }

        public async Task<Result> UpdateProfileAsync(string userId, ProfileUpdateDto dto)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return Result.Fail("İstifadəçi tapılmadı");

            if (dto.Avatar != null)
            {
                var error = await _fileService.CheckImageAsync(dto.Avatar);
                if (error != null)
                    return Result.Fail(error);

                var oldAvatar = user.AvatarUrl;
                user.AvatarUrl = await _fileService.SaveImageAsync(dto.Avatar, "avatars");
                _fileService.DeleteImage(oldAvatar);
            }

            user.FullName = dto.FullName.Trim();

            var result = await _userRepository.UpdateAsync(user);
            if (!result.Succeeded)
                return Result.Fail(result.Errors.First().Description);

            return Result.Ok("Profil yeniləndi");
        }

        public async Task<List<string>> ChangePasswordAsync(string userId, ChangePasswordDto dto)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return new List<string> { "İstifadəçi tapılmadı" };

            var result = await _userRepository.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
            if (!result.Succeeded)
                return result.Errors.Select(x => x.Description).ToList();

            await _userRepository.RefreshSignInAsync(user);
            return new List<string>();
        }

        public async Task<PaginatedDto<UserListDto>> GetAllAsync(string? search, int page)
        {
            var query = _userRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(x => x.FullName.Contains(search) || x.UserName!.Contains(search) || x.Email!.Contains(search));
            }

            var count = await query.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(count / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);

            query = query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((page - 1) * PageSize)
                .Take(PageSize);

            var users = await _mapper.ProjectTo<UserListDto>(query).ToListAsync();
            var roles = await _userRepository.GetRoleNamesAsync(users.Select(x => x.Id).ToList());

            foreach (var user in users)
            {
                if (roles.ContainsKey(user.Id))
                    user.Role = roles[user.Id];
            }

            return new PaginatedDto<UserListDto>
            {
                Items = users,
                Page = page,
                TotalPages = totalPages,
                TotalCount = count
            };
        }

        public async Task<Result> ChangeRoleAsync(string userId, UserRole role, string currentUserId)
        {
            if (!Enum.IsDefined(role))
                return Result.Fail("Belə rol yoxdur");

            if (userId == currentUserId)
                return Result.Fail("Öz rolunu dəyişə bilməzsən");

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return Result.Fail("İstifadəçi tapılmadı");

            var roles = await _userRepository.GetRolesAsync(user);
            if (roles.Count == 1 && roles[0] == role.ToString())
                return Result.Ok($"{user.UserName} onsuz da {role} rolundadır");

            if (!roles.Contains(role.ToString()))
                await _userRepository.AddToRoleAsync(user, role.ToString());

            await _userRepository.RemoveFromRolesAsync(user, roles.Where(x => x != role.ToString()));

            return Result.Ok($"{user.UserName} indi {role} rolundadır");
        }

        public async Task<Result> ChangeBanAsync(string userId, bool isBanned, string currentUserId)
        {
            if (userId == currentUserId)
                return Result.Fail("Öz hesabını bağlaya bilməzsən");

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return Result.Fail("İstifadəçi tapılmadı");

            user.IsBanned = isBanned;

            var result = await _userRepository.UpdateSecurityStampAsync(user);
            if (!result.Succeeded)
                return Result.Fail(result.Errors.First().Description);

            return Result.Ok(isBanned ? $"{user.UserName} bağlandı" : $"{user.UserName} yenidən açıldı");
        }

        public async Task<bool> IsPremiumAsync(string? userId)
        {
            if (userId == null)
                return false;

            return await _userRepository.GetAll().AnyAsync(x => x.Id == userId && x.PremiumUntil > DateTime.UtcNow);
        }
    }
}
