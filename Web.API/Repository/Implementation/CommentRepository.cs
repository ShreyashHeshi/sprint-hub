using Microsoft.EntityFrameworkCore;
using Web.API.Domain.Entities;
using Web.API.Infrastructure.Db;
using Web.API.Repository.Interfaces;

namespace Web.API.Repository.Implementation
{
    public class CommentRepository : ICommentRepository
    {
        private readonly AppDbContext _db;
        public CommentRepository(AppDbContext db) => _db = db;

        public async Task AddAsync(Comment comment, CancellationToken ct = default)
        {
            await _db.Comments.AddAsync(comment, ct);
            await _db.SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<Comment>> GetCommentsByTaskAsync(Guid taskId, CancellationToken ct = default)
            => await _db.Comments.Where(c => c.TaskItemId == taskId).Include(c => c.Author).ToListAsync(ct);
    }
}
