using cinemaTickets.Data.Services;
using cinemaTickets.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace cinemaTickets.Controllers;

public class ProducersController(IProducersService service) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
        => View(await service.GetAllAsync(cancellationToken));

    public IActionResult Create() => View(new ProducerFormModel());

    [HttpPost]
    public async Task<IActionResult> Create(ProducerFormModel model, CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid) return View(model);
        model.Id = 0;
        await service.AddAsync(model.ToEntity(), cancellationToken);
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
        return entity is null ? NotFound() : View(ProducerFormModel.FromEntity(entity));
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, ProducerFormModel model, CancellationToken cancellationToken = default)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);
        if (await service.GetByIdAsync(id, cancellationToken) is null) return NotFound();
        await service.UpdateAsync(model.ToEntity(), cancellationToken);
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
