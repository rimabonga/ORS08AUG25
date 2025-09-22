using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using ORS.Models;

namespace ORS.Attributes
{
    public class SessionAuthorizeAttribute : AuthorizeAttribute
    {
 

        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            bool authorize = false;

            string userName = httpContext.User.Identity.Name;
            string sessionID = System.Web.HttpContext.Current.Session.SessionID;
            int loginID = (int)System.Web.HttpContext.Current.Session["LoginID"];

            authorize = SecurityDataProvider.IsValidSession(userName, sessionID, loginID);


            return authorize;
        }
        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            //filterContext.Result = new HttpUnauthorizedResult();

            //User isn't logged in
            if (!filterContext.HttpContext.User.Identity.IsAuthenticated)
            {
                filterContext.Result = new RedirectToRouteResult(
                        new RouteValueDictionary(new { controller = "Account", action = "Login" })
                );
            }
            //User is logged in but has no access
            else
            {
                filterContext.Result = new RedirectToRouteResult(
                        new RouteValueDictionary(new { controller = "Account", action = "NotAuthorized" })
                );
            }
        }
    }
}