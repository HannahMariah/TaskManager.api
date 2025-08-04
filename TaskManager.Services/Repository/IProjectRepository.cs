using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Entity.Dto;
using TaskManager.Entity.Models;

namespace TaskManager.Services.Repository
{
    public interface IProjectRepository
    {
        public Task<bool> AddProject(CreateprojectDto dto);
        public Task<bool> UpdateProject(UpdateProjectDto dto);
        public Task<bool> DeleteProject(int id);
        public Task<List<Project>> GetAllProjects();
        public Task<Project?> GetProjectById(int id);

        public Task<List<Project>> SearchProjectsAsync(ProjectSearchDto searchDto);
    }
}
