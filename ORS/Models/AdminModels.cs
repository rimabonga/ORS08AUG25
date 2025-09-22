using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ORS.Models
{
    public partial class SystemParameterVM
    {
        public int ID { get; set; }
        public Nullable<short> PwdMinLength { get; set; }
        public Nullable<short> PwdExpiryPeriod { get; set; }
        public Nullable<short> PwdMaxLoginAttempts { get; set; }
        public Nullable<short> PwdMinHistory { get; set; }
        public string PwdStrength { get; set; }
        public string PwdWeak { get; set; }
        public string PwdStrong { get; set; }
        public string PwdVeryStrong { get; set; }
        public Nullable<short> PwdWarningDays { get; set; }
        public Nullable<bool> AuditLogAccessEvents { get; set; }
        public Nullable<bool> AuditLogPageAccess { get; set; }
        public Nullable<bool> AuditLogDataChanges { get; set; }
        public Nullable<bool> AuditAllowLogPurge { get; set; }
        public Nullable<short> AuditMinLogRetentionPeriod { get; set; }
        public Nullable<short> AuditMinDataRetentionPeriod { get; set; }
        public Nullable<bool> StoreRSAKeysOnDB { get; set; }
        public string RSAKeysLocation { get; set; }
        public Nullable<bool> ApplySignatures { get; set; }
        public string ApplySignatureScope { get; set; }
        public Nullable<bool> AllowPwdChange { get; set; }
        public Nullable<bool> AllowMultipleGroups { get; set; }
        public Nullable<short> MaximumLoginAfterPwdExpiry { get; set; }
        public Nullable<bool> PwdChangeOnFirstLogin { get; set; }
        public string MainFunctionCall { get; set; }
        public string ExceptionFunctionCall { get; set; }
        public Nullable<short> ShutDownTime { get; set; }
        public string ShutDownMessage { get; set; }
        public string SelectRoleCall { get; set; }
        public string EmailDomain { get; set; }

        public Nullable<short> SessionTimeout { get; set; }

        public Nullable<System.DateTime> CreateDate { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> LastUpdateDate { get; set; }
        public string LastUpdatedBy { get; set; }

        public Nullable<bool> AllowConcurrentLogins { get; set; }
        public Nullable<bool> DetailedAuditOn { get; set; }
        public string UnlockAccountBy { get; set; }
        public Nullable<bool> AutoFilterOnAge { get; set; }
        public Nullable<bool> AutoFilterOnExperience { get; set; }
        public Nullable<bool> AutoFilterOnQualification { get; set; }
        public Nullable<bool> AutoFilterOnMajors { get; set; }
        public Nullable<bool> AutoFilterOnCompetence { get; set; }
        public Nullable<bool> AutoFilterOnCourses { get; set; }
        public Nullable<int> MinimumCandidateAge { get; set; }

    }
    public class AppnFilterParamVM
    {
        [Key]
        public int ID { get; set; }
        public bool AutoFilterOnAge { get; set; }
        public bool AutoFilterOnExperience { get; set; }
        public bool AutoFilterOnQualification { get; set; }
        public bool AutoFilterOnMajors { get; set; }
        public bool AutoFilterOnCompetence { get; set; }
        public bool AutoFilterOnCourses { get; set; }
    }

    public class SecurityParamVM
    {
        [Key]
        public int ID { get; set; }
        public Nullable<short> PwdMinLength { get; set; }
        public Nullable<short> PwdExpiryPeriod { get; set; }
        public Nullable<short> PwdMaxLoginAttempts { get; set; }
        public Nullable<short> PwdMinHistory { get; set; }
        public string PwdStrength { get; set; }
        public string PwdWeak { get; set; }
        public string PwdStrong { get; set; }
        public string PwdVeryStrong { get; set; }
        public Nullable<short> PwdWarningDays { get; set; }
        public Nullable<bool> AllowPwdChange { get; set; }
        public Nullable<bool> AllowMultipleGroups { get; set; }
        public Nullable<short> MaximumLoginAfterPwdExpiry { get; set; }
        public Nullable<bool> PwdChangeOnFirstLogin { get; set; }
        public Nullable<short> SessionTimeout { get; set; }
        public string UnlockAccountBy { get; set; }
        public Nullable<bool> AllowConcurrentLogins { get; set; }

    }

    public class AuditParamVM
    {
        [Key]
        public int ID { get; set; }
        public Nullable<bool> AuditLogAccessEvents { get; set; }
        public Nullable<bool> AuditLogPageAccess { get; set; }
        public Nullable<bool> AuditLogDataChanges { get; set; }
        public Nullable<bool> AuditAllowLogPurge { get; set; }
        public Nullable<short> AuditMinLogRetentionPeriod { get; set; }
        public Nullable<short> AuditMinDataRetentionPeriod { get; set; }
        public Nullable<bool> DetailedAuditOn { get; set; }

    }

    public class RSAParamVM
    {
        [Key]
        public int ID { get; set; }
        public Nullable<bool> StoreRSAKeysOnDB { get; set; }
        public string RSAKeysLocation { get; set; }
        public Nullable<bool> ApplySignatures { get; set; }
        public string ApplySignatureScope { get; set; }
    }

    public class OtherParamVM
    {
        [Key]
        public int ID { get; set; }
        public string MainFunctionCall { get; set; }
        public string ExceptionFunctionCall { get; set; }
        public Nullable<short> ShutDownTime { get; set; }
        public string ShutDownMessage { get; set; }
        public string SelectRoleCall { get; set; }
        public string EmailDomain { get; set; }
    }

    public class ListOfValueVM
    {
        [Key]
        public int Id { get; set; }
        public string LOVType { get; set; }
        public string LOVCode { get; set; }
        public string LOVDescription { get; set; }
        public string LOVDetail1 { get; set; }
        public Nullable<int> LOVDetail2 { get; set; }
        public Nullable<bool> SystemDefined { get; set; }
        public string ReturnUrl { get; set; }
        public string LOVDetail3 { get; set; }
        public string LOVDetail4 { get; set; }

    }

    public class CodeTypeVM
    {
        [Key]
        public int Id { get; set; }
        public string CodeType { get; set; }
        public bool SubmitForm { get; set; }
        public CodeTypeVM()
        {
            SubmitForm = false;
        }
    }
}