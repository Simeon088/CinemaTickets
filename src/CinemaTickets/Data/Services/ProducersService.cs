using cinemaTickets.Models;

namespace cinemaTickets.Data.Services;

public class ProducersService(ApplicationDbContext db) : EntityService<Producer>(db), IProducersService { }
