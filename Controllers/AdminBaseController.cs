using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


public class AdminBaseController : Controller
{
    protected override void OnActionExecuting(ActionExecutingContext filterContext)
    {
        if (Session["UserId"] == null ||
            Session["UserRole"] == null ||
            Session["UserRole"].ToString() != "Admin")
        {
            filterContext.Result =
                new RedirectToRouteResult(
                    new System.Web.Routing.RouteValueDictionary
                    {
                        { "controller", "Account" },
                        { "action", "Index" }
                    });
        }

        base.OnActionExecuting(filterContext);
    }
}

