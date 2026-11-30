using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace ABCRetailers.Models
{
    public class Order
    {
        public Guid OrderId { get; set; }

        public Guid UserId { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        // Order statuses: Pending, Processing, Completed, Cancelled
        public string Status { get; set; } = "Pending";

        // Navigation
        public List<OrderItem> Items { get; set; } = new();

        // TotalPrice used in multiple Razor Views
        [NotMapped]
        public decimal TotalPrice
        {
            get
            {
                decimal total = 0;

                if (Items != null)
                {
                    foreach (var item in Items)
                    {
                        total += item.LineTotal;
                    }
                }

                return total;
            }
        }

        // Optional: shorthand alias if needed
        [NotMapped]
        public decimal Total => TotalPrice;
    }
}
