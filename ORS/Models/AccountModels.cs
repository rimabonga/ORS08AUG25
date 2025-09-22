using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Globalization;
using System.Web.Mvc;
using System.Web.Security;
using Microsoft.AspNet.Identity;

namespace ORS.Models {
    
 
    public class SendCodeViewModel
    {
        public string SelectedProvider { get; set; }
        public ICollection<System.Web.Mvc.SelectListItem> Providers { get; set; }
        public string ReturnUrl { get; set; }
        public bool RememberMe { get; set; }
    }
    public class VerifyCodeViewModel
    {
        [Required]
        public string Provider { get; set; }

        [Required]
        [Display(Name = "Code")]
        public string Code { get; set; }
        public string ReturnUrl { get; set; }

        [Display(Name = "Remember this browser?")]
        public bool RememberBrowser { get; set; }

        public bool RememberMe { get; set; }
    }
    public class ExternalLoginListViewModel
    {
        public string ReturnUrl { get; set; }
    }
    public class ExternalLoginConfirmationViewModel
    {
        [Required]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }
    public class ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }
    public class ResetPasswordViewModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [System.ComponentModel.DataAnnotations.Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        public string Code { get; set; }
    }

 
    public class ChangePasswordModel {
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Current password")]
        public string OldPassword { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 4)]
        [DataType(DataType.Password)]
        [Display(Name = "New password")]
        public string NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm new password")]
        [System.ComponentModel.DataAnnotations.Compare("NewPassword", ErrorMessage = "The new password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
    }

    public class LoginModel {
        [Required]
        [Display(Name = "User name")]
        public string UserName { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        bool? rememberMe;
        [Display(Name = "Remember me?")]
        public bool? RememberMe {
            get { return rememberMe ?? false; }
            set { rememberMe = value; }
        }
    }

    public class RegisterModel {

        

        [Required]
        [RegularExpression("\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*", ErrorMessage = "Please enter a valid email address.")]
        [DataType(DataType.EmailAddress)]
        [Display(Name = "Email address")]
        public string Email { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [System.ComponentModel.DataAnnotations.Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
        [Display(Name = "User name")]
        public string UserName { get; set; }

    }

    public class OverrideVM
    {
        public int OverrideID { get; set; }
        public string Email { get; set; }
        public bool AllowDuplicate { get; set; }
        public string Reason { get; set; }
        
    }
    
    public class RowAuditLog
    {
        public RowAuditLog()
        {
            CreateDate = DateTime.Now;
            LastUpdateDate = DateTime.Now;
            CreatedBy = System.Web.HttpContext.Current.User.Identity.GetUserName();

        }
        public string CreatedBy;
        public Nullable<System.DateTime> CreateDate;
        public string LastUpdatedBy;
        public Nullable<System.DateTime> LastUpdateDate;
    }
    public class UserViewModel : RowAuditLog
    {

        [Key]
        public int UserID { get; set; }
        [Required]
        [Display(Name = "Login Name")]
        [StringLength(50, ErrorMessage = "The login name should not exceed 50 characters")]
        public string UserName { get; set; }

        [Display(Name = "Employee Number")]
        public string EmployeeNo { get; set; }

        [Required]
        [RegularExpression("\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*", ErrorMessage = "Please enter a valid email address.")]
        [DataType(DataType.EmailAddress)]
        [Display(Name = "Email address")]
        public string EmailAddress { get; set; }

        [DisplayName("First Name")]
        public string FirstName { get; set; }

        [DisplayName("Surname")]
        public string Surname { get; set; }

        public string Phone { get; set; }

        public string Gender { get; set; }
        public string Status { get; set; }

        [DisplayName("Name Prefix")]
        public string Prefix { get; set; }
        [Required]
        public int RoleID { get; set; }

        [Required]
        [DisplayName("Password")]
        [DataType(DataType.Password)]
        [RegularExpression("^(?=.*[A-Z])(?=.*\\d)(?=.*[a-z])(?=.*\\W).{7,15}$", ErrorMessage = "Invalid password format")]
        public string NewPassword { get; set; }


        [DisplayName("Confirm Password")]
        [DataType(DataType.Password)]
        [System.ComponentModel.DataAnnotations.Compare("NewPassword", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
        public Nullable<System.DateTime> InActiveAfter { get; set; }
        public string UserType { get; set; }
        public bool Active { get; set; }
        public bool Locked { get; set; }
        public string Organization { get; set; }
        public bool AllowPasswordExpiry { get; set; }
        public UserViewModel()
        {
            AllowPasswordExpiry = true;
        }
    }


    public class UserDetailVM
    {

        [Key]
        public int UserID { get; set; }
        [Display(Name = "Login Name")]
        public string UserName { get; set; }

        [Display(Name = "Employee Number")]
        public string EmployeeNo { get; set; }

        [Display(Name = "Email address")]
        public string EmailAddress { get; set; }

        [DisplayName("First Name")]
        public string FirstName { get; set; }

        [DisplayName("Surname")]
        public string Surname { get; set; }

        public string Phone { get; set; }

        public string Gender { get; set; }
        public string Active { get; set; }

        [DisplayName("Name Prefix")]
        public string Prefix { get; set; }
        [Required]
        public int RoleID { get; set; }
        public Nullable<System.DateTime> InActiveAfter { get; set; }
        public string UserType { get; set; }
        public bool Locked { get; set; }
        public string Organization { get; set; }
    }
    public class UserEditViewModel
    {

        public UserEditViewModel()
        {
            LastUpdateDate = DateTime.Now;
            LastUpdatedBy = "rmataka";
        }
        [Key]
        public int UserID { get; set; }

        public string UserName { get; set; }

        [Display(Name = "Employee Number")]
        public string EmployeeNo { get; set; }


        [RegularExpression("\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*", ErrorMessage = "Please enter a valid email address.")]
        [DataType(DataType.EmailAddress)]
        [Display(Name = "Email address")]
        public string EmailAddress { get; set; }

        [DisplayName("First Name")]
        public string FirstName { get; set; }
        [DisplayName("Middle Name")]
        public string MiddleName { get; set; }

        [DisplayName("Surname")]
        public string Surname { get; set; }

        public string Phone { get; set; }

        public string Gender { get; set; }
        public bool Active { get; set; }
        public bool Locked { get; set; }

        [DisplayName("Name Prefix")]
        public string Prefix { get; set; }
        [DisplayName("Designation")]
        public string Designation { get; set; }

        public string UserType { get; set; }

        [DisplayName("Password")]
        [DataType(DataType.Password)]
        [RegularExpression("^(?=.*[A-Z])(?=.*\\d)(?=.*[a-z])(?=.*\\W).{7,15}$", ErrorMessage = "Invalid password format")]
        public string NewPassword { get; set; }


        [DisplayName("Confirm Password")]
        [DataType(DataType.Password)]
        [System.ComponentModel.DataAnnotations.Compare("NewPassword", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        public string LastUpdatedBy;
        public DateTime LastUpdateDate;
        public Nullable<System.DateTime> InActiveAfter { get; set; }
        public string Organization { get; set; }
        public bool AllowPasswordExpiry { get; set; }

    }

    public class UnlockAccountModel
    {
        [Key]
        [Required]
        public int UserID { get; set; }
        [Display(Name = "User name")]
        public string UserName { get; set; }
        public string Status { get; set; }
    }

    public class DeleteAccountModel
    {
        [Key]
        [Required]
        [Display(Name = "User name")]
        public string UserName { get; set; }
    }

    public class EnableAccountModel
    {
        [Key]
        [Required]
        public int UserID { get; set; }

        [Display(Name = "User name")]
        public string UserName { get; set; }
        public bool Active { get; set; }
        public string Status { get; set; }
        public Nullable<System.DateTime> InActiveAfter { get; set; }
    }
    public class PasswordExpiryWarningModel
    {



        [DisplayName("Change Password?")]
        public bool ShouldChangePassword { get; set; }
        [DisplayName("Return Url")]
        public string ReturnPath { get; set; }


    }


    public partial class wzLoginVM
    {
        public int LoginID { get; set; }
        public Nullable<int> UserID { get; set; }
        public string UserName { get; set; }
        public System.DateTime LogDate { get; set; }
        public string SessionID { get; set; }
        public bool Active { get; set; }
    }

    public class SelectUserVM
    {

        [Key]
        public int UserID { get; set; }
        [Display(Name = "Login Name")]
        public string UserName { get; set; }

        [Display(Name = "Employee Number")]
        public string EmployeeNo { get; set; }

        [Display(Name = "Email address")]
        public string EmailAddress { get; set; }

        [DisplayName("First Name")]
        public string FirstName { get; set; }

        [DisplayName("Surname")]
        public string Surname { get; set; }

        public string Phone { get; set; }

        public string Gender { get; set; }
        public string Active { get; set; }

        [DisplayName("Name Prefix")]
        public string Prefix { get; set; }
        [Required]
        public int RoleID { get; set; }
        public Nullable<System.DateTime> InActiveAfter { get; set; }
        public string UserType { get; set; }
        public bool Locked { get; set; }


    }

    public class SelectUserRoleVM
    {

        [Key]
        public int UserID { get; set; }
        public string UserName { get; set; }
        public bool Active { get; set; }
        public System.DateTime StartDate { get; set; }
        public int RoleID { get; set; }
        public Nullable<System.DateTime> InActiveAfter { get; set; }


    }
    public class ChangePasswordVM
    {
        [Key]
        public int UserID { get; set; }
        public string UserName { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 8)]
        [DataType(DataType.Password)]
        [Display(Name = "New password")]
        public string NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm new password")]
        [System.ComponentModel.DataAnnotations.Compare("NewPassword", ErrorMessage = "The new password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
    }
}