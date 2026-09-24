using TicketSystem.DAL.Entities;

namespace TicketSystem.BLL.Interfaces;

public interface ITicketService
{
    Task<Ticket> BuyTicketAsync(int eventId);

    Task UseTicketAsync(int ticketId);

    Task<List<Event>> GetUpcomingEventsAsync();

    Task<Ticket> BuyTicketFromUserInputAsync();
}
