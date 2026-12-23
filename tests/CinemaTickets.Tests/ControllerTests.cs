using cinemaTickets.Controllers;
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using cinemaTickets.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace CinemaTickets.Tests;

public class ControllerTests
{
    [Fact]
    public async Task DetailsMissingReturnsNotFound()
    {
        var service = new Mock<IActorsService>();
        var controller = new ActorsController(service.Object);
        Assert.IsType<NotFoundResult>(await controller.Details(999));
    }

    [Fact]
    public async Task InvalidCreateReturnsSameModel()
    {
        var service = new Mock<IActorsService>();
        var controller = new ActorsController(service.Object);
        var actor = new ActorFormModel();
        controller.ModelState.AddModelError("FullName", "Required");
        var result = Assert.IsType<ViewResult>(await controller.Create(actor));
        Assert.Same(actor, result.Model);
        service.Verify(s => s.AddAsync(It.IsAny<Actor>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
