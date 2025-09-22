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
    public class SupplierController : Controller
    {
        private BORDBEntities db = new BORDBEntities();

        // GET: Supplier
        [CustomAuthorize("Supplier_Index")]
        public ActionResult Index()
        {
            SecurityDataProvider.UpdateUserLogin((string)Session["CurrentUser"]);
            SecurityDataProvider.CreateAuditLog((int)AuditEventType.BROWSE, "Page access", "Supplier_Index", (string)Session["CurrentUser"]);


            return View();
        }


        #region Partials

        [ValidateInput(false)]
        public ActionResult gvSupplierOrgPartial()
        {
            //string user = (string)Session["CurrentUser"];
            var model = from m in db.SupplierOrgs
                        
                        select m;
            return PartialView("_gvSupplierOrgPartial", model.ToList());
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult gvSupplierOrgPartialAddNew(ORS.Models.SupplierOrg item)
        {
            var model = db.SupplierOrgs;
            if (ModelState.IsValid)
            {
                try
                {
                    model.Add(item);
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            else
                ViewData["EditError"] = "Please, correct all errors.";
            return PartialView("_gvSupplierPartial", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvSupplierOrgPartialUpdate(ORS.Models.SupplierOrg item)
        {
            var model = db.SupplierOrgs;
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefault(it => it.OrgID == item.OrgID);
                    if (modelItem != null)
                    {
                        this.UpdateModel(modelItem);
                        db.SaveChanges();
                    }
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            else
                ViewData["EditError"] = "Please, correct all errors.";
            return PartialView("_gvSupplierOrgPartial", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvSupplierOrgPartialDelete(System.Int32 OrgID)
        {
            var model = db.SupplierOrgs;
            if (OrgID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.OrgID == OrgID);
                    if (item != null)
                        model.Remove(item);
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            return PartialView("_gvSupplierOrgPartial", model.ToList());
        }


        [ValidateInput(false)]
        public ActionResult gvSupplierPartial(int? id)
        {
            if (id == null)
            {
                id = 0;
            }
            //string user = (string)Session["CurrentUser"];
            var model = from m in db.Suppliers
                        where m.OrgID == id
                        select m;
            return PartialView("_gvSupplierPartial", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult gvSupplierPartialDelete(System.Int32 SupplierID)
        {
            var model = db.Suppliers;
            var orgID = 0;
            if (SupplierID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.SupplierID == SupplierID);
                    if (item != null)
                    {
                        orgID = (int)item.OrgID;
                        model.Remove(item);
                        db.SaveChanges();
                    }
                        
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }

            var model1 = from m in db.Suppliers
                         where m.OrgID == orgID
                         select m;

            return PartialView("_gvSupplierPartial", model1.ToList());
        }


        #endregion Partials

        #region Details
        // GET: Supplier/Details/5

        [CustomAuthorize("Supplier_Details")]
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

        // GET: Supplier/Delete/5
        [CustomAuthorize("Supplier_Delete")]
        public ActionResult Delete(int? id)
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

        // POST: Supplier/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Supplier supplier = db.Suppliers.Find(id);
            db.Suppliers.Remove(supplier);
            db.SaveChanges();
            return RedirectToAction("Index");
        }



        #endregion Details

        #region Supplier Creation
        // GET: Supplier/Create
        [CustomAuthorize("Supplier_Create")]
        public ActionResult Create()
        {
            SecurityDataProvider.CreateAuditLog((int)AuditEventType.BROWSE, "Page access", "Supplier_create", (string)Session["CurrentUser"]);

            SupplierOrgVM vm = new SupplierOrgVM();
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        // POST: Supplier/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SupplierOrgVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                SupplierOrg supplier = new SupplierOrg
                {
                    SupplierName = vm.SupplierName,
                    Address = vm.Address,
                    Email = vm.Email,
                    City = vm.City,
                    Country = vm.Country,
                    Enabled = vm.Enabled,
                    InternalSupplier = vm.InternalSupplier,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"]
                };

                try
                {
                    db.SupplierOrgs.Add(supplier);
                    db.SaveChanges();
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Supplier " + vm.SupplierName + " added", "Supplier", (string)Session["CurrentUser"]);
                    return RedirectToAction("Index");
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
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);
        }

        // GET: Supplier/Edit/5
        [CustomAuthorize("Supplier_Edit")]
        public ActionResult Edit(int? id)
        {
            SecurityDataProvider.CreateAuditLog((int)AuditEventType.BROWSE, "Page access", "Supplier_edit", (string)Session["CurrentUser"]);

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SupplierOrg supplier = db.SupplierOrgs.Find(id);
            if (supplier == null)
            {
                return HttpNotFound();
            }

            SupplierOrgVM vm = new SupplierOrgVM
            {
                OrgID = supplier.OrgID,
                SupplierName = supplier.SupplierName,
                Address = supplier.Address,
                Email = supplier.Email,
                City = supplier.City,
                Country = supplier.Country,
                Enabled = supplier.Enabled,
                InternalSupplier = supplier.InternalSupplier

            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        // POST: Supplier/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SupplierOrgVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                if (vm.SupplierName == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The supplier name is required";
                    return View(vm);
                }

                SupplierOrg supplier = db.SupplierOrgs.Find(vm.OrgID);

                supplier.SupplierName = vm.SupplierName;
                supplier.Address = vm.Address;
                supplier.Email = vm.Email;
                supplier.City = vm.City;
                supplier.Country = vm.Country;
                supplier.Enabled = vm.Enabled;
                supplier.InternalSupplier = vm.InternalSupplier;
                supplier.LastUpdateDate = DateTime.Now;
                supplier.LastUpdatedBy = (string)Session["CurrentUser"];

                try
                {
                    db.Entry(supplier).State = EntityState.Modified;
                    db.SaveChanges();
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Supplier " + vm.SupplierName + " modified", "Supplier", (string)Session["CurrentUser"]);
                    return RedirectToAction("Index");
                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The changes could not be saved. Error: " + e.Message;
                    return View(vm);
                }

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }
            return View(vm);
        }

        [CustomAuthorize("Supplier_ContactList")]
        public ActionResult ContactList(int id)
        {
            ViewBag.OrgID = id;
            return View();
        }

        // GET: Supplier/CreateContact
        [CustomAuthorize("Supplier_CreateContact")]
        public ActionResult CreateContact(int id)
        {
            SupplierVM vm = new SupplierVM
            {
                OrgID = id
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        // POST: Supplier/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateContact(SupplierVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                if (vm.UserID == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The user is required!";
                    return View(vm);
                }

                if (vm.ContactEmail == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The contact email is required!";
                    return View(vm);
                }


                Supplier supplier = new Supplier
                {
                    OrgID = vm.OrgID,
                    ContactAddress = vm.ContactAddress,
                    ContactEmail = vm.ContactEmail,
                    ContactDepartment = vm.ContactDepartment,
                    ContactDesignation = vm.ContactDesignation,
                    ContactName = vm.ContactName,
                    ContactPhone = vm.ContactPhone,
                    Enabled = vm.Enabled,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"],
                    UserID = vm.UserID,
                    Username = SecurityDataProvider.GetUserName((int)vm.UserID)
                };

                try
                {
                    db.Suppliers.Add(supplier);
                    db.SaveChanges();
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Contact " + vm.ContactName + " added", "Contact", (string)Session["CurrentUser"]);
                    return RedirectToAction("ContactList", new { id = vm.OrgID});
                }
                catch (Exception e)
                {
                    db.Suppliers.Remove(supplier);
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The changes could not be saved. Error: " + e.Message;
                }

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);
        }


        // GET: Supplier/EditContact/5
        [CustomAuthorize("Supplier_EditContact")]
        public ActionResult EditContact(int? id)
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

            SupplierVM vm = new SupplierVM
            {
                SupplierID = supplier.SupplierID,
                ContactAddress = supplier.ContactAddress,
                ContactEmail = supplier.ContactEmail,
                ContactDepartment = supplier.ContactDepartment,
                ContactDesignation = supplier.ContactDesignation,
                ContactName = supplier.ContactName,
                ContactPhone = supplier.ContactPhone,
                Enabled = supplier.Enabled,
                OrgID = (int)supplier.OrgID,
                UserID = supplier.UserID

            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        // POST: Supplier/EditContact/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditContact(SupplierVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                if (vm.SupplierID == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The supplier is required";
                    return View(vm);
                }

                if (vm.UserID == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The user is required!";
                    return View(vm);
                }

                if (vm.ContactEmail == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The contact email is required!";
                    return View(vm);
                }

                Supplier supplier = db.Suppliers.Find(vm.SupplierID);

                
                supplier.ContactAddress = vm.ContactAddress;
                supplier.ContactEmail = vm.ContactEmail;
                supplier.ContactDepartment = vm.ContactDepartment;
                supplier.ContactDesignation = vm.ContactDesignation;
                supplier.ContactName = vm.ContactName;
                supplier.ContactPhone = vm.ContactPhone;
                supplier.Enabled = vm.Enabled;
                supplier.LastUpdateDate = DateTime.Now;
                supplier.LastUpdatedBy = (string)Session["CurrentUser"];
                supplier.UserID = vm.UserID;
                supplier.Username = SecurityDataProvider.GetUserName((int)vm.UserID);

                try
                {
                    db.Entry(supplier).State = EntityState.Modified;
                    db.SaveChanges();
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Contact " + vm.ContactName + " modified", "Contact", (string)Session["CurrentUser"]);
                    return RedirectToAction("ContactList", new { id = (int)supplier.OrgID});
                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The changes could not be saved. Error: " + e.Message;
                    return View(vm);
                }

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }
            return View(vm);
        }




        #endregion Supplier Creation

        
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
