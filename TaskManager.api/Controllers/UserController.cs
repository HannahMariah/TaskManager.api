using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Entity.Dto;
using TaskManager.Services.Repository;

namespace TaskManager.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "Bearer")]

    public class UserController : ControllerBase
    {
        private readonly IUserRepository _repository;

        public UserController(IUserRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("GetUserTasks/{userId}")]
        public async Task<IActionResult> GetUserTasks(string userId)
        {
            var result = new Results<List<UserTaskDto>>();
            try
            {
                var tasks = await _repository.GetUserTasks(userId);
                result.Response = tasks;
                return Ok(result);
            }
            catch (Exception ex)
            {
                //result.IsError = true;
                result.Errors.Add(new Errors
                {
                    Id = 1,
                    ErrorCode = 500,
                    ErrorMessage = $"An error occurred: {ex.Message}"
                });
                return StatusCode(500, result);
            }
        }


        [HttpPut("UpdateUserTask")]
        public async Task<IActionResult> UpdateUserTask([FromBody] UserTaskUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var success = await _repository.UpdateUserTaskAsync(dto);

            if (!success)
                return NotFound("Task not found");

            return Ok(new { message = "Task updated successfully" });
        }


        [HttpGet("Dashboard/{userId}")]
        public async Task<IActionResult> GetDashboard(string userId)
        {
            var result = await _repository.GetUserDashboard(userId);
            return Ok(new { response = result });
        }
    }

}
