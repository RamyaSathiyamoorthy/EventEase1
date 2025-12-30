namespace EventEaseClient.Models
{
    public class EventModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Now;
        public string Location { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ImageUrl { get; internal set; }
        public int Capacity { get; internal set; }
        public int RegisteredCount { get; internal set; }
        public decimal Price { get; internal set; }
    }
}
