using Microsoft.EntityFrameworkCore;
using Web.API.Domain.Entities;
using Web.API.Infrastructure.Db;
using Web.API.Repository.Interfaces;

namespace Web.API.Repository.Implementation
{
    public class AttachmentRepository : IAttachmentRepository
    {
        private readonly AppDbContext _db;
        public AttachmentRepository(AppDbContext db) => _db = db;

        public async Task AddAsync(Attachment attachment, CancellationToken ct = default)
        {
            await _db.Attachments.AddAsync(attachment, ct);
            await _db.SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<Attachment>> GetByTaskAsync(Guid taskId, CancellationToken ct = default)
            => await _db.Attachments.Where(a => a.TaskItemId == taskId).Include(a => a.UploadedBy).ToListAsync(ct);
    }
}
