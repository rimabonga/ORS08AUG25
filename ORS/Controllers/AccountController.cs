using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Security;
using ORS.Models;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using System.Configuration;
using System.Net;
using System.Data.Entity;
using System.Data.Entity.Validation;
using Microsoft.AspNet.Identity.EntityFramework;
using ORS.Attributes;
using DevExpress.Web;
using DevExpress.Web.Mvc;
using System.IO;
using System.Web.UI;
using Serilog;

namespace ORS.Controllers
{


    public class AccountController : Controller
    {

        ApplicationSignInManager _signInManager;
        public ApplicationSignInManager SignInManager
        {
            get
            {
                if (_signInManager == null)
                {
                    _signInManager = HttpContext.GetOwinContext().Get<ApplicationSignInManager>();

                }
                return _signInManager;
            }
        }

        ApplicationUserManager _userManager;
        public ApplicationUserManager UserManager
        {
            get
            {
                if (_userManager == null)
                {
                    _userManager = HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
                }
                return _userManager;
            }
        }

        //user management section
        private BORDBEntities db = new BORDBEntities();


        #region Authentication
        //
        // GET: /Account/Login
        [AllowAnonymous]
        public ActionResult Login()
        {
            UpdatePasswords();
            UpdateLogins();
            return View();
        }

        //
        // POST: /Account/Login

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginModel model, string returnUrl)
        {
            string message = "Invalid username or password. Please try again or ask the System Administrator for help. ";
            int userID = 0;

            if (Session["LoginAttempts"] == null)
            {
                Session["LoginAttempts"] = 0;
            }
            TempData["ReturnUrl"] = returnUrl;
            Session["IsInternalUser"] = false;


            if (ModelState.IsValid)
            {
                // This doesn't count login failures towards account lockout
                // To enable password failures to trigger account lockout, change to shouldLockout: true
                // find user by username first
                var user = new ApplicationUser();

                if (model.UserName.IndexOf('@') > 0) //if username is an email
                {
                    user = await UserManager.FindByEmailAsync(model.UserName);
                }
                else
                {
                    user = await UserManager.FindByNameAsync(model.UserName);
                }

                //check if email has been verified
                /*
                 * this will be enabled when the email functionality is working
                bool emailConfirm = await UserManager.IsEmailConfirmedAsync(user.Id);
                if (!emailConfirm)
                {
                    ViewBag.ErrorMessage = "Please verify your email before you can log on!";
                    return RedirectToAction("VerifyEmail");
                }
                */

                if (user != null)
                {

                    var validCredentials = await UserManager.FindAsync(model.UserName, model.Password);

                    // When a user is lockedout, this check is done to ensure that even if the credentials are valid
                    // the user can not login until the lockout duration has passed
                    if (await UserManager.IsLockedOutAsync(user.Id))
                    {
                        message = "Your account has been locked due to multiple failed login attempts. See system administrator for help";


                        //get the user ID. for a public user account, userID = 0
                        userID = SecurityDataProvider.GetUserID(model.UserName);

                        //update the UserPassword table
                        //lock passwords
                        LockPassword(userID);

                        //log the event
                        SecurityDataProvider.CreateAuditLog((int)AuditEventType.LOGIN, message, "Login", user.UserName, 0, userID);

                    }
                    // if user is subject to lockouts and the credentials are invalid
                    // record the failure and check if user is lockedout and display message, otherwise, 
                    // display the number of attempts remaining before lockout
                    else if (await UserManager.GetLockoutEnabledAsync(user.Id) && validCredentials == null)
                    {
                        // Record the failure which also may cause the user to be locked out
                        await UserManager.AccessFailedAsync(user.Id);

                        if (await UserManager.IsLockedOutAsync(user.Id))
                        {

                            userID = SecurityDataProvider.GetUserID(user.UserName);
                            //update the UserPassword table
                            //lock passwords
                            LockUserPassword(userID);


                        }
                        else
                        {
                            int accessFailedCount = await UserManager.GetAccessFailedCountAsync(user.Id);

                            message = string.Format(
                               "Login Failure: Invalid credentials. Please try again or see the system administrator for help.");

                            //log the event
                            SecurityDataProvider.CreateAuditLog((int)AuditEventType.LOGINFAILURE, message, "Login", user.UserName);

                        }

                        ModelState.AddModelError("", message);
                    }
                    else if (validCredentials == null)
                    {
                        message = "Login Failure: Invalid credentials. Please try again or see the system administrator for help";
                        ModelState.AddModelError("", message);
                        //log the event
                        SecurityDataProvider.CreateAuditLog((int)AuditEventType.LOGINFAILURE, message, "Login", user.UserName);
                    }
                    else //good login
                    {

                        message = "Login Success";

                        //are concurrent logins allowed
                        if (!SecurityDataProvider.AllowConcurrentLogins())
                        {
                            //check if there if there is an existing session
                            if (SecurityDataProvider.UserLoginExists(user.UserName))
                            {
                                //message = "You are already logged in another live session. Please log out of the other session first to continue!";
                                //ViewBag.ErrorMessage = message;
                                //return View(model);
                                SecurityDataProvider.DeactivateLogin(user.UserName);
                            }
                        }

                        Log.Information("Attempted log in by {User} at {Time}", user.UserName, DateTime.Now);
                        userID = SecurityDataProvider.GetUserID(user.UserName);
                        //get the user's email. 
                        string userEmail = await UserManager.GetEmailAsync(user.Id);
                        Session["CurrentEmail"] = userEmail;
                        //check if this is an internal user or external
                        bool isInternalUser = SecurityDataProvider.GetOrgEmailDomain() == SecurityDataProvider.GetEmailDomain(userEmail) || SecurityDataProvider.IsUserExist(user.UserName);
                        Session["IsInternalUser"] = isInternalUser;
                        Session["IsAdmin"] = false; //used to check and ensure an internal user exists
                        bool isAdmin = (bool)Session["IsAdmin"];
                        Session["CurrentUser"] = user.UserName;

                        //check account status
                        if (await CheckAccountStatus(userID))
                        {
                            if (!(await UserManager.IsLockedOutAsync(user.Id)))
                            {
                                //first turn on lockout functionality
                                await UserManager.SetLockoutEnabledAsync(user.Id, true);
                                await UserManager.SetLockoutEndDateAsync(user.Id, DateTimeOffset.UtcNow.AddDays(18250));
                            }
                            //the account has been disabled
                            message = "Account has been disabled. See system administrator for help";
                            SecurityDataProvider.CreateAuditLog((int)AuditEventType.LOGINFAILURE, message, "Login", user.UserName);
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = message;
                            return View(model);
                        }

                        //perform more checks
                        if (isInternalUser)
                        {
                            Session["CurrentUserID"] = ORSDataProvider.GetUserID(user.UserName);
                            if (SecurityDataProvider.IsUserExist(user.UserName))
                            {
                                Session["IsAdmin"] = true;
                                isAdmin = (bool)Session["IsAdmin"];

                                //does the password log exist. if not create it
                                if (!SecurityDataProvider.IsPasswordLogExist(model.UserName))
                                {
                                    var msg2 = LogResetPassword(user); //log the password
                                    if (msg2.Length > 0)
                                    {
                                        ModelState.AddModelError("Save Error", msg2);
                                    }
                                }

                                //check if the password has expired.
                                if (SecurityDataProvider.IsPasswordExpired(model.UserName))
                                {
                                    TempData["PasswordExpiryMessage"] = "Your password has expired.  Please change it!";
                                    return RedirectToAction("ExpiredPassword");
                                }

                                if (SecurityDataProvider.ShowPasswordExpiryWarning(model.UserName))
                                {
                                    TempData["PasswordExpiryDays"] = SecurityDataProvider.GetPwdExpiryDays(model.UserName);
                                    return RedirectToAction("PwdExpiryWarning");
                                }
                            }
                            else
                            {
                                message = "User account not correctly setup! See System Administrator for assistance.";
                                SecurityDataProvider.CreateAuditLog((int)AuditEventType.LOGINFAILURE, message, "Login", user.UserName);
                                ViewBag.ProcessResult = false;
                                ViewBag.ErrorMessage = message;
                                return View(model);
                            }
                        }



                        //clear login attempts counter
                        Session["LoginAttempts"] = 0;

                        bool isPersistent = model.RememberMe.HasValue ? model.RememberMe.Value : false;
                        //await SignInManager.SignInAsync(user, model.RememberMe);

                        //check if the user is already signed in


                        await SignInManager.SignInAsync(user, isPersistent, false);

                        //get the session ID
                        Session["SessionID"] = System.Web.HttpContext.Current.Session.SessionID;

                        //create a login
                        Session["LoginID"] = SecurityDataProvider.CreateLogin(user.UserName, (string)Session["SessionID"]);

                        //store the currently logged in user in a Session
                        Session["CurrentUser"] = user.UserName;
                        Session["CurrentUserId"] = User.Identity.GetUserId();
                        Session["CurrentUserRoles"] = ORSDataProvider.GetUserRoles(user.UserName);

                        // When token is verified correctly, clear the access failed count used for lockout
                        await UserManager.ResetAccessFailedCountAsync(user.Id);

                        //after signin then move to selecting a role
                        if (isInternalUser && isAdmin)  //if it is an internal user then determine the role
                        {
                            if (ORSDataProvider.GetRoleCount(model.UserName) > 1)
                            {
                                //log the event
                                SecurityDataProvider.CreateAuditLog((int)AuditEventType.LOGIN, message, "Login", user.UserName, ORSDataProvider.GetRoleID(user.UserName), userID);
                                return RedirectToAction("SelectRole");
                            }
                            else if (ORSDataProvider.GetRoleCount(model.UserName) == 1)
                            {

                                Session["RoleID"] = ORSDataProvider.GetRoleID(model.UserName);
                                //log the event
                                SecurityDataProvider.CreateAuditLog((int)AuditEventType.LOGIN, message, "Login", user.UserName, (int)Session["RoleID"], userID);
                                return RedirectToLocal(returnUrl);
                            }
                            else
                            {
                                message = "There are no assigned roles! See System Administrator for help.";
                                SecurityDataProvider.CreateAuditLog((int)AuditEventType.LOGINFAILURE, message, "Login", user.UserName);
                                ViewBag.ProcessResult = false;
                                ViewBag.ErrorMessage = message;
                                return View(model);

                            }
                        }
                        else //if not an internal user then assign the candidate role
                        {
                            Session["RoleID"] = ORSDataProvider.GetCandidateRoleID();
                            SecurityDataProvider.CreateAuditLog((int)AuditEventType.LOGIN, message, "Login", user.UserName, (int)Session["RoleID"]);
                            return RedirectToLocal(returnUrl);
                        }


                        //return RedirectToLocal(returnUrl);
                    }
                }
                else
                {
                    //log the attempted login
                    SecurityDataProvider.CreateAuditLog((int)AuditEventType.LOGINFAILURE, "Login failure", "Login", model.UserName);
                }
            }

            // If we got this far, something failed, redisplay form
            var intLoginCount = (int)Session["LoginAttempts"];
            intLoginCount++;
            Session["LoginAttempts"] = intLoginCount;
            ViewBag.ErrorMessage = message + intLoginCount.ToString() + " failed login attempts.";


            return View(model);
        }

        public ActionResult SelectRole()
        {
            string userName = (string)Session["CurrentUser"];
            if (userName == null) //if there is no user, then redirect to login
            {
                return RedirectToAction("Login");
            }

            SelectRoleVM vm = new SelectRoleVM
            {
                UserName = userName

            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);

        }

        [ValidateAntiForgeryToken]
        [HttpPost]

        public ActionResult SelectRole(SelectRoleVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                if (vm.RoleID == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please select a role to continue";
                    return View(vm);
                }

                Session["RoleID"] = vm.RoleID;
                //log the event
                SecurityDataProvider.CreateAuditLog((int)AuditEventType.LOGIN, "Role selection", "Login", vm.UserName, (int)Session["RoleID"], SecurityDataProvider.GetUserID(vm.UserName));
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
                Log.Information("There were model validation errors in the SelectRoleVM");

            }

            return View(vm);
        }

        //GET: /Account/PwdExpiryWarning
        public ActionResult PwdExpiryWarning()
        {
            ViewBag.ReturnUrl = TempData["ReturnUrl"];
            ViewBag.PasswordExpiryDays = TempData["PasswordExpiryDays"];

            PasswordExpiryWarningModel pwdExpiryVM = new PasswordExpiryWarningModel() { ShouldChangePassword = true, ReturnPath = (string)TempData["ReturnUrl"] };
            return View(pwdExpiryVM);
            //return View();
        }

        //POST: /Account/PwdExpiryWarning
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PwdExpiryWarning(PasswordExpiryWarningModel pwd)
        {
            if (ModelState.IsValid)
            {
                if (pwd.ShouldChangePassword)
                {
                    return RedirectToAction("ExpiredPassword");
                }
                else
                {
                    return RedirectToLocal(pwd.ReturnPath);
                }
            }
            return View();


        }


        public ActionResult NotAuthorized()
        {
            //return an error
            /*
            ErrorVM e = new ErrorVM
            {

                ErrorMessage = "You don't have sufficient permission to the selected action! Seek help from System Administor",
                LinkText1 = "Home",
                ActionName1 = "Index",
                ControllerName1 = "Home",
                ObjectRouteValues1 = new { },
                LinkText2 = "Login",
                ActionName2 = "Login",
                ControllerName2 = "Account",
                ObjectRouteValues2 = new { },
                Prompt = "The operation is aborted",
                Title = "Permission Error",
                ErrorID = 1

            };
            TempData["ErrorObject"] = e;
            return RedirectToAction("ShowError", "Error", new { });
            */

            return View();
        }

        //
        // GET: /Account/LogOff

        public ActionResult LogOff()
        {
            if (Session["CurrentUser"] == null)
            {
                Session["CurrentUser"] = User.Identity.Name;
            }
            if (Session["CurrentUser"] != null)
            {
                string userName = (string)Session["CurrentUser"];
                //int roleID = (int)Session["RoleID"];
                int userID = SecurityDataProvider.GetUserID(userName);
                //log the event
                SecurityDataProvider.CreateAuditLog((int)AuditEventType.LOGOFF, "Log out", "Logoff", userName, userID);

                //remove session
                string sessionID = System.Web.HttpContext.Current.Session.SessionID;
                if (System.Web.HttpContext.Current.Session["LoginID"] != null)
                {
                    int loginID = (int)System.Web.HttpContext.Current.Session["LoginID"];
                    SecurityDataProvider.RemoveLogin(userName, sessionID, loginID);
                }

            }
            else
            {
                SecurityDataProvider.CreateAuditLog((int)AuditEventType.LOGOFF, "Log out after session timeout", "Logoff", "Unknown");
            }



            AuthenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);

            ViewBag.IsAuthenticated = false;
            Session["CurrentUser"] = null;
            Session["RoleID"] = 0;

            Session["CurrentUserId"] = 0;
            Session["CurrentUserRoles"] = null;
            Session["CurrentEmail"] = null;
            Session["IsInternalUser"] = null;

            Session["Shortlist"] = null;
            Session["Shortlisted"] = null;
            Session["Schedulelist"] = null;
            Session["Applicantlist"] = null;
            Session["SelectedList"] = null;
            Session["SelectCriteria"] = null;



            return Redirect("/");
        }

        //
        // GET: /Account/Register

        [AllowAnonymous]
        public ActionResult Register()
        {
            ViewBag.IsRegistered = false;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View();
        }

        //
        // POST: /Account/Register

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Register(RegisterModel model)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.IsRegistered = false;
            if (ModelState.IsValid)
            {
                // Attempt to register the user
                var user = new ApplicationUser { UserName = model.Email, Email = model.Email };
                var result = await UserManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {

                    //log the event
                    SecurityDataProvider.CreateAuditLog((int)AuditEventType.REGISTER, "Registered", "Register", user.UserName);


                    ViewBag.ProcessResult = true;
                    ViewBag.ErrorMessage = "Sucessfully registered!";
                    ViewBag.IsRegistered = true;

                    //return RedirectToAction("Login");

                    //await SignInManager.SignInAsync(user, isPersistent:false, rememberBrowser:false);

                    // For more information on how to enable account confirmation and password reset please visit http://go.microsoft.com/fwlink/?LinkID=320771

                    // Send an email with this link
                    ///string code = await UserManager.GenerateEmailConfirmationTokenAsync(user.Id);
                    ///var callbackUrl = Url.Action("ConfirmEmail", "Account", new { userId = user.Id, code = code }, protocol: Request.Url.Scheme);
                    //*await UserManager.SendEmailAsync(user.Id, "Confirm your account", "Please confirm your account by clicking <a href=\"" + callbackUrl + "\">here</a>");


                    ///await UserManager.SendEmailAsync(user.Id, "Confirm your account", "TYPE:RESETMSG1:Please confirm your account by clicking the following link HREF: <a href=" + @"\" + callbackUrl + @"\" + ">Confirm email Link</a>MSG2:Or copy and paste the link in your browser URL:" + callbackUrl);

                    //return Redirect("/");
                }
                else
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = result.Errors.First();
                }

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        public ActionResult OverrideDuplicateRegistration(int? id)
        {

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (id == null)
            {
                OverrideVM model = new OverrideVM
                {
                    OverrideID = 0,
                    AllowDuplicate = false
                };
                return View(model);
            }
            else
            {
                DuplicateProfileOverride ov = db.DuplicateProfileOverrides.Find((int)id);
                if (ov == null)
                {
                    return HttpNotFound();
                }

                OverrideVM model = new OverrideVM
                {
                    OverrideID = ov.OverrideID,
                    Email = ov.Email,
                    AllowDuplicate = ov.AllowDuplicate,
                    Reason = ov.Reason
                };
                return View(model);
            }


        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult OverrideDuplicateRegistration(OverrideVM model)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                if (model.Email == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Email is required";
                    return View(model);
                }

                if (model.OverrideID == 0)
                {
                    DuplicateProfileOverride ov = new DuplicateProfileOverride
                    {
                        Email = model.Email,
                        AllowDuplicate = model.AllowDuplicate,
                        Reason = model.Reason,
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"]
                    };

                    db.DuplicateProfileOverrides.Add(ov);
                }
                else
                {
                    DuplicateProfileOverride ov = db.DuplicateProfileOverrides.Find(model.OverrideID);
                    if (ov != null)
                    {
                        ov.AllowDuplicate = model.AllowDuplicate;
                        ov.Reason = model.Reason;
                        ov.LastUpdateDate = DateTime.Now;
                        ov.LastUpdatedBy = (string)Session["CurrentUser"];

                        db.Entry(ov).State = EntityState.Modified;
                    }
                }

                try
                {
                    db.SaveChanges();
                    //log the event
                    SecurityDataProvider.CreateAuditLog((int)AuditEventType.UPDATE, "Updated", "OverrideDuplicateRegistration", (string)Session["CurrentUser"]);

                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Failed to save changes. Error: " + e.Message;
                }


            }

            return View(model);
        }


        [ValidateInput(false)]
        public ActionResult gvOverridePartial()
        {
            var model = db.DuplicateProfileOverrides;

            return PartialView("_gvOverridePartial", model.ToList());
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult gvOverridePartialDelete(System.Int32 OverrideID)
        {
            var model = db.DuplicateProfileOverrides;
            //int planID = 0;

            if (OverrideID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.OverrideID == OverrideID);
                    if (item != null)
                    {
                        //planID = item.PlanID;
                        model.Remove(item);
                    }

                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }



            return PartialView("_gvOverridePartial", model.ToList());
        }



        [AllowAnonymous]
        public ActionResult VerifyEmail()
        {
            ViewBag.ProcessResult = false;
            ViewBag.ErrorMessage = "Your email is not yet verified. Please enter username and email and click Resend Link to resend the email verification link. Verify your email and then login";
            return View();
        }

        //
        // POST: /Account/Register

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> VerifyEmail(RegisterModel model)
        {

            if (ModelState.IsValid)
            {
                // Attempt to register the user
                var user = new ApplicationUser();

                if (model.UserName.IndexOf('@') > 0) //if username is an email
                {
                    user = await UserManager.FindByEmailAsync(model.UserName);
                }
                else
                {
                    user = await UserManager.FindByNameAsync(model.UserName);
                }

                if (user != null)
                {


                    // For more information on how to enable account confirmation and password reset please visit http://go.microsoft.com/fwlink/?LinkID=320771
                    // Send an email with this link
                    string code = await UserManager.GenerateEmailConfirmationTokenAsync(user.Id);
                    var callbackUrl = Url.Action("ConfirmEmail", "Account", new { userId = user.Id, code = code }, protocol: Request.Url.Scheme);
                    //await UserManager.SendEmailAsync(user.Id, "Confirm your account", "Please confirm your account by clicking <a href=\"" + callbackUrl + "\">here</a>");


                    await UserManager.SendEmailAsync(user.Id, "Confirm your account", "TYPE:RESETMSG1:Please confirm your account by clicking the following link HREF: <a href=" + @"\" + callbackUrl + @"\" + ">Confirm email Link</a>MSG2:Or copy and paste the link in your browser URL:" + callbackUrl);
                    ViewBag.ProcessResult = true;
                    ViewBag.ErrorMessage = "An email containing the verification link has been sent to your registered email. Open the email and click on the link to verify your email. Then proceed to login";
                    //return Redirect("/");
                }
                else
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Username not found!";
                }

            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }


        //
        // GET: /Account/ChangePassword

        public ActionResult ChangePassword()
        {

            ViewBag.PasswordExpiryMessage = TempData["PasswordExpiryMessage"];
            ViewBag.CurrentUser = GetCurrentUser();

            return View();
        }

        //
        // POST: /Account/ChangePassword
        //On password change, create a log for the new password

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ChangePassword(ChangePasswordModel model, string returnUrl)
        {
            bool isInternalUser = (bool)Session["IsInternalUser"];

            if (ModelState.IsValid)
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }


                if (isInternalUser) //if this is an internal user, validate the password according to security policies
                {
                    var user = await UserManager.FindByIdAsync(User.Identity.GetUserId());
                    //validate the password
                    if (!SecurityDataProvider.ValidatePwd(user.UserName, model.NewPassword))
                    {
                        ModelState.AddModelError("NewPassword", "Invalid password!");
                        return View(model);
                    }
                }

                var result = await UserManager.ChangePasswordAsync(User.Identity.GetUserId(), model.OldPassword, model.NewPassword); //change password
                if (result.Succeeded)
                {
                    var user = await UserManager.FindByIdAsync(User.Identity.GetUserId());
                    if (user != null)
                    {
                        await SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);

                        if (isInternalUser)
                        {
                            int userID = SecurityDataProvider.GetUserID(user.UserName);
                            DeactivatePreviousPasswords(userID);
                            var msg = LogExpiredPasswordChange(user);
                            if (msg.Length > 0) //if we failed to create a log then revert everything
                            {
                                await UserManager.ChangePasswordAsync(user.Id, model.NewPassword, model.OldPassword); //change password
                                ViewBag.ErrorMessage = "A log for the new password could not be created. Operation was aborted! See System Administrator for assistance";
                                return View(model);
                            }
                        }

                    }

                    //log the event
                    SecurityDataProvider.CreateAuditLog((int)AuditEventType.INSERT, $"{user.UserName} password changed", "ChangePassword", (string)Session["CurrentUser"]);

                    return RedirectToAction("Login");
                }
                else
                {
                    ViewBag.ErrorMessage = result.Errors.First();
                    return View(model);
                }

            }
            else
            {
                ViewBag.ErrorMessage = "There model validation errors. Operation aborted.";
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }


        public ActionResult ExpiredPassword()
        {

            ViewBag.PasswordExpiryMessage = TempData["PasswordExpiryMessage"];

            return View();
        }

        //
        // POST: /Account/ChangePassword
        //On password change, create a log for the new password

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ExpiredPassword(ChangePasswordModel model, string returnUrl)
        {
            bool isInternalUser = (bool)Session["IsInternalUser"];
            string userName = (string)Session["CurrentUser"];

            if (ModelState.IsValid)
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }


                if (isInternalUser) //if this is an internal user, validate the password according to security policies
                {
                    //validate the password
                    if (!SecurityDataProvider.ValidatePwd(userName, model.NewPassword))
                    {
                        ModelState.AddModelError("NewPassword", "Invalid password!");
                        return View(model);
                    }
                }

                //get the user
                var user = await UserManager.FindByNameAsync(userName);
                if (user != null)
                {
                    var result = await UserManager.ChangePasswordAsync(user.Id, model.OldPassword, model.NewPassword); //change password
                    if (result.Succeeded)
                    {
                        //get the user again to get the new password hash
                        user = await UserManager.FindByNameAsync(userName);

                        if (isInternalUser)
                        {
                            int userID = SecurityDataProvider.GetUserID(user.UserName);
                            DeactivatePreviousPasswords(userID);

                            //create a log for the new password
                            var msg = LogExpiredPasswordChange(user);
                            if (msg.Length > 0) //if we failed to create a log then revert everything
                            {
                                await UserManager.ChangePasswordAsync(user.Id, model.NewPassword, model.OldPassword); //change password
                                ViewBag.ErrorMessage = "A log for the new password could not be created. Operation was aborted! See System Administrator for assistance";
                                return View(model);
                            }

                        }

                        //log the event
                        SecurityDataProvider.CreateAuditLog((int)AuditEventType.INSERT, $"{user.UserName} password changed", "ExpiredPassword", (string)Session["CurrentUser"]);

                        //sign the user
                        //await SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
                        return RedirectToAction("Login");
                    }
                    ViewBag.ErrorMessage = result.Errors.First();
                }
                else
                {
                    ViewBag.ErrorMessage = "Oops! Something happened. The user could not be found.";
                }



                return View(model);

            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }
        //
        // GET: /Account/ChangePasswordSuccess

        public ActionResult ChangePasswordSuccess()
        {
            return View();
        }

        //GET: /Account/BackgroundProcesses
        public async Task<ActionResult> BackgroundProcesses()
        {
            //get current user
            string curUserName;

            if (User.Identity.GetUserId() == null)
            {
                curUserName = "system";
            }
            else
            {
                var curUser = await UserManager.FindByIdAsync(User.Identity.GetUserId());
                if (curUser != null)
                {
                    curUserName = curUser.UserName;
                }
                else
                {
                    curUserName = "system";
                }
            }

            //do all background processes here
            //add all users in the Users table to the AspNetUsers table
            var model = from m in db.wzUsers
                        select m;
            foreach (var item in model)
            {
                //check if the user exists already
                var user = await UserManager.FindByNameAsync(item.UserName);
                if (user == null) //if does not exist, then create
                {
                    var apuser = new ApplicationUser { UserName = item.UserName, Email = item.EmailAddress };
                    var result = await UserManager.CreateAsync(apuser, "Welcome!23");

                    if (result.Succeeded) //if succeeded then add to User role
                    {

                        //add the user to the default User role
                        apuser = await UserManager.FindByNameAsync(item.UserName);  // this returns the just created user
                        var result1 = await UserManager.AddToRoleAsync(apuser.Id, "User");


                    }

                }
            }
            //add all users to the User role


            //return RedirectToAction("Index");
            return View();
        }


        //
        // GET: /Account/SendCode
        [AllowAnonymous]
        public async Task<ActionResult> SendCode(string returnUrl, bool rememberMe)
        {
            var userId = await SignInManager.GetVerifiedUserIdAsync();
            if (userId == null)
            {
                return View("Error");
            }
            var userFactors = await UserManager.GetValidTwoFactorProvidersAsync(userId);
            var factorOptions = userFactors.Select(purpose => new SelectListItem { Text = purpose, Value = purpose }).ToList();
            return View(new SendCodeViewModel { Providers = factorOptions, ReturnUrl = returnUrl, RememberMe = rememberMe });
        }

        //
        // POST: /Account/SendCode
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SendCode(SendCodeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            // Generate the token and send it
            if (!await SignInManager.SendTwoFactorCodeAsync(model.SelectedProvider))
            {
                return View("Error");
            }
            return RedirectToAction("VerifyCode", new { Provider = model.SelectedProvider, ReturnUrl = model.ReturnUrl, RememberMe = model.RememberMe });
        }

        //
        // GET: /Account/VerifyCode
        [AllowAnonymous]
        public async Task<ActionResult> VerifyCode(string provider, string returnUrl, bool rememberMe)
        {
            // Require that the user has already logged in via username/password or external login
            if (!await SignInManager.HasBeenVerifiedAsync())
            {
                return View("Error");
            }
            return View(new VerifyCodeViewModel { Provider = provider, ReturnUrl = returnUrl, RememberMe = rememberMe });
        }

        //
        // POST: /Account/VerifyCode
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> VerifyCode(VerifyCodeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // The following code protects for brute force attacks against the two factor codes. 
            // If a user enters incorrect codes for a specified amount of time then the user account 
            // will be locked out for a specified amount of time. 
            // You can configure the account lockout settings in IdentityConfig
            var result = await SignInManager.TwoFactorSignInAsync(model.Provider, model.Code, isPersistent: model.RememberMe, rememberBrowser: model.RememberBrowser);
            switch (result)
            {
                case SignInStatus.Success:
                    return RedirectToLocal(model.ReturnUrl);
                case SignInStatus.LockedOut:
                    return View("Lockout");
                case SignInStatus.Failure:
                default:
                    ModelState.AddModelError("Code", "Invalid code.");
                    return View(model);
            }
        }

        //
        // GET: /Account/ForgotPassword
        [AllowAnonymous]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        //
        // POST: /Account/ForgotPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.Email != null)  //if email is given
                {
                    var user = await UserManager.FindByEmailAsync(model.Email);
                    if (user == null)
                    {
                        //|| !(await UserManager.IsEmailConfirmedAsync(user.Id))
                        //ModelState.AddModelError("Email", "The user either does not exist"); //fail silently
                        return View(model);
                    }

                    //check if internal user and password reset is enabled. if password reset is not enabled for internal users, then they must call System Admin to reset their passwords
                    bool isInternalUser = (bool)Session["IsInternalUser"];
                    if (isInternalUser)
                    {
                        if (!SecurityDataProvider.AllowPwdChange())
                        {

                            ModelState.AddModelError("Email", "The password violates the security policy on user password resets! See System Admin for help"); //fail silently
                            return View(model);
                        }
                    }
                    /*
                    if (!(await UserManager.IsEmailConfirmedAsync(user.Id)))
                    {
                        ModelState.AddModelError("Email", "The user is not confirmed");
                        return View(model);
                    }
                    */

                    // For more information on how to enable account confirmation and password reset please visit http://go.microsoft.com/fwlink/?LinkID=320771
                    // Send an email with this link
                    var code = await UserManager.GeneratePasswordResetTokenAsync(user.Id);
                    var callbackUrl = Url.Action("ResetPassword", "Account", new { UserId = user.Id, code }, protocol: Request.Url.Scheme);
                    await UserManager.SendEmailAsync(user.Id, "Reset Password", "TYPE:RESETMSG1:Please reset your password by clicking the following link HREF: <a href=" + @"\" + callbackUrl + @"\" + ">Reset Password Link</a>MSG2:Or copy and paste the link in your browser URL:" + callbackUrl);


                }
                /*
                else if(model.UserName != null)  //if login name is given
                {
                    var user = await UserManager.FindByNameAsync(model.UserName);
                    if (user == null)
                    {
                        //ModelState.AddModelError("UserName", "The user either does not exist"); //fail silently
                        return View(model);
                    }
                    // For more information on how to enable account confirmation and password reset please visit http://go.microsoft.com/fwlink/?LinkID=320771
                    // Send an email with this link
                    var code = await UserManager.GeneratePasswordResetTokenAsync(user.Id);
                    var callbackUrl = Url.Action("ResetPassword", "Account", new { UserId = user.Id, code }, protocol: Request.Url.Scheme);
                    await UserManager.SendEmailAsync(user.Id, "Reset Password", "TYPE:RESETMSG1:Please reset your password by clicking the following link HREF: <a href=" + @"\" + callbackUrl + @"\" + ">Reset Password Link</a>MSG2:Or copy and paste the link in your browser URL:" + callbackUrl);

                }
                */


                return RedirectToAction("ForgotPasswordConfirmation", "Account");
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        public async Task<ActionResult> SendNotifications(NotificationVM vm)
        {
            if ((bool)SecurityDataProvider.EmailOn())
            {
                string email = vm.Email;
                var user = await UserManager.FindByEmailAsync(email);
                string messageBody = String.Format("TYPE:NOTIFYMSG1:{0}HREF:<a href=#></a>MSG2:{1}URL:{2}", vm.MessageType, vm.Message, vm.Url);
                //"TYPE:RESETMSG1:Please reset your password by clicking the following link HREF: <a href=" + @"\" + callbackUrl + @"\" + ">Reset Password Link</a>MSG2:Or copy and paste the link in your browser URL:" + callbackUrl
                await UserManager.SendEmailAsync(user.Id, vm.Subject, messageBody);

            }
            return RedirectToAction("Index", "Home");
        }

        //
        // GET: /Account/ForgotPasswordConfirmation
        [AllowAnonymous]
        public ActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        //
        // GET: /Account/ResetPassword
        [AllowAnonymous]
        public ActionResult ResetPassword(string code)
        {
            return code == null ? View("Error") : View();
        }

        //
        // POST: /Account/ResetPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.Email != null)
            {
                var user = await UserManager.FindByEmailAsync(model.Email);
                if (user == null)
                {
                    ModelState.AddModelError("Email", "No user found");
                    return View(model);
                }

                if (SecurityDataProvider.IsUser(user.UserName)) //if this is an internal user, validate the password according to security policies
                {
                    //validate the password
                    if (!SecurityDataProvider.ValidatePwd(user.UserName, model.Password))
                    {
                        ModelState.AddModelError("Password", "Invalid password!");
                        return View(model);
                    }
                }



                var result = await UserManager.ResetPasswordAsync(user.Id, model.Code, model.Password);
                if (result.Succeeded)
                {
                    //log the event
                    SecurityDataProvider.CreateAuditLog((int)AuditEventType.INSERT, $"Password for {user.UserName} was reset", "ResetPassword", (string)Session["CurrentUser"]);

                    return RedirectToAction("ResetPasswordConfirmation", "Account");
                }
                AddErrors(result);
            }

            /*
            else if (model.UserName != null)
            {
                var user = await UserManager.FindByNameAsync(model.UserName);
                if (user == null)
                {
                    ModelState.AddModelError("UserName", "No user found");
                    return View(model);
                }
                var result = await UserManager.ResetPasswordAsync(user.Id, model.Code, model.Password);
                if (result.Succeeded)
                {
                    return RedirectToAction("ResetPasswordConfirmation", "Account");
                }
                AddErrors(result);

            }
            */

            return View();
        }

        //
        // GET: /Account/ResetPasswordConfirmation
        [AllowAnonymous]
        public ActionResult ResetPasswordConfirmation()
        {
            return View();
        }




        public ActionResult AdminResetPassword(int id)
        {
            wzUser user = db.wzUsers.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }

            ChangePasswordVM vm = new ChangePasswordVM
            {
                UserID = user.UserID,
                UserName = user.UserName
            };
            return View(vm);
        }

        //
        // POST: /Account/ResetPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AdminResetPassword(ChangePasswordVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string curUserName;

            if (User.Identity.GetUserId() == null)
            {
                curUserName = "system";
            }
            else
            {
                var curUser = await UserManager.FindByIdAsync(User.Identity.GetUserId());
                if (curUser != null)
                {
                    curUserName = curUser.UserName;
                }
                else
                {
                    curUserName = "system";
                }
            }


            //find the user
            var IdUser = await UserManager.FindByNameAsync(model.UserName);

            //remove the old password
            var result = await UserManager.RemovePasswordAsync(IdUser.Id);

            //add a new password
            result = await UserManager.AddPasswordAsync(IdUser.Id, model.NewPassword);

            //create a new log for the password
            //get the saved user to extract password hash
            IdUser = await UserManager.FindByNameAsync(model.UserName);

            //deactivate any previous passwords
            wzUserPassword userPwd = db.wzUserPasswords.FirstOrDefault(x => x.UserID == model.UserID && !x.OutDated);

            if (userPwd != null)
            {
                userPwd.OutDated = true;
                db.Entry(userPwd).State = EntityState.Modified;
                db.SaveChanges();
            }

            //create a log for the password
            var userPassword = new wzUserPassword()
            {
                UserID = model.UserID,
                UserPwd = IdUser.PasswordHash,
                CreateDate = DateTime.Now,
                CreatedBy = curUserName,
                FirstLogin = true,
                ExpiryDate = DateTime.Now,
                Locked = false,
                Expired = true,
                OutDated = false,
                LastUpdateDate = DateTime.Now,
                LastUpdatedBy = curUserName,
                ResetAnswer = "System Admin",
                ResetQuestion = "Who set this password?"


            };

            try
            {
                db.wzUserPasswords.Add(userPassword);
                db.SaveChanges();
                //log the event
                SecurityDataProvider.CreateAuditLog((int)AuditEventType.UPDATE, "Password for " + model.UserName + " reset by System Administrator", "Admin: Reset Password", (string)Session["CurrentUser"]);

            }
            catch (DbEntityValidationException e)
            {
                string msg2 = "";
                foreach (var eve in e.EntityValidationErrors)
                {
                    //msg1 = msg1 + ", " + string.Format("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:", eve.Entry.Entity.GetType().Name, eve.Entry.State);
                    foreach (var ve in eve.ValidationErrors)
                    {
                        msg2 = msg2 + "," + string.Format("- Property: \"{0}\", Error: \"{1}\"", ve.PropertyName, ve.ErrorMessage);
                    }
                }
                ModelState.AddModelError("Save Error", msg2);

                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = msg2;
                return View(model);
            }

            return RedirectToAction("Users");
        }
        //
        // GET: /Account/ConfirmEmail
        [AllowAnonymous]
        public async Task<ActionResult> ConfirmEmail(string userId, string code)
        {
            if (userId == null || code == null)
            {
                //return View("Error");
                return RedirectToAction("Index", "Home");
            }

            var user = await UserManager.FindByIdAsync(userId);

            if (user == null)
            {
                return HttpNotFound(); // User not found, return 404 error
            }

            var result = await UserManager.ConfirmEmailAsync(userId, code);

            if (result.Succeeded)
            {
                return View("ConfirmEmail"); // Email confirmed successfully, show confirmation page
            }
            else
            {
                return View("Error"); // Error confirming email, show error page
            }
            //var result = await UserManager.ConfirmEmailAsync(userId, code);
            //return View(result.Succeeded ? "ConfirmEmail" : "Error");


        }

        //
        // POST: /Account/ExternalLogin
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ExternalLogin(string provider, string returnUrl)
        {
            // Request a redirect to the external login provider
            return new ChallengeResult(provider, Url.Action("ExternalLoginCallback", "Account", new { ReturnUrl = returnUrl }));
        }

        //
        // GET: /Account/ExternalLoginCallback
        [AllowAnonymous]
        public async Task<ActionResult> ExternalLoginCallback(string returnUrl)
        {
            var loginInfo = await AuthenticationManager.GetExternalLoginInfoAsync();
            if (loginInfo == null)
            {
                return RedirectToAction("Login");
            }

            // Sign in the user with this external login provider if the user already has a login
            var result = await SignInManager.ExternalSignInAsync(loginInfo, isPersistent: false);
            switch (result)
            {
                case SignInStatus.Success:
                    return RedirectToLocal(returnUrl);
                case SignInStatus.LockedOut:
                    return View("Lockout");
                case SignInStatus.RequiresVerification:
                    return RedirectToAction("SendCode", new { ReturnUrl = returnUrl, RememberMe = false });
                case SignInStatus.Failure:
                default:
                    // If the user does not have an account, then prompt the user to create an account
                    ViewBag.ReturnUrl = returnUrl;
                    ViewBag.LoginProvider = loginInfo.Login.LoginProvider;
                    return View("ExternalLoginConfirmation", new ExternalLoginConfirmationViewModel { Email = loginInfo.Email });
            }
        }

        //
        // POST: /Account/ExternalLoginConfirmation
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ExternalLoginConfirmation(ExternalLoginConfirmationViewModel model, string returnUrl)
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Manage");
            }

            if (ModelState.IsValid)
            {
                // Get the information about the user from the external login provider
                var info = await AuthenticationManager.GetExternalLoginInfoAsync();
                if (info == null)
                {
                    return View("Login");
                }
                var user = new ApplicationUser { UserName = model.Email, Email = model.Email };
                var result = await UserManager.CreateAsync(user);
                if (result.Succeeded)
                {
                    result = await UserManager.AddLoginAsync(user.Id, info.Login);
                    if (result.Succeeded)
                    {
                        await SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
                        return RedirectToLocal(returnUrl);
                    }
                }
                AddErrors(result);
            }

            ViewBag.ReturnUrl = returnUrl;
            return View(model);
        }

        //
        // GET: /Account/ExternalLoginFailure
        [AllowAnonymous]
        public ActionResult ExternalLoginFailure()
        {
            return View();
        }

        #endregion Authentication

        #region Authorization


        #endregion Authorization

        #region User Management

        // GET: User
        public ActionResult Users()
        {
            SelectUserVM vm = new SelectUserVM();
            return View(vm);
        }

        [ValidateInput(false)]
        public ActionResult gvUserPartial()
        {
            var model = db.wzUsers;

            return PartialView("_gvUserPartial", model.ToList());
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult gvUserPartialDelete(System.Int32 UserID)
        {
            var model = db.wzUsers;
            //int planID = 0;

            if (UserID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.UserID == UserID);
                    if (item != null && item.UserName != "DataAdmin")
                    {
                        //planID = item.PlanID;
                        model.Remove(item);
                    }

                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }



            return PartialView("_gvUserPartial", model.ToList());
        }


        public ActionResult UserRoles()
        {
            SelectUserRoleVM vm = new SelectUserRoleVM
            {
                StartDate = DateTime.Now,
                Active = true
            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UserRoles(SelectUserRoleVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                if (vm.RoleID == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The role is required";
                    return View(vm);
                }

                if (vm.UserID == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The user is required";
                    return View(vm);
                }

                //assign the role to the user
                wzUserRole userRole = new wzUserRole
                {
                    RoleID = vm.RoleID,
                    UserID = vm.UserID,
                    Enabled = vm.Active,
                    StartDate = vm.StartDate,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"]
                };

                db.wzUserRoles.Add(userRole);
                db.SaveChanges();

                string message = "The role " + vm.RoleID + " assigned to user " + vm.UserID;
                int userID = SecurityDataProvider.GetUserID((string)Session["CurrentUser"]);
                //log the event
                SecurityDataProvider.CreateAuditLog((int)AuditEventType.INSERT, message, "Login", (string)Session["CurrentUser"], 0, userID);


                return RedirectToAction("UserRoles", "Authorzn");

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }
            return View(vm);
        }



        [ValidateInput(false)]
        public ActionResult gvUserRolePartial()
        {
            var model = db.wzUsers;

            return PartialView("_gvUserRolePartial", model.ToList());
        }

        public ActionResult UserList()
        {
            if (Session["CurrentUser"] == null)
            {
                ViewBag.IsAuthenticated = false;
            }
            else
            {
                ViewBag.IsAuthenticated = true;
            }

            return View(db.wzUsers.ToList());
        }

        // GET: Account/UserDetails/5

        public async Task<ActionResult> UserDetails(int? id)
        {


            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }


            var model = from m in db.wzUsers
                        where m.UserID == id
                        select m;

            if (model.ToList().Count == 0)
            {
                return HttpNotFound();
            }
            else
            {
                var user = await UserManager.FindByNameAsync(model.ToList()[0].UserName);
                if (user != null)
                {
                    ViewBag.RoleNames = await UserManager.GetRolesAsync(user.Id);
                }

                return View(model.ToList()[0]);
            }
        }





        //
        // GET: /Account/CreateUser

        //[AllowAnonymous]
        public ActionResult CreateUser()
        {
            UserViewModel vm = new UserViewModel
            {
                Active = true,
                Locked = false,
                UserType = "Internal"


            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        //
        // POST: /Account/CreateUser

        //in creating a user, a row is first created in the AspNetUsers table.  If successful, then a corresponding row is created in Users table
        //for the new user, make sure there does not exist any active password in the UserPassword table.  If any exist, deactivate it first
        //for the new user create a log for the password in the UserPasswords table
        //

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateUser(UserViewModel model)
        {
            int userID = 0;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                // Attempt to register the user
                var user = new ApplicationUser
                { UserName = model.UserName, Email = model.EmailAddress };
                var result = await UserManager.CreateAsync(user, model.NewPassword); //Create an identity user

                string curUserName = await GetCurrentUserName();

                if (result.Succeeded)
                {
                    //log the event
                    SecurityDataProvider.CreateAuditLog((int)AuditEventType.INSERT, $"{user.UserName} account created", "CreateUser", (string)Session["CurrentUser"]);

                    //do not login the new user
                    //await SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);


                    //first attempt to find the user details. only save if not exist
                    if (!SecurityDataProvider.IsUser(model.UserName))
                    {
                        string msg2;
                        userID = await CreateInternalUser(model); //create the user in the wzUsers table

                        if (userID == 0)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "There was an error creating the user account";
                            return View(model);
                        }

                        DeactivatePreviousPasswords(userID); //deactivate any existing passwords

                        msg2 = await LogResetPassword(model, userID); //create a log for the password

                        if (msg2.Length > 0)
                        {
                            ModelState.AddModelError("Save Error", msg2);
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = msg2;
                            return View(model);
                        }

                    }


                    // For more information on how to enable account confirmation and password reset please visit http://go.microsoft.com/fwlink/?LinkID=320771
                    // Send an email with this link
                    // string code = await UserManager.GenerateEmailConfirmationTokenAsync(user.Id);
                    // var callbackUrl = Url.Action("ConfirmEmail", "Account", new { userId = user.Id, code = code }, protocol: Request.Url.Scheme);
                    // await UserManager.SendEmailAsync(user.Id, "Confirm your account", "Please confirm your account by clicking <a href=\"" + callbackUrl + "\">here</a>");

                    return RedirectToAction("Users");
                }
                ViewBag.ErrorMessage = result.Errors.First();
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";

            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }


        // GET: Account/EditUser/5
        public async Task< ActionResult> EditUser(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var model1 = await db.wzUsers.FirstOrDefaultAsync(it => it.UserID == id);

            if (model1 == null)
            {
                return HttpNotFound();
            }
            else
            {
                UserEditViewModel userEdit = new UserEditViewModel()
                {
                    UserID = (int)id,
                    UserName = model1.UserName,
                    EmailAddress = model1.EmailAddress,
                    FirstName = model1.FirstName,
                    Surname = model1.Surname,
                    EmployeeNo = model1.EmployeeNo,
                    Gender = model1.Gender,
                    UserType = model1.UserType,
                    Phone = model1.Phone,
                    Organization = model1.Organization,
                    Active = model1.Active,
                    Locked = model1.Locked,
                    AllowPasswordExpiry = model1.AllowPasswordExpiry
                };
                ViewBag.ProcessResult = true;
                ViewBag.ErrorMessage = "";
                return View(userEdit);
            }

        }

        // GET: User/Edit/5
        public ActionResult CancelEdit()
        {
            var data = Session["Data"];
            if (data != null)
            {
                return View("Edit", data);

            }
            else
            {
                //return HttpNotFound();
                return RedirectToAction("Index");

            }

        }

        // POST: User/EditUser/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.

        //in this edit, the AspNetUsers table is modified if there is a new password.  The username and email cannot be modified
        //if there is a password reset, then a log is created in the table UserPasswords 
        //any other changes are updated on the table Users

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditUser(UserEditViewModel userEdit)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {

                //capture the current user name if any
                string curUserName;

                if (User.Identity.GetUserId() == null)
                {
                    curUserName = "system";
                }
                else
                {
                    var curUser = await UserManager.FindByIdAsync(User.Identity.GetUserId());
                    if (curUser != null)
                    {
                        curUserName = curUser.UserName;
                    }
                    else
                    {
                        curUserName = "system";
                    }
                }


                //check if there is a password reset i.e. if new password is not null
                if (userEdit.NewPassword != null)
                {


                    //find the user
                    var IdUser = await UserManager.FindByNameAsync(userEdit.UserName);

                    //remove the old password
                    var result = await UserManager.RemovePasswordAsync(IdUser.Id);


                    if (!result.Succeeded)
                    {
                        //error code
                    }

                    //add a new password
                    result = await UserManager.AddPasswordAsync(IdUser.Id, userEdit.NewPassword);

                    if (!result.Succeeded)
                    {
                        //error code
                    }

                    //create a new log for the password
                    //get the saved user to extract password hash
                    IdUser = await UserManager.FindByNameAsync(userEdit.UserName);

                    //deactivate any previous passwords
                    wzUserPassword userPwd = db.wzUserPasswords.FirstOrDefault(x => x.UserID == userEdit.UserID && !x.OutDated);

                    if (userPwd != null)
                    {
                        userPwd.OutDated = true;
                        db.Entry(userPwd).State = EntityState.Modified;
                        db.SaveChanges();
                    }

                    //create a log for the password
                    var userPassword = new wzUserPassword()
                    {
                        UserID = userEdit.UserID,
                        UserPwd = IdUser.PasswordHash,
                        CreateDate = DateTime.Now,
                        CreatedBy = curUserName,
                        FirstLogin = true,
                        ExpiryDate = DateTime.Now,
                        Locked = false,
                        Expired = true,
                        OutDated = false,
                        LastUpdateDate = DateTime.Now,
                        LastUpdatedBy = curUserName,
                        ResetAnswer = "System Admin",
                        ResetQuestion = "Who set this password?"



                    };

                    try
                    {
                        db.wzUserPasswords.Add(userPassword);
                        await db.SaveChangesAsync();
                    }
                    catch (DbEntityValidationException e)
                    {


                        string msg2 = "";
                        foreach (var eve in e.EntityValidationErrors)
                        {
                            //msg1 = msg1 + ", " + string.Format("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:", eve.Entry.Entity.GetType().Name, eve.Entry.State);
                            foreach (var ve in eve.ValidationErrors)
                            {
                                msg2 = msg2 + "," + string.Format("- Property: \"{0}\", Error: \"{1}\"", ve.PropertyName, ve.ErrorMessage);
                            }
                        }
                        ModelState.AddModelError("Save Error", msg2);

                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = msg2;
                        return View(userEdit);
                    }


                }

                //now save the rest of the changes if any
                wzUser user = await db.wzUsers.FirstOrDefaultAsync(x => x.UserID == userEdit.UserID);

                if (user != null)
                {
                    user.EmailAddress = userEdit.EmailAddress;
                    user.EmployeeNo = userEdit.EmployeeNo;
                    user.FirstName = userEdit.FirstName;
                    user.Surname = userEdit.Surname;
                    user.UserType = userEdit.UserType;
                    user.Gender = userEdit.Gender;
                    user.Phone = userEdit.Phone;
                    user.Organization = userEdit.Organization;
                    user.Active = userEdit.Active;
                    user.Locked = userEdit.Locked;
                    user.LastUpdateDate = DateTime.Now;
                    user.LastUpdatedBy = curUserName;
                    user.AllowPasswordExpiry = userEdit.AllowPasswordExpiry;

                    db.Entry(user).State = EntityState.Modified;

                    //try to save the changes and handle any errors
                    try
                    {
                        await db.SaveChangesAsync();

                        //log the event
                        SecurityDataProvider.CreateAuditLog((int)AuditEventType.UPDATE, "Account for " + userEdit.UserName + " modified", "Account", curUserName);

                    }
                    catch (DbEntityValidationException e)
                    {
                        string msg2 = "";
                        foreach (var eve in e.EntityValidationErrors)
                        {
                            foreach (var ve in eve.ValidationErrors)
                            {
                                msg2 = msg2 + "," + string.Format("- Property: \"{0}\", Error: \"{1}\"", ve.PropertyName, ve.ErrorMessage);
                            }
                        }
                        ModelState.AddModelError("Save Error", msg2);
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = msg2;
                        return View(userEdit);
                    }

                }


                return RedirectToAction("Users");
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }
            //if we reach here then return to form
            return View(userEdit);
        }


        // GET: Account/ChangeAccountStatus/5
        public async Task<ActionResult> ChangeAccountStatus(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }


            var model = await db.wzUsers.FirstOrDefaultAsync(it => it.UserID == id);


            if (model == null)
            {
                return HttpNotFound();
            }
            else
            {
                EnableAccountModel account = new EnableAccountModel();
                account.UserID = model.UserID;
                account.UserName = model.UserName;
                account.Active = model.Active;
                account.InActiveAfter = model.InactiveAfter;

                ViewBag.ProcessResult = true;
                ViewBag.ErrorMessage = "";
                return View(account);

                //Session["Data"] = user;
                //return RedirectToAction("ConfirmOperation", new { Title = "Confirm Operation", Msg = "This action will disable the selected user account! Continue?", CancelLink = "Index", OkLink = "SaveChanges", RedirectAction = "Index" });
                //save record
            }
        }


        //POST
        //Account/ChangeStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ChangeAccountStatus(EnableAccountModel account)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {

                string curUserName = GetCurrentUser();

                //now save the rest of the changes if any
                wzUser user = db.wzUsers.FirstOrDefault(x => x.UserID == account.UserID);

                if (user != null)
                {

                    user.Active = account.Active;
                    user.InactiveAfter = account.InActiveAfter;
                    user.LastUpdateDate = DateTime.Now;
                    user.LastUpdatedBy = curUserName;

                    db.Entry(user).State = EntityState.Modified;

                    //try to save the changes and handle any errors
                    try
                    {
                        await db.SaveChangesAsync();

                        //log the event
                        SecurityDataProvider.CreateAuditLog((int)AuditEventType.UPDATE, "Account status for " + user.UserName + " modified", "Change Account Status", (string)Session["CurrentUser"]);


                        //if status is changed to Disabled, then the account should be locked
                        //if status is changed to Active, then the account should be unlocked
                        if (!account.Active)
                        {
                            var cuser = await UserManager.FindByNameAsync(account.UserName);

                            if (cuser != null)
                            {
                                if (!(await UserManager.IsLockedOutAsync(cuser.Id)))
                                {
                                    //first turn on lockout functionality
                                    await UserManager.SetLockoutEnabledAsync(cuser.Id, true);
                                    await UserManager.SetLockoutEndDateAsync(cuser.Id, DateTimeOffset.UtcNow.AddDays(18250));
                                }

                                //Update the UserPasswords table
                                wzUserPassword userPwd = db.wzUserPasswords.FirstOrDefault(x => x.UserID == account.UserID && !x.OutDated);

                                if (userPwd != null)
                                {
                                    userPwd.Locked = true;
                                    db.Entry(userPwd).State = EntityState.Modified;
                                    db.SaveChanges();
                                }
                            }
                        }
                        else if (account.Active)
                        {
                            var cuser = await UserManager.FindByNameAsync(account.UserName);

                            if (cuser != null)
                            {
                                if (await UserManager.IsLockedOutAsync(cuser.Id))
                                {
                                    //first turn off lockout functionality
                                    var result = await UserManager.SetLockoutEnabledAsync(cuser.Id, false);
                                    if (result.Succeeded)
                                    {
                                        await UserManager.ResetAccessFailedCountAsync(cuser.Id);
                                    }

                                    //then reset the lockout functionality

                                    //find the user 
                                    await UserManager.SetLockoutEnabledAsync(cuser.Id, true);
                                    await UserManager.SetLockoutEndDateAsync(cuser.Id, DateTimeOffset.UtcNow.AddDays(0));


                                }

                                //Update the UserPasswords table
                                wzUserPassword userPwd = db.wzUserPasswords.FirstOrDefault(x => x.UserID == account.UserID && !x.OutDated);

                                if (userPwd != null)
                                {
                                    userPwd.Locked = false;
                                    db.Entry(userPwd).State = EntityState.Modified;
                                    db.SaveChanges();
                                }
                            }
                        }
                    }
                    catch (DbEntityValidationException e)
                    {
                        string msg2 = "";
                        foreach (var eve in e.EntityValidationErrors)
                        {
                            foreach (var ve in eve.ValidationErrors)
                            {
                                msg2 = msg2 + "," + string.Format("- Property: \"{0}\", Error: \"{1}\"", ve.PropertyName, ve.ErrorMessage);
                            }
                        }
                        ModelState.AddModelError("Save Error", msg2);
                        Log.Error(e, "Failed to change account status"); //log error
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = msg2;
                        return View(account);
                    }

                }
                else
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "User not found";
                    return View(account);
                }


                return RedirectToAction("Users");
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }


            return View(account);
        }

        //GET: Account/UnlockAccount
        public ActionResult UnlockAccount()
        {
            return View();
        }

        //POST: Account/UnlockAccount
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UnlockAccount(UnlockAccountModel userAcc)
        {
            string message = " ";
            if (ModelState.IsValid)
            {
                var user = await UserManager.FindByNameAsync(userAcc.UserName);

                if (user != null)
                {
                    if (await UserManager.IsLockedOutAsync(user.Id))
                    {
                        //first turn off lockout functionality
                        var result = await UserManager.SetLockoutEnabledAsync(user.Id, false);
                        if (result.Succeeded)
                        {
                            await UserManager.ResetAccessFailedCountAsync(user.Id);
                        }

                        //then reset the lockout functionality

                        //find the user 
                        await UserManager.SetLockoutEnabledAsync(user.Id, true);
                        await UserManager.SetLockoutEndDateAsync(user.Id, DateTimeOffset.UtcNow.AddDays(0));

                        //log the event
                        SecurityDataProvider.CreateAuditLog((int)AuditEventType.UPDATE, $"{user.UserName} account unlocked", "UnlockAccount", (string)Session["CurrentUser"]);


                    }
                    int userID = SecurityDataProvider.GetUserID(userAcc.UserName);
                    //Update the UserPasswords table
                    wzUserPassword userPwd = db.wzUserPasswords.FirstOrDefault(x => x.UserID == userID && !x.OutDated);

                    if (userPwd != null)
                    {
                        userPwd.Locked = false;
                        db.Entry(userPwd).State = EntityState.Modified;
                        await db.SaveChangesAsync();
                    }


                    return RedirectToAction("Users");

                }
                else
                {
                    return HttpNotFound();
                }


            }
            ModelState.AddModelError("Error", "There is an error in the values submitted. Could not complete operation");
            ViewBag.ErrorMessage = message;
            return View();
        }

        //GET: Account/UnlockAccount
        public async Task< ActionResult> LockAccount(int id)
        {
            wzUser user = await db.wzUsers.FindAsync(id);
            UnlockAccountModel vm = new UnlockAccountModel
            {
                UserID = id,
                UserName = user.UserName,
                Status = "Lock"
            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        //POST: Account/UnlockAccount
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> LockAccount(UnlockAccountModel userAcc)
        {
            //string message = " ";
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                var user = await UserManager.FindByNameAsync(userAcc.UserName);
                bool fLock = userAcc.Status == "Lock" ? true : false;

                if (user != null)
                {
                    await LockUnLockUser(user, fLock);

                    string msg = LockUnlockPassword(userAcc, fLock);

                    if (msg.Length > 0)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = msg;
                        return View(userAcc);
                    }

                    //log the event
                    SecurityDataProvider.CreateAuditLog((int)AuditEventType.UPDATE, $"{userAcc.UserName} account unlocked", "UnlockAccount", (string)Session["CurrentUser"]);

                    return RedirectToAction("Users");

                }
                else
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "User not found";
                    return View(userAcc);
                }


            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There is an error in the values submitted. Could not complete operation";
            }

            return View(userAcc);
        }

        //GET: Account/UnlockAccount
        public async Task<ActionResult> EnableAccount(int id)
        {
            wzUser user = await db.wzUsers.FindAsync(id);
            UnlockAccountModel vm = new UnlockAccountModel
            {
                UserID = id,
                UserName = user.UserName,
                Status = "Enable"
            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        //POST: Account/UnlockAccount
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EnableAccount(EnableAccountModel userAcc)
        {
            //string message = " ";
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                var user = await UserManager.FindByNameAsync(userAcc.UserName);
                bool fLock = userAcc.Status == "Enable" ? true : false;

                if (user != null)
                {
                    if (fLock)
                    {
                        if (!(await UserManager.IsLockedOutAsync(user.Id)))
                        {
                            //first turn on lockout functionality
                            await UserManager.SetLockoutEnabledAsync(user.Id, true);
                            await UserManager.SetLockoutEndDateAsync(user.Id, DateTimeOffset.UtcNow.AddDays(18250));

                            //log the event
                            SecurityDataProvider.CreateAuditLog((int)AuditEventType.UPDATE, $"{user.UserName} account enabled", "EnableAccount", (string)Session["CurrentUser"]);

                        }
                    }
                    else
                    {
                        if (await UserManager.IsLockedOutAsync(user.Id))
                        {
                            //first turn off lockout functionality
                            var result = await UserManager.SetLockoutEnabledAsync(user.Id, false);
                            if (result.Succeeded)
                            {
                                await UserManager.ResetAccessFailedCountAsync(user.Id);
                            }

                            //then reset the lockout functionality

                            //find the user 
                            await UserManager.SetLockoutEnabledAsync(user.Id, true);
                            await UserManager.SetLockoutEndDateAsync(user.Id, DateTimeOffset.UtcNow.AddDays(0));

                            //log the event
                            SecurityDataProvider.CreateAuditLog((int)AuditEventType.UPDATE, $"{user.UserName} account disabled", "EnableAccount", (string)Session["CurrentUser"]);

                        }
                    }

                    //int userID = SecurityDataProvider.GetUserID(userAcc.UserName);
                    //Update the UserPasswords table
                    wzUserPassword userPwd = db.wzUserPasswords.FirstOrDefault(x => x.UserID == userAcc.UserID && !x.OutDated);

                    if (userPwd != null)
                    {
                        userPwd.Locked = fLock;
                        db.Entry(userPwd).State = EntityState.Modified;
                        db.SaveChanges();

                        //log the event
                        SecurityDataProvider.CreateAuditLog((int)AuditEventType.UPDATE, "Account for " + user.UserName + " modified", "Account", (string)Session["CurrentUser"]);
                    }

                    return RedirectToAction("Users");

                }
                else
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "User not found";
                    return View(userAcc);
                }


            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There is an error in the values submitted. Could not complete operation";
            }

            return View(userAcc);
        }




        // GET: Account/DeleteUser/5
        public ActionResult DeleteUser(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            /*
            User user = db.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }
            return View(user);
            */
            int Id;
            if (Int32.TryParse(id, out Id))
            {

                var model = from m in db.wzUsers
                            where m.UserID == Id
                            select m;

                if (model.ToList().Count == 0)
                {
                    return HttpNotFound();
                }
                else
                {
                    return View(model.ToList()[0]);
                }
            }
            else
            {
                return HttpNotFound();
            }

        }

        // POST: User/Delete/5
        [HttpPost, ActionName("DeleteUser")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteUserConfirmed(string id)
        {

            int Id;
            if (Int32.TryParse(id, out Id))
            {

                var model = from m in db.wzUsers
                            where m.UserID == Id
                            select m;

                if (model.ToList().Count == 0)
                {
                    return HttpNotFound();
                }
                else
                {
                    var curUser = model.ToList()[0];

                    if (curUser.UserName == "DataAdmin")
                    {
                        return RedirectToAction("UserList");
                    }
                    var user = await UserManager.FindByNameAsync(curUser.UserName);
                    if (user != null)  //if user exists
                    {
                        var result = await UserManager.DeleteAsync(user);

                        if (!result.Succeeded)
                        {
                            ModelState.AddModelError("", result.Errors.First());
                            return View();
                        }
                    }

                    
                    return RedirectToAction("UserList");

                }


            }
            else
            {
                return HttpNotFound();
            }


        }





        [ValidateInput(false)]
        public ActionResult UserListPartial()
        {
            var model = db.wzUsers;
            return PartialView("_UserListPartial", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult UserListPartialAddNew(wzUser item)
        {
            var model = db.wzUsers;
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
            return PartialView("_UserListPartial", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult UserListPartialUpdate(wzUser item)
        {
            var model = db.wzUsers;
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefault(it => it.UserID == item.UserID);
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
            return PartialView("_UserListPartial", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult UserListPartialDelete(System.Int32 UID)
        {
            var model = db.wzUsers;
            if (UID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.UserID == UID);
                    if (item != null)
                        model.Remove(item);
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            return PartialView("_UserListPartial", model.ToList());
        }
        //end user management

        #endregion User Management




        #region Helpers

        private async Task<int> CreateInternalUser(UserViewModel model)
        {
            var msg2 = "";
            //create the user details
            var userDetails = new wzUser()
            {

                UserName = model.UserName,
                EmailAddress = model.EmailAddress,
                FirstName = model.FirstName,
                Surname = model.Surname,
                Gender = model.Gender,
                Active = model.Active,
                Locked = model.Locked,
                UserType = model.UserType,
                Organization = model.Organization,
                CreatedBy = await GetCurrentUserName(),
                CreateDate = DateTime.Now,
                AllowPasswordExpiry = model.AllowPasswordExpiry

            };

            try
            {
                db.wzUsers.Add(userDetails);
                db.SaveChanges();

                //log the event
                SecurityDataProvider.CreateAuditLog((int)AuditEventType.INSERT, "Account for " + model.UserName + " created", "Login", (string)Session["CurrentUser"]);

            }
            catch (DbEntityValidationException e)
            {
                foreach (var eve in e.EntityValidationErrors)
                {
                    foreach (var ve in eve.ValidationErrors)
                    {
                        msg2 = msg2 + "," + string.Format("- Property: \"{0}\", Error: \"{1}\"", ve.PropertyName, ve.ErrorMessage);
                    }
                }

            }


            if (msg2.Length > 0)
            {
                return 0;
            }

            //find the record
            wzUser user1 = db.wzUsers.FirstOrDefault(x => x.UserName == model.UserName && x.EmailAddress == model.EmailAddress);
            if (user1 != null)
            {
                return user1.UserID;
            }
            else
            {
                return userDetails.UserID;
            }
        }

        /// <summary>
        /// Logs a reset password
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        private string LogResetPassword(ApplicationUser user)
        {
            string msg2 = "";
            //get the change password on first login parameter
            bool changePassword = SecurityDataProvider.ForcePwdChangeOnFirsttLogin();
            int passwordExpiryPeriod = SecurityDataProvider.GetPwdExpiryPeriod();

            //create a log for the password
            var userPassword = new wzUserPassword()
            {
                UserID = SecurityDataProvider.GetUserID(user.UserName),
                UserPwd = user.PasswordHash,
                CreateDate = DateTime.Now,
                CreatedBy = user.UserName,
                FirstLogin = changePassword,
                ExpiryDate = changePassword ? DateTime.Now : DateTime.Now.AddDays(passwordExpiryPeriod),
                Locked = false,
                Expired = changePassword,
                OutDated = false,
                SessionExpired = false,
                LastUpdateDate = DateTime.Now,
                LastUpdatedBy = user.UserName,
                ResetAnswer = "System Admin",
                ResetQuestion = "Who set this password?"


            };

            try
            {
                db.wzUserPasswords.Add(userPassword);
                db.SaveChanges();
            }
            catch (DbEntityValidationException e)
            {
                msg2 = ORSDataProvider.EnumerateErrors(e);

            }

            return msg2;
        }

        /// <summary>
        /// Logs a reset password
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        private string LogExpiredPasswordChange(ApplicationUser user)
        {
            string msg2 = "";
            //get the change password on first login parameter
            int passwordExpiryPeriod = SecurityDataProvider.GetPwdExpiryPeriod();

            //create a log for the password
            var userPassword = new wzUserPassword()
            {
                UserID = SecurityDataProvider.GetUserID(user.UserName),
                UserPwd = user.PasswordHash,
                CreateDate = DateTime.Now,
                CreatedBy = user.UserName,
                FirstLogin = false,
                ExpiryDate = DateTime.Now.AddDays(passwordExpiryPeriod),
                Locked = false,
                Expired = false,
                OutDated = false,
                SessionExpired = false,
                LastUpdateDate = DateTime.Now,
                LastUpdatedBy = user.UserName,
                ResetAnswer = "System Admin",
                ResetQuestion = "Who set this password?"


            };

            try
            {
                db.wzUserPasswords.Add(userPassword);
                db.SaveChanges();
            }
            catch (DbEntityValidationException e)
            {
                msg2 = ORSDataProvider.EnumerateErrors(e);

            }

            return msg2;
        }

        /// <summary>
        /// locks password of a user
        /// </summary>
        /// <param name="userID"></param>
        /// <returns></returns>
        private string LockUserPassword(int userID)
        {
            wzUserPassword userPwd = db.wzUserPasswords.FirstOrDefault(x => x.UserID == userID && !(bool)x.OutDated);

            if (userPwd != null)
            {
                try
                {
                    userPwd.Locked = true;
                    db.Entry(userPwd).State = EntityState.Modified;
                    db.SaveChanges();
                    //message = string.Format("Your account has been locked out for {0} minutes due to multiple failed login attempts.", ConfigurationManager.AppSettings["DefaultAccountLockoutTimeSpan"].ToString());
                    var message = string.Format("Your account has been locked due to multiple failed login attempts.");
                    //log the event
                    SecurityDataProvider.CreateAuditLog((int)AuditEventType.LOGIN, message, "Login", userPwd.UserID.ToString(), 0, userID);

                }
                catch (Exception ex)
                {
                    return ex.Message;
                }

            }

            return "";
        }

        /// <summary>
        /// Locks a password of a user
        /// </summary>
        /// <param name="userID"></param>
        private void LockPassword(int userID)
        {
            wzUserPassword userPwd = db.wzUserPasswords.FirstOrDefault(x => x.UserID == userID && !(bool)x.OutDated);

            if (userPwd != null)
            {
                userPwd.Locked = true;
                db.Entry(userPwd).State = EntityState.Modified;
                db.SaveChanges();
            }
        }



        /// <summary>
        /// Logs a reset password to ensure the user changes it on first login
        /// </summary>
        /// <param name="model">user model</param>
        /// <param name="userID">user ID</param>
        /// <returns></returns>
        private async Task<string> LogResetPassword(UserViewModel model, int userID)
        {
            //get the change password on first login parameter
            bool changePassword = SecurityDataProvider.ForcePwdChangeOnFirsttLogin();
            int passwordExpiryPeriod = SecurityDataProvider.GetPwdExpiryPeriod();

            //get the saved user to extract password hash
            var saveduser = await UserManager.FindByNameAsync(model.UserName);
            var msg2 = "";
            //create a log for the password
            var userPassword = new wzUserPassword()
            {
                UserID = userID,
                UserPwd = saveduser.PasswordHash,
                CreateDate = DateTime.Now,
                CreatedBy = await GetCurrentUserName(),
                FirstLogin = changePassword,
                ExpiryDate = changePassword ? DateTime.Now : DateTime.Now.AddDays(passwordExpiryPeriod),
                Locked = false,
                Expired = changePassword,
                OutDated = false,
                SessionExpired = false,
                LastUpdateDate = DateTime.Now,
                LastUpdatedBy = saveduser.UserName,
                ResetAnswer = "System Admin",
                ResetQuestion = "Who set this password?"


            };

            try
            {
                db.wzUserPasswords.Add(userPassword);
                db.SaveChanges();
            }
            catch (DbEntityValidationException e)
            {
                foreach (var eve in e.EntityValidationErrors)
                {
                    foreach (var ve in eve.ValidationErrors)
                    {
                        msg2 = msg2 + "," + string.Format("- Property: \"{0}\", Error: \"{1}\"", ve.PropertyName, ve.ErrorMessage);
                    }
                }

            }

            return msg2;
        }

        private void DeactivatePreviousPasswords(int userID)
        {
            //deactivate any previous passwords
            wzUserPassword userPwd = db.wzUserPasswords.FirstOrDefault(x => x.UserID == userID && !x.OutDated);

            if (userPwd != null)
            {
                userPwd.OutDated = true;
                db.Entry(userPwd).State = EntityState.Modified;
                db.SaveChanges();
            }
        }

        private async Task<string> GetCurrentUserName()
        {
            string curUserName;

            if (User.Identity.GetUserId() == null)
            {
                curUserName = "system";
            }
            else
            {
                var curUser = await UserManager.FindByIdAsync(User.Identity.GetUserId());
                if (curUser != null)
                {
                    curUserName = curUser.UserName;
                }
                else
                {
                    curUserName = "system";
                }
            }

            return curUserName;
        }


        private string LockUnlockPassword(UnlockAccountModel userAcc, bool fLock)
        {
            var msg = "";
            //int userID = SecurityDataProvider.GetUserID(userAcc.UserName);
            //Update the UserPasswords table
            wzUserPassword userPwd = db.wzUserPasswords.FirstOrDefault(x => x.UserID == userAcc.UserID && !x.OutDated);

            if (userPwd != null)
            {
                userPwd.Locked = fLock;
                db.Entry(userPwd).State = EntityState.Modified;
                try
                {
                    db.SaveChanges();
                    //log the event
                    SecurityDataProvider.CreateAuditLog((int)AuditEventType.UPDATE, "Account status for " + userAcc.UserName + " modified", "Lock Account", (string)Session["CurrentUser"]);

                }
                catch (Exception e)
                {
                    msg = e.Message;

                }

            }

            return msg;
        }

        private async Task LockUnLockUser(ApplicationUser user, bool fLock)
        {
            if (fLock)
            {
                if (!(await UserManager.IsLockedOutAsync(user.Id)))
                {
                    //first turn on lockout functionality
                    await UserManager.SetLockoutEnabledAsync(user.Id, true);
                    await UserManager.SetLockoutEndDateAsync(user.Id, DateTimeOffset.UtcNow.AddDays(18250));

                    //log the event
                    SecurityDataProvider.CreateAuditLog((int)AuditEventType.UPDATE, $"{user.UserName} account locked", "LockUnlockUser", (string)Session["CurrentUser"]);

                }
            }
            else
            {
                if (await UserManager.IsLockedOutAsync(user.Id))
                {
                    //first turn off lockout functionality
                    var result = await UserManager.SetLockoutEnabledAsync(user.Id, false);
                    if (result.Succeeded)
                    {
                        await UserManager.ResetAccessFailedCountAsync(user.Id);
                    }

                    //then reset the lockout functionality

                    //find the user 
                    await UserManager.SetLockoutEnabledAsync(user.Id, true);
                    await UserManager.SetLockoutEndDateAsync(user.Id, DateTimeOffset.UtcNow.AddDays(0));

                    //log the event
                    SecurityDataProvider.CreateAuditLog((int)AuditEventType.UPDATE, $"{user.UserName} account unlocked", "LockUnlockUser", (string)Session["CurrentUser"]);


                }
            }
        }


        // Used for XSRF protection when adding external logins
        private const string XsrfKey = "XsrfId";

        public async Task< bool> CheckAccountStatus(int userID)
        {
            wzUser user = await db.wzUsers.FindAsync(userID);
            if (user == null)
                return false;
            if (user.UserName == "DataAdmin") return false;

            if (user.InactiveAfter == null)
            {
                return false;
            }

            if (user.InactiveAfter < DateTime.Now)
            {
                user.Active = false;
                db.Entry(user).State = System.Data.Entity.EntityState.Modified;
                await db.SaveChangesAsync();


                //disable 
                wzUserPassword userPwd = db.wzUserPasswords.FirstOrDefault(x => x.UserID == userID && !(bool)x.OutDated);

                if (userPwd != null)
                {
                    userPwd.Locked = true;
                    db.Entry(userPwd).State = EntityState.Modified;
                    await db.SaveChangesAsync();
                }


                return true;
            }
            return false;
        }
        /// <summary>
        /// checks for stale logins and removes them
        /// </summary>
        public void UpdateLogins()
        {
            using (var db = new BORDBEntities())
            {
                double sessionTimeOut = SecurityDataProvider.GetSessionTimeout();
                var model = (from m in db.wzLogins
                             select m).ToList();
                for (int i = 0; i < model.Count(); i++)
                {

                    wzLogin item = model[i];

                    if (item.LogDate.AddMinutes(sessionTimeOut) < DateTime.Now)
                    {
                        db.wzLogins.Remove(item);
                    }

                    db.SaveChanges();
                }
            }
        }

        private void UpdatePasswords()
        {
            string userName;
            //int userID;
            wzUserPassword userPwd;
            var model = (from m in db.wzUserPasswords
                         where !(bool)m.OutDated && !(bool)m.Expired && m.ExpiryDate < DateTime.Now
                         select m).ToList();
            for (int i = 0; i < model.Count; i++)
            {
                userPwd = model[i];
                userName = SecurityDataProvider.GetUserName(userPwd.UserID);
                if (userName != "DataAdmin")
                {
                    var user = UserManager.FindByName(userName);

                    //if (user != null)
                    //{
                    //var result = UserManager.SetLockoutEndDate(user.Id, DateTime.Now.AddYears(1000));
                    //await LockUnLockUser(user, true);
                    //}

                }


                userPwd.Expired = true;
                //userPwd.Locked = false;
                db.Entry(userPwd).State = EntityState.Modified;

            }
            db.SaveChanges();
        }

        private string GetCurrentUser()
        {

            if (User.Identity.GetUserId() == null)
            {
                return "";
            }
            else
            {
                var cUser = UserManager.FindById(User.Identity.GetUserId());
                if (cUser != null)
                {
                    return cUser.UserName;
                }
                else
                {
                    return "";
                }
            }


        }

        public string GetCurrentUserEmail()
        {

            if (User.Identity.GetUserId() == null)
            {
                return "";
            }
            else
            {
                var cUser = UserManager.FindById(User.Identity.GetUserId());
                if (cUser != null)
                {
                    return cUser.Email;
                }
                else
                {
                    return "";
                }
            }


        }

        private IAuthenticationManager AuthenticationManager
        {
            get
            {
                return HttpContext.GetOwinContext().Authentication;
            }
        }

        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error);
            }
        }

        private ActionResult RedirectToLocal(string returnUrl)
        {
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

        internal class ChallengeResult : HttpUnauthorizedResult
        {
            public ChallengeResult(string provider, string redirectUri)
                : this(provider, redirectUri, null)
            {
            }

            public ChallengeResult(string provider, string redirectUri, string userId)
            {
                LoginProvider = provider;
                RedirectUri = redirectUri;
                UserId = userId;
            }

            public string LoginProvider { get; set; }
            public string RedirectUri { get; set; }
            public string UserId { get; set; }

            public override void ExecuteResult(ControllerContext context)
            {
                var properties = new AuthenticationProperties { RedirectUri = RedirectUri };
                if (UserId != null)
                {
                    properties.Dictionary[XsrfKey] = UserId;
                }
                context.HttpContext.GetOwinContext().Authentication.Challenge(properties, LoginProvider);
            }
        }
        #endregion

        #region Uploads
        public ActionResult AttachSignaturePic()
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            return View();
        }
        public ActionResult ucSignatureUpload()
        {

            UploadedFile[] files = UploadControlExtension.GetUploadedFiles("ucSignature",
                AccountControllerSignatureUploadSettings.UploadValidationSettings, out string[] errors, (s, e) => { },
                UploadControl_FilesUploadComplete);

            return null;
        }

        public void UploadControl_FilesUploadComplete(object sender, FilesUploadCompleteEventArgs e)
        {
            UploadedFile[] files = ((MVCxUploadControl)sender).UploadedFiles;
            //string memoTempFolder = EMUtils.GetMemoTempDirectory((int)Session["MemoID"]);

            for (int i = 0; i < files.Length; i++)
            {
                if (files[i].IsValid && !string.IsNullOrWhiteSpace(files[i].FileName))
                {
                    if (String.IsNullOrWhiteSpace(files[i].FileName) || !files[i].FileName.Contains("_sig"))
                    {
                        continue;
                    }
                    string resultFilePath = "~/Content/" + files[i].FileName;
                    files[i].SaveAs(System.Web.HttpContext.Current.Request.MapPath(resultFilePath));
                    //string resultFilePath = memoTempFolder + files[i].FileName;
                    //files[i].SaveAs(resultFilePath);

                    FileInfo fInfo = new FileInfo(files[i].FileName);
                    string filename = Path.GetFileNameWithoutExtension(fInfo.Name);
                    string[] splitFilename = filename.Split('_');
                    //char ch = (char)95;  //underscore character to search for to extract the username
                    //int pos = filename.IndexOf(ch);

                    //get the userID
                    //tring userID = filename.Substring(0, pos);
                    string userID = splitFilename[0];

                    string file = string.Format("{0} ({1}KB --- {2})", files[i].FileName, files[i].ContentLength / 1024, userID);
                    string url = ((IUrlResolutionService)sender).ResolveClientUrl(resultFilePath);

                    e.CallbackData += file + "|" + url + "|";

                    wzUser user = db.wzUsers.FirstOrDefault(it => it.UserName == userID);
                    if (user != null)
                    {
                        user.SignaturePic = files[i].FileBytes;
                    }
                    try
                    {
                        db.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        string msg1 = ex.Message;
                    }

                }
            }


        }





        #endregion Uploads
    }

    public class AccountControllerSignatureUploadSettings
    {
        public static DevExpress.Web.UploadControlValidationSettings UploadValidationSettings = new DevExpress.Web.UploadControlValidationSettings()
        {
            //AllowedFileExtensions = new string[] { ".jpg", ".jpeg" },
            //MaxFileSize = 4000000
            AllowedFileExtensions = new string[] { ".jpg", ".jpeg", ".png" },
            MaxFileSize = 4194304
        };
        public static void FileUploadComplete(object sender, DevExpress.Web.FileUploadCompleteEventArgs e)
        {
            if (e.UploadedFile.IsValid)
            {
                // Save uploaded file to some location
            }
        }
    }

}
