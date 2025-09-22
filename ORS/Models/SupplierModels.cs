using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ORS.Models
{

    public class SupplierVM
    {
        [Key]
        public int SupplierID { get; set; }
        [DisplayName("Type")]
        public string SupplierType { get; set; }
        [DisplayName("Supplier Name")]
        public string SupplierName { get; set; }
        [DisplayName("Contact Name")]
        public string ContactName { get; set; }
        [DisplayName("Designation")]
        public string ContactDesignation { get; set; }
        [DisplayName("Contact Phone")]
        public string ContactPhone { get; set; }
        [DisplayName("Contact Email")]
        public string ContactEmail { get; set; }
        [DisplayName("Address")]
        public string ContactAddress { get; set; }
        [DisplayName("Department")]
        public string ContactDepartment { get; set; }
        public bool Enabled { get; set; }
        public string UserName { get; set; }
        public Nullable<int> UserID { get; set; }
        public int OrgID { get; set; }
    }


    public class SupplierOrgVM
    {
        [Key]
        public int OrgID { get; set; }
        public string SupplierName { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public bool InternalSupplier { get; set; }
        public string Directorate { get; set; }
        public string Department { get; set; }
        public bool Enabled { get; set; }
    }
}