using System.Web.Http;
using WebRestful_nfw.Models.modelviews;
using WebRestful_nfw.Models.repositories;

namespace WebRestful_nfw.Areas.Api.Controllers
{
    [RoutePrefix("api/orders")]
    public class OrdersController : ApiController
    {
        private readonly IOrderRepository _orderRepo = new OrderRepository();

        [Route("")]
        public IHttpActionResult GetOrders([FromUri] string status = null)
        {
            var orders = _orderRepo.GetAll(status);
            return Ok(orders);
        }

        [Route("{id:int}/status")]
        [HttpPut]
        public IHttpActionResult UpdateOrderStatus(int id, StatusUpdateView model)
        {
            if (model == null || string.IsNullOrEmpty(model.NewStatus))
            {
                return BadRequest();
            }
            if (_orderRepo.UpdateStatus(id, model.NewStatus))
            {
                return Ok();
            }
            return NotFound();
        }
    }
}