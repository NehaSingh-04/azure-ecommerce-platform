using System;

namespace ABCRetailers.Models
{
    public class Product
    {
        public Guid ProductId { get; set; }

        // New correct field name matching DB
        public string ProductName { get; set; }

        // New correct field
        public string? Description { get; set; }

        public decimal Price { get; set; }

        // New correct stock field
        public int StockAvailable { get; set; }

        public string? ImageUrl { get; set; }
    }
}
