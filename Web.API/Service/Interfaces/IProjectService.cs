using Web.API.DTOs;

namespace Web.API.Service.Interfaces
{
    public interface IProjectService
    {
        Task<ProjectDto> CreateAsync(CreateProjectDto dto, CancellationToken ct = default);
        Task<ProjectDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<IEnumerable<ProjectDto>> ListAsync(CancellationToken ct = default);
        Task UpdateAsync(Guid id, UpdateProjectDto dto, CancellationToken ct = default);
        Task DeleteAsync(Guid id, CancellationToken ct = default);
        Task AddUserToProjectAsync(Guid projectId, Guid userId, CancellationToken ct = default);
        Task<IEnumerable<ProjectDto>> GetProjectsByUserAsync(Guid userId, CancellationToken ct = default);
    }
}
