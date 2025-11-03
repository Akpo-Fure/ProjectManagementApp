using Microsoft.EntityFrameworkCore;
using ProjectManagementApp.Data;
using ProjectManagementApp.Interfaces;
using ProjectManagementApp.Models.Entities;
using System.Linq.Expressions;


public class UserService: IUserService
{

        private readonly ApplicationDbContext dbContext;

        public UserService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<User[]> GetAllUsers()
        {
            var users = await dbContext.Users.ToListAsync();

            return users.ToArray();
        }

        public async Task<User?> FindUserAsync(Expression<Func<User, bool>> predicate)
        {
            var user = await dbContext.Users.FirstOrDefaultAsync(predicate);

            return user; 
        }

}

