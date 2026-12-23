using cinemaTickets.Data;
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Controllers
{
    public class MoviesController : Controller
    {
        private readonly IMoviesService _service;
        public MoviesController(IMoviesService db)
        {
            _service = db;
        }
        public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
        {
            var allMovies = await _service.GetAllAsync(cancellationToken);
            return View(allMovies);
        }
  

        public async Task<IActionResult> Filter(string? searchString, CancellationToken cancellationToken = default)
        {
            var allMovies = await _service.GetAllAsync(cancellationToken);

            if (!string.IsNullOrEmpty(searchString))
            {
                //var filteredResult = allMovies.Where(n => n.Name.ToLower().Contains(searchString.ToLower()) || n.Description.ToLower().Contains(searchString.ToLower())).ToList();

                var filteredResultNew = allMovies.Where(n => string.Equals(n.Name, searchString, StringComparison.CurrentCultureIgnoreCase) || string.Equals(n.Description, searchString, StringComparison.CurrentCultureIgnoreCase)).ToList();

                return View("Index", filteredResultNew);
            }

            return View("Index", allMovies);
        }

        //GET: Movies/Details/1
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
        {
            var movieDetail = await _service.GetByIdAsync(id, cancellationToken);
            return movieDetail is null ? NotFound() : View(movieDetail);
        }

        //GET: Movies/Create
       

        
    }
}
