using Web.API.Domain.Entities;

namespace Web.API.Repository.Interfaces
{
    public interface ITaskRepository
    {
        Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<IEnumerable<TaskItem>> ListAsync(CancellationToken ct = default);
        Task AddAsync(TaskItem task, CancellationToken ct = default);
        Task UpdateAsync(TaskItem task, CancellationToken ct = default);
        Task DeleteAsync(TaskItem task, CancellationToken ct = default);
        Task<IEnumerable<TaskItem>> GetTasksByProjectAsync(Guid projectId, CancellationToken ct = default);
        Task<IEnumerable<TaskItem>> GetTasksByUserAsync(Guid userId, CancellationToken ct = default);
    }
}
