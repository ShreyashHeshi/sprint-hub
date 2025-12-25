using AutoMapper;
using Web.API.Domain.Entities;
using Web.API.DTOs;
using Web.API.Repository.Interfaces;
using Web.API.Service.Interfaces;

namespace Web.API.Service.Implementation
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repo;
        private readonly IUserRepository _userRepo;
        private readonly IProjectRepository _projectRepo;
        private readonly IMapper _mapper;

        public TaskService(ITaskRepository repo, IUserRepository userRepo, IProjectRepository projectRepo, IMapper mapper)
        {
            _repo = repo;
            _userRepo = userRepo;
            _projectRepo = projectRepo;
            _mapper = mapper;
        }

        public async Task<TaskDto> CreateAsync(CreateTaskDto dto, CancellationToken ct = default)
        {
            var project = await _projectRepo.GetByIdAsync(dto.ProjectId, ct) ?? throw new KeyNotFoundException("Project not found");
            var reporter = await _userRepo.GetByIdAsync(dto.ReporterId, ct) ?? throw new KeyNotFoundException("Reporter not found");

            var task = _mapper.Map<TaskItem>(dto);
            task.Id = Guid.NewGuid();
            task.CreatedAt = DateTimeOffset.UtcNow;

            await _repo.AddAsync(task, ct);
            return _mapper.Map<TaskDto>(task);
        }

        public async Task AssignTaskAsync(Guid taskId, Guid assigneeId, CancellationToken ct = default)
        {
            var task = await _repo.GetByIdAsync(taskId, ct) ?? throw new KeyNotFoundException();
            var assignee = await _userRepo.GetByIdAsync(assigneeId, ct) ?? throw new KeyNotFoundException();
            task.AssigneeId = assignee.Id;
            task.UpdatedAt = DateTimeOffset.UtcNow;
            await _repo.UpdateAsync(task, ct);
        }

        public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var task = await _repo.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException();
            await _repo.DeleteAsync(task, ct);
        }

        public async Task<TaskDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var task = await _repo.GetByIdAsync(id, ct);
            return task is null ? null : _mapper.Map<TaskDto>(task);
        }

        public async Task<IEnumerable<TaskDto>> ListAsync(CancellationToken ct = default)
        {
            var tasks = await _repo.ListAsync(ct);
            return _mapper.Map<IEnumerable<TaskDto>>(tasks);
        }

        public async Task<IEnumerable<TaskDto>> ListTasksByProjectAsync(Guid projectId, CancellationToken ct = default)
        {
            var tasks = await _repo.GetTasksByProjectAsync(projectId, ct);
            return _mapper.Map<IEnumerable<TaskDto>>(tasks);
        }

        public async Task<IEnumerable<TaskDto>> ListTasksByUserAsync(Guid userId, CancellationToken ct = default)
        {
            var tasks = await _repo.GetTasksByUserAsync(userId, ct);
            return _mapper.Map<IEnumerable<TaskDto>>(tasks);
        }

        public async Task UpdateAsync(Guid id, UpdateTaskDto dto, CancellationToken ct = default)
        {
            var task = await _repo.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException();
            _mapper.Map(dto, task);
            task.UpdatedAt = DateTimeOffset.UtcNow;
            await _repo.UpdateAsync(task, ct);
        }
    }
}
