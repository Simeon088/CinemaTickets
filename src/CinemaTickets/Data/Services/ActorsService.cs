using cinemaTickets.Models;

namespace cinemaTickets.Data.Services;

public class ActorsService(ApplicationDbContext db) : EntityService<Actor>(db), IActorsService { }
