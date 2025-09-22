using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using ORS.Models;


namespace ORS.Attributes
{
    public class CustomAuthorizeAttribute : AuthorizeAttribute
    {
        private BORDBEntities db = new BORDBEntities(); // my entity  
        private readonly string[] allowedfuncts;
        public CustomAuthorizeAttribute(params string[] functs)
        {
            this.allowedfuncts = functs;
        }
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            bool authorize = false;

            //for purposes of this attribute, only one function is allowed to decorate an action. if more than one is found, the attribute returns false
            if (allowedfuncts.Count() != 1)
            {
                return false;
            }

            string funct = allowedfuncts[0];

            string userName = httpContext.User.Identity.Name;
            if (userName != null && userName.Length > 0) //if the user is authenticated then username is not null
            {
                string sessionID = System.Web.HttpContext.Current.Session.SessionID;
                int loginID = (int)System.Web.HttpContext.Current.Session["LoginID"];

                //check if the session is valid first
                if (SecurityDataProvider.IsValidSession(userName, sessionID, loginID))
                {
                    //check if the user is internal or not by searching in wzUsers
                    bool isInternalUser = db.wzUsers.FirstOrDefault(it => it.UserName == userName) != null;

                    if (isInternalUser)
                    {
                        var userRoles = from m in db.wzUserRoles
                                    where m.InactiveAfter == null || (m.InactiveAfter != null && (DateTime)m.InactiveAfter > DateTime.Now)
                                    select m;
                                    
                        //get the 
                        var model = from m in db.wzUsers
                                    from n in userRoles
                                    from r in db.wzRoles
                                    from k in db.wzMenus
                                    from f in db.wzFuncts
                                    where m.UserID == n.UserID && m.UserName == userName && n.RoleID == r.RoleID
                                    && r.MenuCode == k.MenuCode && k.FunctID == f.FunctID && f.FunctCode == funct
                                    select f;
                        if (model.Count() > 0)
                        {
                            authorize = true;
                        }
                        else
                        {
                            authorize = false;
                        }
                    }
                    else //if it is an external user
                    {
                        //get the default user account for external users
                        int roleID = ORSDataProvider.GetCandidateRoleID();

                        var model1 = (from m in db.wzRoles
                                      from n in db.wzMenus
                                      from k in db.wzFuncts
                                      where m.RoleID == roleID && m.MenuCode == n.MenuCode && n.FunctID == k.FunctID && k.FunctCode == funct
                                      select k);
                        if (model1.Count() > 0)
                        {
                            authorize = true;
                        }
                        else
                        {
                            authorize = false;
                        }
                    }
                }
                else
                {
                    authorize = false;
                }

            }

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

                string userName = filterContext.HttpContext.User.Identity.Name;
                string sessionID = System.Web.HttpContext.Current.Session.SessionID;
                int loginID = (int)System.Web.HttpContext.Current.Session["LoginID"];
                //check if the session is valid first
                if (!SecurityDataProvider.IsValidSession(userName, sessionID, loginID))
                {
                    filterContext.Result = new RedirectToRouteResult(
                        new RouteValueDictionary(new { controller = "Account", action = "Login" }));
                }
                else
                {
                    filterContext.Result = new RedirectToRouteResult(
                        new RouteValueDictionary(new { controller = "Account", action = "NotAuthorized" }));
                }

            }
        }
    }
}