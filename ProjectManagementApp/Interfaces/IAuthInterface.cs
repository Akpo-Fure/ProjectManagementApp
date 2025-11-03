
using ProjectManagementApp.Models.Dto.AuthDto;

namespace ProjectManagementApp.Interfaces
{
    public interface IAuthService
    {
        Task Signup(SignupDto dto);
    }
}
