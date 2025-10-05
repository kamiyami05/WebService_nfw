using System.Collections.Generic;
using WebRestful_nfw.Models.modelviews;

namespace WebRestful_nfw.Models.repositories
{
    public interface IOrderRepository
    {
        OrderDetailView GetDetailsById(int orderId);
        bool UpdateStatus(int orderId, string newStatus);
        IEnumerable<OrderView> GetAll(string status = null);

    }
}