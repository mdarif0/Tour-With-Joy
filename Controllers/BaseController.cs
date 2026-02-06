using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace TourWithJoy.Controllers
{
    public class BaseController : Controller
    {
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (Session["UserId"] == null)
            {
                HttpCookie cookie = Request.Cookies["TourWithJoyAuth"];
                {
                    filterContext.Result =
                         new RedirectToRouteResult(
                             new System.Web.Routing.RouteValueDictionary(
                                 new { controller = "Account", action = "Index" }
                             )
                         );
                    if (cookie != null)
                    {
                        Session["UserId"] = cookie["UserId"];
                        Session["UserName"] = cookie["UserName"];
                        Session["UserEmail"] = cookie["UserEmail"];
                        Session["UserRole"] = cookie["UserRole"];
                    }
                }

                base.OnActionExecuting(filterContext);
            }
        }

    }
}

