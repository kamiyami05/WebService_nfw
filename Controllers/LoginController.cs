using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Linq;
using System.Web.Mvc;
using WebRestful_nfw.Models.entities;
using WebRestful_nfw.Models.modelviews;
using PasswordVerificationResult = Microsoft.AspNet.Identity.PasswordVerificationResult;

namespace WebRestful_nfw.Controllers
{
    public class LoginController : Controller
    {
        private readonly outerity_shopEntities _db = new outerity_shopEntities();

        public ActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        public ActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _db.users.FirstOrDefault(u => u.email == model.Email && u.status == "Active");
                if (user != null && VerifyPassword(model.Password, user.password))
                {
                    Session["CurrentUser"] = new UserView
                    {
                        Id = user.id,
                        Username = user.name,
                        Email = user.email,
                        Password = user.password,
                        Address = user.address,
                        Phone = user.phone,
                        Role = user.role
                    };

                    Session["CurrentUserId"] = user.id;

                    if (user.role == true)
                    {
                        return RedirectToAction("Index", "Category", new { area = "ad" }); 
                    }
                    return RedirectToAction("Index", "Home");
                }
                ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
            }
            return View(model);
        }

        public ActionResult Logout()
        {
            Session.Remove("CurrentUser");
            if (Request.Cookies["ASP.NET_SessionId"] != null)
            {
                Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddDays(-1);
            }
            return RedirectToAction("Index", "Home");
        }

        public ActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        public ActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (_db.users.Any(u => u.email == model.Email))
                {
                    ModelState.AddModelError("", "Email đã được sử dụng.");
                    return View(model);
                }

                var newUser = new WebRestful_nfw.Models.entities.user
                {
                    email = model.Email,
                    name = model.Name,
                    password = HashPassword(model.Password),
                    role = false,
                    created_at = DateTime.Now
                };

                _db.users.Add(newUser);
                try
                {
                    _db.SaveChanges();
                }
                catch (System.Data.Entity.Validation.DbEntityValidationException ex)
                {
                    foreach (var validationErrors in ex.EntityValidationErrors)
                    {
                        foreach (var validationError in validationErrors.ValidationErrors)
                        {
                            ModelState.AddModelError(
                                validationError.PropertyName,
                                $"Lỗi: {validationError.ErrorMessage} (Trường: {validationError.PropertyName})"
                            );
                        }
                    }
                    return View(model);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Đã xảy ra lỗi: {ex.Message}");
                    return View(model);
                }
                TempData["SuccessMessage"] = "Đăng ký tài khoản thành công! Vui lòng đăng nhập.";


                return RedirectToAction("Login");
            }
            return View(model);
        }

        private bool VerifyPassword(string providedPassword, string hashedPassword)
        {
            var passwordHasher = new PasswordHasher();
            return passwordHasher.VerifyHashedPassword(hashedPassword, providedPassword) == PasswordVerificationResult.Success;
        }

        private string HashPassword(string password)
        {
            var passwordHasher = new PasswordHasher();
            return passwordHasher.HashPassword(password);
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
