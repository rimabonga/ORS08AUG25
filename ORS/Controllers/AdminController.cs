using DevExpress.Web.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Web;
using System.Web.Mvc;
using ORS.Models;

namespace ORS.Controllers
{
    public class AdminController : Controller
    {

        BORDBEntities db = new BORDBEntities();
        // GET: Admin
        public ActionResult AppnFilterParams()
        {
            var sysParams = db.SystemParameters.FirstOrDefault(it => it.ID > 0);

            if (sysParams == null)
            {
                return HttpNotFound();
            }

            AppnFilterParamVM vm = new AppnFilterParamVM
            {
                ID = sysParams.ID,
                AutoFilterOnAge = (bool)sysParams.AutoFilterOnAge,
                AutoFilterOnCompetence = (bool)sysParams.AutoFilterOnCompetence,
                AutoFilterOnCourses = (bool)sysParams.AutoFilterOnCourses,
                AutoFilterOnExperience = (bool)sysParams.AutoFilterOnExperience,
                AutoFilterOnMajors = (bool)sysParams.AutoFilterOnMajors,
                AutoFilterOnQualification = (bool)sysParams.AutoFilterOnQualification
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }


        [ValidateAntiForgeryToken]
        [HttpPost]

        public ActionResult AppnFilterParams(AppnFilterParamVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                var userName = (string)Session["CurrentUser"];

                SystemParameter sysParam = db.SystemParameters.Find(vm.ID);

                sysParam.AutoFilterOnAge = vm.AutoFilterOnAge;
                sysParam.AutoFilterOnCompetence = vm.AutoFilterOnCompetence;
                sysParam.AutoFilterOnCourses = vm.AutoFilterOnCourses;
                sysParam.AutoFilterOnExperience = vm.AutoFilterOnExperience;
                sysParam.AutoFilterOnMajors = vm.AutoFilterOnMajors;
                sysParam.AutoFilterOnQualification = vm.AutoFilterOnQualification;
                sysParam.LastUpdateDate = DateTime.Now;
                sysParam.LastUpdatedBy = userName;

                db.Entry(sysParam).State = EntityState.Modified;
                db.SaveChanges();

                //log it
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Filter parameters update", "System Parameters", userName);
                
                return RedirectToAction("Index", "Home");

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }
            return View(vm);
        }


        public ActionResult SecurityParams()
        {
            var sysParams = db.SystemParameters.FirstOrDefault(it => it.ID > 0);

            if (sysParams == null)
            {
                return HttpNotFound();
            }

            SecurityParamVM vm = new SecurityParamVM
            {
                ID = sysParams.ID,
                AllowConcurrentLogins = sysParams.AllowConcurrentLogins,
                AllowMultipleGroups = sysParams.AllowMultipleGroups,
                AllowPwdChange = sysParams.AllowPwdChange,
                MaximumLoginAfterPwdExpiry = sysParams.MaximumLoginAfterPwdExpiry,
                PwdChangeOnFirstLogin = sysParams.PwdChangeOnFirstLogin,
                PwdExpiryPeriod = sysParams.PwdExpiryPeriod,
                PwdMaxLoginAttempts = sysParams.PwdMaxLoginAttempts,
                PwdMinHistory = sysParams.PwdMinHistory,
                PwdMinLength = sysParams.PwdMinLength,
                PwdStrength = sysParams.PwdStrength,
                PwdStrong = sysParams.PwdStrong,
                PwdVeryStrong = sysParams.PwdVeryStrong,
                PwdWarningDays = sysParams.PwdWarningDays,
                PwdWeak = sysParams.PwdWeak,
                UnlockAccountBy = sysParams.UnlockAccountBy,
                SessionTimeout = sysParams.SessionTimeout
                
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }


        [ValidateAntiForgeryToken]
        [HttpPost]

        public ActionResult SecurityParams(SecurityParamVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                var userName = (string)Session["CurrentUser"];

                SystemParameter sysParam = db.SystemParameters.Find(vm.ID);
                if (sysParam == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The system parameter record could not be found!";
                    return View(vm);
                }
                sysParam.AllowConcurrentLogins = (bool)vm.AllowConcurrentLogins;
                sysParam.AllowMultipleGroups = (bool)vm.AllowMultipleGroups;
                sysParam.AllowPwdChange = (bool)vm.AllowPwdChange;
                sysParam.MaximumLoginAfterPwdExpiry = vm.MaximumLoginAfterPwdExpiry;
                sysParam.PwdChangeOnFirstLogin = (bool)vm.PwdChangeOnFirstLogin;
                sysParam.PwdExpiryPeriod = vm.PwdExpiryPeriod;
                sysParam.PwdMaxLoginAttempts = vm.PwdMaxLoginAttempts;
                sysParam.PwdMinHistory = vm.PwdMinHistory;
                sysParam.PwdMinLength = vm.PwdMinLength;
                sysParam.PwdStrength = vm.PwdStrength;
                sysParam.PwdStrong = vm.PwdStrong;
                sysParam.PwdVeryStrong = vm.PwdVeryStrong;
                sysParam.PwdWarningDays = vm.PwdWarningDays;
                sysParam.PwdWeak = vm.PwdWeak;
                sysParam.UnlockAccountBy = vm.UnlockAccountBy;
                sysParam.SessionTimeout = vm.SessionTimeout;


                sysParam.LastUpdateDate = DateTime.Now;
                sysParam.LastUpdatedBy = userName;

                db.Entry(sysParam).State = EntityState.Modified;
                db.SaveChanges();

                //log it
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Security parameters update", "System Parameters", userName);

                return RedirectToAction("Index", "Home");

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }
            return View(vm);
        }

        public ActionResult AuditParams()
        {
            var sysParams = db.SystemParameters.FirstOrDefault(it => it.ID > 0);

            if (sysParams == null)
            {
                return HttpNotFound();
            }

            AuditParamVM vm = new AuditParamVM
            {
                ID = sysParams.ID,
                AuditAllowLogPurge = sysParams.AuditAllowLogPurge,
                AuditLogAccessEvents = sysParams.AuditLogAccessEvents,
                AuditLogDataChanges = sysParams.AuditLogDataChanges,
                AuditLogPageAccess = sysParams.AuditLogPageAccess,
                AuditMinDataRetentionPeriod = sysParams.AuditMinDataRetentionPeriod,
                AuditMinLogRetentionPeriod = sysParams.AuditMinLogRetentionPeriod,
                DetailedAuditOn = sysParams.DetailedAuditOn

            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }


        [ValidateAntiForgeryToken]
        [HttpPost]

        public ActionResult AuditParams(AuditParamVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                var userName = (string)Session["CurrentUser"];

                SystemParameter sysParam = db.SystemParameters.Find(vm.ID);

                sysParam.AuditAllowLogPurge = (bool)vm.AuditAllowLogPurge;
                sysParam.AuditLogAccessEvents = (bool)vm.AuditLogAccessEvents;
                sysParam.AuditLogDataChanges = (bool)vm.AuditLogDataChanges;
                sysParam.AuditLogPageAccess = (bool)vm.AuditLogPageAccess;
                sysParam.AuditMinDataRetentionPeriod = vm.AuditMinDataRetentionPeriod;
                sysParam.AuditMinLogRetentionPeriod = vm.AuditMinLogRetentionPeriod;
                sysParam.DetailedAuditOn = (bool)vm.DetailedAuditOn;

                sysParam.LastUpdateDate = DateTime.Now;
                sysParam.LastUpdatedBy = userName;

                db.Entry(sysParam).State = EntityState.Modified;
                db.SaveChanges();

                //log it
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Audit parameters update", "System Parameters", userName);

                return RedirectToAction("Index", "Home");

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }
            return View(vm);
        }


        public ActionResult RSAParams()
        {
            var sysParams = db.SystemParameters.FirstOrDefault(it => it.ID > 0);

            if (sysParams == null)
            {
                return HttpNotFound();
            }

            RSAParamVM vm = new RSAParamVM
            {
                ID = sysParams.ID,
                ApplySignatures = sysParams.ApplySignatures,
                ApplySignatureScope = sysParams.ApplySignatureScope,
                RSAKeysLocation = sysParams.RSAKeysLocation,
                StoreRSAKeysOnDB = sysParams.StoreRSAKeysOnDB,

            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }


        [ValidateAntiForgeryToken]
        [HttpPost]

        public ActionResult RSAParams(RSAParamVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                var userName = (string)Session["CurrentUser"];

                SystemParameter sysParam = db.SystemParameters.Find(vm.ID);

                sysParam.ApplySignatures = (bool)vm.ApplySignatures;
                sysParam.ApplySignatureScope = vm.ApplySignatureScope;
                sysParam.RSAKeysLocation = vm.RSAKeysLocation;
                sysParam.StoreRSAKeysOnDB = (bool)vm.StoreRSAKeysOnDB;

                sysParam.LastUpdateDate = DateTime.Now;
                sysParam.LastUpdatedBy = userName;

                db.Entry(sysParam).State = EntityState.Modified;
                db.SaveChanges();

                //log it
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "RSA parameters update", "System Parameters", userName);

                return RedirectToAction("Index", "Home");

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }
            return View(vm);
        }

        public ActionResult OtherParams()
        {
            var sysParams = db.SystemParameters.FirstOrDefault(it => it.ID > 0);

            if (sysParams == null)
            {
                return HttpNotFound();
            }

            OtherParamVM vm = new OtherParamVM
            {
                ID = sysParams.ID,
                EmailDomain = sysParams.EmailDomain,
                ExceptionFunctionCall = sysParams.ExceptionFunctionCall,
                MainFunctionCall = sysParams.MainFunctionCall,
                SelectRoleCall = sysParams.SelectRoleCall,
                ShutDownMessage = sysParams.ShutDownMessage,
                ShutDownTime = sysParams.ShutDownTime

            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }


        [ValidateAntiForgeryToken]
        [HttpPost]

        public ActionResult OtherParams(OtherParamVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                var userName = (string)Session["CurrentUser"];

                SystemParameter sysParam = db.SystemParameters.Find(vm.ID);

                sysParam.EmailDomain = vm.EmailDomain;
                sysParam.ExceptionFunctionCall = vm.ExceptionFunctionCall;
                sysParam.MainFunctionCall = vm.MainFunctionCall;
                sysParam.SelectRoleCall = vm.SelectRoleCall;
                sysParam.ShutDownMessage = vm.ShutDownMessage;
                sysParam.ShutDownTime = vm.ShutDownTime;


                sysParam.LastUpdateDate = DateTime.Now;
                sysParam.LastUpdatedBy = userName;

                db.Entry(sysParam).State = EntityState.Modified;
                db.SaveChanges();

                //log it
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Audit parameters update", "System Parameters", userName);

                return RedirectToAction("Index", "Home");

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }
            return View(vm);
        }

        public ActionResult CodeType()
        {
            CodeTypeVM vm = new CodeTypeVM();
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]

        public ActionResult CodeType(CodeTypeVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                if (!vm.SubmitForm)
                {
                    return View(vm);
                }
                if (vm.CodeType == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please select the code type to continue";
                    return View(vm);
                }

                TempData["CodeType"] = vm.CodeType;
                return RedirectToAction("CodeLists");

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);
        }

        public ActionResult CodeLists()
        {
            if (TempData["CodeType"] == null)
            {
                return HttpNotFound();
            }

            ViewBag.CodeType = (string)TempData["CodeType"];
            Session["CodeType"] = (string)TempData["CodeType"];
            /*
            var model = from m in db.ListOfValues
                        where m.LOVType == codeType
                        select m;
            */

            return View();
        }

        //HTTPGET
        public ActionResult CreateCode(string id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            ListOfValueVM vm = new ListOfValueVM
            {
                LOVType = id,
                Id = 1
            };
           
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.CodeType = id;
            return View(vm);
        }


        [ValidateAntiForgeryToken]
        [HttpPost]

        public ActionResult CreateCode(ListOfValueVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                if (vm.LOVCode == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The code is required";
                    return View(vm);
                }

                ListOfValue lov = new ListOfValue
                {
                    LOVType = vm.LOVType,
                    LOVCode = vm.LOVCode,
                    LOVDescription = vm.LOVDescription,
                    LOVDetail1 = vm.LOVDetail1,
                    LOVDetail2 = vm.LOVDetail2,
                    LOVDetail3 = vm.LOVDetail3,
                    LOVDetail4 = vm.LOVDetail4,
                    SystemDefined = vm.SystemDefined,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"]
                };

                db.ListOfValues.Add(lov);
                db.SaveChanges();

                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Code value " + vm.LOVCode + " created", "Create Code", (string)Session["CurrentUser"]);


                TempData["CodeType"] = vm.LOVType;
                return RedirectToAction("CodeType");

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);
        }


        public ActionResult CreateACode(string id, string returnUrl)
        {

            string lovType = id;

            ListOfValueVM vm = new ListOfValueVM
            {
                LOVType = lovType,
                Id = 1,
                ReturnUrl = returnUrl
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.CodeType = id;
            return View(vm);
        }


        [ValidateAntiForgeryToken]
        [HttpPost]

        public ActionResult CreateACode(ListOfValueVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                if (vm.LOVType == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The LOV type is required";
                    return View(vm);
                }
                if (vm.LOVCode == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The code is required";
                    return View(vm);
                }

                ListOfValue lov = new ListOfValue
                {
                    LOVType = vm.LOVType,
                    LOVCode = vm.LOVCode,
                    LOVDescription = vm.LOVDescription,
                    LOVDetail1 = vm.LOVDetail1,
                    LOVDetail2 = vm.LOVDetail2,
                    SystemDefined = vm.SystemDefined,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"]
                };

                db.ListOfValues.Add(lov);
                db.SaveChanges();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Code value " + vm.LOVCode + " created", "Create a Code", (string)Session["CurrentUser"]);


                TempData["CodeType"] = vm.LOVType;
                //return RedirectToAction("CodeLists");
                //http://localhosr/
                return RedirectToLocal(vm.ReturnUrl);

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);
        }



        ORS.Models.BORDBEntities db1 = new ORS.Models.BORDBEntities();
        

        [ValidateInput(false)]
        public ActionResult gvLOVPartial(string id)
        {
            if (id == null)
            {
                id = (string)Session["CodeType"];
            }

            var model = from m in db1.ListOfValues
                        where m.LOVType == id
                        select m;
            return PartialView("_gvLOVPartial", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult gvLOVPartialAddNew(ORS.Models.ListOfValue item)
        {
            var model = db1.ListOfValues;
            if (ModelState.IsValid)
            {
                try
                {
                    model.Add(item);
                    db1.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            else
                ViewData["EditError"] = "Please, correct all errors.";
            return PartialView("_gvLOVPartial", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvLOVPartialUpdate(ORS.Models.ListOfValue item)
        {
            var model = db1.ListOfValues;
            var codeType = "";
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefault(it => it.Id == item.Id);
                    if (modelItem != null)
                    {
                        codeType = modelItem.LOVType;
                        this.UpdateModel(modelItem);
                        db1.SaveChanges();
                    }
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            else
                ViewData["EditError"] = "Please, correct all errors.";

            var model1 = from m in db1.ListOfValues
                        where m.LOVType == codeType
                        select m;

            return PartialView("_gvLOVPartial", model1.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvLOVPartialDelete(System.Int32 Id)
        {
            var model = db1.ListOfValues;
            var codeType = "";
            if (Id >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.Id == Id);
                    if (item != null)
                    {
                        codeType = item.LOVType;
                        model.Remove(item);
                    }
                        
                    db1.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }

            var model1 = from m in db1.ListOfValues
                         where m.LOVType == codeType
                         select m;
            return PartialView("_gvLOVPartial", model1.ToList());
        }

        private ActionResult RedirectToLocal(string returnUrl)
        {
            //Uri myuri = new Uri(System.Web.HttpContext.Current.Request.Url.AbsoluteUri);
            if (returnUrl != null)
            {
                if (Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                else
                {
                    Uri myuri = new Uri(returnUrl);
                    string pathQuery = myuri.PathAndQuery;
                    if (Url.IsLocalUrl(pathQuery))
                    {
                        return Redirect(pathQuery);
                    }
                }
            }

            
            return Redirect("/");
        }
    }
}