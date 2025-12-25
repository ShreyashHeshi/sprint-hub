using AutoMapper;
using Web.API.Domain.Entities;
using Web.API.DTOs;
using Web.API.Repository.Interfaces;
using Web.API.Service.Interfaces;

namespace Web.API.Service.Implementation
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _repo;
        private readonly IUserRepository _userRepo;
        private readonly ITaskRepository _taskRepo;
        private readonly IMapper _mapper;

        public CommentService(ICommentRepository repo, IUserRepository userRepo, ITaskRepository taskRepo, IMapper mapper)
        {
            _repo = repo;
            _userRepo = userRepo;
            _taskRepo = taskRepo;
            _mapper = mapper;
        }

        public async Task<CommentDto> AddCommentAsync(CreateCommentDto dto, CancellationToken ct = default)
        {
            var author = await _userRepo.GetByIdAsync(dto.AuthorId, ct) ?? throw new KeyNotFoundException("Author not found");
            var task = await _taskRepo.GetByIdAsync(dto.TaskItemId, ct) ?? throw new KeyNotFoundException("Task not found");

            var comment = _mapper.Map<Comment>(dto);
            comment.Id = Guid.NewGuid();
            comment.CreatedAt = DateTimeOffset.UtcNow;

            await _repo.AddAsync(comment, ct);
            return _mapper.Map<CommentDto>(comment);
        }

        public async Task<IEnumerable<CommentDto>> GetCommentsByTaskAsync(Guid taskId, CancellationToken ct = default)
        {
            var comments = await _repo.GetCommentsByTaskAsync(taskId, ct);
            return _mapper.Map<IEnumerable<CommentDto>>(comments);
        }
    }
}
