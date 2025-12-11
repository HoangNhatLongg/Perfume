using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Perfume.Areas.Perfume_Admin.Controllers
{
    public class BaseAdminController : Controller
    {
        // GET: Perfume_Admin/BaseAdmin
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (Session["Admin"] == null)
            {
                filterContext.Result = new RedirectToRouteResult(
                    new System.Web.Routing.RouteValueDictionary(
                        new { controller = "Admin_Home", action = "Login" }
                    )
                );
            }
            base.OnActionExecuting(filterContext);
        }
    }
}