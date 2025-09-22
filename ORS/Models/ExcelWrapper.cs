using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.Office.Interop.Excel;
using System.IO;
using System.Data.OleDb;
using System.Data;

namespace ORS.Models
{
    public class ExcelWrapper
    {
        dynamic _excel = null;

        /// <summary>
        /// Creates an instance of the ExcelWrapper class.
        /// </summary>
        public ExcelWrapper()
        {
            this._excel = new Application { Visible = false };
        }

        /// <summary>
        /// Creates blank word document.
        /// </summary>
        public void CreateBlankDocument()
        {
            var doc = this._excel.Documents.Add();
            doc.Activate();
        }
     
        /// <summary>
        /// Saves the current document.
        /// </summary>
        /// <param name="filePath">The absolute file path.</param>
        public void SaveAs(string filePath)
        {
            var currentDocument = this._excel.ActiveDocument;

            currentDocument.SaveAs(filePath);
            currentDocument.Close();
        }

        
        public void Save()
        {
            var currentDocument = this._excel.ActiveDocument;

            currentDocument.Save();
            currentDocument.Close();
        }

        public void OpenDocument(string fileName)
        {
            var doc = this._excel.Documents.Open(fileName);
            doc.Activate();
        }

        public System.Data.DataSet ReadExcel(string fileName, string fileExt)
        {
            string conn = string.Empty;
            System.Data.DataSet dtexcel = new DataSet();
            if (fileExt.CompareTo(".xls") == 0)
            {
                conn = @"provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + fileName + ";Extended Properties='Excel 8.0;HRD=Yes;IMEX=1';"; //for below excel 2007
            }

            else
            {
                conn = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + fileName + ";Extended Properties='Excel 12.0;HDR=NO';"; //for above excel 2007
            } 
            using (OleDbConnection con = new OleDbConnection(conn))
            {
                try
                {
                    OleDbDataAdapter oleAdpt = new OleDbDataAdapter("select * from [Sheet1$]", con); //here we read data from sheet1
                    oleAdpt.Fill(dtexcel); //fill excel data into dataTable
                }
                catch { }
            }
            return dtexcel;
        }

        public void ReadExcelExample()
        {
            Application xlApp;
            Workbook xlWorkBook;
            Worksheet xlWorkSheet;
            Range range;

            object misValue = System.Reflection.Missing.Value;

            xlApp = new Application();
            xlWorkBook = xlApp.Workbooks.Open("testone.xlsx", 0, true, 5, "", "", true, XlPlatform.xlWindows, "\t", false, false, 0, true, 1, 0);
            xlWorkSheet = (Worksheet)xlWorkBook.Worksheets.get_Item(1);


            range = xlWorkSheet.UsedRange;

            Range xlFound = range.EntireRow.Find("C2", misValue, XlFindLookIn.xlValues, XlLookAt.xlPart, XlSearchOrder.xlByColumns, XlSearchDirection.xlNext, true, misValue, misValue);

            if (!(xlFound == null))
            {
                int ID_Number = xlFound.Column;
                int rownum = xlFound.Row;
                Console.WriteLine(ID_Number);
                Console.WriteLine(rownum);
                Console.Read();
            }
        }

        /*
        public void ReadExcelExample2()
        {
            IExcelDataReader reader = null;

            string FilePath = "PathToExcelFile";

            //Load file into a stream
            FileStream stream = File.Open(FilePath, FileMode.Open, FileAccess.Read);

            //Must check file extension to adjust the reader to the excel file type
            if (System.IO.Path.GetExtension(FilePath).Equals(".xls"))
            {
                reader = ExcelReaderFactory.CreateBinaryReader(stream);
            }
            else if (System.IO.Path.GetExtension(FilePath).Equals(".xlsx"))
            {
                reader = ExcelReaderFactory.CreateBinaryReader(stream);
            }

            if (reader != null)
            {
                //Fill DataSet
                System.Data.DataSet result = reader.AsDataSet();
                try
                {
                    //Loop through rows for the desired worksheet
                    //In this case I use the table index "0" to pick the first worksheet in the workbook
                    foreach (DataRow row in result.Tables[0].Rows)
                    {
                        string FirstColumn = row[0].ToString();
                    }
                }
                catch
                {

                }
            }
        }
        */
        public void ReadExcelExample3(string path)
        {
            string testingExcel = @"C:\TestingExcel.xlsx";
            Application xlApp = new Application();
            Workbook xlWorkbook = xlApp.Workbooks.Open(testingExcel, Type.Missing, true);
            _Worksheet xlWorksheet = (_Worksheet)xlWorkbook.Sheets[1];
            Range xlRange = xlWorksheet.UsedRange;
            foreach (Range c in xlRange.Rows.Cells)
            {
                Console.WriteLine("Address: " + c.Address + " - Value: " + c.Value);
            }
            xlWorkbook.Close();
            System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlWorkbook);
            System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlApp);
        }

        public System.Data.DataTable ReadExcelExample4(string path)
        {
            Application app = new Application();
            Workbook workBook = app.Workbooks.Open(path, 0, true, 5, "", "", true, XlPlatform.xlWindows, "\t", false, false, 0, true, 1, 0);

            Worksheet workSheet = (Worksheet)workBook.ActiveSheet;

            int index = 0;
            object rowIndex = 2;

            System.Data.DataTable dt = new System.Data.DataTable();
            dt.Columns.Add("FirstName");
            dt.Columns.Add("LastName");
            dt.Columns.Add("Mobile");
            dt.Columns.Add("Landline");
            dt.Columns.Add("Email");
            dt.Columns.Add("ID");

            DataRow row;

            while (((Range)workSheet.Cells[rowIndex, 1]).Value2 != null)
            {

                row = dt.NewRow();
                row[0] = Convert.ToString(((Range)workSheet.Cells[rowIndex, 1]).Value2);
                row[1] = Convert.ToString(((Range)workSheet.Cells[rowIndex, 2]).Value2);
                row[2] = Convert.ToString(((Range)workSheet.Cells[rowIndex, 3]).Value2);
                row[3] = Convert.ToString(((Range)workSheet.Cells[rowIndex, 4]).Value2);
                row[4] = Convert.ToString(((Range)workSheet.Cells[rowIndex, 5]).Value2);
                index++;

                rowIndex = 2 + index;
                dt.Rows.Add(row);
            }
            app.Workbooks.Close();
            return dt;
        }


    }
}