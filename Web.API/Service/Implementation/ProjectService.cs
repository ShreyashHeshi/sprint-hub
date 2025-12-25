using AutoMapper;
using Web.API.Domain.Entities;
using Web.API.DTOs;
using Web.API.Repository.Interfaces;
using Web.API.Service.Interfaces;

namespace Web.API.Service.Implementation
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _repo;
        private readonly IUserRepository _userRepo;
        private readonly IMapper _mapper;

        public ProjectService(IProjectRepository repo, IUserRepository userRepo, IMapper mapper)
        {
            _repo = repo;
            _userRepo = userRepo;
            _mapper = mapper;
        }

        public async Task<ProjectDto> CreateAsync(CreateProjectDto dto, CancellationToken ct = default)
        {
            var project = _mapper.Map<Project>(dto);
            project.Id = Guid.NewGuid();
            project.CreatedAt = DateTimeOffset.UtcNow;

            // attach team members if provided
            if (dto.TeamMemberIds != null && dto.TeamMemberIds.Any())
            {
                foreach (var id in dto.TeamMemberIds)
                {
                    var user = await _userRepo.GetByIdAsync(id, ct);
                    if (user != null) project.TeamMembers.Add(user);
                }
            }

            await _repo.AddAsync(project, ct);
            return _mapper.Map<ProjectDto>(project);
        }

        public async Task AddUserToProjectAsync(Guid projectId, Guid userId, CancellationToken ct = default)
        {
            var project = await _repo.GetByIdAsync(projectId, ct) ?? throw new KeyNotFoundException();
            var user = await _userRepo.GetByIdAsync(userId, ct) ?? throw new KeyNotFoundException();
            if (!project.TeamMembers.Any(u => u.Id == userId))
            {
                project.TeamMembers.Add(user);
                await _repo.UpdateAsync(project, ct);
            }
        }

        public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var project = await _repo.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException();
            await _repo.DeleteAsync(project, ct);
        }

        public async Task<ProjectDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var project = await _repo.GetByIdAsync(id, ct);
            return project is null ? null : _mapper.Map<ProjectDto>(project);
        }

        public async Task<IEnumerable<ProjectDto>> GetProjectsByUserAsync(Guid userId, CancellationToken ct = default)
        {
            var projects = await _repo.GetProjectsByUserAsync(userId, ct);
            return _mapper.Map<IEnumerable<ProjectDto>>(projects);
        }

        public async Task<IEnumerable<ProjectDto>> ListAsync(CancellationToken ct = default)
        {
            var projects = await _repo.ListAsync(ct);
            return _mapper.Map<IEnumerable<ProjectDto>>(projects);
        }

        public async Task UpdateAsync(Guid id, UpdateProjectDto dto, CancellationToken ct = default)
        {
            var project = await _repo.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException();
            _mapper.Map(dto, project);
            project.UpdatedAt = DateTimeOffset.UtcNow;

            if (dto.TeamMemberIds != null)
            {
                project.TeamMembers.Clear();
                foreach (var userId in dto.TeamMemberIds)
                {
                    var user = await _userRepo.GetByIdAsync(userId, ct);
                    if (user != null) project.TeamMembers.Add(user);
                }
            }

            await _repo.UpdateAsync(project, ct);
        }
    }
}
