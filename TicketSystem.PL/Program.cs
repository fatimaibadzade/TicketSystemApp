using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TicketSystem.BLL.Exceptions;
using TicketSystem.BLL.Interfaces;
using TicketSystem.BLL.Services;
using TicketSystem.DAL.Context;

var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

var services = new ServiceCollection();

services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        configuration.GetConnectionString("DefaultConnection")));

services.AddScoped<IEventService, EventService>();
services.AddScoped<ITicketService, TicketService>();

var serviceProvider = services.BuildServiceProvider();

var eventService =
    serviceProvider.GetRequiredService<IEventService>();

var ticketService =
    serviceProvider.GetRequiredService<ITicketService>();

while (true)
{
    Console.Clear();

    Console.WriteLine("==========================================");
    Console.WriteLine("          TICKET SYSTEM");
    Console.WriteLine("==========================================");
    Console.WriteLine("1. Butun Eventler");
    Console.WriteLine("2. Event yarat");
    Console.WriteLine("3. Event axtar");
    Console.WriteLine("4. Event update");
    Console.WriteLine("5. Event sil");
    Console.WriteLine("6. En cox bilet satilan Eventler");
    Console.WriteLine("7. En cox gelir getiren Eventler");
    Console.WriteLine("8. Gelecek Eventler");
    Console.WriteLine("9. Kecmis Eventler");
    Console.WriteLine("10. Bilet al");
    Console.WriteLine("11. Bilet istifade et");
    Console.WriteLine("0. Cixis");
    Console.WriteLine("==========================================");

    Console.Write("Secim: ");

    string choice = Console.ReadLine() ?? "";

    Console.Clear();

    try
    {
        switch (choice)
        {
            case "1":
                var allEvents = await eventService.GetAllAsync();

                foreach (var item in allEvents)
                {
                    Console.WriteLine(item);
                }

                break;

            case "2":
                var createdEvent =
                    await eventService.CreateFromUserInputAsync();

                Console.WriteLine();
                Console.WriteLine(
                    $"Event yaradildi: {createdEvent}");

                break;

            case "3":
                Console.Write("Event Id: ");

                if (int.TryParse(
                    Console.ReadLine(),
                    out int searchId))
                {
                    var foundEvent =
                        await eventService.GetByIdAsync(searchId);

                    Console.WriteLine(
                        foundEvent == null
                            ? "Event tapilmadi."
                            : foundEvent.ToString());
                }

                break;

            case "4":
                Console.Write("Event Id: ");

                int updateId = int.Parse(Console.ReadLine()!);

                var eventToUpdate =
                    await eventService.GetByIdAsync(updateId);

                if (eventToUpdate == null)
                {
                    Console.WriteLine("Event tapilmadi.");
                    break;
                }

                Console.Write("Yeni ad: ");
                eventToUpdate.Name =
                    Console.ReadLine() ?? eventToUpdate.Name;

                Console.Write("Yeni tarix (dd.MM.yyyy HH:mm): ");

                eventToUpdate.Date =
                    DateTime.ParseExact(
                        Console.ReadLine()!,
                        "dd.MM.yyyy HH:mm",
                        null);

                Console.Write("Yeni qiymet: ");

                eventToUpdate.TicketPrice =
                    decimal.Parse(Console.ReadLine()!);

                await eventService.UpdateAsync(eventToUpdate);

                Console.WriteLine("Event yenilendi.");

                break;

            case "5":
                Console.Write("Silinecek Event Id: ");

                int deleteId = int.Parse(Console.ReadLine()!);

                await eventService.DeleteAsync(deleteId);

                Console.WriteLine("Event silindi.");

                break;

            case "6":
                var byTickets =
                    await eventService
                        .GetEventsByTicketCountAsync();

                foreach (var item in byTickets)
                {
                    Console.WriteLine(
                        $"{item.Event.Name} - " +
                        $"{item.TicketCount} bilet");
                }

                break;

            case "7":
                var byRevenue =
                    await eventService
                        .GetEventsByRevenueAsync();

                foreach (var item in byRevenue)
                {
                    Console.WriteLine(
                        $"{item.Event.Name} - " +
                        $"{item.Revenue} AZN");
                }

                break;

            case "8":
                var upcoming =
                    await eventService.GetUpcomingEventsAsync();

                foreach (var item in upcoming)
                {
                    Console.WriteLine(item);
                }

                break;

            case "9":
                var past =
                    await eventService
                        .GetPastEventsWithTicketInfoAsync();

                foreach (var item in past)
                {
                    Console.WriteLine(
                        $"{item.Event.Name} - " +
                        $"{item.Used}/{item.Purchased}");
                }

                break;

            case "10":
                var ticket =
                    await ticketService
                        .BuyTicketFromUserInputAsync();

                Console.WriteLine();
                Console.WriteLine("Bilet alindi!");
                Console.WriteLine(ticket);

                break;

            case "11":
                Console.Write("Ticket Id: ");

                int ticketId =
                    int.Parse(Console.ReadLine()!);

                await ticketService.UseTicketAsync(ticketId);

                Console.WriteLine(
                    "Bilet ugurla istifade edildi.");

                break;

            case "0":
                return;

            default:
                Console.WriteLine(
                    "Bele bir secim yoxdur.");
                break;
        }
    }
    catch (EventExpiredException ex)
    {
        Console.WriteLine();
        Console.WriteLine(
            $"XETA: {ex.Message}");
    }
    catch (TicketAlreadyUsedException ex)
    {
        Console.WriteLine();
        Console.WriteLine(
            $"XETA: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine();
        Console.WriteLine(
            $"XETA: {ex.Message}");
    }

    Console.WriteLine();
    Console.WriteLine(
        "Davam etmek ucun Enter basin...");

    Console.ReadLine();
}