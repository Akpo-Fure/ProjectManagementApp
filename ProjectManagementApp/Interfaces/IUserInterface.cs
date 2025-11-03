using ProjectManagementApp.Models.Entities;
using System.Linq.Expressions;
namespace ProjectManagementApp.Interfaces
{
    public interface IUserService
    {
        Task<User[]> GetAllUsers();

        Task<User?> FindUserAsync(Expression<Func<User, bool>> predicate);
    }
}
