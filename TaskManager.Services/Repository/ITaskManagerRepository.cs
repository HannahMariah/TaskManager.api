using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Entity.Dto;
using TaskManager.Entity.Models;

namespace TaskManager.Services.Repository
{
    public interface ITaskManagerRepository
    {
        public Task<bool> AddTask(CreateTaskDto dto);
        public Task<bool> AssignTask(AssignTaskDto dto);
        public Task<List<TaskViewDto>> GetAllTasks();
        public Task<TaskViewDto?> GetTaskById(int id);
        public Task<bool> DeleteTask(int id);
        public Task<bool> UpdateTask(UpdateTaskDto dto);

        public Task<List<TaskViewDto>> SearchTasksAsync(TaskSearchDto searchDto);



    }
}
