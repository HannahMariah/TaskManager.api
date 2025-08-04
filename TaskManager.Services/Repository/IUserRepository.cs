using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Entity.Dto;

namespace TaskManager.Services.Repository
{
    public interface IUserRepository
    {
        Task<List<UserTaskDto>> GetUserTasks(string userId);
        Task<bool> UpdateUserTaskAsync(UserTaskUpdateDto dto);

        Task<UserDashboardDto> GetUserDashboard(string userId);


    }
}
