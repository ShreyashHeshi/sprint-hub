using Web.API.DTOs;

namespace Web.API.Service.Interfaces
{
    public interface ICommentService
    {
        Task<CommentDto> AddCommentAsync(CreateCommentDto dto, CancellationToken ct = default);
        Task<IEnumerable<CommentDto>> GetCommentsByTaskAsync(Guid taskId, CancellationToken ct = default);
    }
}
