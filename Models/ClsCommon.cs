using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CheatSheet.Models
{
    public class ClsCommon
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public static class Helper
    {
        public static string CurrentFY
        {
            get { return  FinancialYear(DateTime.Now); }
        }

        public static string CurrentQuater
        {
            get { return GetQuater(DateTime.Now); }
        }

        public static string FinancialYear(DateTime curDate)
        {
            int CurrentYear = curDate.Year;
            int PreviousYear = (curDate.Year - 1);
            int NextYear = (curDate.Year + 1);
            string PreYear = PreviousYear.ToString();
            string NexYear = NextYear.ToString();
            string CurYear = CurrentYear.ToString();
            string FinYear = string.Empty;
            if (curDate.Month > 3)
            {
                FinYear = CurYear + "-" + NexYear;
            }
            else
            {
                FinYear = PreYear + "-" + CurYear;
            }
            return FinYear;
        }

        public static string GetQuater(DateTime date)
        {
            string res = string.Empty;
            int month = date.Month;
            if (month >= 4 && month <= 6)
                res = "Q1";
            else if (month >= 7 && month <= 9)
                res = "Q2";
            else if (month >= 10 && month <= 12)
                res = "Q3";
            else if (month >= 1 && month <= 3)
                res = "Q4";
            return res;
        }
    }
}