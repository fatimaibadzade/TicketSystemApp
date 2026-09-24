using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketSystem.DAL.Entities;

public class Ticket
{
    public int Id { get; set; }

    public decimal Price { get; set; }

    public bool IsUsed { get; set; }

    public int EventId { get; set; }

    public Event Event { get; set; } = null!;

    public override string ToString()
    {
        return $"Ticket Id: {Id} | Event: {Event?.Name} | Price: {Price} AZN | Used: {IsUsed}";
    }
}
