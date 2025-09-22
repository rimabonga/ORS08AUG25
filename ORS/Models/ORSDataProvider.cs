using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Web;

namespace ORS.Models
{
    public class ORSDataProvider
    {
        //private static BORDBEntities db = new BORDBEntities();

        public static int GTemplateID;
        public static int GInterviewID;
        public static string Error404Message = "The requested item was not found! Please check your search parameters and try again.";
        public static string Error400Message = "The information supplied is not sufficient to return a response";

        #region Stats
        public double CalculateStdDev(List<double> values)
        {
            double ret = 0;

            if (values.Count() > 0)
            {
                //compute the average
                double avg = values.Average();
                //perform sum of (value-avg) squared
                double sum = values.Sum(d => Math.Pow(d - avg, 2));

                //put it all together
                ret = Math.Sqrt((sum) / values.Count() - 1);
            }
            return ret;
        }

        #endregion Stats

        #region Profile Validation


        public static bool IsCandidate(string user)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Candidates
                            where m.UserName == user
                            select m;
                if (model.ToList().Count > 0)
                    return true;
                else
                    return false;
            }
        }

        public static bool MyProfileExists(string userName)
        {
            using (var db = new BORDBEntities())
            {
                Candidate cand = db.Candidates.FirstOrDefault(it => it.UserName == userName);

                return (cand != null);
            }
        }

        public static int MyProfileID(string userName)
        {
            using (var db = new BORDBEntities())
            {
                Candidate cand = db.Candidates.FirstOrDefault(it => it.UserName == userName);
                if (cand != null)
                {
                    return cand.CandidateID;
                }
                return 0;
            }
        }

        public static bool AllowDuplicateProfile(string email)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.DuplicateProfileOverrides.FirstOrDefault(it => it.Email == email);
                if (model != null)
                {
                    return model.AllowDuplicate;
                }

                return false;
            }
        }
        public static bool IDUploadExists(int candidateID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Candidates
                             where m.CandidateID == candidateID && ((m.NationalID != null && m.NIDFront == null) || (m.PassportNo != null && m.PassportImage == null))
                             select m).ToList();

                return model.Count() == 0;
            }
        }

        public static int GetCandidateReferees(int candidateID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Referees
                             where m.CandidateID == candidateID
                             select m).ToList();
                return model.Count();
            }
        }

        public static bool IsQualfnExists(int candidateID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Qualfns
                             where m.CandidateID == candidateID && m.QualfnCopy != null
                             select m).ToList();
                return model.Count() > 0;
            }
        }




        #endregion Profile Validation

        #region Error Handling
        public static ErrorVM CreateMsgObject(string msg, string title = "Message", string prompt = "The operation is aborted", bool showButton = false, string buttonText = "", string actionName = "", string controllerName = "", object routeValue = null)
        {
            //return an error
            ErrorVM e = new ErrorVM
            {

                ErrorMessage = msg,
                LinkText1 = "Home",
                ActionName1 = "Index",
                ControllerName1 = "Home",
                ObjectRouteValues1 = new { },
                LinkText2 = buttonText,
                ActionName2 = actionName,
                ControllerName2 = controllerName,
                ObjectRouteValues2 = routeValue,
                Prompt = prompt,
                Title = title,
                ErrorID = 1,
                ShowButton1 = true,
                ShowButton2 = showButton

            };
            return e;
        }
        #endregion Error Handling

        #region Aggregates

        public static int GetAggregateID(int interviewID, int appnID, int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.AggregateScores
                             from n in db.InterviewSchedules
                             from p in db.Appns
                             where p.AppnID == appnID && p.CandidateID == n.CandidateID && n.InterviewID == interviewID && n.ScheduleID == m.ScheduleID && m.VacancyID == vacID
                             select m.Id).ToList();

                if (model.Count() > 0) return model[0];

                return 0;
            }

        }

        #endregion Aggregates

        #region Lists

        public static IEnumerable GetDiplomaAuthorities()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.ListOfValues
                            where m.LOVType == "Exam Authority" || m.LOVType == "Accredited Vocational" || m.LOVType == "University" || m.LOVType == "Other Tertiary Institution"
                            select new
                            {
                                Code = m.LOVCode,
                                Description = m.LOVDescription
                            };
                return model.ToList();
            }
        }

        public static IEnumerable GetDiplomaInstitutions()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.ListOfValues
                            where m.LOVType == "Non-Accredited Vocational" || m.LOVType == "Accredited Vocational" || m.LOVType == "University" || m.LOVType == "Other Tertiary Institution"
                            select new
                            {
                                Code = m.LOVCode,
                                Description = m.LOVDescription
                            };
                return model.ToList();
            }
        }

        public static bool IsExistingLOV(string lovtype, string lov)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.ListOfValues.FirstOrDefault(it => it.LOVType == lovtype && it.LOVCode == lov);

                if (model == null)
                    return false;
                else
                    return true;
            }
        }

        public static bool IsExistingLOV(string lovtype, string lov, string detail)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.ListOfValues.FirstOrDefault(it => it.LOVType == lovtype && it.LOVCode == lov && it.LOVDetail1 == detail);

                if (model == null)
                    return false;
                else
                    return true;
            }
        }

        public static IEnumerable GetLOVS(string stLovType)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.ListOfValues
                            where m.LOVType == stLovType
                            orderby m.LOVCode
                            select new
                            {
                                Code = m.LOVCode,
                                Description = m.LOVDescription
                            };
                return model.ToList();
            }
        }

        public static IEnumerable GetCodes(string stLovType, string newCode)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.ListOfValues
                            where m.LOVType == stLovType || m.LOVCode == newCode
                            orderby m.LOVCode
                            select new
                            {
                                Code = m.LOVCode,
                                Description = m.LOVDescription
                            };
                return model.ToList();
            }
        }

        public static IEnumerable GetLOVS(string stLovType, string lov1)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.ListOfValues
                            where m.LOVType == stLovType && m.LOVDetail1 == lov1
                            select new
                            {
                                Code = m.LOVCode,
                                Description = m.LOVDescription
                            };
                return model.ToList();
            }
        }

        public static string GetLOVDescription(string stLovType, string lovCode)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.ListOfValues
                             where m.LOVType == stLovType && m.LOVCode == lovCode
                             select m.LOVDescription).FirstOrDefault();
                return model;
            }
        }

        public static IEnumerable GetLOVS(string stLovType, int cols)
        {
            using (var db = new BORDBEntities())
            {

                if (cols == 4)
                {
                    var model = from m in db.ListOfValues
                                where m.LOVType == stLovType

                                select new
                                {
                                    Code = m.LOVCode,
                                    Description = m.LOVDescription,
                                    CodeExt1 = m.LOVDetail1,
                                    CodeExt2 = m.LOVDetail2
                                };
                    return model.ToList();
                }
                else if (cols == 3)
                {
                    var model = from m in db.ListOfValues
                                where m.LOVType == stLovType
                                select new
                                {
                                    Code = m.LOVCode,
                                    Description = m.LOVDescription,
                                    CodeExt1 = m.LOVDetail1
                                };
                    return model.ToList();
                }
                else if (cols == 2)
                {
                    var model = from m in db.ListOfValues
                                where m.LOVType == stLovType
                                orderby m.LOVDescription
                                select new
                                {
                                    Code = m.LOVCode,
                                    Description = m.LOVDescription
                                };
                    return model.ToList();
                }
                else
                {
                    var model = from m in db.ListOfValues
                                where m.LOVType == stLovType
                                orderby m.LOVCode
                                select m.LOVCode;

                    return model.ToList();
                }

            }
        }


        public static IEnumerable GetAwardTypes()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.ListOfValues
                            where m.LOVType == "Award Types"
                            select new
                            {
                                Code = m.LOVCode,
                                Description = m.LOVDescription
                            };
                return model.ToList();
            }
        }

        public static IEnumerable GetAwardTypes(string strParam)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.ListOfValues
                            where m.LOVType == "Award Types" && m.LOVDetail1 == strParam
                            select new
                            {
                                Code = m.LOVCode,
                                Description = m.LOVDescription
                            };
                return model.ToList();
            }
        }

        public static IEnumerable GetAllAwardTypes()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.ListOfValues
                            where m.LOVType == "Award Types" && m.LOVDetail2 != 0
                            orderby m.LOVDetail1, m.Id
                            //group m by new { m.LOVDetail1, m.LOVCode, m.LOVDescription } into lovGrp
                            select new
                            {
                                //Code = lovGrp.Key.LOVCode,
                                //Description = lovGrp.Key.LOVDescription
                                Code = m.LOVCode,
                                Description = m.LOVDescription
                            };
                return model.ToList();
            }
        }

        public static IEnumerable GetAllAwardTypes(string param)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.ListOfValues
                            where m.LOVType == "Award Types" && m.LOVDetail2 != 0 && m.LOVDetail1 == param
                            orderby m.LOVDetail1, m.Id
                            //group m by new { m.LOVDetail1, m.LOVCode, m.LOVDescription } into lovGrp
                            select new
                            {
                                Code = m.LOVCode,
                                Description = m.LOVDescription
                            };
                return model.ToList();
            }
        }

        public static IEnumerable GetCourses()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.ListOfValues
                            where m.LOVType == "Courses"
                            orderby m.LOVDetail2, m.LOVDescription
                            select new
                            {
                                CourseCode = m.LOVCode,
                                CourseDescription = m.LOVDescription
                            };

                return model.ToList();
            }
        }

        public static IEnumerable GetCourses(string strParam)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.ListOfValues
                            where m.LOVType == "Courses" && m.LOVDetail1 == strParam
                            orderby m.LOVDetail2, m.LOVDescription
                            select new
                            {
                                Code = m.LOVCode,
                                Description = m.LOVDescription
                            };
                return model.ToList();
            }
        }

        public static IEnumerable GetAllCourses(string strParam)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.ListOfValues
                            where m.LOVType == "Courses" && m.LOVDetail1 == strParam && m.LOVDetail2 != 0
                            group m by new { m.LOVCode, m.LOVDescription } into lovGrp
                            select new
                            {
                                Code = lovGrp.Key.LOVCode,
                                Description = lovGrp.Key.LOVDescription
                            };
                return model.ToList();
            }
        }

        public static IEnumerable GetAllCourses()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.ListOfValues
                            where m.LOVType == "Courses" && m.LOVDetail2 != 0
                            orderby m.LOVCode, m.LOVDescription
                            group m by new { m.LOVCode, m.LOVDescription } into lovGrp
                            select new
                            {
                                Code = lovGrp.Key.LOVCode,
                                Description = lovGrp.Key.LOVDescription
                            };
                return model.ToList();
            }
        }

        public static IEnumerable GetSchoolCourses()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.ListOfValues
                            where m.LOVType == "Courses" && (m.LOVDetail1 == "Secondary School" || m.LOVDetail1 == "Vocational School")
                            orderby m.LOVDetail2, m.LOVDescription
                            select new
                            {
                                Code = m.LOVCode,
                                Description = m.LOVDescription
                            };
                return model.ToList();
            }
        }

        public static IEnumerable GetUniversities()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.ListOfValues
                            where m.LOVType == "University"
                            orderby m.LOVDetail2, m.LOVDescription
                            select new
                            {
                                Code = m.LOVCode,
                                Description = m.LOVDescription
                            };
                return model.ToList();
            }
        }

        public static IEnumerable GetExamAuthorities()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.ListOfValues
                            orderby m.LOVDetail2, m.LOVDescription
                            where m.LOVType == "Exam Authority"
                            select new
                            {
                                Code = m.LOVCode,
                                Description = m.LOVDescription
                            };
                return model.ToList();
            }
        }

        public static IEnumerable<int> ListInt(int id)
        {
            int[] itemList = { id };
            var item = from m in itemList
                       select m;
            return item.ToList();
        }

        public static IEnumerable<decimal> ListDecimal(decimal id)
        {
            decimal[] itemList = { id };
            var item = from m in itemList
                       select m;
            return item.ToList();
        }

        public static IEnumerable<string> ListString(string id)
        {
            string[] itemList = { id };
            var item = from m in itemList
                       select m;
            return item.ToList();
        }

        public static IEnumerable GetCodeTypes()
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.ListOfValues
                             group m by m.LOVType into codeGroup
                             select new { LOVType = codeGroup.Key }).ToList();
                List<string> lst = new List<string>();

                for (int i = 0; i < model.Count(); i++)
                {
                    lst.Add(model[i].LOVType);
                }
                return lst;
            }
        }

        public static IEnumerable GetApplicationStatuses()
        {
            string[] itemList = { "Received",  "Interviewing", "Onboarding", "Rejected", "Closed" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetAuditEvents()
        {
            string[] itemList = { "LOGIN", "LOGOUT", "CREATE", "UPDATE", "DELETE", "BROWSE", "EXECUTE" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetObjectTypes()
        {
            string[] itemList = { "FORM", "REPORT", "VIEW", "MENU", "PAGE", "INTERNAL SCRIPT", "MACRO", "EXTERNAL SCRIPT" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetInstitutionTypes()
        {
            string[] itemList = { "Secondary", "Tertiary" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetAcademicLevels()
        {
            /*
            string[] itemList = { "Primary School Certificate", "Secondary School Certificate", "High School Certificate", "Post-Primary College Certificate", "Post-Secondary College Certificate", "Diploma", "High Diploma", "Bachelors Degree", "Masters Degree", "PhD", "Professional Certificate" };

            var item = from m in itemList
                       select m;
            return item.ToList();
            */

            using (var db = new BORDBEntities())
            {
                var model = from m in db.ListOfValues
                            where m.LOVType == "Academic Levels"
                            orderby m.LOVDescription
                            select new
                            {
                                Code = m.LOVCode,
                                Description = m.LOVDescription
                            };
                return model.ToList();
            }
        }


        public static IEnumerable GetAllAcademicLevels()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.ListOfValues
                            where m.LOVType == "Academic Levels"
                            orderby m.LOVCode, m.LOVDescription
                            group m by new { m.LOVCode, m.LOVDescription } into lovGrp
                            select new
                            {
                                Code = lovGrp.Key.LOVCode,
                                Description = lovGrp.Key.LOVDescription
                            };
                return model.ToList();
            }
        }

        public static IEnumerable GetSelectionActions()
        {
            string[] itemList = { "Search", "Export All", "Export Selection", "Close", "Notify", "Approval" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetInterviewerSelectPlanActions()
        {
            string[] itemList = { "Interviewers", "Create", "Scores", "MyScores" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetScheduleSelectPlanActions()
        {
            string[] itemList = { "Create", "Schedule", "View Schedule", "Initiate", "Invitations", "Aggregates", "Assessment Sheet", "Candidate Source" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetInterviewSelectPlanActions()
        {
            string[] itemList = { "Edit", "Aggregates", "Scores", "Ranking", "Create Ranking", "Complete", "Offer" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }
        public static IEnumerable GetShortlistingActions()
        {
            string[] itemList = { "Search", "Shortlist", "Final Shortlist", "Clear Shortlist", "Export All", "Export Selection", "Blacklist" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable SelectionStartModes()
        {
            string[] itemList = { "New Selection", "Previous Selection" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetInterviewCompleteActions()
        {
            string[] itemList = { "Complete", "Complete and Schedule Next" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetAuditSelectionActions()
        {
            string[] itemList = { "Search", "Export All", "Export Selection" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetAuditPurgeSelectionActions()
        {
            string[] itemList = { "Search", "Export All", "Export Selection", "Purge" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetSearchActions()
        {
            string[] itemList = { "Search", "Export All", "Export Selection", "Notify", "Blacklist", "Close", "Reject", "View" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetProcessSubsets()
        {
            string[] itemList = { "None", "Not Shortlisted", "Shortlisted" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }
        public static IEnumerable GetGeneralStatuses()
        {
            string[] itemList = { "Never Opened", "Open", "Closed" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }


        public static IEnumerable GetCandidateSearchActions()
        {
            string[] itemList = { "Search", "Notify" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetScheduleActions()
        {
            string[] itemList = { "Search", "Schedule", "Clear Search", "Modify" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetAssessmentTypes()
        {
            string[] itemList = { "PASS OR FAIL", "RANKING", "BOTH" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetAggregationMethods()
        {
            string[] itemList = { "Average", "Total" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetSelectionOperands()
        {
            string[] itemList = { "AND", "OR" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetSlotTypes()
        {
            string[] itemList = { "Single", "Multiple" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetVacancyRoleTypes()
        {
            string[] itemList = { "Supervisory", "Non-Supervisory" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetGender()
        {
            string[] itemList = { "Male", "Female" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetMenuItemTypes()
        {
            string[] itemList = { "MENU", "SUBMENU", "MENUITEM" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetVacancySelectActions()
        {
            string[] itemList = { "Approve", "Cancel", "Details", "Edit", "Extend", "Publish", "Submit", "Withdraw" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetCandidateSourceTypes()
        {
            string[] itemList = { "Shortlist", "Interview" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetSchedulingSelectActions()
        {
            string[] itemList = { "Create", "Schedule", "Initiate", "Invitations", "Aggregates", "Assessment Sheet" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetAggregateScoreActions()
        {
            string[] itemList = { "View", "Create", "Update", "Approve", "Notify", "Notify Unsuccessful", "Schedule" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }
        public static IEnumerable GetScheduleStatus()
        {
            string[] itemList = { "New", "Initiated", "Completed", "Postponed", "Canceled" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }
        public static IEnumerable GetSupplierTypes()
        {
            string[] itemList = { "Employee", "Supplier" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetApprovalActions()
        {
            string[] itemList = { "Approve", "Cancel", "Reject", "Return" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetInstitutionCategories()
        {
            string[] itemList = { "Secondary School", "University", "Vocational School", "Other Tertiary Institution" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetInstitutionLocations()
        {
            string[] itemList = { "Local", "External" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }
        public static IEnumerable GetPublishActions()
        {
            string[] itemList = { "Publish", "Future Publish" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetCompetenceTypes()
        {
            string[] itemList = { "Technical", "Behavioral", "Other" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetQualificationPriorities()
        {
            string[] itemList = { "Mandatory", "Highly Desirable", "Optional" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetPriorities()
        {
            string[] itemList = { "Accepted", "Advantageous" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }
        public static IEnumerable GetStatus()
        {
            string[] itemList = { "Active", "Disabled" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetLockStatus()
        {
            string[] itemList = { "Lock", "Unlock" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetEnableStatus()
        {
            string[] itemList = { "Enable", "Disable" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetUserTypes()
        {
            string[] itemList = { "Internal", "External" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetTargetAudience()
        {
            string[] itemList = { "All", "External", "Internal" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetNamePrefixes()
        {
            string[] itemList = { "Mr.", "Mrs.", "Ms.", "Dr.", "Prof." };
            var item = from m in itemList
                       select m;
            /*
                        var item = from m in db.LOVS
                                   where m.LovType == "Name Prefixes"
                                   select new { NamePrefix = m.LOV1 };
            */
            return item.ToList();

        }
        public static IEnumerable GetPasswordStrength()
        {
            string[] itemList = { "GOOD", "STRONG", "VERY STRONG" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetLOVTypes()
        {
            string[] itemList = { "Recipient Groups", "Name Prefixes", "Job Titles", "Organization Types" };

            var item = from m in itemList
                       select m;
            return item.ToList();
        }

        public static string GetDepartmentName(string code)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.ListOfValues
                             where m.LOVType == "Departments" && m.LOVCode == code
                             select m.LOVDescription).ToList();
                return model[0];
            }
        }

        public static IEnumerable GetEmploymentTerms()
        {
            string[] itemList = { "Permanent", "Contract", "Casual" };

            var item = from m in itemList
                       select m;
            return item.ToList();
        }

        public static IEnumerable GetOfferResponses()
        {
            string[] itemList = { "Accept", "Reject"};

            var item = from m in itemList
                       select m;
            return item.ToList();
        }
        public static IEnumerable GetGradingSchemes()
        {
            string[] itemList = { "CGPA", "Percent", "Ratio", "Descriptive","Other","Not Applicable" };

            var item = from m in itemList
                       select m;
            return item.ToList();
        }

        public static IEnumerable GetListSources()
        {
            string[] itemList = { "Applicants", "Internal Users", "Interviewees", "Interviewers" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetButtonAlignments()
        {
            string[] itemList = { "Horizontal", "Vertical" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetButtonDisplayTypes()
        {
            string[] itemList = { "Text Only", "Text and Image" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }


        public static IEnumerable GetSurveyTargetGroups()
        {
            string[] itemList = { "Shortlisted Applicants", "Shortlisted Applicants and Users", "Users" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }

        public static IEnumerable GetMessageTypes()
        {
            string[] itemList = { "Notice", "Application", "Interview", "Offer", "Onboarding", "Request", "Workflow" };

            var item = from m in itemList
                       select m;
            return item.ToList();

        }


        public static IEnumerable GetAnswerTypes()
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.ListOfValues
                             where m.LOVDetail1 == "Answer"
                             group m by m.LOVType into grp
                             select new { AnswerType = grp.Key }).ToList();
                List<string> lst = new List<string>();
                for (int i = 0; i < model.Count(); i++)
                {
                    lst.Add(model[i].AnswerType);
                }
                return lst;
            }
        }


        #endregion Lists


        #region Workflows
        public static bool IsWFApprover(int wfid, int userID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Workflows
                             where m.WFID == wfid && m.WFApprover == userID.ToString()
                             select m).ToList();
                return model.Count() > 0;
            }
        }

        public static bool IsWFPreparer(int wfid, int userID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Workflows
                             where m.WFID == wfid && m.WFPreparer == userID.ToString()
                             select m).ToList();
                return model.Count() > 0;
            }
        }


        public static bool IsWFVerifier1(int wfid, int userID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Workflows
                             where m.WFID == wfid && m.WFVerifier1 == userID.ToString()
                             select m).ToList();
                return model.Count() > 0;
            }
        }

        public static bool IsWFVerifier2(int wfid, int userID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Workflows
                             where m.WFID == wfid && m.WFVerifier2 == userID.ToString()
                             select m).ToList();
                return model.Count() > 0;
            }
        }

        public static bool IsWFVerifier3(int wfid, int userID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Workflows
                             where m.WFID == wfid && m.WFVerifier3 == userID.ToString()
                             select m).ToList();
                return model.Count() > 0;
            }
        }


        public static IEnumerable GetWFProcesses()
        {
            string[] itemList = { "Shortlisted Application Approval", "Interview Stage Approval", "Hiring Approval" };

            var item = from m in itemList
                       select m;
            return item.ToList();
        }

        #endregion Workflows

        #region Candidate Profile

        public static int GetCandidateID(string email)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.Candidates.FirstOrDefault(it => it.Email == email);
                if (model != null)
                {
                    return model.CandidateID;
                }
                return 0;
            }
        }

        public static string GetCandidateUserName(int candidateID)
        {
                using (var db = new BORDBEntities())
                {
                    var model = db.Candidates.Find(candidateID);
                    if (model != null)
                    {
                        return model.UserName;
                    }
                    return null;
                }
        }

        public static IEnumerable GetCandidateUsername()
        {
                using (var db = new BORDBEntities())
                {
                    var model = from m in db.Candidates
                                select new
                                {
                                    m.UserName,
                                    Name = m.FirstName + " " + m.MiddleName + " " + m.Surname
                                };

                    return model.ToList();
                }
        }

        

        public static DateTime CalculateEndDate(DateTime startDate, double validityPeriod)
        {
            DateTime endDate = ((DateTime)startDate).AddDays(validityPeriod);
            DateTime newDate = new DateTime(endDate.Year, endDate.Month, endDate.Day);
            newDate = newDate + TimeSpan.Parse("23:59:59");
            return newDate;
        }

        public static DateTime NormalizeDateEnd(DateTime aDate)
        {
            DateTime endDate = aDate;
            DateTime newDate = new DateTime(endDate.Year, endDate.Month, endDate.Day);
            newDate = newDate + TimeSpan.Parse("23:59:59");
            return newDate;
        }
        public static IEnumerable GetCourseEquivalents()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.vEquivalents
                            select m.CourseEquivalent;
                return model.ToList();
            }
        }

        public static IEnumerable GetCourseEquivalents(int vacID)
        {
                using (var db = new BORDBEntities())
                {
                    var model = from m in db.Equivalents
                                from n in db.VacMajors
                                where m.Approved && m.Item == n.Course
                                select m.ItemEquivalent;
                    return model.ToList();
                }
        }
        public static int GetQualfnMajor(int qlfnID)
        {
                using (var db = new BORDBEntities())
                {
                    Qualfn qlfn = db.Qualfns.Find(qlfnID);
                    if (qlfn == null)
                    {
                        return 0;
                    }
                    var model = (from m in db.Instns
                                 from n in db.InstnMajors
                                 where m.InstnID == n.InstnID && m.CandidateID == qlfn.CandidateID && n.AcademicLevel == qlfn.AcademicLevel && n.Course == qlfn.Course
                                 select n.MajorID).FirstOrDefault();
                    return model;
                }

        }

        public static string GetCandidateCourse(int candidateID, string level)
        {
                using (var db = new BORDBEntities())
                {
                    var model = (from m in db.InstnMajors
                                 from n in db.Instns
                                 where n.InstnID == m.InstnID && n.CandidateID == candidateID && m.AcademicLevel == level
                                 select m.Course).ToList();
                    if (model.Count() > 0)
                    {
                        return model[0];
                    }

                    return null;
                }
        }

        public static string GetCandidateCourseInstitution(int candidateID, string level)
        {
                using (var db = new BORDBEntities())
                {
                    var model = (from m in db.InstnMajors
                                 from n in db.Instns
                                 where n.InstnID == m.InstnID && n.CandidateID == candidateID && m.AcademicLevel == level
                                 select n.InstnName).ToList();
                    if (model.Count() > 0)
                    {
                        return model[0];
                    }

                    return null;
                }
        }

        public static DateTime? GetCandidateCourseDate(int candidateID, string level)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.InstnMajors
                             from n in db.Instns
                             where n.InstnID == m.InstnID && n.CandidateID == candidateID && m.AcademicLevel == level
                             select m.EndDate).ToList();
                if (model.Count() > 0)
                {
                    return model[0];
                }

                return null;
            }
        }

        public static bool IsAgreedTAC(string email)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Agreements
                             where m.Category == "TAC" && m.Email == email
                             select m.Agree).ToList();
                if (model.Count() > 0)
                {
                    return model[0];
                }
                return false;
            }
        }
        public static bool CourseEquivalentExists(string course, string equivalent)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Equivalents
                             where m.ItemType == "Course" && m.Item == course && m.ItemEquivalent == equivalent
                             select m).ToList();
                return model.Count() > 0;
            }
        }


        #endregion Candidate Profile

        #region Surveys

        public static IEnumerable GetQuestionTemplates()
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.SurveyQuestions
                             group m by m.Template into grp
                             select new { TemplateName = grp.Key }).ToList();
                List<string> lst = new List<string>();
                for (int i = 0; i < model.Count(); i++)
                {
                    lst.Add(model[i].TemplateName);
                }
                return lst;
            }
        }

        public static int GetIndexOfAnswerOption(int questionID, string answer)
        {
            using (var db = new BORDBEntities())
            {
                string answerType = GetAnswerType(questionID);
                var model = (from m in db.ListOfValues
                             where m.LOVDetail1 == "Answer" && m.LOVType == answerType
                             orderby m.LOVCode
                             select m.LOVCode).ToList();

                return model.IndexOf(answer);
            }

        }

        public static string GetAnswerOptionFromIndex(int questionID, int index)
        {
            using (var db = new BORDBEntities())
            {
                string answerType = GetAnswerType(questionID);
                var model = (from m in db.ListOfValues
                             where m.LOVDetail1 == "Answer" && m.LOVType == answerType
                             orderby m.LOVCode
                             select m.LOVCode).ToList();

                return model[index];
            }

        }

        public static string GetAnswerType(int questionID)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.SurveyQuestions.Find(questionID);
                if (model != null)
                {
                    return model.AnswerType;
                }

                return null;
            }


        }

        public static string GetDisplayType(int questionID)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.SurveyQuestions.Find(questionID);
                if (model != null)
                {
                    return model.DisplayType;
                }

                return null;
            }


        }

        public static string GetButtonAlignment(int questionID)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.SurveyQuestions.Find(questionID);
                if (model != null)
                {
                    return model.Alignment;
                }

                return null;
            }


        }
        public static bool GetIncludeComment(int questionID)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.SurveyQuestions.Find(questionID);
                if (model != null)
                {
                    return model.IncludeComment;
                }

                return false;
            }


        }

        public static int GetCommentMaxLength(int questionID)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.SurveyQuestions.Find(questionID);
                if (model != null)
                {
                    if (model.MaxLength != null)
                    {
                        return (int)model.MaxLength;
                    }

                }

                return 0;
            }


        }

        public static string GetCommentLabel(int questionID)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.SurveyQuestions.Find(questionID);
                if (model != null)
                {

                    return model.CommentLeadText;

                }

                return null;
            }


        }

        public static IEnumerable GetAnswerOptions(string answerType)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.ListOfValues
                            where m.LOVDetail1 == "Answer" && m.LOVType == answerType
                            orderby m.LOVCode
                            select new
                            {
                                Code = m.LOVCode,
                                Description = m.LOVDescription,
                                ImageUrl = @"~/Content/Images/" + m.LOVCode + ".png"
                                //ImageUrl = @"~/Contents/Images/CLSDFOLD.png"
                            };
                return model.ToList();
            }
        }


        #endregion Surveys

        #region Vacancy

        public static IEnumerable GetAllPublishedVacancies()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Vacs
                            where m.Status == "Published"
                            select new
                            {
                                VacID = m.VacID,
                                VacRef = m.VacRef,
                                Description = m.Description
                            };

                return model.ToList();
            }

        }
        public static IEnumerable GetAllPublishedVacRefs()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Vacs
                            where m.Status == "Published"
                            select
                                m.VacRef;

                return model.ToList();
            }

        }
        public static int GetVacIDFromRef(string vacRef)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Vacs
                             where m.VacRef == vacRef
                             select m.VacID).ToList();
                if (model.Count() > 0)
                {
                    return model[0];
                }
                return 0;
            }
        }


        public static IEnumerable GetAllPublishedVacancies(int interviewID)
        {
            BORDBEntities db = new BORDBEntities();
            //using (var db = new BORDBEntities())
            //{
                List<int> vacList = GetPlanVacList(interviewID);
                var model = from m in db.Vacs
                            from n in vacList
                            where m.Status == "Published" && m.VacID == n
                            select new
                            {
                                VacID = m.VacID,
                                VacRef = m.VacRef,
                                Description = m.Description
                            };

                return model.ToList();
            //}

        }

        public static IEnumerable GetPublishedVacancies()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Vacs
                            where m.Status == "Published" && m.PublishDate <= DateTime.Now && DateTime.Now <= m.EndDate
                            select new
                            {
                                VacID = m.VacID,
                                VacRef = m.VacRef,
                                Description = m.Description
                            };

                return model.ToList();
            }

        }

        public static IEnumerable GetPublishedVacancies(string targetAudience)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Vacs
                            where (m.TargetAudience == targetAudience || m.TargetAudience == "All") && m.Status == "Published" && m.PublishDate <= DateTime.Now && DateTime.Now <= m.EndDate
                            select new
                            {
                                VacID = m.VacID,
                                VacRef = m.VacRef,
                                Description = m.Description
                            };

                return model.ToList();
            }

        }

        public static string GetVacancyStatus(int id)
        {
            using (var db = new BORDBEntities())
            {
                return db.Vacs.FirstOrDefault(it => it.VacID == id).Status;
            }
        }

        public static bool IsValidVacancy(int id, out string errMsg)
        {
            using (var db = new BORDBEntities())
            {
                //validate the vacancy details before submission
                Vac vac = db.Vacs.Find(id);
                bool bValidated = true;
                errMsg = "";

                if (vac == null)
                {
                    errMsg = "Vacancy not found";
                    return false;
                }

                if (vac.VacRef == null)
                {
                    errMsg = "Vacancy reference is missing";
                    bValidated = false;
                }

                if (vac.Description == null)
                {
                    errMsg = "Vacancy description is missing";
                    bValidated = false;
                }
                if (vac.Purpose == null)
                {
                    errMsg = "Vacancy purpose is missing";
                    bValidated = false;
                }
                if (vac.MinimumAge == null)
                {
                    errMsg = "Vacancy minimum is missing";
                    bValidated = false;
                }
                if (vac.Responsibilities == null)
                {
                    errMsg = "Vacancy responsibilities are missing";
                    bValidated = false;
                }
                if (vac.ExpectedOutputs == null)
                {
                    errMsg = "Vacancy expected outputs are missing";
                    bValidated = false;
                }
                if (vac.MinimumWorkExperience == null)
                {
                    errMsg = "Vacancy miimum experience is missing";
                    bValidated = false;
                }
                if (vac.TargetAudience == null)
                {
                    errMsg = "Vacancy target audience is missing";
                    bValidated = false;
                }

                //check qualification criteria exist
                var model = from m in db.VacQualfns
                            where m.VacID == id
                            select m;

                if (model.ToList().Count == 0)
                {
                    errMsg = "Vacancy  qualifications are missing";
                    bValidated = false;
                }

                var model1 = from m in db.VacMajors
                             where m.VacID == id
                             select m;

                if (model1.ToList().Count == 0)
                {
                    errMsg = "Vacancy courses are missing";
                    bValidated = false;
                }

                return bValidated;
            }
        }


        public static bool IsVacancyAppn(int vacID, int appnID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Appns
                             where m.VacID == vacID && m.AppnID == appnID
                             select m).ToList();
                if (model.Count == 0)
                {
                    return false;
                }
                return true;
            }
        }

        public static bool IsVacancyCandidate(int vacID, int candidateID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Appns
                             where m.VacID == vacID && m.CandidateID == candidateID
                             select m).ToList();
                if (model.Count == 0)
                {
                    return false;
                }
                return true;
            }
        }

        public static int? GetVacancyApplication(int vacID, int candidateID)
        {
            using (var db = new BORDBEntities())
            {
                return db.Appns.FirstOrDefault(it => it.VacID == vacID && it.CandidateID == candidateID).AppnID;
            }
        }
        public static bool IsActivePublished(int id)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Vacs
                            where m.Status == "Published" && m.PublishDate <= DateTime.Now && DateTime.Now <= m.EndDate
                            select m;

                if (model.ToList().Count > 0)
                    return true;
                else
                    return false;
            }
        }
        public static Vac GetVacancy(int id)
        {
            using (var db = new BORDBEntities())
            {
                return db.Vacs.FirstOrDefault(it => it.VacID == id);
            }

        }
        public static string GetVacancyName(int id)
        {
            using (var db = new BORDBEntities())
            {
                return db.Vacs.FirstOrDefault(it => it.VacID == id).Description;
            }

        }

        public static int GetVacancyID(string vacRef)
        {
            using (var db = new BORDBEntities())
            {
                return db.Vacs.FirstOrDefault(it => it.VacRef == vacRef).VacID;
            }

        }

        public static string GetVacancyRef(int id)
        {
            using (var db = new BORDBEntities())
            {
                return db.Vacs.FirstOrDefault(it => it.VacID == id).VacRef;
            }

        }
        public static List<VacQualfnVM> GetVacancyQualifications(int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Vacs
                            from n in db.VacQualfns
                            from ac in db.ListOfValues
                            where m.VacID == n.VacID && m.VacID == vacID && n.AcademicLevel == ac.LOVCode && ac.LOVType == "Academic Levels"
                            select new VacQualfnVM
                            {
                                QID = n.QID,
                                VacID = n.VacID,
                                AcademicLevel = n.AcademicLevel,
                                AcademicLevelDescription = ac.LOVDescription,
                                QualfnClass = n.QualfnClass,
                                QualfnPriority = n.QualfnPriority
                            };
                return model.ToList();
            }
        }


        public static List<VacQualfnVM> GetVacancyProfQualifications(int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Vacs
                            from n in db.VacProfQualfns
                            from ac in db.ListOfValues
                            where m.VacID == n.VacID && m.VacID == vacID && n.ProfessionalCourse == ac.LOVCode && ac.LOVType == "Professional Courses"
                            select new VacQualfnVM
                            {
                                QID = n.QID,
                                VacID = n.VacID,
                                AcademicLevelDescription = ac.LOVDescription,
                                QualfnPriority = n.Priority
                            };
                return model.ToList();
            }
        }

        public static List<VacMajorVM> GetVacancyCourses(int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.VacMajors
                            where m.VacID == vacID
                            group m by new { m.VacID, m.Course, m.MajorPriority } into grp
                            select new VacMajorVM
                            {
                                VacID = grp.Key.VacID,
                                Course = grp.Key.Course,
                                MajorPriority = grp.Key.MajorPriority
                            };
                return model.ToList();
            }
        }

        public static IEnumerable GetVacancyCourseList(int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.VacMajors
                            where m.VacID == vacID && m.MajorPriority == "Accepted"
                            orderby m.Course
                            select m.Course;
                return model.ToList();
            }
        }

        public static IEnumerable GetVacancyQualfnList(int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.VacQualfns
                            where m.VacID == vacID && m.QualfnPriority == "Accepted"
                            orderby m.QID
                            select m.QualfnClass;
                return model.ToList();
            }
        }

        public static IEnumerable GetVacancyProfCourseList(int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.VacProfQualfns
                            where m.VacID == vacID && m.Priority == "Accepted"
                            orderby m.ProfessionalCourse
                            select m.ProfessionalCourse;
                return model.ToList();
            }
        }

        public static List<string> GetVacancyCompetences(int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.VacCompetences
                            where m.VacID == vacID
                            select m.Competence;
                return model.ToList();
            }
        }

        #endregion Vacancy


        #region Applications

        public static int GetCandidateExperience(int candidateID)
        {
            using (var db = new BORDBEntities())
            {
                //get list of all employments
                var model = db.vCandidateExperiences.FirstOrDefault(it => it.CandidateID == candidateID);
                if (model != null)
                {
                    return (int)model.SumOfExperience;
                }
                return 0;
            }
        }

        public static bool IsQualified(int candidateID, int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var qualfn = from m in db.Qualfns
                             where m.CandidateID == candidateID
                             select m;

                var vacQualfn = from n in db.VacQualfns
                                where n.VacID == vacID && n.QualfnPriority == "Accepted"
                                select n;
                for (int i = 0; i < qualfn.ToList().Count(); i++)
                {
                    var q = qualfn.ToList()[i].Award;
                    var a = qualfn.ToList()[i].AcademicLevel;
                    for (int j = 0; j < vacQualfn.ToList().Count; j++)
                    {
                        var vq = vacQualfn.ToList()[j].QualfnClass;
                        var va = vacQualfn.ToList()[j].AcademicLevel;
                        if (va == a && vq == q)
                        {
                            return true;
                        }
                    }
                }

                return false;
            }

        }


        public static bool HasAllowedCourseMajors(int candidateID, int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var major = from r in db.CandidateCourseMajors
                            where r.CandidateID == candidateID
                            orderby r.MajorID descending
                            select r;


                /*
                 var major = from r in db.Instns
                             from m in db.InstnMajors
                             where r.CandidateID == candidateID && r.InstnID == m.InstnID
                             select m;
                */
                var vacMajor = from n in db.VacMajors
                               where n.VacID == vacID && n.MajorPriority == "Accepted"
                               select n;

                for (int i = 0; i < major.ToList().Count(); i++)
                {
                    var q = major.ToList()[i].Major;
                    var a = major.ToList()[i].Course;
                    for (int j = 0; j < vacMajor.ToList().Count; j++)
                    {
                        var vq = vacMajor.ToList()[j].Major;
                        var va = vacMajor.ToList()[j].Course;
                        if (va == a && vq == q)
                        {
                            return true;
                        }
                    }
                }

                return false;
            }

        }


        public static bool HasAllowedCourses(int candidateID, int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var course = (from r in db.CandidateCourses
                              where r.CandidateID == candidateID
                              orderby r.Course descending
                              select r).ToList();


                var vacMajor = (from n in db.VacMajors
                                where n.VacID == vacID && n.MajorPriority == "Accepted"
                                select n).ToList();
                //check against the specified candidate courses
                for (int i = 0; i < course.Count(); i++)
                {
                    var a = course[i].Course;
                    for (int j = 0; j < vacMajor.Count; j++)
                    {
                        var va = vacMajor[j].Course;
                        /*
                        if (va == a )
                        {
                            return true;
                        }
                        */
                        if (IsContains(va, a))
                        {
                            return true;
                        }
                    }
                }

                //check against the approved candidate course equivalents
                var courseEquivalent = (from m in db.vApprovedEquivalents
                                        from r in db.CandidateCourses
                                        where r.CandidateID == candidateID && m.Course == r.Course
                                        select m).ToList();

                for (int i = 0; i < courseEquivalent.Count(); i++)
                {
                    var a = courseEquivalent[i].CourseEquivalent;
                    for (int j = 0; j < vacMajor.Count; j++)
                    {
                        var va = vacMajor[j].Course;

                        if (va == a)
                        {
                            return true;
                        }
                        /*
                        if (IsContains(va, a))
                        {
                            return true;
                        }
    */
                    }
                }

                return false;
            }

        }


        public static bool HasAllowedComptences(int candidateID, int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var comp = from r in db.Competences
                           where r.CandidateID == candidateID
                           select r;

                var vacComp = from n in db.VacCompetences
                              where n.VacID == vacID
                              select n;
                var vFound = true;
                for (int j = 0; j < vacComp.ToList().Count; j++)
                {
                    var va = vacComp.ToList()[j].Competence;
                    var bFound = false;

                    for (int i = 0; i < comp.ToList().Count(); i++)
                    {
                        var a = comp.ToList()[i].Competence1;
                        if (va == a)
                        {
                            bFound = true;
                            break;
                        }
                    }

                    vFound = vFound && bFound;
                    if (!vFound)
                    {
                        break;

                    }

                }

                return vFound;
            }

        }

        public static IEnumerable GetApplications()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Appns
                            select m;


                return model.ToList();
            }
        }
        public static IEnumerable GetCandidates()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Candidates
                            orderby m.BirthDate, m.Surname, m.FirstName, m.MiddleName, m.NationalID
                            select new
                            {
                                CandidateID = m.CandidateID,
                                Name = (m.FirstName.Length > 0 ? m.FirstName + " " : "") + (m.MiddleName.Length > 0 ? m.MiddleName + " " : "") + m.Surname,
                                Username = m.UserName,
                                UserID = m.UserID,
                                Email = m.Email,
                                DOB = m.BirthDate,
                                NationalID = m.NationalID
                            };
                return model.ToList();
            }
        }

        public static List<string> GetAppnQualfns()
        {
            using (var db = new BORDBEntities())
            {
                List<string> qfnList = new List<string>();
                var apnID = (from m in db.Appns
                             where m.Status == "Received" && (bool)m.FSelected
                             select m.AppnID).ToList();

                for (int j = 0; j < apnID.Count(); j++)
                {
                    int appnID = apnID[j];
                    var model = (from n in db.AppnQualfns
                                 where n.AppnID == appnID
                                 select n).ToList();
                    string qfnString = "";
                    for (int i = 0; i < model.Count(); i++)
                    {
                        if (qfnString.Length == 0)
                        {
                            qfnString = appnID.ToString() + ";" + model[i].Course + ", " + model[i].Award;
                        }
                        else
                        {
                            qfnString = qfnString + ";" + model[i].Course + ", " + model[i].Award;
                        }

                    }
                    /*
                    AppnQfnList qfn = new AppnQfnList
                    {
                        AppnID = apnID[j],
                        QualfnList = qfnString
                    };
                    */
                    qfnList.Add(qfnString);
                }

                return qfnList;
            }
        }



        public static List<string> GetAllAppnQualfns()
        {
            BORDBEntities db = new BORDBEntities();
            //using (var db = new BORDBEntities())
            //{
                List<string> qfnList = new List<string>();
                var apnID = (from m in db.Appns
                             select m.AppnID).ToList();

                for (int j = 0; j < apnID.Count(); j++)
                {
                    int appnID = apnID[j];
                    var model = (from n in db.AppnQualfns
                                 where n.AppnID == appnID
                                 select n).ToList();
                    string qfnString = "";
                    for (int i = 0; i < model.Count(); i++)
                    {
                        if (qfnString.Length == 0)
                        {
                            qfnString = appnID.ToString() + ";" + model[i].Course + ", " + model[i].Award;
                        }
                        else
                        {
                            qfnString = qfnString + ";" + model[i].Course + ", " + model[i].Award;
                        }

                    }
                    /*
                    AppnQfnList qfn = new AppnQfnList
                    {
                        AppnID = apnID[j],
                        QualfnList = qfnString
                    };
                    */
                    qfnList.Add(qfnString);
                }

                return qfnList;
            //}
        }


        #endregion Applications


        /*
        const string OrsDbContextKey = "DXOrsDbContext";

        public static ORS db
        {
            get
            {
                if (HttpContext.Current.Items[OrsDbContextKey] == null)
                    HttpContext.Current.Items[OrsDbContextKey] = new OrsDbContext();
                return (NorthwindContext)HttpContext.Current.Items[OrsDbContextKey];
            }
        }

    */
        #region Interviews

        public static IEnumerable GetPlanVacancies(int planID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.InterviewPlans
                            from n in db.Vacs
                            where m.PlanID == planID && m.VacList.Contains(n.VacID.ToString())
                            select new
                            {
                                VacID = n.VacID,
                                VacRef = n.VacRef,
                                Description = n.Description
                            };
                return model.ToList();
            }
        }

        public static IEnumerable GetPlanInterviews(int planID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Interviews
                            where m.PlanID == planID
                            select new
                            {
                                InterviewID = m.InterviewID,
                                Description = m.Description
                            };
                return model.ToList();
            }
        }

        public static IEnumerable GetPlanApplicants(int planID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.InterviewPlans
                            from n in db.Vacs
                            from p in db.Appns
                            where m.PlanID == planID && m.VacList.Contains(n.VacID.ToString()) && p.VacID == n.VacID
                            select new
                            {
                                AppnID = p.AppnID,
                                Name = p.FirstName + " " + p.Surname,
                            };
                return model.ToList();
            }
        }


        public static int CountOfPlanApplicants(int planID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.InterviewPlans
                             from n in db.Vacs
                             from p in db.Appns
                             where m.PlanID == planID && m.VacList.Contains(n.VacID.ToString()) && p.VacID == n.VacID
                             select p).ToList();
                return model.Count();
            }
        }

        public static int CountOfInterviewApplicants(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                Interview ivw = db.Interviews.Find(interviewID);
                if (ivw == null)
                {
                    return 0;
                }

                if (ivw.VacID == null || ivw.VacID == 0)
                {
                    var model = (from x in db.InterviewPlans
                                 from m in db.Interviews
                                 from p in db.Appns
                                 where m.InterviewID == interviewID && m.PlanID == x.PlanID && (x.VacList.Contains(p.VacID.ToString()))
                                 select p).ToList();
                    return model.Count();
                }
                else
                {
                    var model = (from m in db.Interviews
                                 from p in db.Appns
                                 where m.InterviewID == interviewID && m.VacID == p.VacID
                                 select p).ToList();
                    return model.Count();
                }
            }

        }

        public static bool IsPlanVacancy(int planID, int vacID)
        {
            using (var db = new BORDBEntities())
            {
                return db.InterviewPlans.FirstOrDefault(it => it.PlanID == planID && it.VacList.Contains(vacID.ToString())) != null;
            }
        }

        public static string[] GetVacList(int planID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.InterviewPlans
                             where m.PlanID == planID
                             select m.VacList).ToList();
                if (model.Count() > 0)
                {
                    string lst = model[0].Trim();
                    if (lst.Substring(lst.Length - 1) == ";")
                        lst = lst.Substring(0, lst.Length - 1);
                    //return model[0].Split(';');
                    return lst.Split(';');
                }

                return null;
            }
        }

        public static List<int> GetPlanVacList(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.InterviewPlans
                             from n in db.Interviews
                             where m.PlanID == n.PlanID && n.InterviewID == interviewID
                             select m.VacList).FirstOrDefault();
                if (model != null)
                {
                    List<int> vacList = StringToIntList(model, ';');
                    return vacList;
                }

                return null;
            }
        }

        public static bool InterviewRequiresPreviousScore(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                Interview interview = db.Interviews.Find(interviewID);
                if (interview != null)
                {
                    return interview.PrevInterviewID != null && interview.PrevInterviewScoreRate != null && interview.PrevInterviewID > 0 && interview.PrevInterviewScoreRate > 0;
                }
                return false;
            }
        }
        public static bool IsInterviewAdmin(int interviewID, int userID)
        {
            using (var db = new BORDBEntities())
            {
                Interview interview = db.Interviews.Find(interviewID);
                if (interview != null)
                {
                    return interview.Administrator == userID;
                }
                return false;
            }
        }
        public static IEnumerable GetApplicants()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Appns
                            orderby m.BirthDate, m.Surname, m.FirstName, m.MiddleName, m.NationalID
                            select new
                            {
                                CandidateID = m.CandidateID,
                                Name = (m.FirstName.Length > 0 ? m.FirstName + " " : "") + (m.MiddleName.Length > 0 ? m.MiddleName + " " : "") + m.Surname,
                                Username = m.UserName,
                                UserID = m.UserID,
                                Email = m.Email,
                                DOB = m.BirthDate,
                                NationalID = m.NationalID
                            };
                return model.ToList();
            }
        }

        public static IEnumerable GetApplicantsByEmail()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Appns
                            orderby m.BirthDate, m.Surname, m.FirstName, m.MiddleName, m.NationalID
                            select new
                            {
                                Email = m.Email,
                                Name = (m.FirstName.Length > 0 ? m.FirstName + " " : "") + (m.MiddleName.Length > 0 ? m.MiddleName + " " : "") + m.Surname,
                            };
                return model.ToList();
            }
        }

        public static IEnumerable GetApplicantsByEmail(int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Appns
                            where m.VacID == vacID
                            orderby m.BirthDate, m.Surname, m.FirstName, m.MiddleName, m.NationalID
                            select new
                            {
                                Email = m.Email,
                                Name = (m.FirstName.Length > 0 ? m.FirstName + " " : "") + (m.MiddleName.Length > 0 ? m.MiddleName + " " : "") + m.Surname,
                            };
                return model.ToList();
            }
        }


        public static IEnumerable GetScheduledApplicantsByEmail(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Appns
                            from n in db.InterviewSchedules
                            where n.InterviewID == interviewID && m.AppnID == n.AppnID
                            orderby m.BirthDate, m.Surname, m.FirstName, m.MiddleName, m.NationalID
                            select new
                            {
                                Email = m.Email,
                                Name = (m.FirstName.Length > 0 ? m.FirstName + " " : "") + (m.MiddleName.Length > 0 ? m.MiddleName + " " : "") + m.Surname,
                            };
                return model.ToList();
            }
        }
        public static IEnumerable GetApplicants(string status)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Appns
                            where m.Status == status
                            orderby m.BirthDate, m.Surname, m.FirstName, m.MiddleName, m.NationalID
                            select new
                            {
                                CandidateID = m.CandidateID,
                                Name = (m.FirstName.Length > 0 ? m.FirstName + " " : "") + (m.MiddleName.Length > 0 ? m.MiddleName + " " : "") + m.Surname,
                                Username = m.UserName,
                                UserID = m.UserID,
                                Email = m.Email,
                                DOB = m.BirthDate,
                                NationalID = m.NationalID
                            };
                return model.ToList();
            }
        }

        public static IEnumerable GetApplicants(string status, bool bUnique)
        {
            using (var db = new BORDBEntities())
            {
                if (bUnique)
                {
                    //first group all open applications by candidate ID
                    var distinctCandidates = (from m in db.Appns
                                              where m.Status == status
                                              group m by m.CandidateID into candidateGroup
                                              select new { CandidateID = candidateGroup.Key }).ToList();

                    var model = from m in db.Candidates
                                from n in distinctCandidates
                                where m.CandidateID == n.CandidateID
                                orderby m.BirthDate, m.Surname, m.FirstName, m.MiddleName, m.NationalID
                                select new
                                {
                                    CandidateID = m.CandidateID,
                                    Name = (m.FirstName.Length > 0 ? m.FirstName + " " : "") + (m.MiddleName.Length > 0 ? m.MiddleName + " " : "") + m.Surname,
                                    Username = m.UserName,
                                    UserID = m.UserID,
                                    Email = m.Email,
                                    DOB = m.BirthDate,
                                    NationalID = m.NationalID
                                };
                    return model.ToList();

                }
                else
                {
                    var model = from m in db.Appns
                                where m.Status == status
                                orderby m.BirthDate, m.Surname, m.FirstName, m.MiddleName, m.NationalID
                                select new
                                {
                                    CandidateID = m.CandidateID,
                                    Name = (m.FirstName.Length > 0 ? m.FirstName + " " : "") + (m.MiddleName.Length > 0 ? m.MiddleName + " " : "") + m.Surname,
                                    Username = m.UserName,
                                    UserID = m.UserID,
                                    Email = m.Email,
                                    DOB = m.BirthDate,
                                    NationalID = m.NationalID
                                };
                    return model.ToList();
                }
            }

        }

        public static IEnumerable GetApplicantIDs(string status)
        {
            using (var db = new BORDBEntities())
            {
                //first group all open applications by candidate ID
                var distinctCandidates = (from m in db.Appns
                                          where m.Status == status
                                          group m by m.CandidateID into candidateGroup
                                          select new { CandidateID = candidateGroup.Key }).ToList();
                List<int> lst = new List<int>();
                for (int i = 0; i < distinctCandidates.Count(); i++)
                {
                    lst.Add(distinctCandidates[i].CandidateID);
                }

                return lst;
            }


        }

        public static List<int> GetApplicantIDList(string status)
        {
            using (var db = new BORDBEntities())
            {
                //first group all open applications by candidate ID
                var distinctCandidates = (from m in db.Appns
                                          where m.Status == status
                                          group m by m.CandidateID into candidateGroup
                                          select new { CandidateID = candidateGroup.Key }).ToList();

                List<int> nList = new List<int>();
                for (int i = 0; i < distinctCandidates.Count; i++)
                {
                    nList.Add((int)distinctCandidates[i].CandidateID);
                }
                return nList;
            }

        }


        public static List<int> GetScheduledApplicantIDList(string status, int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                //first group all open applications by candidate ID
                var distinctCandidates = (from m in db.Appns
                                          from n in db.InterviewSchedules

                                          where m.Status == status && m.CandidateID == n.CandidateID & n.InterviewID == interviewID
                                          group m by m.CandidateID into candidateGroup
                                          select new { CandidateID = candidateGroup.Key }).ToList();

                List<int> nList = new List<int>();
                for (int i = 0; i < distinctCandidates.Count; i++)
                {
                    nList.Add((int)distinctCandidates[i].CandidateID);
                }
                return nList;
            }

        }
        public static IEnumerable GetApplicants(int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Appns
                            where m.VacID == vacID
                            orderby m.BirthDate, m.Surname, m.FirstName, m.MiddleName, m.NationalID
                            select new
                            {
                                CandidateID = m.CandidateID,
                                Name = (m.FirstName.Length > 0 ? m.FirstName + " " : "") + (m.MiddleName.Length > 0 ? m.MiddleName + " " : "") + m.Surname,
                                Username = m.UserName,
                                UserID = m.UserID,
                                Email = m.Email,
                                DOB = m.BirthDate,
                                NationalID = m.NationalID
                            };
                return model.ToList();
            }
        }

        public static int CountOfApplicants(int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Appns
                             where m.VacID == vacID && (bool)m.FSelected
                             select m).ToList();
                return model.Count();
            }
        }
        public static IEnumerable GetSucessfullApplicants(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.AggregateScores
                            from n in db.InterviewSchedules
                            from p in db.Appns
                            where (bool)m.Selected && m.ApprovalStatus == "Approved" && m.ScheduleID == n.ScheduleID && n.InterviewID == interviewID && n.AppnID == p.AppnID
                            select new
                            {
                                AppnID = n.AppnID,
                                Name = (p.Surname + " " + (p.FirstName + " " + p.MiddleName).Trim()).Trim()

                            };

                return model.ToList();
            }

        }

        /// <summary>
        /// List of distinct candidates for all open applications
        /// </summary>
        /// <returns></returns>
        /// 
        public static IEnumerable ListApplicants()
        {
            /*
             var sectionScoreTotals1 = db.ScoreSections
                 .Where(it => it.TemplateID == id)
                 .GroupBy(it => it.TemplateID)
                    .Select(it => new {  TotalScore = it.Sum(b => b.SectionScore), keyTemplateID = it.Key })
                    .OrderBy(it => it.keyTemplateID)
                    .ToList(); 

             */
            using (var db = new BORDBEntities())
            {

                var candidates = db.Appns

                    .GroupBy(it => it.CandidateID)
                    .Select(it => new { AppnNo = it.Count(), keyCandidateID = it.Key })
                    .OrderBy(it => it.keyCandidateID)
                    .ToList();

                return candidates;
            }

        }
        public static IEnumerable ListApplicants(string status)
        {
            /*
             var sectionScoreTotals1 = db.ScoreSections
                 .Where(it => it.TemplateID == id)
                 .GroupBy(it => it.TemplateID)
                    .Select(it => new {  TotalScore = it.Sum(b => b.SectionScore), keyTemplateID = it.Key })
                    .OrderBy(it => it.keyTemplateID)
                    .ToList(); 

             */

            using (var db = new BORDBEntities())
            {
                var candidates = db.Appns
                    .Where(it => it.Status == status)
                    .GroupBy(it => it.CandidateID)
                    .Select(it => new { AppnNo = it.Count(), keyCandidateID = it.Key })
                    .OrderBy(it => it.keyCandidateID)
                    .ToList();

                return candidates;
            }

        }

        public static IEnumerable ListApplicants(string status, string stageStatus)
        {
            /*
             var sectionScoreTotals1 = db.ScoreSections
                 .Where(it => it.TemplateID == id)
                 .GroupBy(it => it.TemplateID)
                    .Select(it => new {  TotalScore = it.Sum(b => b.SectionScore), keyTemplateID = it.Key })
                    .OrderBy(it => it.keyTemplateID)
                    .ToList(); 

             */
            using (var db = new BORDBEntities())
            {

                var candidates = db.Appns
                    .Where(it => it.Status == status && it.StageStatus == stageStatus)
                    .GroupBy(it => it.CandidateID)
                    .Select(it => new { AppnNo = it.Count(), keyCandidateID = it.Key })
                    .OrderBy(it => it.keyCandidateID)
                    .ToList();

                return candidates;
            }

        }
        /// <summary>
        /// Determines if an interview has any initiated schedules
        /// </summary>
        /// <param name="interviewID"></param>
        /// <returns>True if there are initiated schedules</returns>
        public static bool IsInitiated(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.InterviewSchedules.FirstOrDefault(it => it.InterviewID == interviewID && it.Status != "New");
                if (model == null)
                    return false;

                return true;
            }
        }
        /// <summary>
        /// Determines if the specified interview has been assigned to an interview task
        /// </summary>
        /// <param name="interviewerID"></param>
        /// <returns></returns>
        public static bool IsInterviewerAssigned(int interviewerID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Interviewers
                             from n in db.Interviews
                             where m.InterviewerID == interviewerID && m.InterviewID == n.InterviewID
                             select m).FirstOrDefault();
                if (model == null)
                    return false;

                return true;
            }
        }

        public static bool IsInterviewerInitiated(int interviewerID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Interviewers
                             from s in db.InterviewSchedules
                             from n in db.Interviews
                             where m.InterviewerID == interviewerID && m.InterviewID == n.InterviewID && s.InterviewID == n.InterviewID && s.Status != "New"
                             select m).FirstOrDefault();
                if (model == null)
                    return false;

                return true;
            }
        }

        /// <summary>
        /// Determines if the specified interview has existing schedules
        /// </summary>
        /// <param name="interviewID"></param>
        /// <returns></returns>
        public static bool IsScheduled(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.InterviewSchedules.FirstOrDefault(it => it.InterviewID == interviewID);
                if (model == null)
                    return false;

                return true;
            }
        }
        /// <summary>
        /// Checks to determine if a candidate has already been scheduled for a particular interview.
        /// A candidate can only be scheduled once for each interview
        /// </summary>
        /// <param name="candidateID"></param>
        /// <returns></returns>
        public static bool IsScheduled(int interviewID, int candidateID)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.InterviewSchedules.FirstOrDefault(it => it.InterviewID == interviewID && it.CandidateID == candidateID);
                if (model == null)
                    return false;

                return true;
            }
        }

        public static bool IsScheduled(int interviewID, int candidateID, int scheduleID)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.InterviewSchedules.FirstOrDefault(it => it.InterviewID == interviewID && it.CandidateID == candidateID && it.ScheduleID != scheduleID);
                if (model == null)
                    return false;

                return true;
            }
        }


        public static bool IsSupplier(string userName)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Suppliers
                             from u in db.wzUsers
                             where u.UserName == userName && m.UserID == u.UserID
                             select m).ToList();
                if (model.Count() > 0)
                {
                    return true;
                }

                return false;
            }
        }

        public static bool IsSupplier(string userName, string type)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Suppliers
                             from u in db.wzUsers
                             where u.UserName == userName && m.UserID == u.UserID && m.SupplierType == type
                             select m).ToList();
                if (model.Count() > 0)
                {
                    return true;
                }

                return false;
            }
        }



        public static bool IsSlotAvailable(int interviewID, DateTime startTime, int duration)
        {
            using (var db = new BORDBEntities())
            {
                var schedule = (from n in db.Interviews
                                from m in db.InterviewSchedules
                                where (bool)(n.Enabled) && m.InterviewID == interviewID && m.Status != "Completed" && m.Status != "Canceled"
                                select new
                                {
                                    ScheduleID = m.ScheduleID,
                                    StartTime = m.StartTime,
                                    EndTime = ((DateTime)m.StartTime).AddMinutes((double)m.Duration),
                                    CompStartTime = startTime,
                                    CompEndTime = ((DateTime)startTime).AddMinutes((double)duration)
                                }).ToList();

                var model = (from m in schedule
                             where (m.CompStartTime >= m.StartTime && m.CompStartTime <= m.EndTime) ||
                             (m.CompEndTime >= m.StartTime && m.CompEndTime <= m.EndTime)
                             select m).ToList();
                //var model = db.InterviewSchedules.FirstOrDefault(it => it.InterviewID == interviewID && it.CandidateID == candidateID);
                if (model.Count != 0)
                    return false;

                return true;
            }
        }

        public static bool IsSlotAvailable(int interviewID, DateTime startTime, DateTime endTime)
        {
            using (var db = new BORDBEntities())
            {
                var schedule = (from n in db.Interviews
                                from m in db.InterviewSchedules
                                where (bool)(n.Enabled) && m.InterviewID == interviewID && m.Status != "Completed" && m.Status != "Canceled"
                                select new
                                {
                                    ScheduleID = m.ScheduleID,
                                    StartTime = m.StartTime,
                                    EndTime = m.EndTime,
                                    CompStartTime = startTime,
                                    CompEndTime = endTime
                                }).ToList();

                var model = (from m in schedule
                             where (m.CompStartTime >= m.StartTime && m.CompStartTime <= m.EndTime) ||
                             (m.CompEndTime >= m.StartTime && m.CompEndTime <= m.EndTime)
                             select m).ToList();
                //var model = db.InterviewSchedules.FirstOrDefault(it => it.InterviewID == interviewID && it.CandidateID == candidateID);
                if (model.Count != 0)
                    return false;

                return true;
            }
        }

        public static string GetInterviewType(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                return db.Interviews.FirstOrDefault(it => it.InterviewID == interviewID).Type;
            }
        }

        public static string GetInterviewSlotType(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                return db.Interviews.FirstOrDefault(it => it.InterviewID == interviewID).SlotType;
            }
        }
        #endregion Interviews


        #region Access Control

        public static List<string> GetUserRoleList(string userName)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.wzUserRoles
                            from n in db.wzUsers
                            from r in db.wzRoles
                            where m.UserID == n.UserID && n.UserName == userName && r.RoleID == m.RoleID
                            select r.RoleName;


                return model.ToList();
            }
        }

        public static bool IsSysAdmin(string userName)
        {
            List<string> lst = GetUserRoleList(userName);
            return lst.IndexOf("System Administrator") > 0;
        
        }

        public static bool IsMemberOf(string role, string username)
        {
            List<string> lst = GetUserRoleList(username);
            return lst.IndexOf(role) > 0;
        }

        public static IEnumerable<RoleMemberVM> GetRoleMembers(string roleName)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.wzRoles
                            from n in db.wzUserRoles
                            from u in db.wzUsers
                            where m.RoleID == n.RoleID && m.RoleName == roleName && n.UserID == u.UserID
                            select new RoleMemberVM
                            {
                                UserID = u.UserID,
                                UserName = u.UserName,
                                Name = u.Surname + " " + u.FirstName
                            };
                return model.ToList();
            }
        }

        public static int GetRoleCount(string userName)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.wzUserRoles
                             from n in db.wzUsers
                             where n.UserID == m.UserID && (bool)m.Enabled && n.UserName == userName
                             select m).ToList();

                return model.Count();
            }

        }

        public static int GetRoleID(string userName)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.wzUserRoles
                             from n in db.wzUsers
                             where n.UserID == m.UserID && (bool)m.Enabled && n.UserName == userName
                             select m).ToList();
                if (model.Count() == 0)
                    return 0;
                else
                    return model[0].RoleID;
            }


        }

        public static string GetRoleName(string userName)
        {
            using (var db = new BORDBEntities())
            {
                int roleID = 0;
                var model = from m in db.wzUserRoles
                            from r in db.wzRoles
                            from n in db.wzUsers
                            where m.RoleID == r.RoleID && n.UserID == m.UserID && (bool)m.Enabled && n.UserName == userName
                            select r;
                if (System.Web.HttpContext.Current.Session["RoleID"] != null)
                {
                    roleID = (int)System.Web.HttpContext.Current.Session["RoleID"];
                    model = from m in model
                            where m.RoleID == roleID
                            select m;
                }


                if (model.ToList().Count() == 0)
                    return "Candidate";
                else
                    return model.ToList()[0].RoleName;
            }


        }

        public static string IsRoleMember(string userName)
        {
            int roleID = 0;
            using (var db = new BORDBEntities())
            {
                var model = from m in db.wzUserRoles
                            from r in db.wzRoles
                            from n in db.wzUsers
                            where m.RoleID == r.RoleID && n.UserID == m.UserID && (bool)m.Enabled && n.UserName == userName
                            select r;
                if (System.Web.HttpContext.Current.Session["RoleID"] != null)
                {
                    roleID = (int)System.Web.HttpContext.Current.Session["RoleID"];
                    model = from m in model
                            where m.RoleID == roleID
                            select m;
                }


                if (model.ToList().Count() == 0)
                    return "Candidate";
                else
                    return model.ToList()[0].RoleName;
            }


        }

        public static int GetCandidateRoleID()
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.wzRoles
                             where m.RoleName == "Candidate"
                             select m).ToList();
                if (model.Count() == 0)
                    return 0;
                else
                    return model[0].RoleID;
            }


        }

        public static VMenuCollection GetMenuRootCategories()
        {
            return VCommon.GetRootCategories();
        }

        public static VMenuCollection GetMenuRootCategories(int roleID)
        {
            return VCommon.GetRootCategories(roleID);
        }

        public static IEnumerable<wzMenu> GetMenus(int parentNode)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.wzMenus
                            where m.ParentMenuID == parentNode
                            select m;
                return model.ToList();
            }
        }

        public static IEnumerable GetUserRoles(string userName)
        {
                using (var db = new BORDBEntities())
                {
                var userRoles = from m in db.wzUserRoles
                                where m.InactiveAfter == null || (m.InactiveAfter != null && (DateTime)m.InactiveAfter > DateTime.Now)
                                select m;
                var model = from m in userRoles
                                from n in db.wzUsers
                                from r in db.wzRoles
                                where m.UserID == n.UserID && n.UserName == userName && r.RoleID == m.RoleID
                                select new
                                {
                                    RoleID = r.RoleID,
                                    RoleName = r.RoleName
                                };
                    return model.ToList();
                }

        }

        public static IEnumerable GetFolders()
        {
                using (var db = new BORDBEntities())
                {
                    var model = from m in db.wzMenus
                                select m;
                    return model.ToList();
                }
        }

        public static IEnumerable GetFuncts()
        {
                using (var db = new BORDBEntities())
                {
                    var model = from m in db.wzFuncts
                                select new
                                {
                                    Code = m.FunctID,
                                    Description = m.FunctID.ToString() + ": " + m.FunctCode
                                };
                    return model.ToList();
                }
        }

        public static IEnumerable GetFuncts(string controllerName)
        {
                using (var db = new BORDBEntities())
                {
                    var model = from m in db.wzFuncts
                                where m.ControllerName == controllerName
                                select new
                                {
                                    Code = m.FunctID,
                                    Description = m.FunctID.ToString() + ": " + m.FunctCode
                                };
                    return model.ToList();
                }
        }

        public static IEnumerable GetFuncts1()
        {
                using (var db = new BORDBEntities())
                {
                    var model = from m in db.wzFuncts
                                select new
                                {
                                    Code = m.FunctID,
                                    Description = m.FunctCode
                                };
                    return model.ToList();
                }
        }
        public static IEnumerable GetRoles()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.wzRoles
                            select new
                            {
                                RoleID = (int)m.RoleID,
                                RoleName = m.RoleName
                            };
                return model.ToList();
            }
        }



        public static IEnumerable GetUsers()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.wzUsers
                            select new
                            {
                                UserID = m.UserID,
                                FullName = (m.Surname + " " + (m.FirstName + " " + m.MiddleName).Trim()).Trim()
                            };
                return model.ToList();
            }
        }

        public static IEnumerable GetUsersByEmail()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.wzUsers
                            select new
                            {
                                Email = m.EmailAddress,
                                FullName = (m.Surname + " " + (m.FirstName + " " + m.MiddleName).Trim()).Trim()
                            };
                return model.ToList();
            }
        }

        public static IEnumerable GetUserNames()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.wzUsers
                            select new
                            {
                                UserName = m.UserName,
                                FullName = (m.Surname + " " + (m.FirstName + " " + m.MiddleName).Trim()).Trim()
                            };
                return model.ToList();
            }
        }
        public static string GetUserName(int userID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.wzUsers
                             where m.UserID == userID
                             select m.UserName).ToList();
                if (model.Count() > 0)
                {
                    return model[0];
                }
                return null;
            }
        }

        public static int GetUserID(string username)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.wzUsers
                             where m.UserName == username
                             select m.UserID).ToList();
                if (model.Count() > 0)
                {
                    return model[0];
                }
                return 0;
            }
        }

        public static string GetUserFullName(int userID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.wzUsers
                             where m.UserID == userID
                             select m).ToList();
                if (model.Count() > 0)
                {
                    return model[0].FirstName + " " + model[0].Surname;
                }
                return null;
            }
        }

        public static string GetUserFullName(string username)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.wzUsers
                             where m.UserName == username
                             select m).ToList();
                if (model.Count() > 0)
                {
                    return (model[0].Surname + " " + (model[0].FirstName + " " + model[0].MiddleName).Trim()).Trim();
                }
                return null;
            }
        }
        public static string GetUserName(string userName)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.wzUsers
                             where m.UserName == userName
                             select new
                             {
                                 FullName = (m.Surname + " " + (m.FirstName + " " + m.MiddleName).Trim()).Trim()
                             }).ToList();
                if (model.Count() > 0)
                {
                    return model[0].FullName;
                }
                return null;
            }
        }

        public static string GetUserOrganization(string userName)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.wzUsers
                             where m.UserName == userName
                             select m.Organization).ToList();
                if (model.Count() > 0)
                {
                    return model[0];
                }
                return null;
            }
        }

        public static string GetFunctName(int functID)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.wzFuncts.Find(functID);

                if (model != null)
                    return model.FunctName;
                return null;
            }
        }


        public static wzFunct GetFunct(int functID)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.wzFuncts.Find(functID);

                return model;
            }
        }

        public static wzMenu GetMenu(int node)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.wzMenus.FirstOrDefault(it => it.MenuID == node);

                return model;
            }
        }

        public static bool MenuHasChildren(int node)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.wzMenus
                            where m.ParentMenuID == node
                            select m;
                if (model.Count() > 0)
                    return true;
                return false;
            }
        }

        //Gets candidate ID when application ID is given.  Each application has one candidate ID
        public static int GetCandidateFromAppn(int appnID)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.Appns.FirstOrDefault(it => it.AppnID == appnID);
                if (model == null)
                    return 0;

                return (int)model.CandidateID;
            }
        }
        #endregion Access Control


        #region General
        /// <summary>
        /// Searches strIn for existences of all the words in searchStr. By default assumes separator is blank space
        /// </summary>
        /// <param name="strIn"></param>
        /// <param name="searchStr"></param>
        /// <returns></returns>
        public static bool IsContains(string strIn, string searchStr)
        {
            bool bFound = true;
            string[] str1 = strIn.Split();
            string[] str2 = searchStr.Split();

            if (str1.Length != str2.Length)
            {
                return false;
            }
            /*
            for (int i = 0; i < str1.Length; i++)
            {
                if (str1[i] != str2[i])
                {
                    return false;
                }
            }
            */
            for (int i = 0; i < str2.Length; i++)
            {
                bool bResult = false;
                for (int j = 0; j < str1.Length; j++)
                {
                    if (str2[i] == str1[j])
                    {
                        bResult = true;
                        break;
                    }

                }
                bFound = bFound && bResult;
            }

            for (int i = 0; i < str1.Length; i++)
            {
                bool bResult = false;
                for (int j = 0; j < str2.Length; j++)
                {
                    if (str2[j] == str1[i])
                    {
                        bResult = true;
                        break;
                    }

                }
                bFound = bFound && bResult;
            }

            return bFound;
        }

        public static bool GetTrial()
        {
            return true;
        }


        public static int GetAge(DateTime dob)
        {
            var today = DateTime.Today;
            var age = (int)Math.Truncate((today.Subtract(dob).TotalDays) / 365);

            return age;
        }

        public static int GetAge(DateTime dob, int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var vac = db.Vacs.Find(vacID);
                var endDate = DateTime.Now;
                if (vac != null)
                {
                    if (vac.EndDate != null)
                        endDate = (DateTime)vac.EndDate;
                }
                //var today = DateTime.Today;
                var age = (int)Math.Truncate((endDate.Subtract(dob).TotalDays) / 365);

                return age;
            }
        }

        #endregion General



        #region System Parameters

        public static int GetMinimumCandidateAge()
        {
            using (var db = new BORDBEntities())
            {
                var sysParam = from m in db.SystemParameters
                               select m;
                if (sysParam.ToList().Count > 0)
                {
                    return (int)sysParam.ToList()[0].MinimumCandidateAge;
                }

                return 0;
            }
        }

        public static bool GetAutoFilterOnAge()
        {
            using (var db = new BORDBEntities())
            {
                var sysParam = from m in db.SystemParameters
                               select m;
                if (sysParam.ToList().Count > 0)
                {
                    return (bool)sysParam.ToList()[0].AutoFilterOnAge;
                }

                return false;
            }
        }
        public static bool GetAutoFilterOnExperience()
        {
            using (var db = new BORDBEntities())
            {
                var sysParam = from m in db.SystemParameters
                               select m;
                if (sysParam.ToList().Count > 0)
                {
                    return (bool)sysParam.ToList()[0].AutoFilterOnExperience;
                }

                return false;
            }
        }

        public static bool GetAutoFilterOnQualfn()
        {
            using (var db = new BORDBEntities())
            {
                var sysParam = from m in db.SystemParameters
                               select m;
                if (sysParam.ToList().Count > 0)
                {
                    return (bool)sysParam.ToList()[0].AutoFilterOnQualification;
                }

                return false;
            }
        }

        public static bool GetAutoFilterOnCourses()
        {
            using (var db = new BORDBEntities())
            {
                var sysParam = from m in db.SystemParameters
                               select m;
                if (sysParam.ToList().Count > 0)
                {
                    return (bool)sysParam.ToList()[0].AutoFilterOnCourses;
                }

                return false;
            }
        }

        public static bool GetAutoFilterOnMajors()
        {
            using (var db = new BORDBEntities())
            {
                var sysParam = from m in db.SystemParameters
                               select m;
                if (sysParam.ToList().Count > 0)
                {
                    return (bool)sysParam.ToList()[0].AutoFilterOnMajors;
                }

                return false;
            }
        }

        public static bool GetAutoFilterOnCompetence()
        {
            using (var db = new BORDBEntities())
            {
                var sysParam = from m in db.SystemParameters
                               select m;
                if (sysParam.ToList().Count > 0)
                {
                    return (bool)sysParam.ToList()[0].AutoFilterOnCompetence;
                }

                return false;
            }
        }


        public static bool GetAutoFilterOnAge(int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var sysParam = from m in db.Vacs
                               where m.VacID == vacID
                               select m;
                if (sysParam.ToList().Count > 0)
                {
                    return (bool)sysParam.ToList()[0].AutoFilterOnAge;
                }

                return false;
            }
        }
        public static bool GetAutoFilterOnExperience(int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var sysParam = from m in db.Vacs
                               where m.VacID == vacID
                               select m;
                if (sysParam.ToList().Count > 0)
                {
                    return (bool)sysParam.ToList()[0].AutoFilterOnExperience;
                }

                return false;
            }
        }

        public static bool GetAutoFilterOnQualfn(int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var sysParam = from m in db.Vacs
                               where m.VacID == vacID
                               select m;
                if (sysParam.ToList().Count > 0)
                {
                    return (bool)sysParam.ToList()[0].AutoFilterOnQualification;
                }

                return false;
            }
        }

        public static bool GetAutoFilterOnCourses(int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var sysParam = from m in db.Vacs
                               where m.VacID == vacID
                               select m;
                if (sysParam.ToList().Count > 0)
                {
                    return (bool)sysParam.ToList()[0].AutoFilterOnCourses;
                }

                return false;
            }
        }

        public static bool GetAutoFilterOnMajors(int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var sysParam = from m in db.Vacs
                               where m.VacID == vacID
                               select m;
                if (sysParam.ToList().Count > 0)
                {
                    return (bool)sysParam.ToList()[0].AutoFilterOnMajors;
                }

                return false;
            }
        }

        public static bool GetAutoFilterOnCompetence(int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var sysParam = from m in db.Vacs
                               where m.VacID == vacID
                               select m;
                if (sysParam.ToList().Count > 0)
                {
                    return (bool)sysParam.ToList()[0].AutoFilterOnCompetence;
                }

                return false;
            }
        }

        #endregion System Parameters



        public static IEnumerable GetAppnExperience()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.AppnEmplmtDetails
                            select new
                            {
                                m.AppnID


                            };

                return model.ToList();
            }

        }

        public static int GetTSelectedAppns(int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Appns
                            where m.VacID == vacID && (bool)m.TSelected && !(bool)m.FSelected && m.Status == "Received"
                            select m;

                return model.ToList().Count;
            }
        }

        public static IEnumerable GetShortlistedAppns(int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.vAppnShortlistings
                            where m.VacID == vacID && m.StageStatus == "Shortlisted" && (bool)m.FSelected
                            select new
                            {
                                AppnID = m.AppnID,
                                Description = m.Surname + ", " + m.FirstName + ": (" + m.VacRef + ")"
                            };

                return model.ToList();
            }
        }

        public static IEnumerable GetAllAppns()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.vAppnShortlistings
                            select new
                            {
                                AppnID = m.AppnID,
                                Description = m.Surname + ", " + m.FirstName + ": (" + m.VacRef + ")"
                            };

                return model.ToList();
            }
        }



        public static IEnumerable GetShortlistedAppns()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.vAppnShortlistings
                            where m.StageStatus == "Shortlisted" && (bool)m.FSelected
                            select new
                            {
                                AppnID = m.AppnID,
                                Description = m.Surname + ", " + m.FirstName + ": (" + m.VacRef + ")"
                            };

                return model.ToList();
            }
        }

        public static IEnumerable GetShortlistedApplicants()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.vAppnShortlistings
                            where m.StageStatus == "Shortlisted" && (bool)m.FSelected
                            group m by m.CandidateID into candGrp
                            select new
                            {
                                CandidateID = candGrp.Key,
                                FullName = candGrp.Max(p => (p.Surname + " " + (p.FirstName + " " + p.MiddleName).Trim()).Trim())
                            };

                return model.ToList();
            }
        }

        public static IEnumerable GetShortlistedApplicants(string vacList)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.vAppnShortlistings
                            where m.StageStatus == "Shortlisted" && (bool)m.FSelected && vacList.Contains(m.VacID.ToString() + ";")
                            group m by m.CandidateID into candGrp
                            select new
                            {
                                CandidateID = candGrp.Key,
                                FullName = candGrp.Max(p => (p.Surname + " " + (p.FirstName + " " + p.MiddleName).Trim()).Trim())
                            };

                return model.ToList();
            }
        }

        public static List<ApplicantVM> ListShortlistedApplicants()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.vAppnShortlistings
                            where m.StageStatus == "Shortlisted" && (bool)m.FSelected
                            group m by m.CandidateID into candGrp
                            select new ApplicantVM
                            {
                                CandidateID = candGrp.Key,
                                FullName = candGrp.Max(p => (p.Surname + " " + (p.FirstName + " " + p.MiddleName).Trim()).Trim()),
                                UserName = candGrp.Max(p => p.UserName)
                            };

                return model.ToList();
            }
        }

        public static List<int> ListPlanApplicants(int planID)
        {
            using (var db = new BORDBEntities())
            {
                InterviewPlan plan = db.InterviewPlans.Find(planID);
                if (plan == null)
                {
                    return null;
                }

                List<int> vacList = StringToIntList(plan.VacList, ';');

                var model = (from m in db.vAppnShortlistings
                             from n in vacList
                             where (bool)m.FSelected && m.VacID == n
                             group m by m.CandidateID into candGrp
                             select new
                             {
                                 CandidateID = candGrp.Key
                             }).ToList();
                List<int> lst = new List<int>();
                for (int i = 0; i < model.Count(); i++)
                {
                    lst.Add(model[i].CandidateID);
                }


                return lst;
            }
        }

        public static List<int> ListShortlistedCandidateIDs()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.vAppnShortlistings
                            where m.StageStatus == "Shortlisted" && (bool)m.FSelected
                            group m by m.CandidateID into candGrp
                            select candGrp.Key;


                return model.ToList();
            }
        }
        public static IEnumerable GetShortlistedApplicants(int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.vAppnShortlistings
                            where m.VacID == vacID && m.StageStatus == "Shortlisted" && (bool)m.FSelected
                            group m by m.CandidateID into candGrp
                            select new
                            {
                                CandidateID = candGrp.Key,
                                FullName = candGrp.Max(p => (p.Surname + " " + (p.FirstName + " " + p.MiddleName).Trim()).Trim())
                            };

                return model.ToList();
            }
        }

        public static IEnumerable GetAllShortlistedApplicants(int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.vAppnShortlistings
                            where m.VacID == vacID && (bool)m.FSelected
                            group m by m.CandidateID into candGrp
                            select new
                            {
                                CandidateID = candGrp.Key,
                                FullName = candGrp.Max(p => (p.Surname + " " + (p.FirstName + " " + p.MiddleName).Trim()).Trim())
                            };

                return model.ToList();
            }
        }

        public static IEnumerable GetShortlistedApplicantsByEmail(int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.vAppnShortlistings
                            where m.VacID == vacID && m.StageStatus == "Shortlisted" && (bool)m.FSelected
                            group m by m.Email into candGrp
                            select new
                            {
                                Email = candGrp.Key,
                                FullName = candGrp.Max(p => (p.Surname + " " + (p.FirstName + " " + p.MiddleName).Trim()).Trim())
                            };

                return model.ToList();
            }
        }

        public static IEnumerable GetShortlistedApplicantsByEmail()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.vAppnShortlistings
                            where m.StageStatus == "Shortlisted" && (bool)m.FSelected
                            group m by m.Email into candGrp
                            select new
                            {
                                Email = candGrp.Key,
                                FullName = candGrp.Max(p => (p.Surname + " " + (p.FirstName + " " + p.MiddleName).Trim()).Trim())
                            };

                return model.ToList();
            }
        }

        public static IEnumerable GetScheduledApplicants(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                //List<ApplicantVM> appnList = ListShortlistedApplicants();
                var model = from m in db.InterviewSchedules
                            from c in (from t in db.vAppnShortlistings
                                       where t.StageStatus == "Shortlisted" && (bool)t.FSelected
                                       group t by t.CandidateID into candGrp
                                       select new ApplicantVM
                                       {
                                           CandidateID = candGrp.Key,
                                           FullName = candGrp.Max(p => (p.Surname + " " + (p.FirstName + " " + p.MiddleName).Trim()).Trim()),
                                           UserName = candGrp.Max(p => p.UserName)
                                       })
                            where m.InterviewID == interviewID && m.CandidateID == c.CandidateID
                            select new
                            {
                                ScheduleID = m.ScheduleID,
                                FullName = c.FullName
                            };
                return model.ToList();
            }
        }

        public static IEnumerable GetScheduledAppns(int interviewID, int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.InterviewSchedules
                            from c in db.vAppnShortlistings
                            where m.InterviewID == interviewID && m.CandidateID == c.CandidateID && m.AppnID == c.AppnID && c.VacID == vacID
                            select new
                            {
                                AppnID = m.AppnID,
                                Description = c.Surname + ", " + c.FirstName + ": (" + c.VacRef + ")"
                            };
                return model.ToList();
            }
        }


        public static IEnumerable GetInterviewApplicants(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.InterviewSchedules
                            from c in ListShortlistedApplicants()
                            where m.InterviewID == interviewID && m.CandidateID == c.CandidateID
                            select new
                            {
                                CandidateID = c.CandidateID,
                                FullName = c.FullName
                            };
                return model.ToList();
            }
        }

        public static IEnumerable GetVacancies()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Vacs
                            select new
                            {
                                VacID = m.VacID,
                                Description = m.VacRef + ": (" + m.Description + ")"
                            };

                return model.ToList();
            }
        }

        public static IEnumerable GetRequests()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Requests
                            select new
                            {
                                RequestID = m.RequestID,
                                Description = m.PositionCode + "(" + m.PositionName + ")"
                            };

                return model.ToList();
            }
        }

        public static IEnumerable GetScoringTemplates()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.ScoreTemplates
                            select new
                            {
                                Code = m.TemplateID,
                                Description = m.TemplateName
                            };
                return model.ToList();
            }
        }

        public static int GetTemplateMaxScore(int id)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.ScoreTemplates.FirstOrDefault(it => it.TemplateID == id);

                if (model != null)
                {
                    return (int)model.MaximumScore;
                }

                return 0;
            }

        }

        public static int GetSectionMaxScore(int id)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.ScoreSections.FirstOrDefault(it => it.SectionID == id);

                if (model != null)
                {
                    return (int)model.SectionScore;
                }

                return 0;
            }

        }

        public static string GetTemplateInterviewType(int id)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.ScoreTemplates.FirstOrDefault(it => it.TemplateID == id);

                if (model != null)
                {
                    return model.TargetInterviewType;
                }

                return null;
            }

        }

        public static int GetSectionsScore(int id)
        {
            using (var db = new BORDBEntities())
            {
                /*
                            var sectionScoreTotals1 = db.ScoreSections
                                .Where(it => it.TemplateID == id)
                                .GroupBy(it => it.TemplateID)
                                   .Select(it => new {  TotalScore = it.Sum(b => b.SectionScore), keyTemplateID = it.Key })
                                   .OrderBy(it => it.keyTemplateID)
                                   .ToList();
                */
                var sectionScoreTotals =
                        (from secs in db.ScoreSections
                         where secs.TemplateID == id
                         group secs by secs.TemplateID into secsGroup
                         select new { TemplateID = secsGroup.Key, TotalScore = secsGroup.Sum(p => p.SectionScore) }).ToList();

                if (sectionScoreTotals.Count() > 0)
                {
                    return (int)sectionScoreTotals[0].TotalScore;
                }

                return 0;
            }

        }


        public static int GetSubSectionsScore(int id)
        {
            using (var db = new BORDBEntities())
            {
                /*
                            var sectionScoreTotals1 = db.ScoreSections
                                .Where(it => it.TemplateID == id)
                                .GroupBy(it => it.TemplateID)
                                   .Select(it => new {  TotalScore = it.Sum(b => b.SectionScore), keyTemplateID = it.Key })
                                   .OrderBy(it => it.keyTemplateID)
                                   .ToList();
                */
                var subsectionScoreTotals =
                        (from secs in db.ScoreSubSections
                         where secs.SectionID == id
                         group secs by secs.SectionID into secsGroup
                         select new { SectionID = secsGroup.Key, TotalScore = secsGroup.Sum(p => p.SubSectionScore) }).ToList();

                if (subsectionScoreTotals.Count() > 0)
                {
                    return (int)subsectionScoreTotals[0].TotalScore;
                }

                return 0;
            }

        }

        public static List<int> StringToIntList(string inStr, params char[] separator)
        {
            List<int> lst = new List<int>();
            var s = inStr.Split(separator);
            for (int i = 0; i < s.Count(); i++)
            {
                if (!String.IsNullOrEmpty(s[i]))
                {
                    var apnID = Convert.ToInt32(s[i]);

                    //build the common list
                    lst.Add(apnID);
                }
                
            }

            return lst;
        }

        public static List<string> StringToStringList(string inStr, params char[] separator)
        {
            List<string> lst = new List<string>();
            var s = inStr.Split(separator);
            for (int i = 0; i < s.Count(); i++)
            {
                var apn = s[i];

                //build the common list
                lst.Add(apn);
            }

            return lst;
        }

        public static string ListIntToString(List<int> inList, params char[] separator)
        {
            string str = "";
            for (int i = 0; i < inList.Count(); i++)
            {
                if (i == 0)
                {
                    str = inList[0].ToString();
                }
                else
                {
                    str = str + separator[0] + inList[i].ToString();
                }
            }
            return str;
        }

        public static string ListStringToString(List<string> inList, params char[] separator)
        {
            string str = "";
            for (int i = 0; i < inList.Count(); i++)
            {
                if (i == 0)
                {
                    str = inList[0];
                }
                else
                {
                    str = str + separator[0] + inList[i];
                }
            }
            return str;
        }

        public static IEnumerable GetInterviews()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Interviews
                            select new
                            {
                                InterviewID = m.InterviewID,
                                Description = m.Description
                            };
                return model.ToList();
            }
        }

        public static IEnumerable GetInterviews(int? planID)
        {
            using (var db = new BORDBEntities())
            {
                if (planID == null)
                {
                    planID = 0;
                }
                var model = from m in db.Interviews
                            where m.PlanID == planID
                            select new
                            {
                                InterviewID = m.InterviewID,
                                Description = m.Description
                            };
                return model.ToList();
            }
        }

        public static int GetInterviewCount(int? planID)
        {
            using (var db = new BORDBEntities())
            {
                if (planID == null)
                {
                    planID = 0;
                }
                var model = (from m in db.Interviews
                             where m.PlanID == planID
                             select m).ToList();
                return model.Count();
            }
        }

        public static bool IsExternallyAdvertised(int? vacID)
        {
            using (var db = new BORDBEntities())
            {
                if (vacID == null)
                    return false;

                var model = db.Vacs.Find(vacID);
                if (model != null)
                {
                    return model.TargetAudience == "External" || model.TargetAudience == "All";
                }

                return false;
            }
        }
        public static bool PreviousInterviewExists(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Interviews
                             where m.InterviewID == interviewID && m.PreviousInterviewID != 0
                             select m).ToList();
                return model.Count() > 0;
            }
        }

        public static bool PreviousInterviewExists(int planID, int taskOrder)
        {
                using (var db = new BORDBEntities())
                {
                    var model = (from m in db.Interviews
                                 where m.PlanID == planID && m.TaskOrder < taskOrder
                                 select m).ToList();
                    return model.Count() > 0;
                }
        }

        public static IEnumerable<InterviewValue> GetFilteredInterviews(int interviewID)
        {
                using (var db = new BORDBEntities())
                {
                    var model = from m in db.Interviews
                                where m.InterviewID != interviewID
                                select new InterviewValue
                                {
                                    InterviewID = m.InterviewID,
                                    InterviewName = m.Description
                                };
                    return model.ToList();
                }
        }


        public static IEnumerable GetInterviews(string status)
        {
                using (var db = new BORDBEntities())
                {
                    var model = from m in db.Interviews
                                where m.InterviewStatus == status
                                select new
                                {
                                    InterviewID = m.InterviewID,
                                    Description = m.Description
                                };
                    return model.ToList();
                }
        }

        public static IEnumerable GetInterviews(string status, int planID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Interviews
                            where m.InterviewStatus == status && m.PlanID == planID
                            select new
                            {
                                InterviewID = m.InterviewID,
                                Description = m.Description
                            };
                return model.ToList();
            }
        }
        public static IEnumerable GetInterviewPlans()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.InterviewPlans
                            select new
                            {
                                Code = m.PlanID,
                                Description = m.PlanName
                            };
                return model.ToList();
            }
        }

        public static string GetPlanName(int planID)
        {
            using (var db = new BORDBEntities())
            {
                return db.InterviewPlans.Find(planID).PlanName;
            }
        }

        public static int GetPlanID(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Interviews
                             where m.InterviewID == interviewID
                             select m.PlanID).ToList();
                if (model.Count() > 0)
                {
                    return model[0];
                }

                return 0;
            }
        }

        public static string EnumerateErrors(DbEntityValidationException e)
        {
            var msg2 = "";
            foreach (var eve in e.EntityValidationErrors)
            {
                foreach (var ve in eve.ValidationErrors)
                {
                    msg2 = msg2 + "," + string.Format("- Property: \"{0}\", Error: \"{1}\"", ve.PropertyName, ve.ErrorMessage);
                }
            }

            return msg2;
        }

        public static int GetTotalScheduled(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.InterviewSchedules
                             where m.InterviewID == interviewID
                             select m).ToList();
                return model.Count();
            }
        }

        public static int GetTotalCanceled(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.InterviewSchedules
                             where m.InterviewID == interviewID && m.ScheduleStatus == "Canceled"
                             select m).ToList();
                return model.Count();
            }
        }

        public static int GetTotalFailed(int interviewID)
        {

            using (var db = new BORDBEntities())
            {
                var model = (from m in db.InterviewSchedules
                             from n in db.AggregateScores
                             where m.InterviewID == interviewID && n.ScheduleID == m.ScheduleID && !n.Selected
                             select m).ToList();

                return model.Count();
            }
        }
        public static int GetTotalAssessed(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.InterviewSchedules
                             from n in db.AggregateScores
                             where m.InterviewID == interviewID && n.ScheduleID == m.ScheduleID
                             select m).ToList();

                return model.Count();
            }
        }

        public static int GetTotalPassed(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.InterviewSchedules
                             from n in db.AggregateScores
                             where m.InterviewID == interviewID && n.ScheduleID == m.ScheduleID && n.Selected
                             select m).ToList();

                return model.Count();
            }
        }

        public static int GetTotalApproved(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.InterviewSchedules
                             from n in db.AggregateScores
                             where m.InterviewID == interviewID && n.ScheduleID == m.ScheduleID && n.ApprovalStatus == "Approved"
                             select m).ToList();

                return model.Count();
            }
        }
        public static List<int> GetPassedList(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.InterviewSchedules
                             from n in db.AggregateScores
                             where m.InterviewID == interviewID && n.ScheduleID == m.ScheduleID && n.Assessment != "Pass"
                             select m.CandidateID).ToList();
                List<int> lst = new List<int>();

                for (int i = 0; i < model.Count(); i++)
                {
                    lst.Add(model[i]);
                }

                return lst;
            }
        }

        public static bool AllTasksCompleted(int planID)
        {
            using (var db = new BORDBEntities())
            {
                var tasks = (from m in db.Interviews
                             where m.PlanID == planID
                             select m).ToList().Count();
                var completedTasks = (from m in db.Interviews
                                      where m.PlanID == planID && m.InterviewStatus == "Completed"
                                      select m).ToList().Count();


                return (tasks == completedTasks);
            }
        }
        public static IEnumerable GetNextInterview(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Interviews
                             where m.PreviousInterviewID == interviewID
                             select new
                             {
                                 InterviewID = m.InterviewID,
                                 Description = m.Description
                             }).ToList();


                return model;
            }
                

        }


        public static int CountOfNextInterviews(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Interviews
                             where m.PreviousInterviewID == interviewID
                             select m).ToList();


                return model.Count();
            }


        }

        public static int GetPreviousInterview(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Interviews
                             where m.InterviewID == interviewID
                             select m).ToList();
                if (model.Count() > 0)
                {
                    return (int)model[0].PreviousInterviewID;
                }

                return 0;
            }
        }

        public static int GetVacancyPositions(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                //get the interview settings
                Interview ivw = db.Interviews.Find(interviewID);
                if (ivw == null)
                    return 0;
                int positions = 0;
                //if there is a defined vacancy
                if (ivw.VacID != null && ivw.VacID != 0)
                {
                    var model = (from m in db.Interviews
                                 from n in db.Vacs
                                 where m.InterviewID == interviewID && m.VacID == n.VacID
                                 select n.AvailableSlots).FirstOrDefault();
                    if (model != null)
                    {
                        positions = (int)model;
                    }

                }
                else
                {
                    //otherwise get all the vacacies from the plan
                    int planID = ivw.PlanID;

                    string[] vacList = GetVacList(planID);
                    for (int i = 0; i < vacList.Length; i++)
                    {
                        int vacID = Convert.ToInt32(vacList[i]);
                        var model = (from n in db.Vacs
                                     where n.VacID == vacID
                                     select n.AvailableSlots).FirstOrDefault();
                        if (model != null)
                        {
                            positions = positions + (int)model;
                        }
                    }


                }


                return positions;
            }
        }

        public static int GetVacAvailableSlots(int vacID)
        {
            using (var db = new BORDBEntities())
            {
                int positions = 0;
                //if there is a defined vacancy

                var model = (from n in db.Vacs
                             where n.VacID == vacID
                             select n.AvailableSlots).FirstOrDefault();
                if (model != null)
                {
                    positions = (int)model;
                }
                return positions;
            }
        }
        public static int GetInterviewMaxApplications(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Interviews
                             where m.InterviewID == interviewID
                             select m).ToList();
                if (model.Count() > 0)
                {
                    if (model[0].MaxSuccessfulPerPosition != null)
                        return (int)model[0].MaxSuccessfulPerPosition;
                }

                return 0;
            }
        }


        public static int GetPreviousScoreInterview(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Interviews
                             where m.InterviewID == interviewID
                             select m).ToList();
                if (model.Count() > 0)
                {
                    if (model[0].PrevInterviewID != null)
                        return (int)model[0].PrevInterviewID;
                }

                return 0;
            }
        }

        public static decimal? GetPreviousScoreContribution(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                Interview ivw = db.Interviews.Find(interviewID);
                if (ivw != null)
                {
                    return ivw.PrevInterviewScoreRate;
                }

                return null;
            }
        }

        public static decimal? GetScheduleAggregateScore(int scheduleID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.AggregateScores
                             where m.ScheduleID == scheduleID
                             select m.AverageScore).FirstOrDefault();
                return model;
            }
        }

        public static int? GetSchedule(int interviewID, int appnID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.InterviewSchedules
                             where m.InterviewID == interviewID && m.AppnID == appnID
                             select m.ScheduleID).FirstOrDefault();
                return model;
            }
        }





        public static int? GetRankingTemplate(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                return ((db.Interviews.FirstOrDefault(it => it.InterviewID == interviewID)).RankTemplateID);
            }
            
        }

        public static int GetScheduledInterviewID(int scheduleID)
        {
            using (var db = new BORDBEntities())
            {
                return ((db.InterviewSchedules.FirstOrDefault(it => it.ScheduleID == scheduleID)).InterviewID);
            }
        }

        public static string GetScheduledAdmin(int scheduleID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.InterviewSchedules
                             from n in db.Interviews
                             from u in db.wzUsers
                             where m.InterviewID == n.InterviewID && m.ScheduleID == scheduleID && n.Administrator == u.UserID
                             select u.UserName).ToList();
                if (model.Count() > 0)
                {
                    return model[0];
                }

                return null;
            }
        }

        public static IEnumerable GetSuppliers()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Suppliers
                            select new
                            {
                                SupplierID = m.SupplierID,
                                Name = m.ContactName
                            };
                return model.ToList();
            }
        }

        public static int GetContactID(string userName)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Suppliers
                             where m.Username == userName
                             select m.SupplierID).ToList();
                if (model.Count == 0)
                    return 0;

                return model[0];
            }
        }

        public static int GetContactID(int userID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Suppliers
                             where m.UserID == userID
                             select m.SupplierID).ToList();
                if (model.Count == 0)
                    return 0;

                return model[0];
            }
           
        }

        public static IEnumerable GetInterviewerID(string userName)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Suppliers
                             from n in db.Interviewers
                             from u in db.wzUsers
                             where m.UserID == u.UserID && u.UserName == userName && n.SupplierID == m.SupplierID
                             select n.InterviewerID).ToList();


                return model.ToList();
            }
        }

        public static string GetInterviewerUsername(int interviewerID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Suppliers
                             from n in db.Interviewers
                             from u in db.wzUsers
                             where m.UserID == u.UserID && n.InterviewerID == interviewerID && n.SupplierID == m.SupplierID
                             select u.UserName).ToList();

                if (model.Count() > 0)
                {
                    return model[0];
                }

                return null;
            }
        }
        public static List<int> GetInterviewerIDList(string userName)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Suppliers
                             from n in db.Interviewers
                             from u in db.wzUsers
                             where m.UserID == u.UserID && u.UserName == userName && n.SupplierID == m.SupplierID
                             select n.InterviewerID).ToList();
                List<int> lst = new List<int>();

                for (int i = 0; i < model.Count(); i++)
                {
                    lst.Add(model[i]);
                }


                return lst;
            }
        }

        public static string GetCompletedInterviewCandidates(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.InterviewSchedules
                             from n in db.Interviews
                             where m.InterviewID == n.InterviewID && m.InterviewID == interviewID && n.InterviewStatus == "Completed"
                             select m.CandidateID).ToList();
                string lst = "";
                for (int i = 0; i < model.Count(); i++)
                {
                    if (i == 0)
                    {
                        lst = model[0].ToString();
                    }
                    lst = lst + "," + model[i].ToString();
                }
                return lst;
            }
        }

        public static bool IsScoreSheetExists(int scheduleID, int interviewerID)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.ScoreSheets.FirstOrDefault(it => it.ScheduleID == scheduleID && it.InterviewerID == interviewerID);

                if (model == null)
                {
                    return false;
                }

                return true;
            }
        }

        public static int GetInterviewerID(string userName, int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Suppliers
                             from n in db.Interviewers
                             from u in db.wzUsers
                             where n.InterviewID == interviewID && m.UserID == u.UserID && u.UserName == userName && n.SupplierID == m.SupplierID
                             select n.InterviewerID).ToList();
                if (model.Count == 0)
                    return 0;

                return model[0];
            }
        }

        public static IEnumerable GetInterviewers(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Interviewers
                            from n in db.Suppliers
                            where m.InterviewID == interviewID && m.SupplierID == n.SupplierID
                            select new
                            {
                                InterviewerID = m.InterviewerID,
                                InterviewerName = n.ContactName
                            };

                return model.ToList();
            }
        }


        public static int GetInterviewerCount(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Interviewers
                            from n in db.Suppliers
                            where m.InterviewID == interviewID && m.SupplierID == n.SupplierID
                            select m;

                return model.Count();
            }
        }

        public static bool IsInterviewerActive(int interviewerID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Interviewers
                             where m.InterviewerID == interviewerID && m.StartDate <= DateTime.Now && (m.EndDate == null || m.EndDate >= DateTime.Now)
                             select m).FirstOrDefault();
                return model != null;
            }
        }
        public static string GetInterviewName(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                return db.Interviews.Find(interviewID).Description;
            }
        }

        public static int? GetInterviewVacID(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Interviews
                             where m.InterviewID == interviewID
                             select m).FirstOrDefault();
                if (model != null)
                {
                    return model.VacID;
                }
                return 0;
            }
        }

        public static IEnumerable GetInterviewers()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Interviewers
                            from n in db.Suppliers
                            where m.SupplierID == n.SupplierID
                            select new
                            {
                                InterviewerID = m.InterviewerID,
                                InterviewerName = n.ContactName
                            };

                return model.ToList();
            }
        }

        public static IEnumerable GetInterviewersByEmail()
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Interviewers
                            from n in db.Suppliers
                            where m.SupplierID == n.SupplierID
                            select new
                            {
                                Email = m.Email,
                                InterviewerName = n.ContactName
                            };

                return model.ToList();
            }
        }

        public static IEnumerable GetInterviewersByEmail(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = from m in db.Interviewers
                            from n in db.Suppliers
                            where m.SupplierID == n.SupplierID && m.InterviewID == interviewID
                            select new
                            {
                                Email = m.Email,
                                Name = n.ContactName
                            };

                return model.ToList();
            }
        }

        public static int GetAppnID(int candidateID, int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Appns
                             where m.CandidateID == candidateID && m.VacID == vacID
                             select m).ToList();
                if (model.Count() > 0)
                {
                    return model[0].AppnID;
                }
                return 0;
            }
        }

        public static string GetApplicantName(int appnID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Appns
                             where m.AppnID == appnID
                             select m).ToList();
                if (model.Count() > 0)
                {
                    return model[0].FirstName + " " + model[0].MiddleName + " " + model[0].Surname;
                }
                return null;
            }
        }


        public static int GetTemplateSections(int templateID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.ScoreSections
                             where m.TemplateID == templateID
                             select m).ToList();

                return model.Count();
            }
        }

        public static int GetInterviewTemplateID(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.Interviews.FirstOrDefault(it => it.InterviewID == interviewID);
                if (model == null)
                {
                    return 0;
                }
                return (int)model.ScoreTemplateID;
            }
        }

        public static decimal GetInterviewPassMark(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.Interviews.FirstOrDefault(it => it.InterviewID == interviewID);
                if (model == null)
                {
                    return 0;
                }

                return (int)model.MinimumScore;
            }
        }

        public static string GetInterviewAssessmentType(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.Interviews.FirstOrDefault(it => it.InterviewID == interviewID);
                if (model == null)
                {
                    return null;
                }

                return model.AssessmentType;
            }
        }

        public static int GetInterviewSelection(int interviewID)
        {
            using (var db = new BORDBEntities())
            {
                var model = db.Interviews.FirstOrDefault(it => it.InterviewID == interviewID);
                if (model == null)
                {
                    return 0;
                }
                return (int)model.Selection;
            }
        }

        public static int GetLastInterviewTask(int planID, int vacID)
        {
            /*
            var model = (from m in db.Interviews
                         where m.PlanID == planID && m.VacID == vacID
                         group m by m.PlanID into mGroup
                         let maxTask = mGroup.Max(p => p.TaskOrder)
                         select new { Plan = mGroup.Key, LastTask = mGroup.Where(p => p.TaskOrder == maxTask).ToList()[0].InterviewID }).ToList();
            */
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Interviews
                             where m.PlanID == planID && m.VacID == vacID && (bool)m.FinalTask
                             select m).ToList();
                int cnt = model.Count();
                if (cnt > 0)
                {
                    return model[cnt - 1].InterviewID;
                }

                return 0;
            }
        }

        public static int GetVacPlanID(int vacID)
        {
            using (var db = new BORDBEntities())
            {
                var model = (from m in db.Interviews
                             from n in db.InterviewPlans
                             where m.PlanID == n.PlanID && (m.VacID == vacID || n.VacList.Contains(vacID.ToString() + ";"))
                             select n).ToList();

                if (model.Count() > 0)
                {
                    return model[0].PlanID;
                }

                return 0;
            }
        }

        public static bool PassesBasicCriteria(int candidateID, int vacID)
        {
            bool bPass = true;
            using (var db = new BORDBEntities())
            {

                Vac vac = db.Vacs.FirstOrDefault(it => it.VacID == vacID);
                Candidate cand = db.Candidates.FirstOrDefault(it => it.CandidateID == candidateID);

                if (vac == null || cand == null)
                    return false;

                //check the age condition
                if (GetAutoFilterOnAge(vacID))
                {
                    var candidateAge = GetAge((DateTime)cand.BirthDate);
                    bPass = candidateAge >= vac.MinimumAge && candidateAge <= vac.MaximumAge;
                }


                if (GetAutoFilterOnExperience(vacID))
                {
                    //check experience
                    var candidateExperience = GetCandidateExperience(cand.CandidateID);
                    bPass = bPass && candidateExperience >= vac.MinimumWorkExperience;
                }

                if (GetAutoFilterOnQualfn(vacID))
                {
                    //check qualifications
                    bPass = bPass && IsQualified(candidateID, vacID);
                }

                if (GetAutoFilterOnCourses(vacID))
                {
                    //check courses
                    bPass = bPass && HasAllowedCourses(candidateID, vacID);

                }
                /*
                 * filtering on majors and competences suspended
                if (GetAutoFilterOnMajors(vacID))
                {
                    //check courses
                    bPass = bPass && HasAllowedCourseMajors(candidateID, vacID);

                }


                if (GetAutoFilterOnCompetence(vacID))
                {

                    //check competences
                    bPass = bPass && HasAllowedComptences(candidateID, vacID);
                }


                */
                return bPass;
            }
        }
    }




}
