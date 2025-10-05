using System.Web.Http;
using WebRestful_nfw.Models.repositories;

namespace WebRestful_nfw.Areas.Api.Controllers
{
    [RoutePrefix("api/dashboard")]
    public class DashboardController : ApiController
    {
        private readonly IDashboardRepository _dashboardRepo = new DashboardRepository();

        [Route("data")]
        public IHttpActionResult GetData()
        {
            var data = _dashboardRepo.GetDashboardData();
            return Ok(data);
        }
    }
}