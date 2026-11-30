using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace ABCRetailers.Models
{
    public class OrderItem
    {
        public Guid OrderItemId { get; set; }

        public Guid OrderId { get; set; }
        public Order? Order { get; set; }

        public Guid ProductId { get; set; }
        public Product? Product { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        // Computed ONLY in C#, not mapped to DB
        [NotMapped]
        public decimal LineTotal => UnitPrice * Quantity;
    }
}
