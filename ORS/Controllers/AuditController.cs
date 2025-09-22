using DevExpress.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ORS.Models;
using ORS.Attributes;


namespace ORS.Controllers
{
    public class AuditController : Controller
    {
        private BORDBEntities db = new BORDBEntities();


        #region Reports

        [CustomAuthorize("Audit_AuditLogsReport")]
        public ActionResult AuditLogsReport()
        {
            return View();
        }

        [CustomAuthorize("Audit_UserReport")]
        public ActionResult UserReport()
        {
            return View();
        }

        [CustomAuthorize("Audit_RolesReport")]
        public ActionResult RolesReport()
        {
            return View();
        }

        [CustomAuthorize("Audit_RoleUserReport")]
        public ActionResult RoleUserReport()
        {
            return View();
        }

        [CustomAuthorize("Audit_UserRolesReport")]
        public ActionResult UserRolesReport()
        {
            return View();
        }
        #endregion Reports
        // GET: Audit
        #region Audit Search

        [ValidateInput(false)]
        public ActionResult gvAuditSearchPartial(GridViewSelectAllCheckBoxMode selectAllMode = GridViewSelectAllCheckBoxMode.Page)
        {
            ViewBag.SelectAllCheckBoxMode = selectAllMode;
            //ViewBag.SelectAllCheckBoxMode = GridViewSelectAllCheckBoxMode.AllPages;

            var model = from m in db.wzAuditTrails
                        where m.AuditID == 0
                        select m;

            //check if there are any filtered items
            if (Session["AuditSearchlist"] != null)
            {
                List<int> listCommon = (List<int>)Session["AuditSearchlist"];

                if (listCommon.Count() > 0)
                {
                    model = from m in db.wzAuditTrails
                            from n in listCommon.ToList()
                            where m.AuditID == n
                            select m;
                }
                else
                {
                    model = from m in db.wzAuditTrails
                            where m.AuditID == 0
                            select m;
                }

            }

            return PartialView("_gvAuditSearchPartial", model.ToList());
        }


        [CustomAuthorize("Audit_Index")]
        public ActionResult Index()
        {
            wzAuditSearchVM vm = new wzAuditSearchVM
            {
                SelectedAction = "Search",
                SelectedOperand = "AND"
            };

            if (Session["AuditSelectCriteria"] != null)
            {
                vm = (wzAuditSearchVM)Session["AuditSelectCriteria"];
            }
            
            
            GridViewSelectAllCheckBoxMode selectAllMode = GridViewSelectAllCheckBoxMode.AllPages;
            ViewBag.SelectAllCheckBoxMode = selectAllMode;

            if (TempData["Cleared"] != null)
            {
                if ((bool)TempData["Cleared"])
                {
                    ViewBag.ProcessResult = (bool)TempData["ProcessResult"];
                    ViewBag.ErrorMessage = (string)TempData["ErrorMessage"];
                }
                else
                {
                    ViewBag.ProcessResult = true;
                    ViewBag.ErrorMessage = "";
                }
            }
            else
            {
                ViewBag.ProcessResult = true;
                ViewBag.ErrorMessage = "";
            }

            return View(vm);

        }

        [ValidateAntiForgeryToken]
        [HttpPost]

        public ActionResult Index(wzAuditSearchVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            GridViewSelectAllCheckBoxMode selectAllMode = GridViewSelectAllCheckBoxMode.AllPages;
            ViewBag.SelectAllCheckBoxMode = selectAllMode;

            if (ModelState.IsValid)
            {
                Session["AuditSelectCriteria"] = vm;
                var audits = db.wzAuditTrails;

                List<int> listAuditID = new List<int>();
                List<int> listCommon = new List<int>();


                if (vm.SelectedAction == "Search")
                {
                    //search in applications first   
                    listCommon = (from m in audits
                                  select m.AuditID).ToList();

                    //if audit is selected then search among qualifications
                    if (vm.AuditEvent != null)
                    {
                        listAuditID = (from m in audits
                                       where m.AuditEvent == vm.AuditEvent
                                       select m.AuditID).ToList();

                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAuditID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAuditID).ToList();
                        }
                        else
                        {
                            listCommon = listAuditID;
                        }

                    }

                    //if the minimum age is indicated
                    if (vm.StartDate != null)
                    {
                        listAuditID = (from m in audits
                                       where m.AuditDate >= vm.StartDate 
                                       select m.AuditID).ToList();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAuditID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAuditID).ToList();
                        }
                        else
                        {
                            listCommon = listAuditID;
                        }
                    }

                    //if the maximum age is given
                    if (vm.EndDate != null)
                    {
                        listAuditID = (from m in audits
                                       where m.AuditDate <= vm.EndDate 
                                       select m.AuditID).ToList();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAuditID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAuditID).ToList();
                        }
                        else
                        {
                            listCommon = listAuditID;
                        }
                    }

                    //if the experience is given
                    if (vm.AuditObject != null)
                    {

                        listAuditID = (from m in audits
                                       where m.AuditObject == vm.AuditObject
                                       select m.AuditID).ToList();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAuditID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAuditID).ToList();
                        }
                        else
                        {
                            listCommon = listAuditID;
                        }

                    }

                    //if a course is selected
                    if (vm.RoleID != null)
                    {

                        listAuditID = (from m in audits
                                       where m.UserRoleID == vm.RoleID
                                       select m.AuditID).ToList();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAuditID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAuditID).ToList();
                        }
                        else
                        {
                            listCommon = listAuditID;
                        }
                    }


                    //if a major is given
                    if (vm.UserName != null)
                    {

                        listAuditID = (from m in audits
                                       where m.UserName == vm.UserName
                                       select m.AuditID).ToList();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAuditID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAuditID).ToList();
                        }
                        else
                        {
                            listCommon = listAuditID;
                        }
                    }

                    

                    //store the shortlist
                    Session["AuditSearchlist"] = listCommon;
                }

                //schedule selected appns for an interview
                if (vm.SelectedAction == "Export All")
                {
                    if (Session["AuditSearchlist"] != null)
                    {
                        return RedirectToAction("Export");
                    }

                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Nothing to export";

                }

                if (vm.SelectedAction == "Export Selection")
                {
                    if (vm.SelectedAuditID != null)
                    {
                        Session["AuditSearchlist"] = ORSDataProvider.StringToIntList(vm.SelectedAuditID, ',');

                        return RedirectToAction("Export");
                    }

                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Nothing to export";

                }

                if (vm.SelectedAction == "Purge")
                {
                    List<int> lst = ORSDataProvider.StringToIntList(vm.SelectedAuditID, ',');
                    //for each item to purge, check against retention period
                    for (int i = 0; i < lst.Count; i++)
                    {
                        wzAuditTrail audit = db.wzAuditTrails.Find(lst[i]);
                        if (audit == null) continue;

                        if (((DateTime)audit.AuditDate).AddYears(10) < DateTime.Today)
                        {
                            db.wzAuditTrails.Remove(audit);
                        }
                    }
                    db.SaveChanges();

                }
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }
            //set page selection mode

            return View(vm);
        }

        [CustomAuthorize("Audit_Purge")]
        public ActionResult Purge()
        {
            wzAuditSearchVM vm = new wzAuditSearchVM
            {
                SelectedAction = "Search",
                SelectedOperand = "AND"
            };

            if (Session["AuditSelectCriteria"] != null)
            {
                vm = (wzAuditSearchVM)Session["AuditSelectCriteria"];
            }


            GridViewSelectAllCheckBoxMode selectAllMode = GridViewSelectAllCheckBoxMode.AllPages;
            ViewBag.SelectAllCheckBoxMode = selectAllMode;

            if (TempData["Cleared"] != null)
            {
                if ((bool)TempData["Cleared"])
                {
                    ViewBag.ProcessResult = (bool)TempData["ProcessResult"];
                    ViewBag.ErrorMessage = (string)TempData["ErrorMessage"];
                }
                else
                {
                    ViewBag.ProcessResult = true;
                    ViewBag.ErrorMessage = "";
                }
            }
            else
            {
                ViewBag.ProcessResult = true;
                ViewBag.ErrorMessage = "";
            }

            return View(vm);

        }

        [ValidateAntiForgeryToken]
        [HttpPost]

        public ActionResult Purge(wzAuditSearchVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            GridViewSelectAllCheckBoxMode selectAllMode = GridViewSelectAllCheckBoxMode.AllPages;
            ViewBag.SelectAllCheckBoxMode = selectAllMode;

            if (ModelState.IsValid)
            {
                Session["AuditSelectCriteria"] = vm;
                var audits = db.wzAuditTrails;

                List<int> listAuditID = new List<int>();
                List<int> listCommon = new List<int>();


                if (vm.SelectedAction == "Search")
                {
                    //search in applications first   
                    listCommon = (from m in audits
                                  select m.AuditID).ToList();

                    //if audit is selected then search among qualifications
                    if (vm.AuditEvent != null)
                    {
                        listAuditID = (from m in audits
                                       where m.AuditEvent == vm.AuditEvent
                                       select m.AuditID).ToList();

                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAuditID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAuditID).ToList();
                        }
                        else
                        {
                            listCommon = listAuditID;
                        }

                    }

                    //if the minimum age is indicated
                    if (vm.StartDate != null)
                    {
                        listAuditID = (from m in audits
                                       where m.AuditDate >= vm.StartDate
                                       select m.AuditID).ToList();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAuditID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAuditID).ToList();
                        }
                        else
                        {
                            listCommon = listAuditID;
                        }
                    }

                    //if the maximum age is given
                    if (vm.EndDate != null)
                    {
                        listAuditID = (from m in audits
                                       where m.AuditDate <= vm.EndDate
                                       select m.AuditID).ToList();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAuditID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAuditID).ToList();
                        }
                        else
                        {
                            listCommon = listAuditID;
                        }
                    }

                    //if the experience is given
                    if (vm.AuditObject != null)
                    {

                        listAuditID = (from m in audits
                                       where m.AuditObject == vm.AuditObject
                                       select m.AuditID).ToList();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAuditID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAuditID).ToList();
                        }
                        else
                        {
                            listCommon = listAuditID;
                        }

                    }

                    //if a course is selected
                    if (vm.RoleID != null)
                    {

                        listAuditID = (from m in audits
                                       where m.UserRoleID == vm.RoleID
                                       select m.AuditID).ToList();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAuditID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAuditID).ToList();
                        }
                        else
                        {
                            listCommon = listAuditID;
                        }
                    }


                    //if a major is given
                    if (vm.UserName != null)
                    {

                        listAuditID = (from m in audits
                                       where m.UserName == vm.UserName
                                       select m.AuditID).ToList();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAuditID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAuditID).ToList();
                        }
                        else
                        {
                            listCommon = listAuditID;
                        }
                    }



                    //store the shortlist
                    Session["AuditSearchlist"] = listCommon;
                }

                //schedule selected appns for an interview
                if (vm.SelectedAction == "Export All")
                {
                    if (Session["AuditSearchlist"] != null)
                    {
                        return RedirectToAction("Export");
                    }

                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Nothing to export";

                }

                if (vm.SelectedAction == "Export Selection")
                {
                    if (vm.SelectedAuditID != null)
                    {
                        Session["AuditSearchlist"] = ORSDataProvider.StringToIntList(vm.SelectedAuditID, ',');

                        return RedirectToAction("Export");
                    }

                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Nothing to export";

                }

                if (vm.SelectedAction == "Purge")
                {
                    List<int> lst = ORSDataProvider.StringToIntList(vm.SelectedAuditID, ',');
                    //for each item to purge, check against retention period
                    for (int i = 0; i < lst.Count; i++)
                    {
                        wzAuditTrail audit = db.wzAuditTrails.Find(lst[i]);
                        if (audit == null) continue;

                        if (((DateTime)audit.AuditDate).AddYears(10) < DateTime.Today)
                        {
                            db.wzAuditTrails.Remove(audit);
                        }
                    }
                    db.SaveChanges();

                }
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }
            //set page selection mode

            return View(vm);
        }


        public ActionResult ClearSearch()
        {
            Session["AuditSearchlist"] = new List<int>();
            TempData["Cleared"] = true;
            TempData["ErrorMessage"] = "Search criteria have been cleared";
            TempData["ProcessResult"] = true;
            return RedirectToAction("Index");

        }

        #endregion Audit Search


        #region Exporting
        [CustomAuthorize("Audit_Export")]
        public ActionResult Export()
        {
            List<int> listCommon = new List<int>();
            var model = from m in db.wzAuditTrails
                        where m.AuditID == 0
                        select m;

            if (Session["AuditSearchList"] != null)
            {
                listCommon = (List<int>)Session["AuditSearchList"];
                model = from m in db.wzAuditTrails
                        from n in listCommon
                        where m.AuditID == n
                        select m;

                
            }
            return View(model.ToList()); 
        }
        public ActionResult ExportPartial()
        {
            List<int> listCommon = new List<int>();
            var model = from m in db.wzAuditTrails
                        where m.AuditID == 0
                        select m;

            if (Session["AuditSearchList"] != null)
            {
                listCommon = (List<int>)Session["AuditSearchList"];
                model = from m in db.wzAuditTrails
                        from n in listCommon
                        where m.AuditID == n
                        select m;


            }
            return PartialView("_ExportPartial", model.ToList());
        }

        #endregion Exporting

        
    }
}