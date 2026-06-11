namespace viva_Bakes.Models
{
    public class OrderTrackerViewModel
    {
        public string Phone { get; set; } = string.Empty;
        public string? OrderId { get; set; }
        public List<Order> Orders { get; set; } = new();
        public string? ErrorMessage { get; set; }
        public bool HasSearched { get; set; }
    }
}
