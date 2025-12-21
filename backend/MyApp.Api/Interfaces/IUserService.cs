using System.Threading.Tasks;
using MyApp.Api.Models;
using System.Collections.Generic;

namespace MyApp.Api.Interfaces
{
    public interface IUserService
    {
        Task<User?> RegisterAsync(string username, string password);
        Task<User?> AuthenticateAsync(string username, string password);
        Task<User?> GetByIdAsync(string id);
        Task<List<User>> GetAllAsync();
        Task<bool> UpdateAsync(string id, string? newUsername, string? newPassword);
        Task<bool> DeleteAsync(string id);
    }
}
