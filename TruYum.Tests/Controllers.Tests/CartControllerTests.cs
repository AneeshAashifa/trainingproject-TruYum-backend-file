using NUnit.Framework;
using TruYum.Api.Controllers;
using TruYum.Api.Data;
using TruYum.Api.Models;
using TruYum.Api.Hubs;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Moq;
using System.Security.Claims;
using System.Threading.Tasks;

[TestFixture]
public class CartControllerTests
{
    private AppDbContext _db;
    private CartController _controller;
    private Mock<IHubContext<NotificationHub>> _mockHub;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase("CartTestDb")
            .Options;
        _db = new AppDbContext(options);

        // Mock SignalR Hub
        _mockHub = new Mock<IHubContext<NotificationHub>>();
        var mockClients = new Mock<IHubClients>();
        var mockClientProxy = new Mock<IClientProxy>();
        mockClients.Setup(c => c.Group(It.IsAny<string>())).Returns(mockClientProxy.Object);
        _mockHub.Setup(h => h.Clients).Returns(mockClients.Object);

        _controller = new CartController(_db, _mockHub.Object);

        // Fake user with ID = 1
        var user = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "1")
        }, "mock"));
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };
    }
    [TearDown]   // ✅ Added to fix the warning
    public void TearDown()
    {
        _db.Dispose();
    }

    [Test]
    public async Task Get_ReturnsEmptyCart_WhenNoItems()
    {
        var result = await _controller.Get() as OkObjectResult;
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Value?.ToString(), Does.Contain("total"));
    }

    [Test]
    public async Task Add_AddsItemToCart()
    {
        // Arrange - create menu item
        _db.MenuItems.Add(new MenuItem { Id = 101, Name = "Pizza", Price = 100, ImageUrl = "test.jpg" });
        _db.SaveChanges();

        // Act
        var result = await _controller.Add(101) as OkObjectResult;

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Value?.ToString(), Does.Contain("Pizza"));
    }
}