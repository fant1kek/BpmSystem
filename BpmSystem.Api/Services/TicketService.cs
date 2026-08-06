using BpmSystem.Api.Data;
using BpmSystem.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BpmSystem.Api.Services
{
    public class TicketService(AppDbContext context)
    {
        // Получить все заявки вместе с привязанными инженерами
        public async Task<List<Ticket>> GetAllTicketsAsync()
        {
            return await context.Tickets.Include(t => t.Engineer).ToListAsync();
        }

        // Создать новую заявку от клиента
        public async Task<Ticket> CreateTicketAsync(Ticket ticket)
        {
            ticket.Status = "New";
            ticket.CreatedAt = DateTime.UtcNow;

            context.Tickets.Add(ticket);
            await context.SaveChangesAsync();
            return ticket;
        }

        // Назначить инженера на заявку (Бизнес-логика изменения статуса)
        public async Task<bool> AssignEngineerAsync(int ticketId, int engineerId)
        {
            var ticket = await context.Tickets.FindAsync(ticketId);
            var engineer = await context.Users.FindAsync(engineerId);

            // Проверка: существует ли заявка, инженер и действительно ли у него роль Engineer
            if (ticket == null || engineer == null || engineer.Role != "Engineer")
            {
                return false;
            }

            ticket.EngineerId = engineerId;
            ticket.Status = "InProgress"; // Автоматически переводим в работу

            await context.SaveChangesAsync();
            return true;
        }
    }
}
