using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Web;
using System.IO;

namespace ORS.Models
{
    public class Utils
    {
        public static string GetValidatorErrors(DbEntityValidationException e)
        {
            string msg2 = e.Message;

            foreach (var eve in e.EntityValidationErrors)
            {
                foreach (var ve in eve.ValidationErrors)
                {
                    msg2 = msg2 + "," + string.Format("- Property: \"{0}\", Error: \"{1}\"", ve.PropertyName, ve.ErrorMessage);
                }
            }

            return msg2;
        }

        public static string GetInnerErrors(Exception e)
        {
            string msg2 = e.ToString();

            /*
            while (e.InnerException != null)
                e = e.InnerException;

            msg2 = e.ToString(); 
            */

            return msg2;
        }
        /// <summary>
        /// Parses an error to get the inner exception details
        /// </summary>
        /// <param name="e">Error object</param>
        /// <returns>Parsed error string</returns>
        public static string GetErrors(Exception e)
        {
            string msg2 = e.Message;
            Exception ex;
            ex = e;
            while (ex != null)
            {
                msg2 = e.Message;
                msg2 = msg2 + "," + string.Format("- Property: \"{0}\", Error: \"{1}\"", ex.Source, ex.Message);
                ex = ex.InnerException;
            }


            return msg2;
        }

        public static void LogError(string msg)
        {

            //get the temporary temp directory
            string tempDirectory = Path.GetTempPath() + @"ORS";
            //create the subfolder for the memo if it does not already exist

            string directoryPath = tempDirectory;
            if (!Directory.Exists(directoryPath))
                Directory.CreateDirectory(directoryPath);

            string monthyear = DateTime.Now.Year.ToString() + @"_" + DateTime.Now.Month.ToString();
            directoryPath = directoryPath + @"\" + monthyear;
            if (!Directory.Exists(directoryPath))
                Directory.CreateDirectory(directoryPath);

            string errorFilePath = directoryPath + @"\ErrorLog.txt";

            using (StreamWriter writer = new StreamWriter(errorFilePath, append: true))
            {
                writer.WriteLine(msg);

            }


        }

    }
}