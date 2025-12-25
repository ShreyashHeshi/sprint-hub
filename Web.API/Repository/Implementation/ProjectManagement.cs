using Microsoft.EntityFrameworkCore;
using Web.API.Domain.Entities;
using Web.API.Infrastructure.Db;
using Web.API.Repository.Interfaces;

namespace Web.API.Repository.Implementation
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _db;
        public TaskRepository(AppDbContext db) => _db = db;

        public async Task AddAsync(TaskItem task, CancellationToken ct = default)
        {
            await _db.Tasks.AddAsync(task, ct);
            await _db.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(TaskItem task, CancellationToken ct = default)
        {
            _db.Tasks.Remove(task);
            await _db.SaveChangesAsync(ct);
        }

        public async Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken ct = default)
            => await _db.Tasks
                .Include(t => t.Assignee)
                .Include(t => t.Reporter)
                .Include(t => t.Project)
                .FirstOrDefaultAsync(t => t.Id == id, ct);

        public async Task<IEnumerable<TaskItem>> ListAsync(CancellationToken ct = default)
            => await _db.Tasks.Include(t => t.Project).ToListAsync(ct);

        public async Task<IEnumerable<TaskItem>> GetTasksByProjectAsync(Guid projectId, CancellationToken ct = default)
            => await _db.Tasks.Where(t => t.ProjectId == projectId).Include(t => t.Assignee).ToListAsync(ct);

        public async Task<IEnumerable<TaskItem>> GetTasksByUserAsync(Guid userId, CancellationToken ct = default)
            => await _db.Tasks.Where(t => t.AssigneeId == userId || t.ReporterId == userId).Include(t => t.Project).ToListAsync(ct);

        public async Task UpdateAsync(TaskItem task, CancellationToken ct = default)
        {
            _db.Tasks.Update(task);
            await _db.SaveChangesAsync(ct);
        }
    }
}
