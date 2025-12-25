using Web.API.DTOs;

namespace Web.API.Service.Interfaces
{
    public interface IUserService
    {
        Task<UserDto> RegisterAsync(CreateUserDto dto, CancellationToken ct = default);
        Task<UserDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<IEnumerable<UserDto>> ListAsync(CancellationToken ct = default);
        Task UpdateAsync(Guid id, UpdateUserDto dto, CancellationToken ct = default);
        Task DeleteAsync(Guid id, CancellationToken ct = default);
    }
}
