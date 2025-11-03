using Microsoft.AspNetCore.Identity;
using ProjectManagementApp.Models.Entities;
namespace ProjectManagementApp.Interfaces
{
    public interface IPasswordService
    {
        string HashPassword(string password);

        PasswordVerificationResult VerifyPassword(string hashedPassword, string providedPassword);
    }
}
