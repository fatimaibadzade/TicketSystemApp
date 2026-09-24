using Microsoft.EntityFrameworkCore;
using TicketSystem.BLL.Interfaces;
using TicketSystem.DAL.Context;
using TicketSystem.DAL.Entities;

namespace TicketSystem.BLL.Services;

public class EventService : IEventService
{
    private readonly AppDbContext _context;

    public EventService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Event>> GetAllAsync()
    {
        return await _context.Events
            .Include(x => x.Tickets)
            .ToListAsync();
    }

    public async Task<Event?> GetByIdAsync(int id)
    {
        return await _context.Events
            .Include(x => x.Tickets)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Event> CreateAsync(Event newEvent)
    {
        _context.Events.Add(newEvent);

        await _context.SaveChangesAsync();

        return newEvent;
    }

    public async Task UpdateAsync(Event newEvent)
    {
        var existingEvent = await _context.Events
            .FirstOrDefaultAsync(x => x.Id == newEvent.Id);

        if (existingEvent == null)
        {
            throw new Exception("Event tapilmadi.");
        }

        existingEvent.Name = newEvent.Name;
        existingEvent.Date = newEvent.Date;
        existingEvent.TicketPrice = newEvent.TicketPrice;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var existingEvent = await _context.Events
            .FirstOrDefaultAsync(x => x.Id == id);

        if (existingEvent == null)
        {
            throw new Exception("Event tapilmadi.");
        }

        _context.Events.Remove(existingEvent);

        await _context.SaveChangesAsync();
    }

    public async Task<List<(Event Event, int TicketCount)>>
        GetEventsByTicketCountAsync()
    {
        var events = await _context.Events
            .Include(x => x.Tickets)
            .ToListAsync();

        return events
            .Select(x => (x, x.Tickets.Count))
            .OrderByDescending(x => x.Item2)
            .ToList();
    }

    public async Task<List<(Event Event, decimal Revenue)>>
        GetEventsByRevenueAsync()
    {
        var events = await _context.Events
            .Include(x => x.Tickets)
            .ToListAsync();

        return events
            .Select(x =>
                (
                    x,
                    x.Tickets.Sum(t => t.Price)
                ))
            .OrderByDescending(x => x.Item2)
            .ToList();
    }

    public async Task<List<Event>> GetUpcomingEventsAsync()
    {
        return await _context.Events
            .Where(x => x.Date > DateTime.Now)
            .OrderBy(x => x.Date)
            .ToListAsync();
    }

    public async Task<List<(Event Event, int Purchased, int Used)>>
        GetPastEventsWithTicketInfoAsync()
    {
        var events = await _context.Events
            .Include(x => x.Tickets)
            .Where(x => x.Date < DateTime.Now)
            .ToListAsync();

        return events
            .Select(x =>
                (
                    x,
                    x.Tickets.Count,
                    x.Tickets.Count(t => t.IsUsed)
                ))
            .ToList();
    }

    public async Task<Event> CreateFromUserInputAsync()
    {
        Console.WriteLine("Yeni Event yarat");

        Console.Write("Ad: ");
        string name = Console.ReadLine() ?? "";

        while (string.IsNullOrWhiteSpace(name))
        {
            Console.Write("Ad bos ola bilmez. Yeniden daxil edin: ");
            name = Console.ReadLine() ?? "";
        }

        Console.Write("Tarix ve saat (dd.MM.yyyy HH:mm): ");

        DateTime date;

        while (!DateTime.TryParseExact(
                   Console.ReadLine(),
                   "dd.MM.yyyy HH:mm",
                   null,
                   System.Globalization.DateTimeStyles.None,
                   out date))
        {
            Console.Write(
                "Format sehvdir. Meselen: 25.12.2026 19:30: ");
        }

        Console.Write("Bilet qiymeti: ");

        decimal price;

        while (!decimal.TryParse(Console.ReadLine(), out price)
               || price <= 0)
        {
            Console.Write(
                "Qiymet 0-dan boyuk olmalidir. Yeniden daxil edin: ");
        }

        var newEvent = new Event
        {
            Name = name,
            Date = date,
            TicketPrice = price
        };

        return await CreateAsync(newEvent);
    }
}
