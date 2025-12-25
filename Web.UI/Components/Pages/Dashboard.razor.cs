using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using Web.UI.Models;
using Web.UI.Services;
using Web.UI.Routes;
using Web.UI.DTOs;

namespace Web.UI.Components.Pages
{
    public partial class Dashboard : ComponentBase
    {
        [Inject] protected IAuthService AuthService { get; set; } = null!;
        [Inject] protected ApiClient Api { get; set; } = null!;
        [Inject] protected ILogger<Dashboard> Logger { get; set; } = null!;

        protected UserSession? User;
        protected List<TaskItem>? Tasks;
        protected TaskStats? TaskStats;
        private bool _initialized;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender && !_initialized)
            {
                _initialized = true;
                try
                {
                    User = await AuthService.GetCurrentUserAsync();

                    CalculateStats();
                    StateHasChanged();
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Failed to load dashboard data.");
                }
            }
        }

     

        private TaskItem MapDtoToUi(TaskDto dto)
        {
            return new TaskItem
            {
                Id = dto.Id,
                Title = dto.Title,
                Description = dto.Description ?? string.Empty,
                Status = dto.Status.ToString().ToLowerInvariant(), // adapt for UI display
                Priority = dto.Priority.ToString(),
                AssignedTo = dto.AssigneeId?.ToString() ?? "Unassigned", // show id or replace with user fetch later
                DueDate = dto.DueDate?.DateTime,
                ProgressPercentage = 0 // derive or extend DTO if you want progress
            };
        }

        private void LoadSampleTasks()
        {
            // Use Guid.NewGuid() to avoid parse/format exceptions when using sample data.
            Tasks = new List<TaskItem>
            {
                new TaskItem
                {
                    Id = Guid.NewGuid(),
                    Title = "Design UI Mockups",
                    Description = "Create mockups for new dashboard",
                    Status = "in-progress",
                    Priority = "High",
                    AssignedTo = "You",
                    DueDate = DateTime.Now.AddDays(3),
                    ProgressPercentage = 65
                },
                new TaskItem
                {
                    Id = Guid.NewGuid(),
                    Title = "API Integration",
                    Description = "Integrate payment gateway API",
                    Status = "todo",
                    Priority = "High",
                    AssignedTo = "John Doe",
                    DueDate = DateTime.Now.AddDays(5),
                    ProgressPercentage = 0
                },
                new TaskItem
                {
                    Id = Guid.NewGuid(),
                    Title = "Database Schema",
                    Description = "Design and optimize database schema",
                    Status = "review",
                    Priority = "Medium",
                    AssignedTo = "Jane Smith",
                    DueDate = DateTime.Now.AddDays(2),
                    ProgressPercentage = 100
                },
                new TaskItem
                {
                    Id = Guid.NewGuid(),
                    Title = "Unit Tests",
                    Description = "Write unit tests for auth module",
                    Status = "done",
                    Priority = "Medium",
                    AssignedTo = "You",
                    DueDate = DateTime.Now.AddDays(-1),
                    ProgressPercentage = 100
                },
                new TaskItem
                {
                    Id = Guid.NewGuid(),
                    Title = "Documentation",
                    Description = "Update API documentation",
                    Status = "todo",
                    Priority = "Low",
                    AssignedTo = "You",
                    DueDate = DateTime.Now.AddDays(7),
                    ProgressPercentage = 0
                },
                new TaskItem
                {
                    Id = Guid.NewGuid(),
                    Title = "Code Review",
                    Description = "Review PR #124",
                    Status = "in-progress",
                    Priority = "High",
                    AssignedTo = "Senior Dev",
                    DueDate = DateTime.Now.AddDays(1),
                    ProgressPercentage = 40
                },
                new TaskItem
                {
                    Id = Guid.NewGuid(),
                    Title = "Bug Fixes",
                    Description = "Fix critical bugs in auth",
                    Status = "done",
                    Priority = "High",
                    AssignedTo = "You",
                    DueDate = DateTime.Now,
                    ProgressPercentage = 100
                }
            };
        }

        private void CalculateStats()
        {
            if (Tasks == null)
            {
                TaskStats = new TaskStats();
                return;
            }

            TaskStats = new TaskStats
            {
                TotalTasks = Tasks.Count,
                ActiveProjects = 3,
                TeamMembers = 5,
                CompletedTasks = Tasks.Count(t => t.Status == "done"),
                TodoTasks = Tasks.Count(t => t.Status == "todo"),
                InProgressTasks = Tasks.Count(t => t.Status == "in-progress"),
                ReviewTasks = Tasks.Count(t => t.Status == "review")
            };
        }
    }

}