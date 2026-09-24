using Microsoft.EntityFrameworkCore;
using TicketSystem.BLL.Exceptions;
using TicketSystem.BLL.Interfaces;
using TicketSystem.DAL.Context;
using TicketSystem.DAL.Entities;

namespace TicketSystem.BLL.Services;

public class TicketService : ITicketService
{
    private readonly AppDbContext _context;

    public TicketService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Ticket> BuyTicketAsync(int eventId)
    {
        var eventItem = await _context.Events
            .FirstOrDefaultAsync(x => x.Id == eventId);

        if (eventItem == null)
        {
            throw new Exception("Event tapilmadi.");
        }

        if (eventItem.Date <= DateTime.Now)
        {
            throw new EventExpiredException();
        }

        var ticket = new Ticket
        {
            Price = eventItem.TicketPrice,
            EventId = eventItem.Id,
            IsUsed = false
        };

        _context.Tickets.Add(ticket);

        await _context.SaveChangesAsync();

        return ticket;
    }

    public async Task UseTicketAsync(int ticketId)
    {
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(x => x.Id == ticketId);

        if (ticket == null)
        {
            throw new Exception("Ticket tapilmadi.");
        }

        if (ticket.IsUsed)
        {
            throw new TicketAlreadyUsedException();
        }

        ticket.IsUsed = true;

        await _context.SaveChangesAsync();
    }

    public async Task<List<Event>> GetUpcomingEventsAsync()
    {
        return await _context.Events
            .Where(x => x.Date > DateTime.Now)
            .OrderBy(x => x.Date)
            .ToListAsync();
    }

    public async Task<Ticket> BuyTicketFromUserInputAsync()
    {
        while (true)
        {
            var events = await GetUpcomingEventsAsync();

            if (events.Count == 0)
            {
                throw new Exception(
                    "Gelecekde hec bir Event yoxdur.");
            }

            Console.WriteLine();
            Console.WriteLine("Gelecekde olacaq Eventler:");
            Console.WriteLine("------------------------------------------");

            foreach (var eventItem in events)
            {
                Console.WriteLine(
                    $"Id: {eventItem.Id} | " +
                    $"Ad: {eventItem.Name} | " +
                    $"Qiymet: {eventItem.TicketPrice} AZN");
            }

            Console.WriteLine("------------------------------------------");

            Console.Write("Bilet almaq istediyiniz Event Id: ");

            if (!int.TryParse(Console.ReadLine(), out int eventId))
            {
                Console.WriteLine("Id duzgun daxil edilmeyib.");
                continue;
            }

            var selectedEvent = events
                .FirstOrDefault(x => x.Id == eventId);

            if (selectedEvent == null)
            {
                Console.WriteLine(
                    "Bu Id-li gelecek Event yoxdur.");
                continue;
            }

            return await BuyTicketAsync(eventId);
        }
    }
}
