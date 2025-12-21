using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using MyApp.Api.Controllers;
using MyApp.Api.Interfaces;
using MyApp.Api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace MyApp.UnitTests.Controllers
{
    /// <summary>
    /// Tests unitaires pour UserController
    /// Vérifie le comportement des endpoints de gestion des utilisateurs
    /// </summary>
    public class UserControllerTests
    {
        private readonly Mock<IUserService> _mockUserService;
        private readonly UserController _controller;

        public UserControllerTests()
        {
            _mockUserService = new Mock<IUserService>();
            _controller = new UserController(_mockUserService.Object);
        }

        /// <summary>
        /// Configure un utilisateur authentifié dans le contexte HTTP du contrôleur
        /// </summary>
        private void SetupAuthenticatedUser(string userId, string username)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Name, username)
            };
            var identity = new ClaimsIdentity(claims, "TestAuthType");
            var claimsPrincipal = new ClaimsPrincipal(identity);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = claimsPrincipal }
            };
        }

        [Fact]
        public async Task GetAll_ReturnsOkWithUserList()
        {
            // Arrange
            SetupAuthenticatedUser("user1", "testuser");
            var users = new List<User>
            {
                new User { Id = "1", Username = "user1", PasswordHash = "hash1" },
                new User { Id = "2", Username = "user2", PasswordHash = "hash2" }
            };
            _mockUserService.Setup(s => s.GetAllAsync()).ReturnsAsync(users);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task GetById_WithValidId_ReturnsOk()
        {
            // Arrange
            var userId = "user123";
            SetupAuthenticatedUser(userId, "testuser");
            var user = new User { Id = userId, Username = "testuser", PasswordHash = "hash" };
            _mockUserService.Setup(s => s.GetByIdAsync(userId)).ReturnsAsync(user);

            // Act
            var result = await _controller.GetById(userId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task GetById_WithDifferentUserId_ReturnsForbid()
        {
            // Arrange
            SetupAuthenticatedUser("user1", "testuser");
            var user = new User { Id = "user2", Username = "otheruser", PasswordHash = "hash" };
            _mockUserService.Setup(s => s.GetByIdAsync("user2")).ReturnsAsync(user);

            // Act
            var result = await _controller.GetById("user2");

            // Assert
            Assert.IsType<ForbidResult>(result);
        }

        [Fact]
        public async Task GetById_WithNonExistentId_ReturnsNotFound()
        {
            // Arrange
            var userId = "user123";
            SetupAuthenticatedUser(userId, "testuser");
            _mockUserService.Setup(s => s.GetByIdAsync(userId)).ReturnsAsync((User?)null);

            // Act
            var result = await _controller.GetById(userId);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.NotNull(notFoundResult.Value);
        }

        [Fact]
        public async Task Update_WithValidData_ReturnsOk()
        {
            // Arrange
            var userId = "user123";
            SetupAuthenticatedUser(userId, "testuser");
            var request = new UpdateUserRequest { Username = "newusername", Password = "newpassword" };
            _mockUserService.Setup(s => s.UpdateAsync(userId, request.Username, request.Password)).ReturnsAsync(true);

            // Act
            var result = await _controller.Update(userId, request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task Update_WithDifferentUserId_ReturnsForbid()
        {
            // Arrange
            SetupAuthenticatedUser("user1", "testuser");
            var request = new UpdateUserRequest { Username = "newusername" };

            // Act
            var result = await _controller.Update("user2", request);

            // Assert
            Assert.IsType<ForbidResult>(result);
        }

        [Fact]
        public async Task Update_WithEmptyData_ReturnsBadRequest()
        {
            // Arrange
            var userId = "user123";
            SetupAuthenticatedUser(userId, "testuser");
            var request = new UpdateUserRequest { Username = "", Password = "" };

            // Act
            var result = await _controller.Update(userId, request);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.NotNull(badRequestResult.Value);
        }

        [Fact]
        public async Task Update_WhenServiceFails_ReturnsBadRequest()
        {
            // Arrange
            var userId = "user123";
            SetupAuthenticatedUser(userId, "testuser");
            var request = new UpdateUserRequest { Username = "existingusername" };
            _mockUserService.Setup(s => s.UpdateAsync(userId, request.Username, request.Password)).ReturnsAsync(false);

            // Act
            var result = await _controller.Update(userId, request);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.NotNull(badRequestResult.Value);
        }

        [Fact]
        public async Task Delete_WithValidId_ReturnsOk()
        {
            // Arrange
            var userId = "user123";
            SetupAuthenticatedUser(userId, "testuser");
            _mockUserService.Setup(s => s.DeleteAsync(userId)).ReturnsAsync(true);

            // Act
            var result = await _controller.Delete(userId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task Delete_WithDifferentUserId_ReturnsForbid()
        {
            // Arrange
            SetupAuthenticatedUser("user1", "testuser");

            // Act
            var result = await _controller.Delete("user2");

            // Assert
            Assert.IsType<ForbidResult>(result);
        }

        [Fact]
        public async Task Delete_WhenUserNotFound_ReturnsNotFound()
        {
            // Arrange
            var userId = "user123";
            SetupAuthenticatedUser(userId, "testuser");
            _mockUserService.Setup(s => s.DeleteAsync(userId)).ReturnsAsync(false);

            // Act
            var result = await _controller.Delete(userId);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.NotNull(notFoundResult.Value);
        }
    }
}
