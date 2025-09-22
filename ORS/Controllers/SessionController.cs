using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ORS.Models;

namespace ORS.Controllers
{
    public class SessionController : Controller
    {
        private BORDBEntities db = new BORDBEntities();
        public JsonResult CheckLogout()
        {
            var sessionId = Session["SessionID"]?.ToString();
            if (string.IsNullOrEmpty(sessionId))
                return Json(new { shouldLogout = true }, JsonRequestBehavior.AllowGet);

            var session = db.wzLogins.FirstOrDefault(s => s.SessionID == sessionId);

            bool shouldLogout = false;
            if (session == null)
            {
                return Json(new { shouldLogout }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                shouldLogout = !session.Active;
                return Json(new { shouldLogout }, JsonRequestBehavior.AllowGet);
            }
            //bool shouldLogout = session?.Active ?? true;

            
        }
    }

}