using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Entity.Dto;
using TaskManager.Entity.Models;

namespace TaskManager.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "Bearer")]

    public class AdministrativeController : ControllerBase
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        public AdministrativeController(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }





        [HttpPost("CreateRole")]
        public async Task<IActionResult> CreateRoles(CreateRoleDto role)
        {
            var result = new Results<object>();

            if (role == null || string.IsNullOrWhiteSpace(role.RoleName))
            {
                result.Errors.Add(new Errors
                {
                    Id = 1,
                    ErrorCode = 400,
                    ErrorMessage = "RoleName is required"
                });
                return BadRequest(result);
            }

            var existingRole = await _roleManager.FindByNameAsync(role.RoleName);
            if (existingRole != null)
            {
                result.Errors.Add(new Errors
                {
                    Id = 2,
                    ErrorCode = 409,
                    ErrorMessage = "Role already exists"
                });
                return BadRequest(result);
            }

            var newRole = new IdentityRole(role.RoleName);
            var creationResult = await _roleManager.CreateAsync(newRole);

            if (creationResult.Succeeded)
            {
                result.Response = new
                {
                    message = $"Role '{role.RoleName}' created successfully",
                    roleId = newRole.Id
                };
                return Ok(result);
            }

            return BadRequest(result);
        }








        [HttpGet("ListRoles")]
        public async Task<IActionResult> ListRoles()
        {
            var result = new Results<List<IdentityRole>>();

            var roles = await _roleManager.Roles.ToListAsync();

            if (roles == null || roles.Count == 0)
            {
                result.Errors.Add(new Errors
                {
                    Id = 1,
                    ErrorCode = 404,
                    ErrorMessage = "No roles found"
                });

                return BadRequest(result); 
            }

            result.Response = roles;
            return Ok(result);
        }





        [HttpPost("AddRemoveRoles/{userId}")]
        public async Task<IActionResult> AddRemoveRoles([FromBody] List<AddRemoveRoleDto> request, string userId)
        {
            var result = new Results<object>();

            if (request == null || !request.Any())
            {   
                result.Errors.Add(new Errors
                {
                    Id = 1,
                    ErrorCode = 400,
                    ErrorMessage = "Invalid role assignment data provided."
                });
                return BadRequest(result);
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                result.Errors.Add(new Errors
                {
                    Id = 2,
                    ErrorCode = 404,
                    ErrorMessage = $"User with ID '{userId}' not found."
                });
                return NotFound(result);
            }

            var errorList = new List<string>();
            int errorId = 3;

            foreach (var roleDto in request)
            {
                // Check if role exists
                var role = await _roleManager.FindByNameAsync(roleDto.RoleName);
                if (role == null)
                {
                    result.Errors.Add(new Errors
                    {
                        Id = errorId++,
                        ErrorCode = 400,
                        ErrorMessage = $"Role '{roleDto.RoleName}' does not exist."
                    });
                    continue; // Skip this role and continue to next
                }

                if (roleDto.IsSelected && !await _userManager.IsInRoleAsync(user, roleDto.RoleName))
                {
                    var addResult = await _userManager.AddToRoleAsync(user, roleDto.RoleName);
                    if (!addResult.Succeeded)
                    {
                        errorList.AddRange(addResult.Errors.Select(e => e.Description));
                    }
                }
                else if (!roleDto.IsSelected && await _userManager.IsInRoleAsync(user, roleDto.RoleName))
                {
                    var removeResult = await _userManager.RemoveFromRoleAsync(user, roleDto.RoleName);
                    if (!removeResult.Succeeded)
                    {
                        errorList.AddRange(removeResult.Errors.Select(e => e.Description));
                    }
                }
            }

            if (errorList.Any())
            {
                foreach (var err in errorList)
                {
                    result.Errors.Add(new Errors
                    {
                        Id = errorId++,
                        ErrorCode = 400,
                        ErrorMessage = err
                    });
                }
                return BadRequest(result);
            }

            result.Response = new
            {
                message = "Roles updated successfully",
                userId = user.Id,
                userName = user.UserName
            };

            return Ok(result);
        }




        [HttpGet("UserRoles")]
        public async Task<IActionResult> ListUserRoles()
        {
            var result = new Results<List<object>>();

            var users = await _userManager.Users.ToListAsync();
            var userRoles = new List<object>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                foreach (var role in roles)
                {
                    userRoles.Add(new
                    {
                        UserId = user.Id,
                        UserName = user.UserName,
                        RoleName = role
                    });
                }
            }

            result.Response = userRoles;
            return Ok(result);
        }


    }
}
