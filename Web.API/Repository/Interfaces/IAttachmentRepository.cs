using Web.API.Domain.Entities;

namespace Web.API.Repository.Interfaces
{
    public interface IAttachmentRepository
    {
        Task AddAsync(Attachment attachment, CancellationToken ct = default);
        Task<IEnumerable<Attachment>> GetByTaskAsync(Guid taskId, CancellationToken ct = default);
    }
}
