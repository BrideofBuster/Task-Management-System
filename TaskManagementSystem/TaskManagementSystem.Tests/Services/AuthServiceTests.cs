using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using System;
using System.IdentityModel.Tokens.Jwt;
using TaskManagementSystem.Data;
using TaskManagementSystem.DTO;
using TaskManagementSystem.Models;
using TaskManagementSystem.Services;
using Xunit;

namespace TaskManagementSystem.Tests.Services
{
    public class AuthServiceTests : IDisposable
    {
        private readonly AppDbContext _context;
        private readonly AuthService _service;
        private readonly IConfiguration _configuration;

        public AuthServiceTests()
        {
            // Setup in-memory database
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "AuthServiceTestDb")
                .Options;

            _context = new AppDbContext(options);
            SeedTestData();

            // Setup configuration
            _configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
            {"Jwt:Key", "32_character_long_test_key_1234567890"},
            {"Jwt:Issuer", "test_issuer"},
            {"Jwt:Audience", "test_audience"}
                }!)
                .Build();

            _service = new AuthService(_context, _configuration);
        }


        private void SeedTestData()
        {
            _context.Users.AddRange(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Email = "admins@example.com",
                    Password = BCrypt.Net.BCrypt.HashPassword("Pass@word1"),
                    Role = "ADMIN"
                },
                new User
                {
                    Id = 2,
                    Username = "user",
                    Email = "user@example.com",
                    Password = BCrypt.Net.BCrypt.HashPassword("user123"),
                    Role = "USER"
                }
            );

            _context.SaveChanges();
        }

        [Fact]
        public async Task Register_ValidUser_CreatesUser()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                Username = "newuser",
                Email = "new@example.com",
                Password = "NewPass123!"
            };

            // Act
            var user = await _service.Register(registerDto);

            // Assert
            Assert.NotNull(user);
            Assert.Equal("newuser", user.Username);
            Assert.True(BCrypt.Net.BCrypt.Verify("NewPass123!", user.Password));

            // Verify user was saved
            var dbUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == "new@example.com");
            Assert.NotNull(dbUser);
        }

        [Fact]
        public async Task Register_DuplicateEmail_ThrowsException()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                Username = "duplicate",
                Email = "admins@example.com", // Existing email
                Password = "Password123!"
            };

            // Act & Assert
            var ex = await Assert.ThrowsAsync<Exception>(() => _service.Register(registerDto));
            Assert.Equal("Email already exists", ex.Message);
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsToken()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Email = "admins@example.com",
                Password = "Pass@word1"
            };

            // Act
            var response = await _service.Login(loginDto);

            // Assert
            Assert.NotNull(response);
            Assert.NotNull(response.Token);
            Assert.NotEmpty(response.Token);

            // Verify token format
            var handler = new JwtSecurityTokenHandler();
            var token = handler.ReadJwtToken(response.Token);
            Assert.Equal("admin", token.Claims.First(c => c.Type == "username").Value);
        }

        [Fact]
        public async Task Login_InvalidPassword_ThrowsException()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Email = "admin@example.com",
                Password = "wrongpassword"
            };

            // Act & Assert
            var ex = await Assert.ThrowsAsync<Exception>(() => _service.Login(loginDto));
            Assert.Equal("Invalid credentials", ex.Message);
        }

        [Fact]
        public async Task Login_UserNotFound_ThrowsException()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Email = "notfound@example.com",
                Password = "anypassword"
            };

            // Act & Assert
            var ex = await Assert.ThrowsAsync<Exception>(() => _service.Login(loginDto));
            Assert.Equal("Invalid credentials", ex.Message);
        }

        [Fact]
        public void GenerateJwtToken_ValidUser_ReturnsToken()
        {
            // Arrange
            var user = new User
            {
                Id = 3,
                Username = "tester",
                Email = "test@example.com",
                Role = "USER"
            };

            // Act
            var token = _service.GenerateJwtToken(user);

            // Assert
            Assert.NotNull(token);
            Assert.NotEmpty(token);

            // Verify token content
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            Assert.Equal(user.Id.ToString(), jwt.Claims.First(c => c.Type == "sub").Value);
            Assert.Equal(user.Email, jwt.Claims.First(c => c.Type == "email").Value);
            Assert.Equal(user.Role, jwt.Claims.First(c => c.Type == "role").Value);
            Assert.Equal(user.Username, jwt.Claims.First(c => c.Type == "username").Value);
        }

        [Fact]
   
        public void GenerateJwtToken_ShortKey_ThrowsException()
        {
            // Arrange
            var badConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
            {"Jwt:Key", "short_key"},
            {"Jwt:Issuer", "test"},
            {"Jwt:Audience", "test"}
                }!)
                .Build();

            var badService = new AuthService(_context, badConfig);
            var user = new User { Id = 1, Username = "test" };

            // Act & Assert
            var ex = Assert.Throws<Exception>(() => badService.GenerateJwtToken(user));
            Assert.Contains("JWT Key is missing or too short", ex.Message);
        }


        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}