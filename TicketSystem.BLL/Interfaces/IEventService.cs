using TicketSystem.DAL.Entities;

namespace TicketSystem.BLL.Interfaces;

public interface IEventService
{
    Task<List<Event>> GetAllAsync();

    Task<Event?> GetByIdAsync(int id);

    Task<Event> CreateAsync(Event newEvent);

    Task UpdateAsync(Event newEvent);

    Task DeleteAsync(int id);

    Task<List<(Event Event, int TicketCount)>> GetEventsByTicketCountAsync();

    Task<List<(Event Event, decimal Revenue)>> GetEventsByRevenueAsync();

    Task<List<Event>> GetUpcomingEventsAsync();

    Task<List<(Event Event, int Purchased, int Used)>> GetPastEventsWithTicketInfoAsync();

    Task<Event> CreateFromUserInputAsync();
}
