using Web.API.Domain.Entities;

namespace Web.API.Repository.Interfaces
{
    public interface IProjectRepository
    {
        Task<Project?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<IEnumerable<Project>> ListAsync(CancellationToken ct = default);
        Task AddAsync(Project project, CancellationToken ct = default);
        Task UpdateAsync(Project project, CancellationToken ct = default);
        Task DeleteAsync(Project project, CancellationToken ct = default);
        Task<IEnumerable<Project>> GetProjectsByUserAsync(Guid userId, CancellationToken ct = default);
    }
}
