using System.Web.Mvc;
using WebRestful_nfw.Models.repositories; // Thêm using

namespace WebRestful_nfw.Areas.Ad.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserRepository _userRepo = new UserRepository();

        // GET: Ad/User
        public ActionResult Index()
        {
            ViewBag.Title = "Danh sách người dùng";
            return View();
        }

        // GET: Ad/User/Edit/5
        public ActionResult Edit(int id)
        {
            var userModel = _userRepo.GetById(id);
            if (userModel == null)
            {
                return HttpNotFound();
            }
            ViewBag.Title = "Chỉnh sửa người dùng";
            return View(userModel);
        }

    }
}