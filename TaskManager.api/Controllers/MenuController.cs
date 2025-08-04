using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Entity.Models;

namespace TaskManager.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuController : ControllerBase
    {
        private readonly ApplicationDB _context;

        public MenuController(ApplicationDB context)
        {
            _context = context;
        }

        [HttpGet("GetMenyByRole/{roleId}")]
        public async Task<IActionResult> GetMenusByRole(string roleId)
        {
            var menus = await _context.MenuRoles
                .Where(mr => mr.RoleId == roleId)
                .Include(mr => mr.Menu)
                .Select(mr => new
                {
                    mr.Menu.MenuId,
                    mr.Menu.DisplayName,
                    mr.Menu.RoutingLink,
                    mr.Menu.IsParent,
                    mr.Menu.ParentId,
                    mr.Menu.Order,
                    mr.Menu.Icon
                })
                .OrderBy(m => m.Order)
                .ToListAsync();

            return Ok(menus);
        }
    }
}
