using CheatSheet.ActionFilters;
using CheatSheet.DAL;
using CheatSheet.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Mvc;

namespace CheatSheet.Controllers
{
    [LoginActionFilter]
    public class DashboardController : Controller
    {
        // GET: Dashboard
        DBConnection db = new DBConnection();
        List<SqlParameter> paralist = new List<SqlParameter>();
        SqlParameter para1 = new SqlParameter();
        string SpName = "GetExcelData";
        string HtmlStr = String.Empty;
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult List(string Type = null)
        {
            ViewBag.Type = Type;
            KeyFactDAL objFact = new KeyFactDAL();
            UploadModal objfile = new UploadModal();
            objfile.FinancialYear = Helper.CurrentFY;
            objfile.Quarter = Helper.CurrentQuater;
            KeyFactDAL objdal = new KeyFactDAL();
            ViewBag.data = objdal.GetKeyFactExcel(0);
            var lstFiles = objFact.GetUploadDocuments(objfile);
            ClsExcelOperation obj = new ClsExcelOperation();
            //obj.CrtHtmlFileForCurQuater(lstFiles);
            return View(lstFiles);
        }

        public ActionResult KeyAndFact()
        {
            para1.ParameterName = "DataFor";
            para1.Value = "Suzlon Key Facts";
            ViewBag.Type = "KeyFact";
            paralist.Add(para1);
            DataSet ds = db.ExecuteReaderds(SpName, paralist);


            HtmlStr = String.Empty;
            foreach (DataRow dr in ds.Tables[0].Rows)
            {


                bool isMatch = false;
                bool isDone1 = false;
                bool isDone2 = false;
                bool isDone3 = false;

                bool isDone4 = false;
                int rowSpan1 = 1;
                int rowSpan2 = 1;
                int rowSpan3 = 1;
                int rowSpan4 = 1;
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {

                    if (isMatch)
                    {
                        if (dr1[0].ToString() != "--")
                            isDone1 = true;
                        if (dr1[1].ToString() != "--")
                            isDone2 = true;
                        if (dr1[2].ToString() != "--")
                            isDone3 = true;
                        if (dr1[4].ToString() != "--")
                            isDone4 = true;


                        if (!isDone1)
                            rowSpan1++;
                        if (!isDone2)
                            rowSpan2++;
                        if (!isDone3)
                            rowSpan3++;
                        if (!isDone4)
                            rowSpan4++;


                    }
                    if (dr[0].ToString() == dr1[0].ToString() && dr[1].ToString() == dr1[1].ToString() && dr[2].ToString() == dr1[2].ToString() && dr[4].ToString() == dr1[4].ToString())
                    {
                        isMatch = true;
                    }


                }

                if (dr[0].ToString() != "" || dr[1].ToString() != "" || dr[2].ToString() != "" || dr[4].ToString() != "")
                {
                    string css = String.Empty;

                    if (dr[0].ToString() == "Total no of employees" || dr[0].ToString() == "Manufacturing and R&D units" || dr[0].ToString() == "Suzlon OMS" || dr[0].ToString() == "Order Book Position" || dr[0].ToString() == "Global Customer" || dr[0].ToString() == "Green Facts")
                    {
                        HtmlStr += "<tr class='" + css + "'>";
                        HtmlStr += "<td class='tdBorder bold green' colspan='" + 4 + "'>" + dr[0].ToString() + "</td>";
                        HtmlStr += "</tr>";
                    }
                    else
                    {


                        HtmlStr += "<tr class='" + css + "'>";
                        if (dr[0].ToString() != "--")
                            HtmlStr += "<td class='tdBorder centerText ' rowspan='" + rowSpan1 + "'>" + dr[0].ToString() + "</td>";
                        if (dr[1].ToString() != "--")
                            HtmlStr += "<td class='tdBorder'rowspan='" + rowSpan2 + "'>" + dr[1].ToString() + "</td>";
                        if (dr[2].ToString() != "--")
                            HtmlStr += "<td class='tdBorder bold'rowspan='" + rowSpan3 + "'>" + dr[2].ToString() + "</td>";
                        if (dr[4].ToString() != "--")
                            HtmlStr += "<td class='tdBorder'rowspan='" + rowSpan4 + "'>" + dr[4].ToString() + "</td>";

                        HtmlStr += "</tr>";
                    }
                }
            }

            ViewBag.KeyAnfFacts = HtmlStr;




            return View();
        }
        public ActionResult Manufacturing()
        {
            para1.ParameterName = "DataFor";
            para1.Value = "Manufacturing";
            ViewBag.Type = "Manufacturing";
            paralist.Add(para1);
            DataSet ds = db.ExecuteReaderds(SpName, paralist);
            HtmlStr = String.Empty;
            //side1
            foreach (DataRow dr in ds.Tables[0].Rows)
            {


                bool isMatch = false;
                bool isDone1 = false;
                bool isDone2 = false;
                bool isDone3 = false;
                int rowSpan1 = 1;
                int rowSpan2 = 1;
                int rowSpan3 = 1;
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {

                    if (isMatch)
                    {
                        if (dr1[0].ToString() != "--")
                            isDone1 = true;
                        if (dr1[1].ToString() != "--")
                            isDone2 = true;
                        if (dr1[2].ToString() != "--")
                            isDone3 = true;


                        if (!isDone1)
                            rowSpan1++;
                        if (!isDone2)
                            rowSpan2++;
                        if (!isDone3)
                            rowSpan3++;



                    }
                    if (dr[0].ToString() == dr1[0].ToString() && dr[1].ToString() == dr1[1].ToString() && dr[2].ToString() == dr1[2].ToString())
                    {
                        isMatch = true;
                    }


                }

                if (dr[0].ToString() != "" || dr[1].ToString() != "" || dr[2].ToString() != "")
                {
                    string css = String.Empty;
                    if (dr[0].ToString() == "SE Forge")
                        css = "gray";
                    HtmlStr += "<tr class='" + css + "'>";
                    if (dr[0].ToString() != "--")
                        HtmlStr += "<td class='tdBorder' rowspan='" + rowSpan1 + "'>" + dr[0].ToString() + "</td>";
                    if (dr[1].ToString() != "--")
                        HtmlStr += "<td class='tdBorder center'rowspan='" + rowSpan2 + "'>" + dr[1].ToString() + "</td>";
                    if (dr[2].ToString() != "--")
                        HtmlStr += "<td class='tdBorder'rowspan='" + rowSpan3 + "'>" + dr[2].ToString() + "</td>";
                    HtmlStr += "</tr>";
                }
            }

            ViewBag.ManufacturingSide1 = HtmlStr;

            HtmlStr = String.Empty;


            //side2
            foreach (DataRow dr in ds.Tables[1].Rows)
            {


                bool isMatch = false;
                bool isDone1 = false;
                bool isDone2 = false;
                bool isDone3 = false;
                int rowSpan1 = 1;
                int rowSpan2 = 1;
                int rowSpan3 = 1;
                foreach (DataRow dr1 in ds.Tables[1].Rows)
                {

                    if (isMatch)
                    {
                        if (dr1[0].ToString() != "--")
                            isDone1 = true;
                        if (dr1[1].ToString() != "--")
                            isDone2 = true;
                        if (dr1[2].ToString() != "--")
                            isDone3 = true;


                        if (!isDone1)
                            rowSpan1++;
                        if (!isDone2)
                            rowSpan2++;
                        if (!isDone3)
                            rowSpan3++;



                    }
                    if (dr[0].ToString() == dr1[0].ToString() && dr[1].ToString() == dr1[1].ToString() && dr[2].ToString() == dr1[2].ToString())
                    {
                        isMatch = true;
                    }


                }

                if (dr[0].ToString() != "" || dr[1].ToString() != "" || dr[2].ToString() != "")
                {
                    string css = String.Empty;
                    if (dr[0].ToString() == "SE Forge")
                    {
                        HtmlStr += "<tr class='gray'>";
                        if (dr[0].ToString() != "--")
                            HtmlStr += "<td class='tdBorder' colspan='" + 3 + "'>" + dr[0].ToString() + "</td>";

                        HtmlStr += "</tr>";
                    }
                    else
                    {
                        HtmlStr += "<tr class='" + css + "'>";
                        if (dr[0].ToString() != "--")
                            HtmlStr += "<td class='tdBorder' rowspan='" + rowSpan1 + "'>" + dr[0].ToString() + "</td>";
                        if (dr[1].ToString() != "--")
                            HtmlStr += "<td class='tdBorder centerText'rowspan='" + rowSpan2 + "'>" + dr[1].ToString() + "</td>";
                        if (dr[2].ToString() != "--")
                            HtmlStr += "<td class='tdBorder'rowspan='" + rowSpan3 + "'>" + dr[2].ToString() + "</td>";
                        HtmlStr += "</tr>";
                    }
                }
            }

            ViewBag.ManufacturingSide2 = HtmlStr;

            HtmlStr = String.Empty;


            return View();
        }
        public ActionResult RandDProduct()
        {
            para1.ParameterName = "DataFor";
            para1.Value = "R&D and Products";
            ViewBag.Type = "Product";
            paralist.Add(para1);
            DataSet ds = db.ExecuteReaderds(SpName, paralist);

            HtmlStr = String.Empty;
            //rndData
            foreach (DataRow dr in ds.Tables[0].Rows)
            {


                bool isMatch = false;
                bool isDone1 = false;
                bool isDone2 = false;
                bool isDone3 = false;
                int rowSpan1 = 1;
                int rowSpan2 = 1;
                int rowSpan3 = 1;
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {

                    if (isMatch)
                    {
                        if (dr1[0].ToString() != "--")
                            isDone1 = true;
                        if (dr1[1].ToString() != "--")
                            isDone2 = true;
                        if (dr1[2].ToString() != "--")
                            isDone3 = true;


                        if (!isDone1)
                            rowSpan1++;
                        if (!isDone2)
                            rowSpan2++;
                        if (!isDone3)
                            rowSpan3++;



                    }
                    if (dr[0].ToString() == dr1[0].ToString() && dr[1].ToString() == dr1[1].ToString() && dr[2].ToString() == dr1[2].ToString())
                    {
                        isMatch = true;
                    }


                }

                if (dr[0].ToString() != "" || dr[1].ToString() != "" || dr[2].ToString() != "")
                {
                    string css = String.Empty;
                    if (dr[0].ToString() == "Netherlands" || dr[0].ToString() == "Denmark")
                        css = "green";
                    HtmlStr += "<tr class='" + css + "'>";
                    if (dr[0].ToString() != "--")
                        HtmlStr += "<td class='tdBorder bold center' rowspan='" + rowSpan1 + "'>" + dr[0].ToString() + "</td>";
                    if (dr[1].ToString() != "--")
                        HtmlStr += "<td class='tdBorder center'rowspan='" + rowSpan2 + "'>" + dr[1].ToString() + "</td>";
                    if (dr[2].ToString() != "--")
                        HtmlStr += "<td class='tdBorder'rowspan='" + rowSpan3 + "'>" + dr[2].ToString() + "</td>";
                    HtmlStr += "</tr>";
                }
            }

            ViewBag.RandDData = HtmlStr;

            HtmlStr = String.Empty;
            //article
            foreach (DataRow dr in ds.Tables[1].Rows)
            {
                if (dr[0].ToString() != "" || dr[1].ToString() != "")
                {
                    HtmlStr += "<p>";

                    HtmlStr += "<td class='tdBorder' style='font-size: small;'>" + dr[0].ToString() + "</td>";


                    HtmlStr += "</p>";
                }
            }
            ViewBag.Article = HtmlStr;

            return View();
        }
        public ActionResult Leadership()
        {
            para1.ParameterName = "DataFor";
            para1.Value = "Leadership Team";
            ViewBag.Type = "Leadership";
            paralist.Add(para1);
            DataSet ds = db.ExecuteReaderds(SpName, paralist);

            HtmlStr = String.Empty;
            //topLeadership
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                if (dr[0].ToString() != "" || dr[1].ToString() != "")
                {
                    HtmlStr += "<tr>";

                    HtmlStr += "<td class='tdBorder'>" + dr[0].ToString() + "</td>";
                    HtmlStr += "<td class='tdBorder'>" + dr[1].ToString() + "</td>";

                    HtmlStr += "</tr>";
                }
            }
            ViewBag.TopLeadership = HtmlStr;
            HtmlStr = String.Empty;
            //  Board Of Directors
            foreach (DataRow dr in ds.Tables[1].Rows)
            {
                if (dr[0].ToString() != "" || dr[1].ToString() != "")
                {
                    HtmlStr += "<tr>";

                    HtmlStr += "<td class='tdBorder'>" + dr[0].ToString() + "</td>";
                    HtmlStr += "<td class='tdBorder'>" + dr[1].ToString() + "</td>";

                    HtmlStr += "</tr>";
                }
            }

            ViewBag.BoardOfDirectors = HtmlStr;
            HtmlStr = String.Empty;
            //Executive Group
            foreach (DataRow dr in ds.Tables[2].Rows)
            {
                if (dr[0].ToString() != "" || dr[1].ToString() != "")
                {
                    HtmlStr += "<tr>";

                    HtmlStr += "<td class='tdBorder'>" + dr[0].ToString() + "</td>";
                    HtmlStr += "<td class='tdBorder'>" + dr[1].ToString() + "</td>";

                    HtmlStr += "</tr>";
                }
            }
            ViewBag.ExecutiveGroup = HtmlStr;
            HtmlStr = String.Empty;
            // Committees Of Board
            foreach (DataRow dr in ds.Tables[3].Rows)
            {
                if (dr[0].ToString() != "" || dr[1].ToString() != "")
                {
                    string[] news = dr[0].ToString().Split(new string[] { "Mr" }, StringSplitOptions.None);
                    news = news.Where(x => !string.IsNullOrEmpty(x)).ToArray();
                    bool isfirst = true;
                    if (dr[0].ToString() != "" || dr[1].ToString() != "")
                    {
                        foreach (string s in news)
                        {
                            if (isfirst)
                            {
                                HtmlStr += "<tr>";
                                HtmlStr += "<td class='tdBorder centerText' rowspan='" + news.Length + "'>" + dr[1].ToString() + "</td>";
                                HtmlStr += "<td class='tdBorder'>Mr" + s + "</td>";

                                HtmlStr += "</tr>";
                                isfirst = false;
                            }
                            else
                            {
                                HtmlStr += "<tr>";

                                HtmlStr += "<td class='tdBorder'>Mr" + s + "</td>";

                                HtmlStr += "</tr>";
                            }
                        }
                    }
                }
            }
            ViewBag.CommitiesOfBoard = HtmlStr;
            HtmlStr = String.Empty;

            return View();
        }
        public ActionResult CSR()
        {
            para1.ParameterName = "DataFor";
            para1.Value = "CSR Out reach";
            ViewBag.Type = "CSR";
            paralist.Add(para1);
            DataSet ds = db.ExecuteReaderds(SpName, paralist);

            HtmlStr = String.Empty;
            foreach (DataRow dr in ds.Tables[0].Rows)
            {


                bool isMatch = false;
                bool isDone1 = false;
                bool isDone2 = false;
                bool isDone3 = false;

                bool isDone4 = false;
                int rowSpan1 = 1;
                int rowSpan2 = 1;
                int rowSpan3 = 1;
                int rowSpan4 = 1;
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {

                    if (isMatch)
                    {
                        if (dr1[0].ToString() != "--")
                            isDone1 = true;
                        if (dr1[1].ToString() != "--")
                            isDone2 = true;
                        if (dr1[2].ToString() != "--")
                            isDone3 = true;
                        if (dr1[3].ToString() != "--")
                            isDone4 = true;


                        if (!isDone1)
                            rowSpan1++;
                        if (!isDone2)
                            rowSpan2++;
                        if (!isDone3)
                            rowSpan3++;
                        if (!isDone4)
                            rowSpan4++;


                    }
                    if (dr[0].ToString() == dr1[0].ToString() && dr[1].ToString() == dr1[1].ToString() && dr[2].ToString() == dr1[2].ToString() && dr[3].ToString() == dr1[3].ToString())
                    {
                        isMatch = true;
                    }


                }

                if (dr[0].ToString() != "" || dr[1].ToString() != "" || dr[2].ToString() != "" || dr[3].ToString() != "")
                {
                    string css = String.Empty;

                    HtmlStr += "<tr class='" + css + "'>";
                    if (dr[0].ToString() != "--")
                        HtmlStr += "<td class='tdBorder centerText' rowspan='" + rowSpan1 + "'>" + dr[0].ToString() + "</td>";
                    if (dr[1].ToString() != "--")
                        HtmlStr += "<td class='tdBorder'rowspan='" + rowSpan2 + "'>" + dr[1].ToString() + "</td>";
                    if (dr[2].ToString() != "--")
                        HtmlStr += "<td class='tdBorder rightText'rowspan='" + rowSpan3 + "'>" + dr[2].ToString() + "</td>";
                    if (dr[3].ToString() != "--")
                        HtmlStr += "<td class='tdBorder rightText'rowspan='" + rowSpan4 + "'>" + dr[3].ToString() + "</td>";
                    HtmlStr += "</tr>";
                }
            }

            ViewBag.CSRData = HtmlStr;

            HtmlStr = String.Empty;

            return View();
        }

        public ActionResult DownloadKeyFact()
        {
            KeyFactDAL objdal = new KeyFactDAL();
            string FileName = "Key Fact-" + DateTime.Now.ToString("dd-MMM-yyyy") + ".xls";
            MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(objdal.GetKeyFactExcel(0)));
            return File(stream.ToArray(), "application/vnd.ms-excel", FileName);
        }
    }
}