using Web.API.DTOs;

namespace Web.API.Service.Interfaces
{
    public interface IAttachmentService
    {
        Task<AttachmentDto> UploadAsync(UploadAttachmentDto dto, CancellationToken ct = default);
        Task<IEnumerable<AttachmentDto>> GetByTaskAsync(Guid taskId, CancellationToken ct = default);
    }
}
