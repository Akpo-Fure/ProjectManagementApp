using Microsoft.AspNetCore.Mvc;
using ProjectManagementApp.Models.Dto.AuthDto;
using ProjectManagementApp.Interfaces;
using System.Linq.Expressions;

namespace ProjectManagementApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly IAuthService authService;

        public AuthController(IAuthService authService)
        {
            this.authService = authService;
        }

        [HttpPost]
        [Route("signup")]
        public async Task<IActionResult> Signup([FromBody] SignupDto dto) { 
        
            await this.authService.Signup(dto);

            return Ok(ApiResponse<object>.SuccessResponse(null, "User registered successfully"));


        }

    }
}
