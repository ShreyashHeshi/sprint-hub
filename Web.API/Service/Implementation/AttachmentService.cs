using AutoMapper;
using Web.API.Domain.Entities;
using Web.API.DTOs;
using Web.API.Repository.Interfaces;
using Web.API.Service.Interfaces;

namespace Web.API.Service.Implementation
{
    public class AttachmentService : IAttachmentService
    {
        private readonly IAttachmentRepository _repo;
        private readonly IUserRepository _userRepo;
        private readonly ITaskRepository _taskRepo;
        private readonly IMapper _mapper;

        public AttachmentService(IAttachmentRepository repo, IUserRepository userRepo, ITaskRepository taskRepo, IMapper mapper)
        {
            _repo = repo;
            _userRepo = userRepo;
            _taskRepo = taskRepo;
            _mapper = mapper;
        }

        public async Task<AttachmentDto> UploadAsync(UploadAttachmentDto dto, CancellationToken ct = default)
        {
            var user = await _userRepo.GetByIdAsync(dto.UploadedById, ct) ?? throw new KeyNotFoundException("Uploader not found");
            var task = await _taskRepo.GetByIdAsync(dto.TaskItemId, ct) ?? throw new KeyNotFoundException("Task not found");

            var att = _mapper.Map<Attachment>(dto);
            att.Id = Guid.NewGuid();
            att.CreatedAt = DateTimeOffset.UtcNow;

            await _repo.AddAsync(att, ct);
            return _mapper.Map<AttachmentDto>(att);
        }

        public async Task<IEnumerable<AttachmentDto>> GetByTaskAsync(Guid taskId, CancellationToken ct = default)
        {
            var atts = await _repo.GetByTaskAsync(taskId, ct);
            return _mapper.Map<IEnumerable<AttachmentDto>>(atts);
        }
    }
}
