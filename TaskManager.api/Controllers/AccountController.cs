using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Entity.Dto;
using TaskManager.Entity.Models;
using TaskManager.Services.Repository;

namespace TaskManager.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly ITokenRepository _tokenRepository;

        public AccountController(UserManager<ApplicationUser> userManager, ITokenRepository tokenRepository)
        {
            this.userManager = userManager;
            _tokenRepository = tokenRepository;
        }


        [HttpPost("Authenticate")]
        public async Task<IActionResult> Authenticate(UserInfoRequestDto request)
        {
            if (request == null)
            {
                return BadRequest("Invalid Credentials");
            }

            var user = await userManager.FindByNameAsync(request.UserName);
            var result = await userManager.CheckPasswordAsync(user, request.Password);

            if (result)
            {
                var token = await _tokenRepository.GetToken();

                var userInfo = new UserInfoResultDto
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Token = token
                };
                return Ok(userInfo);
            }

            return Ok();
        }
        // This method handles user authentication
        //public async Task<IActionResult> Authenticate(UserInfoRequestDto request)
        //{
        //    var result = new Results<object>();

        //    //checking if all fields are filled
        //    if (request == null || string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.Password))
        //    {
        //        result.Errors.Add(new Errors
        //        {
        //            Id = 1,
        //            ErrorCode = 100,
        //            ErrorMessage = "Fill all fields correctly"
        //        });
        //        return BadRequest(result);
        //    }

        //    //checking if user exists
        //    var user = await userManager.FindByNameAsync(request.UserName);
        //    if (user == null)
        //    {
        //        result.Errors.Add(new Errors
        //        {
        //            Id = 2,
        //            ErrorCode = 101,
        //            ErrorMessage = "User not found"
        //        });
        //        return BadRequest(result);
        //    }

        //    //checking if password is valid
        //    var res = await userManager.CheckPasswordAsync(user, request.Password);

        //    if (!res)
        //    {
        //        result.Errors.Add(new Errors
        //        {
        //            Id = 3,
        //            ErrorCode = 102,
        //            ErrorMessage = "Invalid credentials"
        //        });
        //        return BadRequest(result);

        //    }

        //    result.Response = new
        //    {

        //        user.UserName,
        //        user.Id

        //    };

        //    return Ok(result);
        //}








        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterInfoDto request)
        {
            var result = new Results<object>();

            //checking if fields are empty
            if (request == null)
            {
                result.Errors.Add(new Errors
                {
                    Id = 1,
                    ErrorCode = 400,
                    ErrorMessage = "Please fill all fields correctly"
                });
                return BadRequest(result);
            }

            //checking if passwords match
            if (request.Password != request.ConfirmPassword)
            {
                result.Errors.Add(new Errors
                {
                    Id = 2,
                    ErrorCode = 400,
                    ErrorMessage = "Passwords do not match!"
                });
                return BadRequest(result);
            }

            //checking if username already exists
            var existingUser = await userManager.FindByNameAsync(request.UserName);
            if (existingUser != null)
            {
                result.Errors.Add(new Errors
                {
                    Id = 3,
                    ErrorCode = 409,
                    ErrorMessage = "Username is already taken"
                });
                return BadRequest(result);
            }

            //creating new user
            var user = new ApplicationUser
            {
                UserName = request.UserName
            };

            var creationResult = await userManager.CreateAsync(user, request.Password);

            if (creationResult.Succeeded)
            {
                result.Response = new
                {
                    message = "User registered successfully",
                    userId = user.Id,
                    userName = user.UserName
                };
                return Ok(result);
            }

            return BadRequest(result);
        }





        [HttpGet("GetUsers")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await userManager.Users
                .Select(u => new UserDropdownDto
                {
                    Id = u.Id,
                    UserName = u.UserName
                })
                .ToListAsync();

            return Ok(users);
        }







    }
}
