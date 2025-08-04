using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Entity.Dto;
using TaskManager.Services.Repository;

namespace TaskManager.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "Bearer")]

    public class TaskController : ControllerBase
    {
        private readonly ITaskManagerRepository _repository;

        public TaskController(ITaskManagerRepository repository)
        {
            _repository = repository;
        }


        [HttpPost("AddTask")]
        public async Task<IActionResult> CreateTask([FromBody] CreateTaskDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _repository.AddTask(dto);
            if (result)
                return Ok("Task created successfully.");
            else
                return StatusCode(500, "An error occurred while creating the task.");
        }


        [HttpPost("AssignTask")]
        public async Task<IActionResult> AssignTask([FromBody] AssignTaskDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _repository.AssignTask(dto);
            if (!result)
                return NotFound(new { message = "Task not found." });

            return Ok(new { message = "Task assigned successfully." });
        }


        [HttpGet("GetAllTasks")]
        public async Task<IActionResult> GetAllTasks()
        {
            var tasks = await _repository.GetAllTasks();
            return Ok(tasks);
        }


        [HttpGet("GetTaskById")]
        public async Task<IActionResult> GetTaskById(int id)
        {
            var task = await _repository.GetTaskById(id);
            if (task == null)
                return NotFound(new { message = "Task not found." });

            return Ok(task);
        }


        [HttpDelete("DeleteTask")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var deleted = await _repository.DeleteTask(id);
            if (!deleted)
                return NotFound(new { message = "Task not found." });

            return Ok(new { message = "Task deleted successfully." });
        }



        [HttpPut("UpdateTask")]
        public async Task<IActionResult> UpdateTask([FromBody] UpdateTaskDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var success = await _repository.UpdateTask(dto);
            if (!success)
                return NotFound(new { message = "Task not found." });

            return Ok(new { message = "Task updated successfully." });
        }




        [HttpGet("search")]
        public async Task<IActionResult> SearchTasks([FromQuery] TaskSearchDto filter)
        {
            var result = await _repository.SearchTasksAsync(filter);
            return Ok(result);
        }




    }
}
