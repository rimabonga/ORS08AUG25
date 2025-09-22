using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Security.Cryptography;
using System.Text.RegularExpressions;


namespace ORS.Models
{
    public class SecurityDataProvider
    {


        //private static BORDBEntities db = new BORDBEntities();

        public static string GetUserEmaill(string userName)
        {
            //search in Users
            using (var db = new BORDBEntities())
            {
                var model = db.wzUsers.FirstOrDefault(it => it.UserName == userName);
                if (model == null)
                {
                    return null;
                }
                else
                {
                    return model.EmailAddress;
                }
            }

        }


        public static bool EmailOn()
        {

            using (var db = new BORDBEntities())
            {
                var model = from m in db.SystemParameters
                            select m.EmailOn;
                try
                {
                    if (model.FirstOrDefault())
                    {
                        return Convert.ToBoolean(model.FirstOrDefault());
                    }
                    else
                        return false;
                }
                catch (Exception e)
                {
                    var msg = e.Message;
                    return false;
                }

            }

        }

        public static string EmailOverrideAddress()
        {

            using (var db = new BORDBEntities())
            {
                var model = from m in db.SystemParameters
                            select m.EmailOverrideAddress;
                try
                {
                    if (model.FirstOrDefault() != null)
                    {
                        return model.FirstOrDefault();
                    }
                    else
                        return null;
                }
                catch (Exception e)
                {
                    var msg = e.Message;
                    return null;
                }

            }
        }

        public static bool AllowConcurrentLogon()
        {
            using (var db = new BORDBEntities())
            {
                return (bool)db.SystemParameters.Find(1).AllowConcurrentLogins;
            }
        }
        public static IEnumerable<string> GetAllowedFuncts(string userName, string userEmail)
        {
            using (var db = new BORDBEntities())
            {
                bool isInternalUser = SecurityDataProvider.GetOrgEmailDomain() == SecurityDataProvider.GetEmailDomain(userEmail);
                int roleID = 0;

                if (isInternalUser)  //if it is an internal user then determine the role
                {
                    if (ORSDataProvider.GetRoleCount(userName) > 1)
                    {
                        //get the list of roles and add to the lst
                        var model = from m in db.wzUserRoles
                                    from n in db.wzUsers
                                    where m.UserID == n.UserID && n.UserName == userName
                                    select m;

                        var model1 = from m in model
                                     from r in db.wzRoles
                                     from n in db.wzMenus
                                     from k in db.wzFuncts
                                     where m.RoleID == roleID && m.RoleID == r.RoleID && r.MenuCode == n.MenuCode && n.FunctID == k.FunctID
                                     select k.FunctCode;

                        return model1.ToList();

                    }
                    else
                    {
                        //ad the role to the list
                        roleID = ORSDataProvider.GetRoleID(userName);

                        var model1 = (from m in db.wzRoles
                                      from n in db.wzMenus
                                      from k in db.wzFuncts
                                      where m.RoleID == roleID && m.MenuCode == n.MenuCode && n.FunctID == k.FunctID
                                      select k.FunctCode);
                        return model1.ToList();
                    }
                }
                else //if not an internal user then assign the candidate role
                {
                    roleID = ORSDataProvider.GetCandidateRoleID();

                    var model1 = (from m in db.wzRoles
                                  from n in db.wzMenus
                                  from k in db.wzFuncts
                                  where m.RoleID == roleID && m.MenuCode == n.MenuCode && n.FunctID == k.FunctID
                                  select k.FunctCode);
                    return model1.ToList();

                }
            }

        }
        public static string GetOrgEmailDomain()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.SystemParameters
                            select m.EmailDomain;


                return model.FirstOrDefault();
            }

        }



        public static string GetEmailDomain(string email)
        {
            int indexOfAt = email.IndexOf('@');
            return email.Substring(indexOfAt + 1);
        }
        public static int GetDefaultRole()
        {
            using (var db = new BORDBEntities())
            {
                var model = db.wzRoles.FirstOrDefault(it => it.DefaultRole == true);
                if (model == null)
                    return 0;

                return model.RoleID;
            }

        }

        public static string GetCurrentUserName()
        {
            //return System.Security.Principal.WindowsIdentity.GetCurrent().Name;
            return HttpContext.Current.User.Identity.Name;
        }

        public static int CreateUser(string userName, string email)
        {
            //create a user in wzUsers
            wzUser user = new wzUser
            {
                UserName = userName,
                EmailAddress = email,
                Surname = userName,
                Active = true,
                Locked = false
            };

            using (var db = new BORDBEntities())
            {

                db.wzUsers.Add(user);

                try
                {
                    db.SaveChanges();
                }
                catch
                {
                    db.wzUsers.Remove(user);
                }


                return user.UserID;
            }
        }


        public static void CreateUserPassword(int userID, string pwdHash)
        {
            wzUserPassword usrpwd = new wzUserPassword
            {
                UserID = userID,
                UserPwd = pwdHash,
                CreateDate = DateTime.Now,
                SessionExpired = false,
                FirstLogin = false,
                Locked = false
            };
            using (var db = new BORDBEntities())
            {
                db.wzUserPasswords.Add(usrpwd);
                try
                {
                    db.SaveChanges();
                }
                catch
                {
                    db.wzUserPasswords.Remove(usrpwd);

                }
            }


        }


        public static int GetUserID(string userName)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.wzUsers.FirstOrDefault(it => it.UserName == userName);
                if (model != null)
                {
                    return model.UserID;
                }

                return 0;
            }
        }

        public static string GetUserName(int userID)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.wzUsers.FirstOrDefault(it => it.UserID == userID);
                if (model != null)
                {
                    return model.UserName;
                }

                return null;
            }
        }

        public static bool IsUserExist(string userName)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.wzUsers
                            where m.UserName.Equals(userName)
                            select m;
                if (model.Count() > 0)
                    return true;
                else
                    return false;
            }
        }

        public static bool IsUserExist(int userID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.wzUsers
                            where m.UserID == userID
                            select m;
                if (model.Count() > 0)
                    return true;
                else
                    return false;
            }
        }

        public static bool IsPasswordLogExist(string userName)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.wzUserPasswords
                            from n in db.wzUsers
                            where m.UserID == n.UserID && n.UserName.Equals(userName)
                            select m;
                if (model.Count() > 0)
                    return true;
                else
                    return false;
            }
        }

        public static bool IsPasswordLogExist(int userId)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.wzUserPasswords
                            where m.UserID.Equals(userId)
                            select m;
                if (model.Count() > 0)
                    return true;
                else
                    return false;
            }
        }

        public static bool IsPasswordExpired(string userName)
        {
            using (var db = new BORDBEntities())
            {
                if (userName == "DataAdmin")
                {
                    return false;
                }
                var model = from m in db.wzUserPasswords
                            from n in db.wzUsers
                            where n.AllowPasswordExpiry && m.UserID == n.UserID && n.UserName == userName && (bool)!m.OutDated && (m.ExpiryDate <= DateTime.Now || (bool)m.Expired)
                            select m;
                if (model.Count() > 0)
                    return true;
                else
                    return false;
            }
        }



        public static bool IsPasswordExpired(int userID)
        {
            using (var db = new BORDBEntities())
            {
                string userName = GetUserName(userID);

                if (userName == "DataAdmin")
                {
                    return false;
                }

                var model = from m in db.wzUserPasswords
                            where m.UserID.Equals(userID) && (bool)!m.OutDated && (m.ExpiryDate <= DateTime.Now || (bool)m.Expired)
                            select m;
                if (model.Count() > 0)
                    return true;
                else
                    return false;
            }
        }


        public static int GetPwdMinLength()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.SystemParameters
                            select m.PwdMinLength;
                try
                {
                    if (model.FirstOrDefault() != null)
                    {
                        return Convert.ToInt32(model.FirstOrDefault());
                    }
                    else
                        return 8;
                }
                catch (Exception e)
                {
                    var msg = e.Message;
                    return 8;
                }
            }
        }


        public static bool AllowPwdChange()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.SystemParameters
                            select m;
                try
                {
                    if (model.FirstOrDefault() != null)
                    {
                        return Convert.ToBoolean(model.FirstOrDefault().AllowPwdChange);
                    }
                    else
                        return true;
                }
                catch (Exception e)
                {
                    var msg = e.Message;
                    return true;
                }
            }
        }


        public static int GetPwdMinHistory()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.SystemParameters
                            select m.PwdMinHistory;
                try
                {
                    if (model.FirstOrDefault() != null)
                    {
                        return Convert.ToInt32(model.FirstOrDefault());
                    }
                    else
                        return 80;
                }
                catch (Exception e)
                {
                    var msg = e.Message;
                    return 80;
                }
            }

        }

        public static int GetPwdMinLife()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.SystemParameters
                            select m.MaximumLoginAfterPwdExpiry;
                try
                {
                    if (model.FirstOrDefault() != null)
                    {
                        return Convert.ToInt32(model.FirstOrDefault());
                    }
                    else
                        return 0;
                }
                catch (Exception e)
                {
                    var msg = e.Message;
                    return 0;
                }
            }

        }

        public static bool SearchPwdHistory(int userID, string password)
        {

            using (var db = new BORDBEntities())
            {
                //get the password history setting
                int pwdHistory = GetPwdMinHistory();

                //get all passwords for the selected user arranged in descending order of creation date
                var model = (from m in db.wzUserPasswords
                             where m.UserID == userID && !(bool)m.FirstLogin
                             orderby m.CreateDate descending
                             select m).ToList();
                //search for any previous password that is similar to the selected password

                int i = 0;
                while (i < pwdHistory && i < model.Count)
                {
                    wzUserPassword pwd = model[i];
                    if (!VerifyHashedPassword(pwd.UserPwd, password))
                    {
                        i++;
                    }
                    else
                    {
                        return true; //this means there is an existing similar password within the history period
                    }
                }

                return false; //this means there is no similar password in the listed ones
            }

        }

        public static bool AllowNewPwd(string userName)
        {
            using (var db = new BORDBEntities())
            {
                int userID = GetUserID(userName);
                int pwdMinLife = GetPwdMinLife();

                var model = (from m in db.wzUserPasswords
                             where m.UserID == userID && !(bool)m.FirstLogin
                             orderby m.CreateDate descending
                             select m).ToList();
                if (model.Count > 0)
                {
                    DateTime newDate = ((DateTime)model[0].CreateDate).AddDays(pwdMinLife);
                    if (newDate > DateTime.Now) return false;
                }

                return true;
            }
        }

        public static bool ValidatePwd(string userName, string password)
        {
            using (var db = new BORDBEntities())
            {
                int userID = GetUserID(userName);

                if (!AllowPwdChange()) return false;

                //check if a new password is allowed
                if (!AllowNewPwd(userName)) return false;

                //check password length
                if (password.Length < GetPwdMinLength()) return false;

                //check password complexity
                if (!IsPwdComplex(password)) return false;

                //check password history
                if (SearchPwdHistory(userID, password)) return false;

                return true;
            }
        }

        public static bool ValidatePwd(string userName, string password, out string msg)
        {
            using (var db = new BORDBEntities())
            {
                int userID = GetUserID(userName);



                //check if a new password is allowed
                if (!AllowNewPwd(userName))
                {
                    msg = "The password violates the security policy on new password lifetime!";
                    return false;
                }

                //check password length
                if (password.Length < GetPwdMinLength())
                {
                    msg = "The password length must be greater than " + GetPwdMinLength().ToString();
                    return false;
                }

                //check password complexity
                if (!IsPwdComplex(password))
                {
                    msg = "The new password violates the security policy on password complexity!";
                    return false;
                };

                //check password history
                if (SearchPwdHistory(userID, password))
                {
                    msg = "The selected password has already been used. Please try another one.";
                    return false;
                }

                msg = "The selected password is valid!";
                return true;
            }
        }

        public static bool AllowConcurrentLogins()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.SystemParameters
                            select m.AllowConcurrentLogins;
                try
                {
                    if (model.FirstOrDefault())
                    {
                        return Convert.ToBoolean(model.FirstOrDefault());
                    }
                    else
                        return false;
                }
                catch (Exception e)
                {
                    var msg = e.Message;
                    return false;
                }

            }


        }

        public static bool LogAccessEvents()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.SystemParameters
                            select m.AuditLogAccessEvents;
                try
                {
                    if (model.FirstOrDefault())
                    {
                        return Convert.ToBoolean(model.FirstOrDefault());
                    }
                    else
                        return false;
                }
                catch (Exception e)
                {
                    var msg = e.Message;
                    return false;
                }
            }
        }

        public static bool LogDataChanges()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.SystemParameters
                            select m.AuditLogDataChanges;
                try
                {
                    if (model.FirstOrDefault())
                    {
                        return Convert.ToBoolean(model.FirstOrDefault());
                    }
                    else
                        return false;
                }
                catch (Exception e)
                {
                    var msg = e.Message;
                    return false;
                }
            }
        }

        public static bool LogPageAccess()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.SystemParameters
                            select m.AuditLogPageAccess;
                try
                {
                    if (model.FirstOrDefault())
                    {
                        return Convert.ToBoolean(model.FirstOrDefault());
                    }
                    else
                        return false;
                }
                catch (Exception e)
                {
                    var msg = e.Message;
                    return false;
                }
            }
        }


        public static bool ForcePwdChangeOnFirsttLogin()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.SystemParameters
                            select m.PwdChangeOnFirstLogin;
                try
                {
                    if (model.FirstOrDefault())
                    {
                        return Convert.ToBoolean(model.FirstOrDefault());
                    }
                    else
                        return false;
                }
                catch (Exception e)
                {
                    return false;
                }

            }
        }


        public static int GetPwdMaxLoginAttempts()
        {
            using (var db = new BORDBEntities())
            {
                try
                {
                    var model = from m in db.SystemParameters
                                select m.PwdMaxLoginAttempts;

                    if (model.FirstOrDefault() != null)
                    {
                        return Convert.ToInt32(model.FirstOrDefault());
                    }
                    else
                        return 3;
                }
                catch (Exception e)
                {
                    var message = e.Message;
                }

                return 3;
            }

        }

        public static int GetPwdWarningDays()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.SystemParameters
                            select m.PwdWarningDays;

                if (model.FirstOrDefault() != null)
                {
                    return Convert.ToInt32(model.FirstOrDefault());
                }
                else
                    return 14;
            }


        }

        public static double GetSessionTimeout()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.SystemParameters
                            select m.SessionTimeout;

                if (model.FirstOrDefault() != null)
                {
                    return Convert.ToDouble(model.FirstOrDefault());
                }
                else
                    return 240;
            }


        }

        public static int GetPwdExpiryPeriod()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.SystemParameters
                            select m.PwdExpiryPeriod;

                if (model.FirstOrDefault() != null)
                {
                    return Convert.ToInt32(model.FirstOrDefault());
                }
                else
                    return 90;

            }
        }

        public static string GetPwdStrength()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.SystemParameters
                            select m.PwdStrength;

                if (model.FirstOrDefault() != null)
                {
                    return model.FirstOrDefault();
                }
                else
                    return null;
            }

        }

        public static bool GetDetailedAuditOn()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.SystemParameters
                            select m;

                if (model.FirstOrDefault() != null)
                {
                    return model.FirstOrDefault().DetailedAuditOn;
                }
                else
                    return false;
            }
        }


        public static bool ShowPasswordExpiryWarning(string userName)
        {
            using (var db = new BORDBEntities())
            {
                if (userName == "DataAdmin")
                {
                    return false;
                }
                int pwdWarnDays = GetPwdWarningDays();

                DateTime maxWarnDate = DateTime.Now.Add(new TimeSpan(pwdWarnDays, 0, 0, 0, 0));

                var model = from m in db.wzUserPasswords
                            from n in db.wzUsers
                            where n.AllowPasswordExpiry && m.UserID == n.UserID && n.UserName.Equals(userName) && !(bool)m.OutDated && m.ExpiryDate <= maxWarnDate
                            select m;
                if (model.Count() > 0)
                    return true;
                else
                    return false;
            }
        }


        public static int GetPwdExpiryDays(int userId)
        {
            using (var db = new BORDBEntities())
            {
                DateTime curDate = DateTime.Now.Add(new TimeSpan(0, 0, 0, 0, 0));
                var model = (from m in db.wzUserPasswords
                             where m.UserID.Equals(userId) && (bool)!m.OutDated
                             select m).FirstOrDefault();

                if (model != null)
                {
                    DateTime selDate = (DateTime)model.ExpiryDate;
                    int pwdExpiryDays = (selDate - curDate).Days;
                    //var dys = model.ToList()[0].pwdExpiryDays;
                    return pwdExpiryDays;
                }
                else
                    return 0;
            }

        }

        public static int GetPwdExpiryDays(string userName)
        {
            using (var db = new BORDBEntities())
            {
                DateTime curDate = DateTime.Now.Add(new TimeSpan(0, 0, 0, 0, 0));
                var model = (from m in db.wzUserPasswords
                             from n in db.wzUsers
                             where m.UserID == n.UserID && n.UserName.Equals(userName) && (bool)!m.OutDated
                             select m).FirstOrDefault();

                if (model != null)
                {
                    DateTime selDate = (DateTime)model.ExpiryDate;
                    int pwdExpiryDays = (selDate - curDate).Days;
                    //var dys = model.ToList()[0].pwdExpiryDays;
                    return pwdExpiryDays;
                }
                else
                    return 0;
            }

        }

        public static bool IsUser(string username)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.wzUsers
                            where m.UserName.Equals(username)
                            select m;

                var cnt = model.Count();
                if (cnt == 0)
                    return false;
                else
                    return true;
            }
            //return (model.Count() != 0);


        }

        public static bool IsUser(int userID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.wzUsers
                            where m.UserID.Equals(userID)
                            select m;

                var cnt = model.Count();
                if (cnt == 0)
                    return false;
                else
                    return true;
            }
            //return (model.Count() != 0);


        }

        public static void CreateAuditLog(int eventType, string auditDetail, string auditObject, string userName, int roleID = 0, int userID = 0)
        {
            bool createAudit = false;

            using (var db = new BORDBEntities())
            {
                string strEventType = "ERROR";
                switch (eventType)
                {
                    case 0:
                        strEventType = "LOGIN";
                        if (LogAccessEvents())
                        {
                            createAudit = true;
                        }

                        break;
                    case 1:
                        strEventType = "INSERT";
                        if (GetDetailedAuditOn())
                        {
                            createAudit = true;
                        }
                        else if (LogDataChanges())
                        {
                            createAudit = true;
                        }
                        break;
                    case 2:
                        strEventType = "UPDATE";
                        if (GetDetailedAuditOn())
                        {
                            createAudit = true;
                        }
                        else if (LogDataChanges())
                        {
                            createAudit = true;
                        }
                        break;
                    case 3:
                        strEventType = "DELETE";
                        if (GetDetailedAuditOn())
                        {
                            createAudit = true;
                        }
                        else if (LogDataChanges())
                        {
                            createAudit = true;
                        }
                        break;
                    case 4:
                        strEventType = "BROWSE";
                        if (GetDetailedAuditOn())
                        {
                            createAudit = true;
                        }
                        else if (LogPageAccess())
                        {
                            createAudit = true;
                        }
                        break;
                    case 5:
                        strEventType = "RUN_PROGRAM";
                        if (GetDetailedAuditOn())
                        {
                            createAudit = true;
                        }
                        break;
                    case 6:
                        strEventType = "NOTAUTHORIZED";
                        createAudit = true;
                        break;
                    case 7:
                        strEventType = "ERROR";
                        if (GetDetailedAuditOn())
                        {
                            createAudit = true;
                        }
                        break;
                    case 8:
                        strEventType = "LOGOFF";
                        createAudit = true;
                        break;
                    case 9:
                        strEventType = "REGISTER";
                        createAudit = true;
                        break;
                    case 10:
                        strEventType = "LOGIN_FAILURE";
                        createAudit = true;
                        break;

                }

                if (createAudit)
                {
                    wzAuditTrail audit = new wzAuditTrail
                    {
                        AuditDate = DateTime.Now,
                        AuditDetail = auditDetail,
                        AuditEvent = strEventType,
                        AuditObject = auditObject,
                        UserID = userID,
                        UserName = userName,
                        UserRoleID = roleID,
                        IPAddress = GetIPAddress()
                    };

                    db.wzAuditTrails.Add(audit);

                    try
                    {
                        db.SaveChanges();
                    }
                    catch
                    {
                        db.wzAuditTrails.Remove(audit);
                        return;
                    }
                }

            }
        }

        public static void CreateDetailedAuditLog(int eventType, string auditDetail, string auditObject, string userName, int roleID = 0, int userID = 0)
        {
            bool createAudit = false;

            using (var db = new BORDBEntities())
            {

                string strEventType = "ERROR";
                switch (eventType)
                {
                    case 0:
                        strEventType = "LOGIN";
                        if (LogAccessEvents())
                        {
                            createAudit = true;
                        }

                        break;
                    case 1:
                        strEventType = "INSERT";
                        if (GetDetailedAuditOn())
                        {
                            createAudit = true;
                        }
                        else if (LogDataChanges())
                        {
                            createAudit = true;
                        }
                        break;
                    case 2:
                        strEventType = "UPDATE";
                        if (GetDetailedAuditOn())
                        {
                            createAudit = true;
                        }
                        else if (LogDataChanges())
                        {
                            createAudit = true;
                        }
                        break;
                    case 3:
                        strEventType = "DELETE";
                        if (GetDetailedAuditOn())
                        {
                            createAudit = true;
                        }
                        else if (LogDataChanges())
                        {
                            createAudit = true;
                        }
                        break;
                    case 4:
                        strEventType = "BROWSE";
                        if (GetDetailedAuditOn())
                        {
                            createAudit = true;
                        }
                        else if (LogPageAccess())
                        {
                            createAudit = true;
                        }
                        break;
                    case 5:
                        strEventType = "RUN_PROGRAM";
                        if (GetDetailedAuditOn())
                        {
                            createAudit = true;
                        }
                        break;
                    case 6:
                        strEventType = "NOTAUTHORIZED";
                        createAudit = true;
                        break;
                    case 7:
                        strEventType = "ERROR";
                        if (GetDetailedAuditOn())
                        {
                            createAudit = true;
                        }
                        break;
                    case 8:
                        strEventType = "LOGOFF";
                        createAudit = true;
                        break;
                    case 9:
                        strEventType = "REGISTER";
                        createAudit = true;
                        break;
                    case 10:
                        strEventType = "LOGIN_FAILURE";
                        createAudit = true;
                        break;

                }

                if (createAudit)
                {
                    wzAuditTrail audit = new wzAuditTrail
                    {
                        AuditDate = DateTime.Now,
                        AuditDetail = auditDetail,
                        AuditEvent = strEventType,
                        AuditObject = auditObject,
                        UserID = userID,
                        UserName = userName,
                        UserRoleID = roleID,
                        IPAddress = GetIPAddress()
                    };

                    db.wzAuditTrails.Add(audit);

                    try
                    {
                        db.SaveChanges();
                    }
                    catch
                    {
                        db.wzAuditTrails.Remove(audit);
                        return;
                    }
                }

            }
        }

        /// <summary>
        /// checks for any existing active user logins
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public static bool UserLoginExists(string userName)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.wzLogins
                             where m.UserName == userName
                             select m).ToList();
                if (model.Count() > 0)
                {
                    return true;
                }
            }

            return false;
        }

        public static void DeactivateLogin(string userName)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.wzLogins
                             where m.UserName == userName
                             select m).ToList();

                for (int i = 0; i < model.Count(); i++)
                {
                    wzLogin login = model[i];
                    login.Active = false;
                    db.Entry(login).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();
                }
                
            }

            
        }

        /// <summary>
        /// used to update a user's login to ensure it is current
        /// </summary>
        /// <param name="username"></param>
        public static void UpdateUserLogin(string userName)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.wzLogins
                             where m.UserName == userName
                             select m).ToList();
                for (int i = 0; i < model.Count(); i++)
                {
                    wzLogin item = model[i];
                    item.LogDate = DateTime.Now;
                    db.Entry(item).State = System.Data.Entity.EntityState.Modified;

                    db.SaveChanges();
                }
            }
        }

        public static int CreateLogin(string userName, string sessionID)
        {

            using (var db = new BORDBEntities())
            {
                //get the concurrent login setting
                bool allowConcurrentLogins = AllowConcurrentLogins();

                if (!allowConcurrentLogins)
                {
                    //remove any existing logins
                    var model = (from m in db.wzLogins
                                 where m.UserName == userName
                                 select m).ToList();

                    for (int i = 0; i < model.Count(); i++)
                    {
                        wzLogin item = model[i];
                        db.wzLogins.Remove(item);
                        db.SaveChanges();
                    }

                }
                wzLogin login = new wzLogin
                {
                    UserID = SecurityDataProvider.GetUserID(userName),
                    UserName = userName,
                    LogDate = DateTime.Now,
                    SessionID = sessionID,
                    Active = true


                };

                db.wzLogins.Add(login);
                try
                {
                    db.SaveChanges();
                    return login.LoginID;
                }
                catch
                {
                    db.wzLogins.Remove(login);

                }

                return 0;
            }
        }

        public static bool IsValidSession(string userName, string sessionID, int loginID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.wzLogins
                             where m.UserName == userName && m.SessionID == sessionID && m.Active && m.LoginID == loginID
                             select m).ToList();

                if (model.Count() > 0)
                {
                    return true;
                }

                return false;
            }
        }

        public static void RemoveLogin(string userName, string sessionID, int loginID)
        {
            using (var db = new BORDBEntities())
            {
                //remove any existing logins
                var model = (from m in db.wzLogins
                             where m.UserName == userName && m.SessionID == sessionID && m.LoginID == loginID
                             select m).ToList();

                for (int i = 0; i < model.Count(); i++)
                {
                    wzLogin item = model[i];
                    db.wzLogins.Remove(item);
                    db.SaveChanges();
                }

                return;
            }
        }

        public static string GetIPAddress()
        {
            string hostName = System.Net.Dns.GetHostName();
            string ipAddresses = "";
            System.Net.IPAddress[] ff = System.Net.Dns.GetHostEntry(hostName).AddressList;
            for (int i = 0; i < ff.Count(); i++)
            {
                ipAddresses = ipAddresses + "; " + ff[i].ToString();

            }
            return ipAddresses;

        }

        public static string HashPassword(string password)
        {
            byte[] salt;
            byte[] buffer2;
            if (password == null)
            {
                throw new ArgumentNullException("password");
            }
            using (Rfc2898DeriveBytes bytes = new Rfc2898DeriveBytes(password, 0x10, 0x3e8))
            {
                salt = bytes.Salt;
                buffer2 = bytes.GetBytes(0x20);
            }
            byte[] dst = new byte[0x31];
            Buffer.BlockCopy(salt, 0, dst, 1, 0x10);
            Buffer.BlockCopy(buffer2, 0, dst, 0x11, 0x20);
            return Convert.ToBase64String(dst);
        }


        public static bool VerifyHashedPassword(string hashedPassword, string password)
        {
            byte[] buffer4;
            if (hashedPassword == null)
            {
                return false;
            }
            if (password == null)
            {
                throw new ArgumentNullException("password");
            }
            byte[] src = Convert.FromBase64String(hashedPassword);
            if ((src.Length != 0x31) || (src[0] != 0))
            {
                return false;
            }
            byte[] dst = new byte[0x10];
            Buffer.BlockCopy(src, 1, dst, 0, 0x10);
            byte[] buffer3 = new byte[0x20];
            Buffer.BlockCopy(src, 0x11, buffer3, 0, 0x20);
            using (Rfc2898DeriveBytes bytes = new Rfc2898DeriveBytes(password, dst, 0x3e8))
            {
                buffer4 = bytes.GetBytes(0x20);
            }
            return AreHashesEqual(buffer3, buffer4);
        }

        private const int SaltByteSize = 24;
        private const int HashByteSize = 24;
        private const int HasingIterationsCount = 10101;


        public static string HashPassword1(string password)
        {
            // http://stackoverflow.com/questions/19957176/asp-net-identity-password-hashing

            byte[] salt;
            byte[] buffer2;
            if (password == null)
            {
                throw new ArgumentNullException("password");
            }
            using (Rfc2898DeriveBytes bytes = new Rfc2898DeriveBytes(password, SaltByteSize, HasingIterationsCount))
            {
                salt = bytes.Salt;
                buffer2 = bytes.GetBytes(HashByteSize);
            }
            byte[] dst = new byte[(SaltByteSize + HashByteSize) + 1];
            Buffer.BlockCopy(salt, 0, dst, 1, SaltByteSize);
            Buffer.BlockCopy(buffer2, 0, dst, SaltByteSize + 1, HashByteSize);
            return Convert.ToBase64String(dst);
        }

        public static bool VerifyHashedPassword1(string hashedPassword, string password)
        {
            byte[] _passwordHashBytes;

            int _arrayLen = (SaltByteSize + HashByteSize) + 1;

            if (hashedPassword == null)
            {
                return false;
            }

            if (password == null)
            {
                throw new ArgumentNullException("password");
            }

            byte[] src = Convert.FromBase64String(hashedPassword);

            if ((src.Length != _arrayLen) || (src[0] != 0))
            {
                return false;
            }

            byte[] _currentSaltBytes = new byte[SaltByteSize];
            Buffer.BlockCopy(src, 1, _currentSaltBytes, 0, SaltByteSize);

            byte[] _currentHashBytes = new byte[HashByteSize];
            Buffer.BlockCopy(src, SaltByteSize + 1, _currentHashBytes, 0, HashByteSize);

            using (Rfc2898DeriveBytes bytes = new Rfc2898DeriveBytes(password, _currentSaltBytes, HasingIterationsCount))
            {
                _passwordHashBytes = bytes.GetBytes(SaltByteSize);
            }

            return AreHashesEqual(_currentHashBytes, _passwordHashBytes);

        }

        private static bool AreHashesEqual(byte[] firstHash, byte[] secondHash)
        {
            int _minHashLength = firstHash.Length <= secondHash.Length ? firstHash.Length : secondHash.Length;
            var xor = firstHash.Length ^ secondHash.Length;
            for (int i = 0; i < _minHashLength; i++)
                xor |= firstHash[i] ^ secondHash[i];
            return 0 == xor;
        }

        public static bool IsPwdComplex(string password)
        {
            string pwdComplexity = GetPwdStrength();
            Regex rx = new Regex(@"^.*(?=.*[a-z]).*(?=.*[A-Z]).*(?=.*[0-9]).*(?=.*[\W]).*$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

            switch (pwdComplexity)
            {
                case "VERY STRONG":
                    rx = new Regex(@"^.*(?=.*[a-z]).*(?=.*[A-Z]).*(?=.*[0-9]).*(?=.*[\W]).*$", RegexOptions.Compiled | RegexOptions.IgnoreCase);
                    break;
                case "STRONG":
                    rx = new Regex(@"^.*(?=.*[a-z]).*(?=.*[A-Z]).*(?=.*[0-9]).*$", RegexOptions.Compiled | RegexOptions.IgnoreCase);
                    break;
                case "GOOD":
                    rx = new Regex(@"^.*(?=.*[a-z]).*(?=.*[A-Z]).*$", RegexOptions.Compiled | RegexOptions.IgnoreCase);
                    break;
            }

            MatchCollection matches = rx.Matches(password);

            if (matches.Count >= 1)
            {
                return true;
            }

            return false;
        }



    }
}