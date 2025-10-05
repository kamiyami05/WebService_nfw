using System.Web.Mvc;
using WebRestful_nfw.Models.modelviews;
namespace WebRestful_nfw.Models.modelview
{
    public class AdminAuthorizeAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var user = filterContext.HttpContext.Session["CurrentUser"] as UserView;

            if (user == null || !user.Role)
            {
                filterContext.Result = new RedirectResult("/Login/Login");
            }
            base.OnActionExecuting(filterContext);
        }
    }
}