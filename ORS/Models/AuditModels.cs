using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ORS.Models
{
    public class wzAuditTrailVM
    {
        public int AuditID { get; set; }
        public System.DateTime AuditDate { get; set; }
        public int UserID { get; set; }
        public string AuditEvent { get; set; }
        public string AuditObject { get; set; }
        public string AuditDetail { get; set; }
        public string UserName { get; set; }
        public Nullable<int> UserRoleID { get; set; }
    }

    public class wzAuditSearchVM
    {
        public int AuditID { get; set; }
        public Nullable<DateTime> StartDate { get; set; }
        public Nullable<DateTime> EndDate { get; set; }
        public string AuditEvent { get; set; }
        public string AuditObject { get; set; }
        public string UserName { get; set; }
        public Nullable<int> RoleID { get; set; }
        public string SelectedAction { get; set; }
        public string SelectedAuditID { get; set; }
        public string SelectedOperand { get; set; }
    }


    enum AuditEventType
    {
        LOGIN,
        INSERT,
        UPDATE,
        DELETE,
        BROWSE,
        RUN_PROGRAM,
        NOTAUTHORIZED,
        ERROR,
        LOGOFF,
        REGISTER,
        LOGINFAILURE

    }


}