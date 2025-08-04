using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskManager.Entity.Dto;
using TaskManager.Entity.Models;

namespace TaskManager.Services.Repository
{
    public class UserRepository: IUserRepository
    {
        private readonly ApplicationDB _context;

        public UserRepository(ApplicationDB context)
        {
            _context = context;
        }

        public async Task<List<UserTaskDto>> GetUserTasks(string userId)
        {
            return await _context.Tasks
                .Where(t => t.Assignee == userId)
                .Select(t => new UserTaskDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,

                    PriorityId = t.TaskPriorityId,
                    Priority = t.TaskPriority.Name,

                    StatusId = t.TaskStatusId,
                    Status = t.TaskStatus.Name,

                    ProjectId = t.ProjectId,
                    ProjectName = t.Project.Title,


                    AssignedDate = t.AssignedDate,
                    StartDate = t.StartDate,
                    SpentTime = t.SpentTime,
                    EstimatedTime = t.EstimatedTime,

                   
                })
                .ToListAsync();
        }


        public async Task<bool> UpdateUserTaskAsync(UserTaskUpdateDto dto)
        {
            var task = await _context.Tasks.FindAsync(dto.Id);

            if (task == null)
                return false;

            task.TaskStatusId = dto.StatusId;
            task.StartDate = dto.StartDate;
            task.SpentTime = dto.SpentTime;
            


            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();

            return true;
        }




        public async Task<UserDashboardDto> GetUserDashboard(string userId)
        {
            var tasks = await _context.Tasks
                .Where(t => t.Assignee == userId)
                .Include(t => t.TaskPriority)
                .Include(t => t.TaskStatus)
                .Include(t => t.Project)
                .ToListAsync();

            var user = await _context.Users.FindAsync(userId);

            var completedStatusIds = _context.TaskStatuses
                .Where(s => s.Name == "Completed" || s.Name == "Done")
                .Select(s => s.Id)
                .ToList();

            var dashboard = new UserDashboardDto
            {
                UserName = user?.UserName ?? "User",

                TotalProjects = _context.Projects.Count(),
                AssignedProjects = tasks.Select(t => t.ProjectId).Distinct().Count(),
                CompletedProjects = tasks.Where(t => completedStatusIds.Contains(t.TaskStatusId))
                                         .Select(t => t.ProjectId)
                                         .Distinct()
                                         .Count(),

                TotalTasks = tasks.Count,
                CompletedTasks = tasks.Count(t => completedStatusIds.Contains(t.TaskStatusId)),

                TotalEstimatedTime = tasks.Sum(t => t.EstimatedTime ?? 0),
                TotalSpentTime = tasks.Sum(t => t.SpentTime ?? 0),

                RecentTasks = tasks
                    .OrderByDescending(t => t.AssignedDate)
                    .Take(5)
                    .Select(t => new UserTaskDto
                    {
                        Id = t.Id,
                        Title = t.Title,
                        Description = t.Description,
                        PriorityId = t.TaskPriorityId,
                        Priority = t.TaskPriority.Name,
                        StatusId = t.TaskStatusId,
                        Status = t.TaskStatus.Name,
                        ProjectId = t.ProjectId,
                        ProjectName = t.Project.Title,
                        AssignedDate = t.AssignedDate,
                        StartDate = t.StartDate,
                        SpentTime = t.SpentTime,
                        EstimatedTime = t.EstimatedTime
                    }).ToList()
            };

            return dashboard;
        }


    }
}
