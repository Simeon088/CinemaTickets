using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using cinemaTickets.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace cinemaTickets.Controllers;

public class MoviesController(IMoviesService service, ICinemasService cinemas, IProducersService producers, IActorsService actors) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
        => View(await service.GetAllAsync(cancellationToken));

    public async Task<IActionResult> Filter(string? searchString, CancellationToken cancellationToken = default)
    {
        var movies = await service.GetAllAsync(cancellationToken);
        return View("Index", string.IsNullOrWhiteSpace(searchString) ? movies :
            movies.Where(m => m.Name.Contains(searchString) || m.Description.Contains(searchString)).ToList());
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
    {
        var movie = await service.GetByIdAsync(id, cancellationToken);
        return movie is null ? NotFound() : View(movie);
    }

    public async Task<IActionResult> Create(CancellationToken cancellationToken = default)
    {
        await LoadOptionsAsync(cancellationToken);
        return View(new MovieFormModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(MovieFormModel model, CancellationToken cancellationToken = default)
    {
        await LoadOptionsAsync(cancellationToken, model);
        if (!ModelState.IsValid) return View(model);
        model.Id = 0;
        await service.AddAsync(model.ToEntity(), cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken = default)
    {
        var movie = await service.GetByIdAsync(id, cancellationToken);
        if (movie is null) return NotFound();
        await LoadOptionsAsync(cancellationToken);
        return View(MovieFormModel.FromEntity(movie));
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, MovieFormModel model, CancellationToken cancellationToken = default)
    {
        if (id != model.Id) return BadRequest();
        if (await service.GetByIdAsync(id, cancellationToken) is null) return NotFound();
        await LoadOptionsAsync(cancellationToken, model);
        if (!ModelState.IsValid) return View(model);
        await service.UpdateAsync(model.ToEntity(), cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
    {
        var movie = await service.GetByIdAsync(id, cancellationToken);
        return movie is null ? NotFound() : View(movie);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken = default)
    {
        if (await service.GetByIdAsync(id, cancellationToken) is null) return NotFound();
        await service.DeleteAsync(id, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadOptionsAsync(CancellationToken cancellationToken, MovieFormModel? model = null)
    {
        var allCinemas = await cinemas.GetAllAsync(cancellationToken);
        var allProducers = await producers.GetAllAsync(cancellationToken);
        var allActors = await actors.GetAllAsync(cancellationToken);
        ViewBag.Cinemas = new SelectList(allCinemas, nameof(Cinema.Id), nameof(Cinema.Name));
        ViewBag.Producers = new SelectList(allProducers, nameof(Producer.Id), nameof(Producer.FullName));
        ViewBag.Actors = new MultiSelectList(allActors, nameof(Actor.Id), nameof(Actor.FullName));
        if (model is null) return;
        if (!allCinemas.Any(c => c.Id == model.CinemaId))
            ModelState.AddModelError(nameof(model.CinemaId), "Select an existing cinema.");
        if (!allProducers.Any(p => p.Id == model.ProducerId))
            ModelState.AddModelError(nameof(model.ProducerId), "Select an existing producer.");
        if (model.ActorIds.Any(id => !allActors.Any(a => a.Id == id)))
            ModelState.AddModelError(nameof(model.ActorIds), "Select existing actors.");
    }
}
