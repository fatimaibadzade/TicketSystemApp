using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketSystem.DAL.Entities;

public class Event
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public DateTime Date { get; set; }

    public decimal TicketPrice { get; set; }

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

    public override string ToString()
    {
        return $"{Id} - {Name} - {Date:dd.MM.yyyy HH:mm} - {TicketPrice} AZN";
    }
}
