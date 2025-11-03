using Microsoft.AspNetCore.Identity;
using ProjectManagementApp.Interfaces;
namespace ProjectManagementApp.Services;

public class PasswordService : IPasswordService
{
    private readonly PasswordHasher<Object> passwordHasher = new();

    public string HashPassword(string password)
    {
        return passwordHasher.HashPassword(default!, password);
    }

    public PasswordVerificationResult VerifyPassword(string hashedPassword, string providedPassword)
    {
        return passwordHasher.VerifyHashedPassword(default!, hashedPassword, providedPassword);

    }
}

