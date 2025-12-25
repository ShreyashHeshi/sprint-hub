using Web.API.Domain.Entities;

namespace Web.API.Repository.Interfaces
{
    public interface ICommentRepository
    {
        Task AddAsync(Comment comment, CancellationToken ct = default);
        Task<IEnumerable<Comment>> GetCommentsByTaskAsync(Guid taskId, CancellationToken ct = default);
    }
}
