using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using MyApp.Api.Models;
using MyApp.Api.Interfaces;

namespace MyApp.Api.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User?> RegisterAsync(string username, string password)
        {
            var existing = await _userRepository.GetByUsernameAsync(username);
            if (existing != null) return null;

            var passwordHash = HashPassword(password);
            var user = new User { Username = username, PasswordHash = passwordHash };
            await _userRepository.CreateAsync(user);
            return user;
        }

        public async Task<User?> AuthenticateAsync(string username, string password)
        {
            var user = await _userRepository.GetByUsernameAsync(username);
            if (user == null) return null;
            if (user.PasswordHash != HashPassword(password)) return null;
            return user;
        }

        public async Task<User?> GetByIdAsync(string id)
        {
            return await _userRepository.GetByIdAsync(id);
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await _userRepository.GetAllAsync();
        }

        public async Task<bool> UpdateAsync(string id, string? newUsername, string? newPassword)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return false;

            // Mettre à jour le nom d'utilisateur si fourni
            if (!string.IsNullOrWhiteSpace(newUsername))
            {
                // Vérifier que le nouveau nom n'est pas déjà pris
                var existing = await _userRepository.GetByUsernameAsync(newUsername);
                if (existing != null && existing.Id != id)
                    return false;
                user.Username = newUsername;
            }

            // Mettre à jour le mot de passe si fourni
            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                user.PasswordHash = HashPassword(newPassword);
            }

            return await _userRepository.UpdateAsync(id, user);
        }

        public async Task<bool> DeleteAsync(string id)
        {
            return await _userRepository.DeleteAsync(id);
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return BitConverter.ToString(bytes).Replace("-", "").ToLower();
        }
    }
}
