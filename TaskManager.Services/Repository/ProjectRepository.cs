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
    public class ProjectRepository: IProjectRepository
    {
        private readonly ApplicationDB _context;

        public ProjectRepository(ApplicationDB context)
        {
            _context = context;
        }

        public async Task<bool> AddProject(CreateprojectDto dto)
        {
            var project = new Project
            {
                Title = dto.Title,
                Client = dto.Client,
                Description = dto.Description,
                CreatedDate = DateTime.Now,
                Deadline = dto.Deadline,
                TaskStatusId = dto.TaskStatusId
            };

            _context.Projects.Add(project);
            return await _context.SaveChangesAsync() > 0;
        }


        public async Task<bool> UpdateProject(UpdateProjectDto dto)
        {
            var project = await _context.Projects.FindAsync(dto.Id);
            if (project == null) return false;

            project.Title = dto.Title;
            project.Client = dto.Client;
            project.Description = dto.Description;
            project.Deadline = dto.Deadline;
            project.TaskStatusId = dto.TaskStatusId;

            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<bool> DeleteProject(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null)
                return false;
            
            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Project>> GetAllProjects()
        {
            return await _context.Projects
                .Include(p => p.TaskStatus)
                //.Include(p => p.Tasks) // Include related tasks
                .ToListAsync();
        }


        public async Task<Project?> GetProjectById(int id)
        {
            return await _context.Projects
                .Include(p => p.TaskStatus) // Include related status
                //.Include(p => p.Tasks)      // Include related tasks 
                .FirstOrDefaultAsync(p => p.Id == id);
        }


        public async Task<List<Project>> SearchProjectsAsync(ProjectSearchDto searchDto)
        {
            var query = _context.Projects
                .Include(p => p.TaskStatus)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchDto.Title))
                query = query.Where(p => p.Title.Contains(searchDto.Title));

            if (!string.IsNullOrWhiteSpace(searchDto.Client))
                query = query.Where(p => p.Client.Contains(searchDto.Client));

            return await query.ToListAsync();
        }



    }
}
