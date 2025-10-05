using System.Collections.Generic;

namespace WebRestful_nfw.Models.modelviews
{
    public class DashboardView
    {
        public decimal TotalRevenue { get; set; }
        public int NewOrdersCount { get; set; }
        public int NewUsersCount { get; set; }

        public List<string> RevenueChartLabels { get; set; }
        public List<decimal> RevenueChartData { get; set; }

        public List<OrderView> RecentOrders { get; set; }

        public DashboardView()
        {
            RevenueChartLabels = new List<string>();
            RevenueChartData = new List<decimal>();
            RecentOrders = new List<OrderView>();
        }
    }
}