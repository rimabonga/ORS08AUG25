using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ORS.Models
{
    public class wzFunctVM
    {
        [Key]
        public int FunctID { get; set; }
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public string FunctCode { get; set; }
        public string FunctName { get; set; }
        public string Description { get; set; }
        public Nullable<int> Command { get; set; }
        public string Argument { get; set; }
        public string Tooltip { get; set; }
    }

    public class wzMenuVM
    {
        [Key]
        public int MenuID { get; set; }
        public string MenuCode { get; set; }
        public string MenuText { get; set; }
        public int ParentMenuID { get; set; }
        public string MenuType { get; set; }
        public Nullable<int> FunctID { get; set; }
        public string NavigationUrl { get; set; }
        public bool Visible { get; set; }
        public bool Enabled { get; set; }
        public Nullable<int> SwitchboardID { get; set; }
        public Nullable<int> ItemNumber { get; set; }
        public bool SubmitForm { get; set; }
        public string ControllerName { get; set; }
        public wzMenuVM()
        {
            SubmitForm = false;
        }
    }

    public class wzRoleVM
    {
        [Key]
        public int RoleID { get; set; }
        public string RoleName { get; set; }
        public string Description { get; set; }
        public int MenuID { get; set; }
        public string MenuCode { get; set; }
    }

    public class wzUserRoleVM
    {
        [Key]
        public int UserRoleID { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public System.DateTime StartDate { get; set; }
        public Nullable<System.DateTime> InactiveAfter { get; set; }
        public Nullable<bool> Enabled { get; set; }
    }

    public class LoadFunctsVM
    {
        [Key]
        public int FunctID { get; set; }
        public string ViewPath { get; set; }
    }

    public class SelectRoleVM
    {
        [Key]
        public int RoleID { get; set; }
        public string UserName { get; set; }
    }

    public class RoleMemberVM
    {
        [Key]
        public int UserID { get; set; }
        public string UserName { get; set; }
        public string Name { get; set; }
    }

    public class SelectRolesVM
    {
        public int UserID { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string SelectedRoles { get; set; }
        public bool ConfirmAction { get; set; }
        public System.DateTime StartDate { get; set; }
        public Nullable<System.DateTime> InactiveAfter { get; set; }
        public bool Enabled { get; set; }
    }
}