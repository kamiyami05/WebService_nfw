using WebRestful_nfw.Models.modelviews;

namespace WebRestful_nfw.Models.repositories
{
    public interface IDashboardRepository
    {
        DashboardView GetDashboardData();
    }
}