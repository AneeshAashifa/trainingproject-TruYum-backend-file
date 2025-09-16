using NUnit.Framework;
using TruYum.Api.Controllers;
using TruYum.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Moq;
using System.Threading.Tasks;

[TestFixture]
public class OrdersControllerTests
{
    private AppDbContext _db;
    private OrdersController _controller;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase("OrdersTestDb")
            .Options;

        _db = new AppDbContext(options);

        // Mock SignalR hub (required dependency for OrdersController)
        var mockHub = new Mock<IHubContext<TruYum.Api.Hubs.NotificationHub>>();
        _controller = new OrdersController(_db, mockHub.Object);
    }
    [TearDown]   // ✅ Added to fix the warning
    public void TearDown()
    {
        _db.Dispose();
    }

    [Test]
    public async Task PlaceOrder_ReturnsBadRequest_WhenCartEmpty()
    {
        // Act
        var result = await _controller.PlaceOrder();

        // Assert
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task History_ReturnsOkResult()
    {
        // Act
        var result = await _controller.History();

        // Assert
        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        var okResult = result as OkObjectResult;
        Assert.That(okResult?.Value, Is.Not.Null);
    }
}