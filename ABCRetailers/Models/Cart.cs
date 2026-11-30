using System;
using System.Collections.Generic;

namespace ABCRetailers.Models
{
    public class Cart
    {
        public Guid CartId { get; set; }

        public Guid UserId { get; set; }

        public List<CartItem> Items { get; set; } = new();
    }
}
