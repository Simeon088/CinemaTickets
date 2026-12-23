using cinemaTickets.Models;

namespace cinemaTickets.Data.Services;

public class CinemasService(ApplicationDbContext db) : EntityService<Cinema>(db), ICinemasService { }
