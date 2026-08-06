using BpmSystem.Api.Models;
using BpmSystem.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace BpmSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketsController(TicketService ticketService) : ControllerBase
    {
        // GET: api/tickets
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var tickets = await ticketService.GetAllTicketsAsync();
            return Ok(tickets);
        }

        // POST: api/tickets
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Ticket ticket)
        {
            var createdTicket = await ticketService.CreateTicketAsync(ticket);
            return Ok(createdTicket);
        }

        // PUT: api/tickets/{id}/assign/{engineerId}
        [HttpPut("{id}/assign/{engineerId}")]
        public async Task<IActionResult> Assign(int id, int engineerId)
        {
            var result = await ticketService.AssignEngineerAsync(id, engineerId);

            if (!result)
            {
                return BadRequest("Не удалось назначить инженера. Проверьте ID заявки и роль сотрудника.");
            }

            return Ok();
        }
    }
}
