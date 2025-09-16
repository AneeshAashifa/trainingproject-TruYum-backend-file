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
    public class MenuItemsControllerTests
    {
        private AppDbContext _db;
        private MenuController _controller;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase("MenuItemsTestDb")
                .Options;

            _db = new AppDbContext(options);

            // Seed one category and one menu item
            var category = new Category { Id = 1, Name = "Starters" };
            _db.Categories.Add(category);
            _db.MenuItems.Add(new MenuItem
            {
                Id = 1,
                Name = "Spring Rolls",
                Description = "Crispy rolls",
                Price = 120,
                Active = true,
                Veg = true,
                CategoryId = 1
            });
            _db.SaveChanges();

            _controller = new MenuController(_db);
        }
        [TearDown]   // ? Added to fix the warning
        public void TearDown()
        {
            _db.Dispose();
        }

        [Test]
        public async Task GetAll_ReturnsOkResult()
        {
            var result = await _controller.GetAll(null);
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task GetById_ReturnsNotFound_ForInvalidId()
        {
            var result = await _controller.GetById(999);
            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }
    }
}