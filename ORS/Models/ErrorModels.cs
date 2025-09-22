using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ORS.Models
{
    public class ErrorVM
    {
        [Key]
        public int ErrorID { get; set; }
        public string ErrorMessage { get; set; }
        public string Title { get; set; }
        public string Prompt { get; set; }
        public string LinkText1 { get; set; }
        public string Button1Url { get; set; }
        public string ActionName1 { get; set; }
        public string ControllerName1 { get; set; }
        public object ObjectRouteValues1 { get; set; }
        public string LinkText2 { get; set; }
        public string Button2Url { get; set; }
        public string ActionName2 { get; set; }
        public string ControllerName2 { get; set; }
        public object ObjectRouteValues2 { get; set; }
        public bool ShowButton1 { get; set; }
        public bool ShowButton2 { get; set; }
        public object HtmlAttributes { get; set; }


        public ErrorVM()
        {
            ErrorID = 1;
            Title = "Error";
            Prompt = "An error has occurred. Continue?";
            LinkText1 = "OK";
            LinkText2 = "Cancel";
            ShowButton1 = false;
            ShowButton2 = true;
            ActionName2 = "Index";
            ControllerName2 = "Home";
            ObjectRouteValues2 = new { };

        }
    }
}