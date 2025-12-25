using Microsoft.EntityFrameworkCore;
using Web.API.Domain.Entities;
using Web.API.Infrastructure.Db;
using Web.API.Repository.Interfaces;

namespace Web.API.Repository.Implementation
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly AppDbContext _db;
        public ProjectRepository(AppDbContext db) => _db = db;

        public async Task AddAsync(Project project, CancellationToken ct = default)
        {
            await _db.Projects.AddAsync(project, ct);
            await _db.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(Project project, CancellationToken ct = default)
        {
            _db.Projects.Remove(project);
            await _db.SaveChangesAsync(ct);
        }

        public async Task<Project?> GetByIdAsync(Guid id, CancellationToken ct = default)
            => await _db.Projects
                .Include(p => p.TeamMembers)
                .Include(p => p.Tasks)
                .FirstOrDefaultAsync(p => p.Id == id, ct);

        public async Task<IEnumerable<Project>> ListAsync(CancellationToken ct = default)
            => await _db.Projects.Include(p => p.TeamMembers).ToListAsync(ct);

        public async Task<IEnumerable<Project>> GetProjectsByUserAsync(Guid userId, CancellationToken ct = default)
            => await _db.Projects
                .Where(p => p.TeamMembers.Any(u => u.Id == userId))
                .Include(p => p.TeamMembers)
                .ToListAsync(ct);

        public async Task UpdateAsync(Project project, CancellationToken ct = default)
        {
            _db.Projects.Update(project);
            await _db.SaveChangesAsync(ct);
        }
    }
}
