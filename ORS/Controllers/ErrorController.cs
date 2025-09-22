using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ORS.Models;

namespace ORS.Controllers
{
    public class ErrorController : Controller
    {
        // GET: Error
        public ActionResult Index()
        {
            ErrorVM e = new ErrorVM
            {
                
                ErrorMessage = "Testing an error handler",
                ActionName1 = "Index",
                ControllerName1 = "Vac",
                ObjectRouteValues1 = new { },
                ActionName2 = "VacancyMajor",
                ControllerName2 = "Vac",
                ObjectRouteValues2 = new { id = 1},
                Prompt = "This is a test",
                Title = "Test Title",
                ErrorID = 1
               
            };
            TempData["ErrorObject"] = e;
            if (ORSDataProvider.GetTrial())
                return RedirectToAction("ShowError");
            return View();
        }

        public ActionResult ShowError()
        {
            ErrorVM e = (ErrorVM)TempData["ErrorObject"];
            if (Session["CurrentUser"] == null)
            {
                ViewBag.IsAuthenticated = false;
            }
            else
            {
                ViewBag.IsAuthenticated = true;
            }

            return View(e);
        }
    }
}