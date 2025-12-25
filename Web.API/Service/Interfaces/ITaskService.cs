using Web.API.DTOs;

namespace Web.API.Service.Interfaces
{
    public interface ITaskService
    {
        Task<TaskDto> CreateAsync(CreateTaskDto dto, CancellationToken ct = default);
        Task<TaskDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<IEnumerable<TaskDto>> ListAsync(CancellationToken ct = default);
        Task UpdateAsync(Guid id, UpdateTaskDto dto, CancellationToken ct = default);
        Task DeleteAsync(Guid id, CancellationToken ct = default);
        Task AssignTaskAsync(Guid taskId, Guid assigneeId, CancellationToken ct = default);
        Task<IEnumerable<TaskDto>> ListTasksByProjectAsync(Guid projectId, CancellationToken ct = default);
        Task<IEnumerable<TaskDto>> ListTasksByUserAsync(Guid userId, CancellationToken ct = default);
    }
}
