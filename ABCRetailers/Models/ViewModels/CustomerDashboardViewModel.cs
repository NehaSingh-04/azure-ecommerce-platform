using System;
using System.Collections.Generic;

namespace ABCRetailers.Models.ViewModels
{
    public class CustomerDashboardViewModel
    {
        public string Username { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalSpent { get; set; }

        public List<CustomerOrderSummary> RecentOrders { get; set; } = new();
    }

    public class CustomerOrderSummary
    {
        public Guid OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal Total { get; set; }

        // For timeline / display
        public string StatusClass
            => Status switch
            {
                "Pending" => "timeline-pending",
                "Processing" => "timeline-processing",
                "Completed" => "timeline-completed",
                "Cancelled" => "timeline-cancelled",
                _ => "timeline-pending"
            };
    }
}
