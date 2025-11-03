using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectManagementApp.Data;
using ProjectManagementApp.Interfaces;
using ProjectManagementApp.Services;

namespace ProjectManagementApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
       private readonly IUserService userService;


       public UserController(IUserService userService)
       {
            this.userService = userService;
       }

       [HttpGet]
       public async Task<IActionResult> GetAllUsers()
        {
            var users = await userService.GetAllUsers();

            return Ok(users);
        }
        
    }
}
