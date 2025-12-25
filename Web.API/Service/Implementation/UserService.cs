using AutoMapper;
using Web.API.Domain.Entities;
using Web.API.DTOs;
using Web.API.Repository.Interfaces;
using Web.API.Service.Interfaces;

namespace Web.API.Service.Implementation
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly IMapper _mapper;

        public UserService(IUserRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<UserDto> RegisterAsync(CreateUserDto dto, CancellationToken ct = default)
        {
            var exists = await _repo.GetByEmailAsync(dto.Email, ct);
            if (exists is not null) throw new InvalidOperationException("Email already in use.");

            // Simple hash placeholder. Replace with a proper password hasher in prod.
            var user = _mapper.Map<User>(dto);
            user.Id = Guid.NewGuid();
            user.PasswordHash = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(dto.Password));
            user.CreatedAt = DateTimeOffset.UtcNow;

            await _repo.AddAsync(user, ct);
            return _mapper.Map<UserDto>(user);
        }

        public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var user = await _repo.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException();
            await _repo.DeleteAsync(user, ct);
        }

        public async Task<UserDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var user = await _repo.GetByIdAsync(id, ct);
            return user is null ? null : _mapper.Map<UserDto>(user);
        }

        public async Task<IEnumerable<UserDto>> ListAsync(CancellationToken ct = default)
        {
            var users = await _repo.ListAsync(ct);
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }

        public async Task UpdateAsync(Guid id, UpdateUserDto dto, CancellationToken ct = default)
        {
            var user = await _repo.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException();
            _mapper.Map(dto, user);
            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                user.PasswordHash = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(dto.Password));
            }
            user.UpdatedAt = DateTimeOffset.UtcNow;
            await _repo.UpdateAsync(user, ct);
        }
    }
}
