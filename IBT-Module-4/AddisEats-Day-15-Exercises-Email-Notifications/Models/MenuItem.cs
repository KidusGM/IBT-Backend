namespace AddisEats_Day_5_RestaurantService.Models
{
    public class MenuItem
    {
        public int Id { get; set; }

        public int RestaurantId { get; set; }

        public string Name { get; set; } = "";

        public decimal PriceEtb { get; set; }

        public string? PhotoFileName { get; set; }

        public string? PhotoOriginalName { get; set; }

        public string? PhotoContentType { get; set; }
    }
}
