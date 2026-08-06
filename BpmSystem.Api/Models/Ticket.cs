namespace BpmSystem.Api.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = "New"; // Статусы: New, InProgress, Resolved
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Внешний ключ на инженера (может быть пустым, если исполнитель не назначен)
        public int? EngineerId { get; set; }
        public User? Engineer { get; set; }
    }
}
