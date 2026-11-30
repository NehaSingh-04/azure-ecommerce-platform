using System;
using System.Collections.Generic;

namespace ABCRetailers.Models.ViewModels
{
    public class DashboardViewModel
    {
        // High-level metrics
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public int ProcessingOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int CancelledOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TodaysOrders { get; set; }

        // Recent orders list
        public List<LatestOrderSummary> LatestOrders { get; set; } = new();

        // Daily sales for charts (optional, but safe to keep)
        public List<DailySalesPoint> DailySales { get; set; } = new();

        // Status breakdown for charts
        public List<StatusCount> StatusBreakdown { get; set; } = new();
    }

    public class LatestOrderSummary
    {
        public Guid OrderId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal Total { get; set; }
    }

    public class DailySalesPoint
    {
        public DateTime Date { get; set; }
        public decimal Revenue { get; set; }

        public string DateLabel => Date.ToString("dd MMM");
    }

    public class StatusCount
    {
        public string Status { get; set; }
        public int Count { get; set; }
    }
}
