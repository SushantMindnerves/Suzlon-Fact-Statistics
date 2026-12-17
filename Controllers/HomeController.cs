using System;
using System.Web.Mvc;
using System.IO;
using CheatSheet.ActionFilters;
using CheatSheet.DAL;
using CheatSheet.Models;
using System.Text;
using System.Data;

namespace CheatSheet.Controllers
{
    [LoginActionFilter]
    public class HomeController : Controller
    {
        KeyFactDAL objFact = null;
        // GET: Home
        public ActionResult index()
        {
            UserModel usr = (UserModel)HttpContext.Session["__userDetails"];
            if (usr.DeptId > 7)
                return RedirectToAction("Index", "Upload");
            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }
            KeyFact fact = new KeyFact();
            objFact = new KeyFactDAL();
            ViewBag.FYears = objFact.GetFinancialYears();
            ViewBag.lstEquivalent = objFact.GetEnergyEquivalent();
            string FinacialYear = Helper.CurrentFY;
            string Quarters = Helper.CurrentQuater;
            fact = objFact.GetQuaterFact(FinacialYear, Quarters);
            if (string.IsNullOrEmpty(fact.FinacialYear))
                fact.FinacialYear = FinacialYear;
            if (string.IsNullOrEmpty(fact.Quarters))
                fact.Quarters = Quarters;
            return View(fact);
        }

        [HttpPost]
        public ActionResult Create(KeyFact _fact)
        {
            ClsResponse objRes = new ClsResponse();
            if (ModelState.IsValid)
            {
                try
                {
                    UserModel usr = (UserModel)HttpContext.Session["__userDetails"];
                    _fact.ActionBy = usr.DomainID;
                    objFact = new KeyFactDAL();
                    objFact.SubmitKeyFact(_fact);
                    if (_fact.FactId > 0)
                    {
                        objRes.IsSuccess = true;
                        objRes.Msg = "Record Updated Successfully for the FY " + _fact.FinacialYear + " and quarter " + _fact.Quarters;
                    }
                    else
                        objRes.Msg = "Error during upload!!!";
                }
                catch (Exception ex) {
                    objRes.Msg = ex.Message;
                }
                TempData["ResultMessage"] = objRes;
            }
            return RedirectToAction("Index");
        }

        public JsonResult GetKeyFact(string FYear,string quarter)
        {
            objFact = new KeyFactDAL();
            var result = objFact.GetQuaterFact(FYear, quarter);
            return new JsonResult { Data = result, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }

        public FileResult DownloadKeyFact(KeyFact _fact)
        {
            KeyFactDAL objFact = new KeyFactDAL();
            long keyFactId = _fact.FactId ?? 0;
            string FileName = "Key Fact-" + _fact.FinacialYear + "_" + _fact.Quarters + ".xls";
            MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(objFact.GetKeyFactExcel(keyFactId)));
            return File(stream.ToArray(), "application/vnd.ms-excel", FileName);
        }

        //private string GetKeyFactExcel(long keyFactId=0)
        //{
        //    KeyFactDAL objFact = new KeyFactDAL();
        //    DataTable dt = objFact.GetKeyFactInfo(keyFactId);

        //    string result = "";
        //    if (dt.Rows.Count > 0)
        //    {
        //        DataRow dr = dt.Rows[0];
        //        string lastUpdate = string.IsNullOrEmpty(dr["ModifiedOn"].ToString()) ? "" : Convert.ToDateTime(dr["ModifiedOn"]).ToString("dd-MMM-yyyy");
        //        result += "<table border='1' borderColor='#aaaaaa' cellSpacing='0' cellPadding='0' width='100%' style='font-size:10.0pt; font-family:Calibri;'>";
        //        result += "<tr><td colspan='4' align='center' style='background-color:#C1F0F6;'>Suzlon Cheat Sheet<br/><span style='font-size:13.0pt;'><b>Key Fact</b></span><br/>Last Updated : " + lastUpdate +" </td></tr>";
        //        result += "<tr align='center'><td style='background-color:#00BEFE; color:#fff;'>Sr. no.</td><td style='background-color:#00BEFE; color:#fff;'>Perticular</td><td colspan='2' style='background-color:#00BEFE; color:#fff;'>Details</td></tr>";
        //        result += "<tr><td colspan='4' style='background-color:#FBF489; font-size:11.0pt;'>Suzlon Installed capacity and global presence</td></tr>";
        //        result += "<tr><td align='center'>1</td><td>Total MW installed (cumulative)</td><td colspan='2'>"+ dr["TotalMw"].ToString() +" </td></tr>";
        //        result += "<tr><td align='center'>2</td><td>Total Nos. of WTG</td><td colspan='2'>" + dr["WTGNo"].ToString() + " </td></tr>";
        //        result += "<tr><td align='center'>3</td><td>Total No of Countries presence (installed presence)</td><td colspan='2'>" + dr["InstalledPresence"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'>4</td><td>Total No of Countries presence</td><td colspan='2'>" + dr["ContriesPresence"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'>5</td><td>Continental Spread</td><td colspan='2'>across six continents</td></tr>";
        //        result += "<tr><td align='center'></td><td>1.      Asia </td><td colspan='2'>" + dr["CsAsia"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'></td><td>2.      North America </td><td colspan='2'>" + dr["CsNorthAmerica"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'></td><td>3.      South America </td><td colspan='2'>" + dr["CsSouthAmerica"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'></td><td>4.      Australia </td><td colspan='2'> "+ dr["CsAustralia"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'></td><td>5.      Europe </td><td colspan='2'>	"+ dr["CsEurope"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'></td><td>6.      Africa </td><td colspan='2'>"+ dr["CsAfrica"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'>6</td><td>Total installed capacity in India   </td><td colspan='2'> " + dr["InstalledCapcacity"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'>7</td><td>Total number of turbines installed in India </td><td colspan='2'>" + dr["TotalTurbineInd"].ToString() + " </td></tr>";
        //        result += "<tr><td align='center'>8</td><td> Average Turbine Size</td><td colspan='2'>" + dr["AverageTurbineSize"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'>9</td><td>Product Size (Range)</td><td colspan='2'>% of total MW installed</td></tr>";
        //        result += "<tr><td align='center'></td><td>Small WTGs < 750 kW </td><td colspan='2'>" + dr["PSSmallWtg"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'></td><td>Megawatt  < 750 – 1500 kW</td><td colspan='2'>" + dr["PSMegawatt"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'></td><td>Mainstream< 1501 – 2500 kW </td><td colspan='2'>" + dr["PSMainStream"].ToString() + "</td></tr>";
        //        result += "<tr><td colspan='4' style='background-color:#FBF489; font-size:11.0pt;'>Total no of employees</td></tr>";
        //        result += "<tr><td align='center'>10</td><td>Global Head Count for the group</td><td colspan='2'>" + dr["GlobalHeadCount"].ToString() + "</td></tr>";
        //        result += "<tr><td></td><td>India Employees</td><td colspan='2'>" + dr["IndEmployee"].ToString() + "</td></tr>";
        //        result += "<tr><td></td><td>1.      Wind Business</td><td colspan='2'>" + dr["WindBussiness"].ToString() + "</td></tr>";
        //        result += "<tr><td></td><td>2.      SEForge</td><td colspan='2'>" + dr["SEForge"].ToString() + "</td></tr>";
        //        result += "<tr><td></td><td>Overseas</td><td colspan='2'>" + dr["Overseas"].ToString() + "</td></tr>";
        //        result += "<tr><td colspan='4' style='background-color:#FBF489; font-size:11.0pt;'>Manufacturing and R&amd;D units</td></tr>";
        //        result += "<tr><td align='center'>11</td><td>Existing manufacturing facilities (Including SE Forge)</td><td colspan='2'>" + dr["ExitManufactureFac"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'>12</td><td>Research and Development</td><td colspan='2'>" + dr["ResearchDevelope"].ToString() + "</td></tr>";
        //        result += "<tr><td colspan='4' style='background-color:#FBF489; font-size:11.0pt;'>Suzlon OMS</td></tr>";
        //        result += "<tr><td align='center'>13</td><td>Total MW under service portfolio</td><td colspan='2'>" + dr["TotalMWSerivePortfolio"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'>14</td><td>Total no of turbine under service portfolio</td><td colspan='2'>" + dr["TurbineServicePortfolio"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'>15</td><td>Country wise service details</td><td align='center'>WTG</td><td align='center'>MW</td></tr>";
        //        result += "<tr><td align='center'></td><td>1.      India </td><td>" + dr["IndWtg"].ToString() + "</td><td>" + dr["IndMw"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'></td><td>2.      Sri Lanka </td><td>" + dr["SLWtg"].ToString() + "</td><td>" + dr["SLMw"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'></td><td>3.      Australia </td><td>" + dr["AusWtg"].ToString() + "</td><td>" + dr["AusMw"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'></td><td>4.      South Africa </td><td>" + dr["SAWtg"].ToString() + "</td><td>" + dr["SAMw"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'></td><td>5.      Portugal </td><td>" + dr["PtgWtg"].ToString() + "</td><td>" + dr["PtgMw"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'></td><td>6.      Romania </td><td>" + dr["RomWtg"].ToString() + "</td><td>" + dr["RomWtg"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'></td><td>7.      Spain </td><td>" + dr["SpainWtg"].ToString() + "</td><td>" + dr["SpainMw"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'></td><td>8.      Turkey </td><td>" + dr["TurkeyWtg"].ToString() + "</td><td>" + dr["TurkeyMw"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'></td><td>9.      Nicaragua </td><td>" + dr["NicarWtg"].ToString() + "</td><td>" + dr["NicarMw"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'>16</td><td>Avarage Machine availability</td><td align='center'></td><td align='center'>" + dr["AvgMachineAvailable"].ToString() + "</td></tr>";
        //        result += "<tr><td colspan='4' style='background-color:#FBF489; font-size:11.0pt;'>Order Book Position</td></tr>";
        //        result += "<tr><td align='center'>17</td><td>Order book position (MW)<br/>(SEFL and Service orders over and above this order book)</td><td align='center' colspan='2'>" + dr["OrderBookPosition"].ToString() + "</td></tr>";
        //        result += "<tr><td></td><td>Central Auctions</td><td align='center' colspan='2'>" + dr["CentralAuction"].ToString() + "</td></tr>";
        //        result += "<tr><td></td><td>State Auctions/PSU</td><td align='center' colspan='2'>" + dr["StateAuction"].ToString() + "</td></tr>";
        //        result += "<tr><td></td><td>Captive/Retail</td><td align='center' colspan='2'>" + dr["CapativeOrRetail"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'>18</td><td>Value of Order Book</td><td align='center' colspan='2'>" + dr["ValOrderBook"].ToString() + "</td></tr>";
        //        result += "<tr><td colspan='4' style='background-color:#FBF489; font-size:11.0pt;'>Global Customer</td></tr>";
        //        result += "<tr><td align='center'>19</td><td>Customers Globally (Including OMS)</td><td align='center' colspan='2'>" + dr["CustomerGlob"].ToString() + "</td></tr>";
        //        result += "<tr><td colspan='4' style='background-color:#FBF489; font-size:11.0pt;'>Green Facts</td></tr>";
        //        result += "<tr><td align='center'>20</td><td colspan='3'>Suzlon’s 18800+ MW wind energy installations are equivalent to:</td></tr>";
        //        result += "<tr><td align='center'></td><td>Trees absorbing CO2 per year</td><td colspan='2'>"+ dr["EqvtToTree"].ToString() +"</td></tr>";
        //        result += "<tr><td align='center'></td><td>Cars taken off the road</td><td colspan='2'>"+ dr["EqvtToCars"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'></td><td>Households powered</td><td colspan='2'>" + dr["EqvtToHousehold"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'></td><td>Tonnes of coal saved</td><td colspan='2'>" + dr["EqvtToCoal"].ToString() + "</td></tr>";
        //        result += "<tr><td align='center'></td><td>Tonnes of C02 emissions prevented</td><td colspan='2'>" + dr["EqvtToCo"].ToString() + "</td></tr>";

        //        result += "</table>";
        //    }
        //    return result;
        //}
    }
}