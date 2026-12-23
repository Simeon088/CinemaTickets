using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using Microsoft.AspNetCore.Mvc;

namespace cinemaTickets.Controllers;

public class ProducersController(IProducersService service) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
        => View(await service.GetAllAsync(cancellationToken));

    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create([Bind("FullName,ProfilePictureURL,Bio")] Producer entity, CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid) return View(entity);
        await service.AddAsync(entity, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
    {
        var entity = await service.GetByIdAsync(id, cancellationToken);
        return entity is null ? NotFound() : View(entity);
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken = default)
    {
        var entity = await service.GetByIdAsync(id, cancellationToken);
        return entity is null ? NotFound() : View(entity);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,ProfilePictureURL,Bio")] Producer entity, CancellationToken cancellationToken = default)
    {
        if (id != entity.Id) return BadRequest();
        if (!ModelState.IsValid) return View(entity);
        if (await service.GetByIdAsync(id, cancellationToken) is null) return NotFound();
        await service.UpdateAsync(entity, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
    {
        var entity = await service.GetByIdAsync(id, cancellationToken);
        return entity is null ? NotFound() : View(entity);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken = default)
    {
        if (await service.GetByIdAsync(id, cancellationToken) is null) return NotFound();
        await service.DeleteAsync(id, cancellationToken);
        return RedirectToAction(nameof(Index));
    }
}
