namespace TicketSystem.BLL.Exceptions;

public class EventExpiredException : Exception
{
    public EventExpiredException()
        : base("Bu tədbirin vaxtı artıq keçib.")
    {
    }

    public EventExpiredException(string message)
        : base(message)
    {
    }
}
