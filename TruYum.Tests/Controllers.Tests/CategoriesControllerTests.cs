using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System.Threading.Tasks;
using TruYum.Api.Controllers;
using TruYum.Api.Data;
using TruYum.Api.Models;
using TruYum.models;

namespace TruYum.Tests
{
    [TestFixture]
    public class CategoriesControllerTests
    {
        private AppDbContext _db;
        private CategoriesController _controller;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase("CategoriesTestDb")
                .Options;

            _db = new AppDbContext(options);
            _controller = new CategoriesController(_db);

            // Seed test data
            _db.Categories.Add(new Category { Id = 1, Name = "Main" });
            _db.Categories.Add(new Category { Id = 2, Name = "Starters" });
            _db.SaveChanges();
        }
        [TearDown]   // ? Added to fix the warning
        public void TearDown()
        {
            _db.Dispose();
        }

        [Test]
        public async Task GetAll_ReturnsCategories()
        {
            // Act
            var result = await _controller.GetAll();

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.That(okResult.Value, Is.Not.Null);
        }

        [Test]
        public async Task GetById_ReturnsOk_ForValidId()
        {
            // Act
            var result = await _controller.GetById(1);

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.That(okResult.Value, Is.Not.Null);
        }

        [Test]
        public async Task GetById_ReturnsNotFound_ForInvalidId()
        {
            // Act
            var result = await _controller.GetById(999);

            // Assert
            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }
    }
}