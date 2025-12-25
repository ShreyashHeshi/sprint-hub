using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Web.API.Domain.Entities;
using Web.API.Domain.Enums;
using TaskStatus = Web.API.Domain.Enums.TaskStatus;

namespace Web.API.Infrastructure.Db
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Project> Projects => Set<Project>();
        public DbSet<TaskItem> Tasks => Set<TaskItem>();
        public DbSet<Comment> Comments => Set<Comment>();
        public DbSet<Attachment> Attachments => Set<Attachment>();

        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // many-to-many Project <-> User (TeamMembers)
            modelBuilder.Entity<Project>()
                .HasMany(p => p.TeamMembers)
                .WithMany(u => u.Projects);

            // relationships
            modelBuilder.Entity<Project>()
                .HasOne(p => p.CreatedBy)
                .WithMany()
                .HasForeignKey(p => p.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskItem>()
                .HasOne(t => t.Assignee)
                .WithMany(u => u.AssignedTasks)
                .HasForeignKey(t => t.AssigneeId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<TaskItem>()
                .HasOne(t => t.Reporter)
                .WithMany(u => u.ReportedTasks)
                .HasForeignKey(t => t.ReporterId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskItem>()
                .HasOne(t => t.Project)
                .WithMany(p => p.Tasks)
                .HasForeignKey(t => t.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Comment>()
                .HasOne(c => c.Author)
                .WithMany(u => u.Comments)
                .HasForeignKey(c => c.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Comment>()
                .HasOne(c => c.TaskItem)
                .WithMany(t => t.Comments)
                .HasForeignKey(c => c.TaskItemId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Attachment>()
                .HasOne(a => a.UploadedBy)
                .WithMany(u => u.Attachments)
                .HasForeignKey(a => a.UploadedById)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Attachment>()
                .HasOne(a => a.TaskItem)
                .WithMany(t => t.Attachments)
                .HasForeignKey(a => a.TaskItemId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed sample data — use static values (not DateTimeOffset.UtcNow) to keep model deterministic.
            var user1 = new User
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                FirstName = "Alice",
                LastName = "Admin",
                Email = "alice@example.com",
                Role = Role.Admin,
                PasswordHash = "HASHED_PASSWORD_PLACEHOLDER",
                CreatedAt = new DateTimeOffset(new DateTime(2025, 11, 8, 22, 5, 56, 880, DateTimeKind.Unspecified).AddTicks(5842), TimeSpan.Zero)
            };
            var user2 = new User
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                FirstName = "Bob",
                LastName = "Manager",
                Email = "bob@example.com",
                Role = Role.Manager,
                PasswordHash = "HASHED_PASSWORD_PLACEHOLDER",
                CreatedAt = new DateTimeOffset(new DateTime(2025, 11, 8, 22, 5, 56, 880, DateTimeKind.Unspecified).AddTicks(6083), TimeSpan.Zero)
            };

            var project1 = new Project
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                Name = "Project Alpha",
                Description = "Sample seeded project",
                Status = ProjectStatus.InProgress,
                CreatedById = user1.Id,
                CreatedAt = new DateTimeOffset(new DateTime(2025, 11, 8, 22, 5, 56, 880, DateTimeKind.Unspecified).AddTicks(8273), TimeSpan.Zero)
            };

            var task1 = new TaskItem
            {
                Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                Title = "Initial Setup",
                Description = "Set up repo and CI",
                Status = TaskStatus.InProgress,
                Priority = TaskPriority.High,
                ReporterId = user2.Id,
                AssigneeId = user1.Id,
                ProjectId = project1.Id,
                CreatedAt = new DateTimeOffset(new DateTime(2025, 11, 8, 22, 5, 56, 881, DateTimeKind.Unspecified).AddTicks(992), TimeSpan.Zero)
            };

            // additional seeded tasks
            var task2 = new TaskItem
            {
                Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                Title = "Write API Docs",
                Description = "Add OpenAPI descriptions and examples",
                Status = TaskStatus.ToDo,
                Priority = TaskPriority.Medium,
                ReporterId = user1.Id,
                AssigneeId = user2.Id,
                ProjectId = project1.Id,
                CreatedAt = new DateTimeOffset(new DateTime(2025, 11, 8, 22, 6, 10, 0, DateTimeKind.Unspecified), TimeSpan.Zero),
                DueDate = new DateTimeOffset(new DateTime(2025, 11, 15, 0, 0, 0, DateTimeKind.Unspecified), TimeSpan.Zero)
            };

            var task3 = new TaskItem
            {
                Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                Title = "Release v0.1",
                Description = "Prepare release notes and bump version",
                Status = TaskStatus.Review,
                Priority = TaskPriority.High,
                ReporterId = user2.Id,
                AssigneeId = user1.Id,
                ProjectId = project1.Id,
                CreatedAt = new DateTimeOffset(new DateTime(2025, 11, 9, 8, 0, 0, DateTimeKind.Unspecified), TimeSpan.Zero),
                DueDate = new DateTimeOffset(new DateTime(2025, 11, 12, 0, 0, 0, DateTimeKind.Unspecified), TimeSpan.Zero)
            };

            // comments
            var comment1 = new Comment
            {
                Id = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                Content = "Initial repo created. CI pipeline added.",
                AuthorId = user1.Id,
                TaskItemId = task1.Id,
                CreatedAt = new DateTimeOffset(new DateTime(2025, 11, 8, 23, 0, 0, DateTimeKind.Unspecified), TimeSpan.Zero)
            };

            var comment2 = new Comment
            {
                Id = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                Content = "Docs drafted — please review.",
                AuthorId = user2.Id,
                TaskItemId = task2.Id,
                CreatedAt = new DateTimeOffset(new DateTime(2025, 11, 9, 9, 30, 0, DateTimeKind.Unspecified), TimeSpan.Zero)
            };

            // attachments
            var attachment1 = new Attachment
            {
                Id = Guid.Parse("11111111-2222-3333-4444-555555555555"),
                FileName = "ci-pipeline.yml",
                FileUrl = "/files/ci-pipeline.yml",
                UploadedById = user1.Id,
                TaskItemId = task1.Id,
                CreatedAt = new DateTimeOffset(new DateTime(2025, 11, 8, 23, 5, 0, DateTimeKind.Unspecified), TimeSpan.Zero)
            };

            modelBuilder.Entity<User>().HasData(user1, user2);
            modelBuilder.Entity<Project>().HasData(project1);
            modelBuilder.Entity<TaskItem>().HasData(task1, task2, task3);
            modelBuilder.Entity<Comment>().HasData(comment1, comment2);
            modelBuilder.Entity<Attachment>().HasData(attachment1);

            // Seed many-to-many linking Project Alpha to Alice & Bob
            modelBuilder.Entity<Project>()
                .HasMany(p => p.TeamMembers)
                .WithMany(u => u.Projects)
                .UsingEntity(j => j.HasData(
                    new { ProjectsId = project1.Id, TeamMembersId = user1.Id },
                    new { ProjectsId = project1.Id, TeamMembersId = user2.Id }
                ));
        }
    }
}
