using DevExpress.Web.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using ORS.Models;
using ORS.Attributes;

namespace ORS.Controllers
{
    public class ContactController : Controller
    {
        private BORDBEntities db = new BORDBEntities();

        // GET: Supplier
        [CustomAuthorize("Contact_Index")]
        public ActionResult Index()
        {
            var model = from m in db.Suppliers
                        select new SupplierVM
                        {
                            SupplierID = m.SupplierID,
                            SupplierName = m.SupplierName,
                            SupplierType = m.SupplierType,
                            ContactName = m.ContactName,
                            ContactDesignation = m.ContactDesignation,
                            ContactDepartment = m.ContactDepartment,
                            ContactAddress = m.ContactAddress,
                            ContactEmail = m.ContactEmail,
                            ContactPhone = m.ContactPhone,
                            Enabled = m.Enabled
                        };

            SecurityDataProvider.UpdateUserLogin((string)Session["CurrentUser"]);

            return View(model.ToList());
        }

        // GET: Supplier/Details/5
        [CustomAuthorize("Contact_Details")]
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Supplier supplier = db.Suppliers.Find(id);
            if (supplier == null)
            {
                return HttpNotFound();
            }
            return View(supplier);
        }

        // GET: Supplier/Create
        [CustomAuthorize("Contact_Create")]
        public ActionResult Create()
        {
            SupplierVM vm = new SupplierVM();
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);
        }

        // POST: Supplier/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SupplierVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                if (vm.SupplierType == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Contact Type is required";
                    return View(vm);
                }

                if (vm.SupplierName == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Company Name is required";
                    return View(vm);
                }

                if (vm.ContactName == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Contact Name is required";
                    return View(vm);
                }

                Supplier supplier = new Supplier
                {

                    SupplierName = vm.SupplierName,
                    SupplierType = vm.SupplierType,
                    ContactName = vm.ContactName,
                    ContactDesignation = vm.ContactDesignation,
                    ContactDepartment = vm.ContactDepartment,
                    ContactAddress = vm.ContactAddress,
                    ContactEmail = vm.ContactEmail,
                    ContactPhone = vm.ContactPhone,
                    Enabled = vm.Enabled,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"],
                    UserID = vm.UserID,
                    Username = vm.UserID == null? null : ORSDataProvider.GetUserName((int)vm.UserID)
                };
                db.Suppliers.Add(supplier);

                try
                {
                    db.SaveChanges();
                    //log the event
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Contact " + vm.ContactName + "  added", "Contact", (string)Session["CurrentUser"]);

                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = e.Message;
                    return View(vm);
                }
                if (vm.UserID == null)
                {
                    ViewBag.ProcessResult = true;
                    ViewBag.ErrorMessage = "Contact successfully created but with no associated username. The contact will not be able to login";
                }
                else
                {
                    ViewBag.ProcessResult = true;
                    ViewBag.ErrorMessage = "Contact successfully created";


                }
                vm = new SupplierVM();
                return View(vm);
            }
            else 
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation aborted";
            }

            return View(vm);
        }

        // GET: Supplier/Edit/5
        [CustomAuthorize("Contact_Edit")]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Supplier m = db.Suppliers.Find(id);
            if (m == null)
            {
                return HttpNotFound();
            }

            SupplierVM vm = new SupplierVM
            {

                SupplierID = m.SupplierID,
                SupplierName = m.SupplierName,
                SupplierType = m.SupplierType,
                ContactName = m.ContactName,
                ContactDesignation = m.ContactDesignation,
                ContactDepartment = m.ContactDepartment,
                ContactAddress = m.ContactAddress,
                ContactEmail = m.ContactEmail,
                ContactPhone = m.ContactPhone,
                Enabled = m.Enabled,
                UserID = m.UserID
            };

            ViewBag.SupplierID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);
        }

        // POST: Supplier/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SupplierVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {

                if (vm.SupplierType == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Contact Type is required";
                    return View(vm);
                }

                if (vm.SupplierName == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Company Name is required";
                    return View(vm);
                }

                if (vm.ContactName == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Contact Name is required";
                    return View(vm);
                }

                Supplier supplier = new Supplier
                {

                    SupplierName = vm.SupplierName,
                    SupplierType = vm.SupplierType,
                    ContactName = vm.ContactName,
                    ContactDesignation = vm.ContactDesignation,
                    ContactDepartment = vm.ContactDepartment,
                    ContactAddress = vm.ContactAddress,
                    ContactEmail = vm.ContactEmail,
                    ContactPhone = vm.ContactPhone,
                    Enabled = vm.Enabled,
                    LastUpdateDate = DateTime.Now,
                    LastUpdatedBy = (string)Session["CurrentUser"],
                    UserID = vm.UserID,
                    Username = vm.UserID == null ? null : ORSDataProvider.GetUserName((int)vm.UserID)
                };
                db.Entry(supplier).State = EntityState.Modified;
                try
                {
                    db.SaveChanges();

                    //log the event
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Contact " +  vm.ContactName + " modified", "Contact", (string)Session["CurrentUser"]);

                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = e.Message;
                }
                
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation aborted";
            }
            return View(vm);
        }

        

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }



        [ValidateInput(false)]
        public ActionResult gvContactPartial()
        {
            var model = db.Suppliers;
            return PartialView("_gvContactPartial", model.ToList());
        }

 
        [HttpPost, ValidateInput(false)]
        public ActionResult gvContactPartialDelete(System.Int32 SupplierID)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            var model = db.Suppliers;
            if (SupplierID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.SupplierID == SupplierID);
                    if (item != null)
                        model.Remove(item);
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = e.Message;
                }
            }
            return PartialView("_gvContactPartial", model.ToList());
        }
    }
}
