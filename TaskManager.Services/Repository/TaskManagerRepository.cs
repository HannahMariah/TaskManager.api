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
    public class TaskManagerRepository : ITaskManagerRepository
    {
        private readonly ApplicationDB _context;

        public TaskManagerRepository(ApplicationDB context)
        {
            _context = context;
        }

        public async Task<bool> AddTask(CreateTaskDto dto)
        {
            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                ProjectId = dto.ProjectId,
                TaskTypeId = dto.TaskTypeId,
                TaskStatusId = dto.TaskStatusId,
                TaskPriorityId = dto.TaskPriorityId,
                EstimatedTime = dto.EstimatedTime,
                CreatedDate = DateTime.Now
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AssignTask(AssignTaskDto dto)
        {
            var task = await _context.Tasks.FindAsync(dto.TaskId);

            if (task == null)
                return false;

            // Assign values
            task.Assignee = dto.AssigneeId;
            task.AssignedDate = DateTime.Now;
            task.Deadline = dto.Deadline;
            task.TaskStatusId = dto.StatusId;

            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<List<TaskViewDto>> GetAllTasks()
        {
            return await _context.Tasks
                .Include(t => t.Project)
                .Include(t => t.TaskType)
                .Include(t => t.TaskPriority)
                .Include(t => t.TaskStatus)
                .Include(t => t.AssignedToUser)
                .Select(t => new TaskViewDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Project = t.Project.Title,
                    ProjectId = t.ProjectId,
                    TaskType = t.TaskType.Name,
                    TaskTypeId = t.TaskTypeId,
                    TaskPriority = t.TaskPriority.Name,
                    TaskPriorityId = t.TaskPriorityId,
                    TaskStatus = t.TaskStatus.Name,
                    TaskStatusId = t.TaskStatusId,
                    Assignee = t.AssignedToUser != null ? t.AssignedToUser.UserName : null,
                    CreatedDate = t.CreatedDate,
                    AssignedDate = t.AssignedDate,
                    EstimatedTime = t.EstimatedTime,
                    SpentTime = t.SpentTime,
                    Deadline = t.Deadline,
                    Description = t.Description
                })
                .ToListAsync();
        }


        public async Task<TaskViewDto?> GetTaskById(int id)
        {
            return await _context.Tasks
                .Include(t => t.Project)
                .Include(t => t.TaskType)
                .Include(t => t.TaskPriority)
                .Include(t => t.TaskStatus)
                .Include(t => t.AssignedToUser)
                .Where(t => t.Id == id)
                .Select(t => new TaskViewDto
                {
                    Title = t.Title,
                    Project = t.Project.Title,
                    TaskType = t.TaskType.Name,
                    TaskPriority = t.TaskPriority.Name,
                    TaskStatus = t.TaskStatus.Name,
                    Assignee = t.AssignedToUser != null ? t.AssignedToUser.UserName : null,
                    CreatedDate = t.CreatedDate,
                    AssignedDate = t.AssignedDate,
                    EstimatedTime = t.EstimatedTime,
                    Deadline = t.Deadline,
                    Description = t.Description
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> DeleteTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return false;

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return true;
        }



        public async Task<bool> UpdateTask(UpdateTaskDto dto)
        {
            var task = await _context.Tasks.FindAsync(dto.Id);
            if (task == null)
                return false;

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.ProjectId = dto.ProjectId;
            task.TaskTypeId = dto.TaskTypeId;
            task.TaskStatusId = dto.TaskStatusId;
            task.TaskPriorityId = dto.TaskPriorityId;
            task.EstimatedTime = dto.EstimatedTime;
            task.Deadline = dto.Deadline;

            //_context.Tasks.Update(task);
            await _context.SaveChangesAsync();
            return true;
        }




        public async Task<List<TaskViewDto>> SearchTasksAsync(TaskSearchDto searchDto)
        {
            var query = _context.Tasks
                .Include(t => t.Project)
                .Include(t => t.AssignedToUser)
                .Include(t => t.TaskPriority)
                .Include(t => t.TaskType)
                .Include(t => t.TaskStatus)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(searchDto.Title))
                query = query.Where(t => t.Title.Contains(searchDto.Title));

            if (searchDto.ProjectId.HasValue)
                query = query.Where(t => t.ProjectId == searchDto.ProjectId);

            if (searchDto.TypeId.HasValue)
                query = query.Where(t => t.TaskTypeId == searchDto.TypeId);

            if (searchDto.StatusId.HasValue)
                query = query.Where(t => t.TaskStatusId == searchDto.StatusId);

            if (searchDto.PriorityId.HasValue)
                query = query.Where(t => t.TaskPriorityId == searchDto.PriorityId);

            if (!string.IsNullOrWhiteSpace(searchDto.AssigneeId))
                query = query.Where(t => t.Assignee == searchDto.AssigneeId);

            // Map to TaskViewDto
            var result = await query.Select(t => new TaskViewDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                CreatedDate = t.CreatedDate,
                AssignedDate = t.AssignedDate,
                EstimatedTime = t.EstimatedTime,
                Deadline = t.Deadline,

                Assignee = t.AssignedToUser != null ? t.AssignedToUser.UserName : null,

                Project = t.Project.Title,
                ProjectId = t.ProjectId,

                TaskType = t.TaskType.Name,
                TaskTypeId = t.TaskTypeId,

                TaskPriority = t.TaskPriority.Name,
                TaskPriorityId = t.TaskPriorityId,

                TaskStatus = t.TaskStatus.Name,
                TaskStatusId = t.TaskStatusId
            }).ToListAsync();

            return result;
        }





    }
}