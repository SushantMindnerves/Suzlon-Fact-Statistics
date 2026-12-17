using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CheatSheet.Models
{
    public class ClsEnum
    {
        public struct Quarter
        {
            public const string Quarter1 = "Q1";
            public const string Quarter2 = "Q2";
            public const string Quarter3 = "Q3";
            public const string Quarter4 = "Q4";
        }

        public static List<SelectListItem> lstQuarter = new List<SelectListItem>()
        {
            new SelectListItem() { Text="Quarter1", Value="Q1" },
            new SelectListItem() { Text="Quarter2", Value="Q2" },
            new SelectListItem() { Text="Quarter3", Value="Q3" },
            new SelectListItem() { Text="Quarter4", Value="Q4" }
        };
    }
}