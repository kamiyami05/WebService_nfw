using System.Linq;
using System.Web.Mvc;
using WebRestful_nfw.Models.entities;
using WebRestful_nfw.Models.modelviews;

namespace WebRestful_nfw.Controllers
{
    public class ProfileController : BaseController
    {
        private readonly outerity_shopEntities _context = new outerity_shopEntities();

        // GET: /Profile/Index
        public ActionResult Index()
        {
            var currentUserSession = Session["CurrentUser"] as UserView;
            if (currentUserSession == null)
            {
                return RedirectToAction("Login", "Login");
            }

            var userInDb = _context.users.Find(currentUserSession.Id);
            if (userInDb == null)
            {
                Session.Clear();
                return RedirectToAction("Login", "Login");
            }

            var modelForView = new UserView
            {
                Id = userInDb.id,   
                Username = userInDb.name,
                Email = userInDb.email,
                Phone = userInDb.phone,
                Address = userInDb.address
            };

            return View(modelForView);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(UserView model)
        {
            if (string.IsNullOrWhiteSpace(model.Username))
            {
                ModelState.AddModelError("Username", "Vui lòng nhập họ tên.");
            }
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return Json(new { success = false, errors = errors });
            }

            var currentUserSession = Session["CurrentUser"] as UserView;
            if (currentUserSession == null || currentUserSession.Id != model.Id)
            {
                return new HttpUnauthorizedResult();
            }

            var userToUpdate = _context.users.Find(model.Id);
            if (userToUpdate == null)
            {
                return HttpNotFound();
            }

            userToUpdate.name = model.Username;
            userToUpdate.phone = model.Phone;
            userToUpdate.address = model.Address;

            _context.SaveChanges();

            currentUserSession.Username = model.Username;
            Session["CurrentUser"] = currentUserSession;

            return Json(new
            {
                success = true,
                message = "Cập nhật thông tin thành công!",
                newData = new
                {
                    name = userToUpdate.name,
                    phone = userToUpdate.phone,
                    address = userToUpdate.address
                }
            });
        }
    }
}