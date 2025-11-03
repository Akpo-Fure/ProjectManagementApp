using Microsoft.AspNetCore.Http.HttpResults;
using ProjectManagementApp.Data;
using ProjectManagementApp.Interfaces;
using ProjectManagementApp.Models.Dto.AuthDto;
using ProjectManagementApp.Models.Entities;


public class AuthService: IAuthService
{
    private readonly ApplicationDbContext dbContext;
    private readonly IPasswordService passwordHasher;
    private readonly IUserService userService;

    public AuthService(ApplicationDbContext dbContext, IPasswordService passwordHasher, IUserService userService)
    {
        this.dbContext = dbContext;
        this.passwordHasher = passwordHasher;
        this.userService = userService;
    }

    public async Task Signup(SignupDto dto)
    {

        var user = await this.userService.FindUserAsync(u => u.Email == dto.Email);

        if (user != null) 
        {
            throw new AppException("User with this email already exists", 400);
        }
      

        var newUser = User.Create(dto.Name, dto.Email, this.passwordHasher.HashPassword(dto.Password));

        await dbContext.Users.AddAsync(newUser);  
        await dbContext.SaveChangesAsync();

        return ;

    }
}