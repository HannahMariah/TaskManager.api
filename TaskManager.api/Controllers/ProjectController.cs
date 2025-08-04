using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Entity.Dto;
using TaskManager.Entity.Models;
using TaskManager.Services.Repository;

namespace TaskManager.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "Bearer")]

    public class ProjectController : ControllerBase
    {
        private readonly IProjectRepository _repository;

        public ProjectController(IProjectRepository repository)
        {
            _repository = repository;
        }


        [HttpPost("AddProject")]
        public async Task<IActionResult> CreateProject([FromBody] CreateprojectDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _repository.AddProject(dto);
            if (result)
                return Ok("Project created successfully.");
            else
                return StatusCode(500, "An error occurred while creating the project.");
        }


        [HttpPut("UpdateProject")]
        public async Task<IActionResult> UpdateProject([FromBody] UpdateProjectDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _repository.UpdateProject(dto);
            if (!result)
                return NotFound(new { message = "Project not found." });

            return Ok(new { message = "Project updated successfully." });
        }



        [HttpDelete("DeleteProject")]
        public async Task<IActionResult> DeleteProject(int id)
        {
            var result = await _repository.DeleteProject(id);
            if (!result)
                return NotFound(new { message = "Project not found." });

            return Ok(new { message = "Project deleted successfully." });
        }

        [HttpGet("GetAllProjects")]
        public async Task<IActionResult> GetAllProjects()
        {
            var projects = await _repository.GetAllProjects();
            return Ok(projects);
        }

        [HttpGet("GetProjectById")]
        public async Task<IActionResult> GetProjectById(int id)
        {
            var project = await _repository.GetProjectById(id);

            if (project == null)
                return NotFound(new { message = "Project not found." });

            return Ok(project);
        }

        [HttpGet("search")]
        public async Task<ActionResult<List<Project>>> SearchProjects([FromQuery] ProjectSearchDto searchDto)
        {
            var projects = await _repository.SearchProjectsAsync(searchDto);
            return Ok(projects);
        }
    }
}
