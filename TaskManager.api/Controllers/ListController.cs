using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Entity.Models;

namespace TaskManager.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "Bearer")]

    public class ListController : ControllerBase
    {
        private readonly ApplicationDB _context;

        public ListController(ApplicationDB context)
        {
            _context = context;
        }
        [HttpGet("GetAllPriorities")]
        public async Task<IActionResult> GetAllPriorities()
        {
            var priorities = await _context.TaskPriorities.ToListAsync();
            return Ok(priorities);
        }

        [HttpGet("GetAllStatuses")]
        public async Task<IActionResult> GetAllStatuses()
        {
            var statuses = await _context.TaskStatuses.ToListAsync();
            return Ok(statuses);
        }

        [HttpGet("GetAllTypes")]
        public async Task<IActionResult> GetAllTypes()
        {
            var types = await _context.TaskTypes.ToListAsync();
            return Ok(types);
        }

    }
}
