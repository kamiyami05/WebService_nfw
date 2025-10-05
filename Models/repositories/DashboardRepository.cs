using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using WebRestful_nfw.Models.entities;
using WebRestful_nfw.Models.modelviews;

namespace WebRestful_nfw.Models.repositories
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly outerity_shopEntities _context = new outerity_shopEntities();
        public DashboardView GetDashboardData()
        {
            try
            {
                var viewModel = new DashboardView();
                var today = DateTime.Now.Date;
                var startOfMonth = new DateTime(today.Year, today.Month, 1);
                var revenueStatuses = new List<string> { "Processing", "Shipped", "Delivered" };

                viewModel.TotalRevenue = _context.orders
                    .Where(o => o.created_at >= startOfMonth && revenueStatuses.Contains(o.status))
                    .Sum(o => (decimal?)o.total) ?? 0;

                viewModel.NewOrdersCount = _context.orders.Count(o => o.created_at >= startOfMonth);
                viewModel.NewUsersCount = _context.users.Count(u => u.created_at >= startOfMonth);

                viewModel.RecentOrders = _context.orders
                    .Include(o => o.user)
                    .OrderByDescending(o => o.created_at)
                    .Take(5)
                    .ToList()
                    .Select(o => new OrderView
                    {
                        Id = o.id,
                        CustomerName = o.user?.name ?? "N/A",
                        OrderDate = o.created_at.Value.ToString("dd/MM/yyyy"),
                        TotalAmount = o.total,
                        Status = o.status
                    }).ToList();

                var startDateOfChart = today.AddDays(-6);
                var revenueData = _context.orders
                    .Where(o => o.created_at >= startDateOfChart && revenueStatuses.Contains(o.status))
                    .GroupBy(o => DbFunctions.TruncateTime(o.created_at))
                    .Select(g => new { Date = g.Key, Total = g.Sum(o => o.total) })
                    .ToDictionary(r => r.Date.Value, r => r.Total);

                for (int i = 6; i >= 0; i--)
                {
                    var date = today.AddDays(-i);
                    viewModel.RevenueChartLabels.Add(date.ToString("dd/MM"));
                    viewModel.RevenueChartData.Add(revenueData.ContainsKey(date) ? revenueData[date] : 0);
                }

                return viewModel;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi trong DashboardRepository: " + ex.ToString());
                throw;
            }
        }
    }
}
