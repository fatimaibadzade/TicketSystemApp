namespace TicketSystem.BLL.Exceptions;

public class TicketAlreadyUsedException : Exception
{
    public TicketAlreadyUsedException()
        : base("Bu bilet artıq istifadə olunub.")
    {
    }

    public TicketAlreadyUsedException(string message)
        : base(message)
    {
    }
}
