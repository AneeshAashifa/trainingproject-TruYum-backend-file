using NUnit.Framework;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TruYum.Api.Controllers;
using TruYum.Api.Data;
using TruYum.Api.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace TruYum.Tests
{
    [TestFixture]
    public class AuthControllerTests
    {
        private AppDbContext _context;
        private IConfiguration _config;
        private AuthController _controller;

        [SetUp]
        public void Setup()
        {
            // Setup in-memory DB
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "AuthTestDb")
                .Options;

            _context = new AppDbContext(options);

            // Add sample user
            _context.Users.Add(new User
            {
                Id = 1,
                Username = "testuser",
                Password = "password123",   // plain text for test only
                Role = "User"
            });
            _context.SaveChanges();

            // Setup in-memory configuration (for JWT, etc.)
            var inMemorySettings = new Dictionary<string, string> {
                {"Jwt:Key", "ThisIsASecretKeyForTesting"},
                {"Jwt:Issuer", "TestIssuer"},
                {"Jwt:Audience", "TestAudience"}
            };

            _config = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();

            // Create controller
            _controller = new AuthController(_context, _config);
        }
        [TearDown]   // ✅ Added to fix the warning
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public void Login_WithValidUser_ReturnsOk()
        {
            // Arrange
            var user = new User { Username = "testuser", Password = "password123" };

            // Act
            var result = _controller.Login(user);

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.That(okResult?.Value, Is.Not.Null);
        }

        [Test]
        public void Login_WithInvalidUser_ReturnsUnauthorized()
        {
            // Arrange
            var user = new User { Username = "wronguser", Password = "wrongpass" };

            // Act
            var result = _controller.Login(user);

            // Assert
            Assert.That(result, Is.InstanceOf<UnauthorizedObjectResult>());
        }
    }
}