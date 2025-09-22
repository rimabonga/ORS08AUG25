using DevExpress.Web.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ORS.Models;
using System.Data.Entity;
using DevExpress.Web;
using ORS.Attributes;

namespace ORS.Controllers
{
    public class AuthorznController : Controller
    {
        private BORDBEntities db = new BORDBEntities();
        
        // GET: Authorzn
        public ActionResult Index()
        {
            VMenuCollection collection = VCommon.GetRootCategories();
            
            
            //return View(new CategoriesData());
            return View(collection);
        }



        #region Functions

        public ActionResult LoadFuncts()
        {
            LoadFunctsVM vm = new LoadFunctsVM
            {
                FunctID = 1,
                ViewPath = "D:\\Projects\\ORS\\ORS\\Views"
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult LoadFuncts(LoadFunctsVM vm)
        {
            string controllerName = "";
            string actionName = "";
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                if (vm.ViewPath != null)
                {
                    //get the directory contents and write into table
                    DirectoryInfo rootDirectory = new DirectoryInfo(vm.ViewPath);
                    if (!rootDirectory.Exists)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "Directory does not exist";
                        return View(vm);
                    }

                    int countProcessed = 0;
                    foreach (FileSystemInfo fsi in rootDirectory.GetFileSystemInfos())
                    {
                        if (typeof(DirectoryInfo) == fsi.GetType())
                        {
                            controllerName = fsi.Name;
                            DirectoryInfo temp = (DirectoryInfo)fsi;
                            foreach (FileSystemInfo fileObj in temp.GetFileSystemInfos())
                            {

                                actionName = Path.GetFileNameWithoutExtension(fileObj.Name);

                                wzFunct wz = new wzFunct
                                {
                                    ControllerName = controllerName,
                                    ActionName = actionName,
                                    FunctCode = controllerName + "_" + actionName,
                                    FunctName = actionName,
                                    Description = actionName
                                };

                                db.wzFuncts.Add(wz);
                                db.SaveChanges();
                                countProcessed++;
                            }
                        }
                    }
                    ViewBag.ProcessResult = true;
                    ViewBag.ErrorMessage = "Success " + countProcessed + " rows processed";
                }
                else
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Path is empty";
                }
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "Validation errors found";
            }

            return View(vm);
        }

        [CustomAuthorize("Authorzn_Functs")]
        public ActionResult Functs()
        {
            var model = from m in db.wzFuncts
                        select new wzFunctVM
                        {
                            FunctID = m.FunctID,
                            ControllerName = m.ControllerName,
                            ActionName = m.ActionName,
                            FunctCode = m.FunctCode,
                            FunctName = m.FunctName,
                            Description = m.Description,
                            Argument = m.Argument

                        };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(model.ToList());

        }
        [CustomAuthorize("Authorzn_AddFunct")]
        public ActionResult AddFunct()
        {
            wzFunctVM vm = new wzFunctVM();
            
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult AddFunct(wzFunctVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                wzFunct funct = new wzFunct
                {
                    ControllerName = vm.ControllerName,
                    ActionName = vm.ActionName,
                    FunctCode = vm.ControllerName + "_" + vm.ActionName,
                    FunctName = vm.FunctName,
                    Description = vm.Description,
                    Argument = vm.Argument,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"]

                };

                db.wzFuncts.Add(funct);
                try
                {
                    db.SaveChanges();
                }
                catch(Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Changes could not be saved! Error: " + e.Message;
                    db.wzFuncts.Remove(funct);
                    return View(vm);
                }

                vm.ActionName = null;
                vm.Description = null;
                vm.FunctName = null;
                ViewBag.ErrorMessage = "Function was added!";
                //return RedirectToAction("Functs");
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation aborted";
            }

            return View(vm);
        }

        [CustomAuthorize("Authorzn_EditFunct")]
        public ActionResult EditFunct(int id)
        {
            wzFunct funct = db.wzFuncts.Find(id);
            if (funct == null)
            {
                return HttpNotFound();
            }

            wzFunctVM vm = new wzFunctVM
            {
                FunctID = funct.FunctID,
                FunctCode = funct.FunctCode,
                FunctName = funct.FunctName,
                ControllerName = funct.ControllerName,
                ActionName = funct.ActionName,
                Description = funct.Description,
                Argument = funct.Argument
                //Tooltip = funct.Tooltip,
                //Command = funct.Command
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.FunctID = id;

            return View(vm);
        }


        [ValidateAntiForgeryToken]
        [HttpPost]

        public ActionResult EditFunct(wzFunctVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                wzFunct funct = db.wzFuncts.Find(vm.FunctID);
                if (funct == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Object to update was not found";
                    return View(vm);
                }

                funct.FunctName = vm.FunctName;
                funct.FunctCode = vm.FunctCode;
                funct.ControllerName = vm.ControllerName;
                funct.ActionName = vm.ActionName;
                funct.Argument = vm.Argument;
                //funct.Tooltip = vm.Tooltip;
                //funct.Command = vm.Command;

                db.Entry(funct).State = EntityState.Modified;
                try
                {
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Changes could not be saved! Error: " + e.Message;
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




        [ValidateInput(false)]
        public ActionResult gvFunctsPartial()
        {
            var model = db.wzFuncts;
            return PartialView("_gvFunctsPartial", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult gvFunctsPartialAddNew(ORS.Models.wzFunct item)
        {
            var model = db.wzFuncts;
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
            return PartialView("_gvFunctsPartial", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvFunctsPartialUpdate(ORS.Models.wzFunct item)
        {
            var model = db.wzFuncts;
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefault(it => it.FunctID == item.FunctID);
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
            return PartialView("_gvFunctsPartial", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvFunctsPartialDelete(System.Int32 FunctID)
        {
            var model = db.wzFuncts;
            if (FunctID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.FunctID == FunctID);
                    if (item != null)
                        model.Remove(item);
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            return PartialView("_gvFunctsPartial", model.ToList());
        }

        [CustomAuthorize("Authorzn_FunctDetail")]
        public ActionResult FunctDetail(int id)
        {
            wzFunct funct = db.wzFuncts.Find(id);

            if (funct == null)
            {
                return HttpNotFound();
            }

            wzFunctVM vm = new wzFunctVM
            {
                FunctID = funct.FunctID,
                FunctCode = funct.FunctCode,
                FunctName = funct.FunctName,
                ControllerName = funct.ControllerName,
                ActionName = funct.ActionName,
                Description = funct.Description,
                Argument = funct.Argument,
                Tooltip = funct.Tooltip,
                Command = funct.Command
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.FunctID = id;

            return View(vm);

        }

        [ValidateInput(false)]
        public ActionResult gvFunctMenuPartial(int? id)
        {
            if (id == null)
            {
                id = 0;
            }
            var model = from m in db.wzMenus
                        where m.FunctID == id
                        select m;
            return PartialView("_gvFunctMenuPartial", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult gvFunctMenuPartialAddNew(ORS.Models.wzMenu item)
        {
            var model = db.wzMenus;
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
            return PartialView("_gvFunctMenuPartial", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvFunctMenuPartialUpdate(ORS.Models.wzMenu item)
        {
            var model = db.wzMenus;
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefault(it => it.MenuID == item.MenuID);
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
            return PartialView("_gvFunctMenuPartial", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvFunctMenuPartialDelete(System.Int32 MenuID)
        {
            var model = db.wzMenus;
            if (MenuID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.MenuID == MenuID);
                    if (item != null)
                        model.Remove(item);
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            return PartialView("_gvFunctMenuPartial", model.ToList());
        }


        #endregion Functions

        #region Menus
        [CustomAuthorize("Authorzn_MenuListing")]
        public ActionResult MenuListing()
        {
            var model = from m in db.wzMenus
                        select new wzMenuVM {
                        MenuID = m.MenuID,
                        MenuCode = m.MenuCode,
                        MenuText = m.MenuText,
                        MenuType = m.MenuType,
                        Enabled = m.Enabled,
                        Visible = m.Visible,
                        FunctID = m.FunctID,
                        NavigationUrl = m.NavigationUrl,
                        ParentMenuID = m.ParentMenuID
                        
                        };
            return View(model.ToList());
        }

        [ValidateInput(false)]
        public ActionResult gvMenuPartial()
        {
            var model = from m in db.wzMenus
                        select new wzMenuVM
                        {
                            MenuID = m.MenuID,
                            MenuCode = m.MenuCode,
                            MenuText = m.MenuText,
                            MenuType = m.MenuType,
                            Enabled = m.Enabled,
                            Visible = m.Visible,
                            FunctID = m.FunctID,
                            NavigationUrl = m.NavigationUrl,
                            ParentMenuID = m.ParentMenuID,
                            ItemNumber = m.ItemNumber

                        };
            return PartialView("_gvMenuPartial", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult gvMenuPartialAddNew(ORS.Models.wzMenu item)
        {
            var model = db.wzMenus;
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
            return PartialView("_gvMenuPartial", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvMenuPartialUpdate(ORS.Models.wzMenu item)
        {
            var model = db.wzMenus;
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefault(it => it.MenuID == item.MenuID);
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
            return PartialView("_gvMenuPartial", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvMenuPartialDelete(System.Int32 MenuID)
        {
            var model = db.wzMenus;
            if (MenuID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.MenuID == MenuID);
                    if (item != null)
                        model.Remove(item);
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            return PartialView("_gvMenuPartial", model.ToList());
        }

        [CustomAuthorize("Authorzn_AddMenu")]
        public ActionResult AddMenu(int id)
        {
            string strMenu = "";

            if (id != 0)
            {
                strMenu = ORSDataProvider.GetMenu(id).MenuCode;
            }


            wzMenuVM vm = new wzMenuVM
            {

                MenuCode = strMenu,
                Enabled = true,
                Visible = true,
                ParentMenuID = id,
                MenuType = id == 0 ? "MENU" : "MENUITEM",
                FunctID = 0
            };

            if (id == 0)
            {
                ViewBag.ProcessResult = true;
                ViewBag.ErrorMessage = "";
                return View(vm);
            }

            if ((ORSDataProvider.GetMenu(id)).MenuType == "MENUITEM")
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "You cannot add a child menu to the selected parent. It must be a MENU or SUBMENU";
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

        public ActionResult AddMenu(wzMenuVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                if (!vm.SubmitForm)
                {
                    return View(vm);
                }
                //check what is to be added. if it is a MENU, then parentID must be 0, 
                //if it is a child, then the parent must not be a MENUITEM
                if (vm.MenuType == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The menu type must be specified";
                    return View(vm);
                }

                if (vm.ItemNumber == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The item number is required";
                    return View(vm);
                }

                if (vm.MenuType == "MENU")
                {
                    vm.ParentMenuID = 0;
                    
                }
                else
                {
                    if ((ORSDataProvider.GetMenu(vm.ParentMenuID)).MenuType == "MENUITEM")
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "You cannot add a child menu to the selected parent. It must be a MENU or SUBMENU";
                        return View(vm);
                    }
                }

                if (vm.MenuType == "MENUITEM")
                {
                    if (vm.FunctID == null || vm.FunctID == 0)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "You must specify a function for a menu of type MENUITEM";
                        return View(vm);
                    }
                    wzFunct fnct = ORSDataProvider.GetFunct((int)vm.FunctID);

                    wzMenu menu = new wzMenu
                    {
                        MenuCode = vm.MenuCode,
                        MenuText = vm.MenuText == null ? ORSDataProvider.GetFunctName((int)vm.FunctID) : vm.MenuText,
                        MenuType = vm.MenuType,
                        ParentMenuID = vm.ParentMenuID,
                        Enabled = vm.Enabled,
                        Visible = vm.Visible,
                        FunctID = vm.FunctID,
                        ItemNumber = vm.ItemNumber,
                        NavigationUrl = vm.NavigationUrl == null ? "/" + fnct.ControllerName + "/" + fnct.ActionName + "/" + fnct.Argument : vm.NavigationUrl,
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"]

                    };
                    db.wzMenus.Add(menu);
                }
                else
                {
                    if (vm.MenuText == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "You must enter menu text for this menu type";
                        return View(vm);
                    }

                    wzMenu menu1 = new wzMenu
                    {
                        MenuCode = vm.MenuCode,
                        MenuText = vm.MenuText,
                        MenuType = vm.MenuType,
                        ParentMenuID = vm.ParentMenuID,
                        Enabled = vm.Enabled,
                        Visible = vm.Visible,
                        ItemNumber = vm.ItemNumber,

                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"]

                    };
                    db.wzMenus.Add(menu1);

                }

                db.SaveChanges();
                //return RedirectToAction("MenuListing");

                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "Successfully added. ";
                if (vm.ParentMenuID == 0)
                {
                    return RedirectToAction("MenuListing");
                }
                else
                {
                    vm.FunctID = 0;
                    vm.ItemNumber = vm.ItemNumber + 1;
                    vm.Visible = false;

                    return View(vm);
                }
                
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "Validation errors found";
            }

            return View(vm);
        }

        //HTTPGET
        [CustomAuthorize("Authorzn_EditMenu")]
        public ActionResult EditMenu(int id)
        {
            wzMenu menu = db.wzMenus.Find(id);
            if (menu == null)
            {
                return HttpNotFound();
            }

            wzMenuVM vm = new wzMenuVM
            {
                MenuID = menu.MenuID,
                MenuCode = menu.MenuCode,
                MenuText = menu.MenuText,
                MenuType = menu.MenuType,
                Enabled = menu.Enabled,
                Visible = menu.Visible,
                ParentMenuID = menu.ParentMenuID,
                FunctID = menu.FunctID,
                NavigationUrl = menu.NavigationUrl,
                ItemNumber = menu.ItemNumber
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.MenuID = id;
            return View(vm);
        }


        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult EditMenu(wzMenuVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                if (!vm.SubmitForm)
                {
                    return View(vm);
                }

                wzMenu menu = db.wzMenus.Find(vm.MenuID);
                if (menu == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The item was not found. Operation aborted";
                    return View(vm);
                }

                menu.MenuText = vm.MenuText;
                menu.FunctID = vm.FunctID;
                menu.Enabled = vm.Enabled;
                menu.Visible = vm.Visible;
                menu.ItemNumber = vm.ItemNumber;
                menu.LastUpdateDate = DateTime.Now;
                menu.LastUpdatedBy = (string)Session["CurrentUser"];

                //menu.MenuType = vm.MenuType;
                //menu.MenuCode = vm.MenuCode;

                db.Entry(menu).State = EntityState.Modified;
                db.SaveChanges();

                return RedirectToAction("MenuListing");

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation aborted";
            }

            return View(vm);
        }

        #endregion Menus

        #region Roles
        [CustomAuthorize("Authorzn_RoleListing")]
        public ActionResult RoleListing()
        {
            var model = from m in db.wzRoles
                        select new wzRoleVM
                        {
                            RoleID = m.RoleID,
                            RoleName = m.RoleName,
                            MenuCode = m.MenuCode,
                            Description = m.Description
                        };

            return View(model.ToList());

        }

        [CustomAuthorize("Authorzn_AddRole")]
        public ActionResult AddRole()
        {
            wzRoleVM vm = new wzRoleVM();

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);
        }

        
        [ValidateAntiForgeryToken]
        [HttpPost]

        public ActionResult AddRole(wzRoleVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                wzRole role = new wzRole
                {
                    RoleName = vm.RoleName,
                    MenuCode = vm.MenuCode,
                    Description = vm.Description,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"]
                };

                db.wzRoles.Add(role);
                db.SaveChanges();

                return RedirectToAction("RoleListing");

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There validation errors!";
            }

            return View(vm);

        }

        [CustomAuthorize("Authorzn_EditRole")]
        public ActionResult EditRole(int id)
        {
            wzRole role = db.wzRoles.Find(id);
            if (role == null)
            {
                return HttpNotFound();
            }

            wzRoleVM vm = new wzRoleVM
            {
                RoleName = role.RoleName,
                MenuCode = role.MenuCode,
                Description = role.Description,
                RoleID = role.RoleID

            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.RoleID = id;

            return View(vm);
        }



        [ValidateAntiForgeryToken]
        [HttpPost]

        public ActionResult EditRole(wzRoleVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {

                wzRole role = db.wzRoles.Find(vm.RoleID);

                if (role == null)
                {
                    ViewBag.ProcessResult = true;
                    ViewBag.ErrorMessage = "";
                    return View(vm);
                }

                role.RoleName = vm.RoleName;
                role.MenuCode = vm.MenuCode;
                role.Description = vm.Description;
                role.LastUpdateDate = DateTime.Now;
                role.LastUpdatedBy = (string)Session["CurrentUser"];


                db.Entry(role).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("RoleListing");
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There validation errors!";
            }

            return View(vm);

        }



        [ValidateInput(false)]
        public ActionResult gvRolePartial()
        {
            var model = db.wzRoles;
            return PartialView("_gvRolePartial", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult gvRolePartialAddNew(ORS.Models.wzRole item)
        {
            var model = db.wzRoles;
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
            return PartialView("_gvRolePartial", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvRolePartialUpdate(ORS.Models.wzRole item)
        {
            var model = db.wzRoles;
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefault(it => it.RoleID == item.RoleID);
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
            return PartialView("_gvRolePartial", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvRolePartialDelete(System.Int32 RoleID)
        {
            var model = db.wzRoles;
            if (RoleID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.RoleID == RoleID);
                    if (item != null)
                        model.Remove(item);
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            return PartialView("_gvRolePartial", model.ToList());
        }

        #endregion Roles

        #region User Roles

        [CustomAuthorize("Authorzn_UserRoles")]
        public ActionResult UserRoles()
        {
            var model = from m in db.wzUserRoles
                        select new wzUserRoleVM
                        {
                            UserID = m.UserID,
                            RoleID = m.RoleID,
                            UserRoleID = m.UserRoleID,
                            InactiveAfter = m.InactiveAfter,
                            StartDate = m.StartDate,
                            Enabled = m.Enabled

                        };

            return View(model.ToList());

        }

        [CustomAuthorize("Authorzn_RoleDetail")]
        public ActionResult RoleDetail(int id)
        {
            wzRole wzrole = db.wzRoles.Find(id);
            if (wzrole == null)
            {
                return HttpNotFound();
            }

            wzRoleVM vm = new wzRoleVM
            {
                RoleID = wzrole.RoleID,
                RoleName = wzrole.RoleName,
                Description = wzrole.Description,
                MenuCode = wzrole.MenuCode
            };

            return View(vm);
        }

        [ValidateInput(false)]
        public ActionResult gvUserPartial(int? id)
        {
            if (id != null)
            {
                var model = from m in db.wzUsers
                            from n in db.wzUserRoles
                            where m.UserID == n.UserID && n.RoleID == id
                            select m;
                return PartialView("_gvUserPartial", model.ToList());
            }
            else
            {
                var model = from m in db.wzUsers
                            from n in db.wzUserRoles
                            where m.UserID == n.UserID && n.RoleID == 0
                            select m;
                return PartialView("_gvUserPartial", model.ToList());
            }
            

            
        }


        [ValidateInput(false)]
        public ActionResult gvUserRolePartial()
        {
            var model = db.wzUserRoles;
            return PartialView("_gvUserRolePartial", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult gvUserRolePartialAddNew(ORS.Models.wzUserRole item)
        {
            var model = db.wzUserRoles;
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
            return PartialView("_gvUserRolePartial", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvUserRolePartialUpdate(ORS.Models.wzUserRole item)
        {
            var model = db.wzUserRoles;
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefault(it => it.UserRoleID == item.UserRoleID);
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
            return PartialView("_gvUserRolePartial", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvUserRolePartialDelete(System.Int32 UserRoleID)
        {
            var model = db.wzUserRoles;
            if (UserRoleID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.UserRoleID == UserRoleID);
                    if (item != null)
                        model.Remove(item);
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            return PartialView("_gvUserRolePartial", model.ToList());
        }

        [CustomAuthorize("Authorzn_AddUserRole")]
        public ActionResult AddUserRole(int? id)
        {
            wzUserRoleVM vm = new wzUserRoleVM
            {
                StartDate = DateTime.Now,
                Enabled = true
            };
            if (id != null)
            {
                vm.UserID = (int)id;
            }
            
            

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);

        }

        [ValidateAntiForgeryToken]
        [HttpPost]

        public ActionResult AddUserRole(wzUserRoleVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                wzUserRole role = new wzUserRole
                {
                    UserID = vm.UserID,
                    RoleID = vm.RoleID,
                    StartDate = vm.StartDate,
                    InactiveAfter = vm.InactiveAfter,
                    Enabled = vm.Enabled,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"]
                };

                db.wzUserRoles.Add(role);
                db.SaveChanges();
                return RedirectToAction("UserRoles");
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);
        }

        [CustomAuthorize("Authorzn_EditUserRole")]
        public ActionResult EditUserRole(int id)
        {
            wzUserRole role = db.wzUserRoles.Find(id);
            if (role == null)
            {
                return HttpNotFound();
            }

            wzUserRoleVM vm = new wzUserRoleVM
            {
                UserRoleID = role.UserRoleID,
                UserID = role.UserID,
                RoleID = role.RoleID,
                StartDate = role.StartDate,
                InactiveAfter = role.InactiveAfter,
                Enabled = role.Enabled
            };


            ViewBag.UserRoleID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);

        }

        [ValidateAntiForgeryToken]
        [HttpPost]

        public ActionResult EditUserRole(wzUserRoleVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                wzUserRole role = db.wzUserRoles.Find(vm.UserRoleID);
                if (role == null)
                {
                    return HttpNotFound();
                }

                if (vm.InactiveAfter != null)
                {
                    if (vm.InactiveAfter <= DateTime.Now)
                    {
                        vm.Enabled = false;
                    }
                    
                }

                role.UserID = vm.UserID;
                role.RoleID = vm.RoleID;
                role.StartDate = vm.StartDate;
                role.InactiveAfter = vm.InactiveAfter;
                role.Enabled = vm.Enabled;
                role.LastUpdateDate = DateTime.Now;
                role.LastUpdatedBy = (string)Session["CurrentUser"];


                db.Entry(role).State = EntityState.Modified;
                db.SaveChanges();

                return RedirectToAction("UserRoles");

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);
        }

        #endregion User Roles


        #region Selecting Roles

        
        public ActionResult SelectRoles(int id)
        {
            wzUser user = db.wzUsers.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }


            //AppnSearchVM vm = (AppnSearchVM)Session["SelectCriteria"];
            SelectRolesVM vm = new SelectRolesVM
            {
                UserID = id,
                FullName = user.FirstName + " " + user.Surname,
                UserName = user.UserName,
                StartDate = DateTime.Today,
                Enabled = true
            };
            Session["AssignUser"] = id;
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

        public ActionResult SelectRoles(SelectRolesVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            GridViewSelectAllCheckBoxMode selectAllMode = GridViewSelectAllCheckBoxMode.AllPages;
            ViewBag.SelectAllCheckBoxMode = selectAllMode;

            if (ModelState.IsValid)
            {

                //search in applications first
                if (vm.UserID == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The user is required";
                    return View(vm);
                }

                if (!vm.ConfirmAction)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please confirm action?";
                    return View(vm);
                }


                if (vm.SelectedRoles == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "There were no selected roles to assign. ";
                    return View(vm);
                }

                //process the selected items
                //string l = vm.SelectedAppnID;  //get the string of selected items
                var selectedRoles = vm.SelectedRoles.Split(',');  //split it into a string array
                                                                  //listCommon = CreateList(vm.SelectedAppnID,  ',' );
                for (int i = 0; i < selectedRoles.Count(); i++)
                {
                    var roleID = Convert.ToInt32(selectedRoles[i]);

                    wzUserRole role = new wzUserRole
                    {
                        UserID = vm.UserID,
                        RoleID = roleID,
                        StartDate = vm.StartDate,
                        InactiveAfter = vm.InactiveAfter,
                        Enabled = vm.Enabled,
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"]
                    };

                    db.wzUserRoles.Add(role);
                    db.SaveChanges();
                }

                return RedirectToAction("Users", "Account");
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }
            //set page selection mode

            return View(vm);
        }


        [ValidateInput(false)]
        public ActionResult gvSelectRolePartial(GridViewSelectAllCheckBoxMode selectAllMode = GridViewSelectAllCheckBoxMode.Page)
        {
            List<int> lstAll = new List<int>();            
            List<int> lst = new List<int>();
            List<int> lstException = new List<int>();

            int userID = (int)Session["AssignUser"];

            //Session["SelectedList"] = selectedAllIDs;
            ViewBag.SelectAllCheckBoxMode = selectAllMode;

            var roles = (from m in db.wzRoles
                        select m).ToList();
            for (int i = 0; i < roles.Count(); i++)  //create a list of all roles
            {
                lstAll.Add(roles[i].RoleID);
            }

                var userRoles = (from w in db.wzUserRoles
                            where w.UserID == userID
                            select w).ToList();
            for (int i = 0; i < userRoles.Count(); i++)  //create a list of existing user roles
            {
                lst.Add(userRoles[i].RoleID);
            }

            lstException = lstAll.Except(lst).ToList();  //remove the assigned roles

            var    model = from m in db.wzRoles
                        from n in lstException
                        where m.RoleID == n
                        select m;

            return PartialView("_gvSelectRolePartial", model.ToList());
        }

        #endregion Selecting Roles
    }
}