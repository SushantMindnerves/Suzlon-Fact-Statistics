using CheatSheet.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace CheatSheet.DAL
{
    public class KeyFactDAL
    {
        DBConnection conn = null;
        public KeyFactDAL()
        {
            conn = new DBConnection();
        }

        public List<ClsCommon> GetFinancialYears()
        {
            List<ClsCommon> lstFY = new List<ClsCommon>();
            DataTable dt = conn.ExecuteReader("Usp_Get_CS_FinancialYear");
            if (dt.Rows.Count > 0)
            {
                foreach(DataRow dr in dt.Rows)
                {
                    ClsCommon obj = new ClsCommon();
                    obj.Id = Convert.ToInt32(dr["Id"].ToString());
                    obj.Name = dr["FYear"].ToString();
                    lstFY.Add(obj);
                }
            }
            return lstFY;
        }

        public List<ClsCommon> GetEnergyEquivalent()
        {
            List<ClsCommon> lstEqui = new List<ClsCommon>();
            DataTable dt = conn.ExecuteReader("Usp_Get_CS_EnergyEquivalentTo");
            if (dt.Rows.Count > 0)
            {
                foreach(DataRow dr in dt.Rows)
                {
                    ClsCommon obj = new ClsCommon();
                    obj.Id = Convert.ToInt32(dr["Id"].ToString());
                    obj.Name = dr["EquivalentTo"].ToString();
                    lstEqui.Add(obj);
                }
            }
            return lstEqui;
        }
        public KeyFact GetQuaterFact(string FinacialYear, string Quater)
        {
            KeyFact objFact = new KeyFact();
            List<SqlParameter> lstParam = new List<SqlParameter>()
            {
                new SqlParameter { ParameterName = "@FactId", SqlDbType=SqlDbType.Int, Value=0 },
                new SqlParameter { ParameterName = "@FinacialYear", SqlDbType=SqlDbType.NVarChar, Value= FinacialYear },
                new SqlParameter { ParameterName = "@Quarter", SqlDbType = SqlDbType.NVarChar, Value = Quater}
            };
            DataTable dt = conn.ExecuteReader("Usp_Get_CS_KeyFacts", lstParam);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                objFact.TotalMw = string.IsNullOrEmpty(dr["TotalMw"].ToString()) ? (decimal?)null : Convert.ToDecimal(dr["TotalMw"].ToString());
                objFact.WTGNo = string.IsNullOrEmpty(dr["WTGNo"].ToString()) ? (decimal?)null : Convert.ToDecimal(dr["WTGNo"].ToString());
                objFact.InstalledPresence = string.IsNullOrEmpty(dr["InstalledPresence"].ToString()) ? (int?)null : Convert.ToInt32(dr["InstalledPresence"].ToString());
                objFact.ContriesPresence = string.IsNullOrEmpty(dr["ContriesPresence"].ToString()) ? (int?)null : Convert.ToInt32(dr["ContriesPresence"].ToString());
                objFact.CsAsia = string.IsNullOrEmpty(dr["CsAsia"].ToString()) ? (decimal?)null : Convert.ToDecimal(dr["CsAsia"].ToString());
                objFact.CsNorthAmerica = string.IsNullOrEmpty(dr["CsNorthAmerica"].ToString()) ? (decimal?)null : Convert.ToDecimal(dr["CsNorthAmerica"].ToString());
                objFact.CsSouthAmerica = string.IsNullOrEmpty(dr["CsSouthAmerica"].ToString()) ? (decimal?)null : Convert.ToDecimal(dr["CsSouthAmerica"].ToString());
                objFact.CsAustralia = string.IsNullOrEmpty(dr["CsAustralia"].ToString()) ? (decimal?)null : Convert.ToDecimal(dr["CsAustralia"].ToString());
                objFact.CsEurope = string.IsNullOrEmpty(dr["CsEurope"].ToString()) ? (decimal?)null : Convert.ToDecimal(dr["CsEurope"].ToString());
                objFact.CsAfrica = string.IsNullOrEmpty(dr["CsAfrica"].ToString()) ? (decimal?)null : Convert.ToDecimal(dr["CsAfrica"].ToString());
                objFact.InstalledCapcacity = string.IsNullOrEmpty(dr["InstalledCapcacity"].ToString()) ? (decimal?)null : Convert.ToDecimal(dr["InstalledCapcacity"].ToString());
                objFact.TotalTurbineInd = string.IsNullOrEmpty(dr["TotalTurbineInd"].ToString()) ? (int?)null : Convert.ToInt32(dr["TotalTurbineInd"].ToString());
                objFact.CountryWiseInstallCap = string.IsNullOrEmpty(dr["CountryWiseInstallCap"].ToString()) ? (int?)null : Convert.ToInt32(dr["CountryWiseInstallCap"].ToString());
                objFact.IndStateWiseInstallCap = string.IsNullOrEmpty(dr["IndStateWiseInstallCap"].ToString()) ? (int?)null : Convert.ToInt32(dr["IndStateWiseInstallCap"].ToString());
                objFact.AverageTurbineSize = string.IsNullOrEmpty(dr["AverageTurbineSize"].ToString()) ? (decimal?)null : Convert.ToDecimal(dr["AverageTurbineSize"].ToString());
                objFact.PSSmallWtg = string.IsNullOrEmpty(dr["PSSmallWtg"].ToString()) ? (decimal?)null : Convert.ToDecimal(dr["PSSmallWtg"].ToString());
                objFact.PSMegawatt = string.IsNullOrEmpty(dr["PSMegawatt"].ToString()) ? (decimal?)null : Convert.ToDecimal(dr["PSMegawatt"].ToString());
                objFact.PSMainStream = string.IsNullOrEmpty(dr["PSMainStream"].ToString()) ? (decimal?)null : Convert.ToDecimal(dr["PSMainStream"].ToString());
                objFact.GlobalHeadCount = string.IsNullOrEmpty(dr["GlobalHeadCount"].ToString()) ? (int?)null : Convert.ToInt32(dr["GlobalHeadCount"].ToString());
                objFact.ExitManufactureFac = string.IsNullOrEmpty(dr["ExitManufactureFac"].ToString()) ? (int?)null : Convert.ToInt32(dr["ExitManufactureFac"].ToString());
                objFact.ResearchDevelope = dr["ResearchDevelope"].ToString();
                objFact.CustomerGlob = string.IsNullOrEmpty(dr["CustomerGlob"].ToString()) ? (int?)null : Convert.ToInt32(dr["CustomerGlob"].ToString());
                objFact.OrderBookPosition = string.IsNullOrEmpty(dr["OrderBookPosition"].ToString()) ? (decimal?)null : Convert.ToDecimal(dr["OrderBookPosition"].ToString());
                objFact.CentralAuction = string.IsNullOrEmpty(dr["CentralAuction"].ToString()) ? (decimal?)null : Convert.ToDecimal(dr["CentralAuction"].ToString());
                objFact.StateAuction = string.IsNullOrEmpty(dr["StateAuction"].ToString()) ? (decimal?)null : Convert.ToDecimal(dr["StateAuction"].ToString());
                objFact.CapativeOrRetail = string.IsNullOrEmpty(dr["CapativeOrRetail"].ToString()) ? (decimal?)null : Convert.ToDecimal(dr["CapativeOrRetail"].ToString());
                objFact.ValOrderBook = string.IsNullOrEmpty(dr["ValOrderBook"].ToString()) ? (decimal?)null : Convert.ToDecimal(dr["ValOrderBook"].ToString());
                objFact.TotalMWSerivePortfolio = string.IsNullOrEmpty(dr["TotalMWSerivePortfolio"].ToString()) ? (decimal?)null : Convert.ToDecimal(dr["TotalMWSerivePortfolio"].ToString());
                objFact.TurbineServicePortfolio = string.IsNullOrEmpty(dr["TurbineServicePortfolio"].ToString()) ? (decimal?)null : Convert.ToDecimal(dr["TurbineServicePortfolio"].ToString());
                objFact.AvgMachineAvailable = string.IsNullOrEmpty(dr["AvgMachineAvailable"].ToString()) ? (decimal?)null : Convert.ToDecimal(dr["AvgMachineAvailable"].ToString());
                objFact.EquivalentTo = string.IsNullOrEmpty(dr["EquivalentTo"].ToString()) ? (int?)null : Convert.ToInt32(dr["EquivalentTo"].ToString());
                objFact.IndianEmployee = string.IsNullOrEmpty(dr["IndEmployee"].ToString()) ? (int?)null : Convert.ToInt32(dr["IndEmployee"].ToString());
                objFact.Overseas = string.IsNullOrEmpty(dr["Overseas"].ToString()) ? (int?)null : Convert.ToInt32(dr["Overseas"].ToString());
                objFact.WindBussuness = string.IsNullOrEmpty(dr["WindBussiness"].ToString()) ? (int?)null : Convert.ToInt32(dr["WindBussiness"].ToString());
                objFact.SEForge = string.IsNullOrEmpty(dr["SEForge"].ToString()) ? (int?)null : Convert.ToInt32(dr["SEForge"].ToString());
                objFact.IndWTG = string.IsNullOrEmpty(dr["IndWtg"].ToString()) ? (int?)null : Convert.ToInt32(dr["IndWtg"].ToString());
                objFact.IndMW = string.IsNullOrEmpty(dr["IndMw"].ToString()) ? (int?)null : Convert.ToInt32(dr["IndMw"].ToString());
                objFact.SLWTG = string.IsNullOrEmpty(dr["SLWtg"].ToString()) ? (int?)null : Convert.ToInt32(dr["SLWtg"].ToString());
                objFact.SLMW = string.IsNullOrEmpty(dr["SLMw"].ToString()) ? (int?)null : Convert.ToInt32(dr["SLMw"].ToString());
                objFact.AusWTG = string.IsNullOrEmpty(dr["AusWtg"].ToString()) ? (int?)null : Convert.ToInt32(dr["AusWtg"].ToString());
                objFact.AusMW = string.IsNullOrEmpty(dr["AusMw"].ToString()) ? (int?)null : Convert.ToInt32(dr["AusMw"].ToString());
                objFact.SAWTG = string.IsNullOrEmpty(dr["SAWtg"].ToString()) ? (int?)null : Convert.ToInt32(dr["SAWtg"].ToString());
                objFact.SAMW = string.IsNullOrEmpty(dr["SAMw"].ToString()) ? (int?)null : Convert.ToInt32(dr["SAMw"].ToString());
                objFact.PtgWTG = string.IsNullOrEmpty(dr["PtgWtg"].ToString()) ? (int?)null : Convert.ToInt32(dr["PtgWtg"].ToString());
                objFact.ptgMW = string.IsNullOrEmpty(dr["PtgMw"].ToString()) ? (int?)null : Convert.ToInt32(dr["PtgMw"].ToString());
                objFact.RomWTG = string.IsNullOrEmpty(dr["RomWtg"].ToString()) ? (int?)null : Convert.ToInt32(dr["RomWtg"].ToString());
                objFact.RomMW = string.IsNullOrEmpty(dr["RomMw"].ToString()) ? (int?)null : Convert.ToInt32(dr["RomMw"].ToString());
                objFact.SpainWTG = string.IsNullOrEmpty(dr["SpainWtg"].ToString()) ? (int?)null : Convert.ToInt32(dr["SpainWtg"].ToString());
                objFact.SpainMW = string.IsNullOrEmpty(dr["SpainMw"].ToString()) ? (int?)null : Convert.ToInt32(dr["SpainMw"].ToString());
                objFact.TurkWTG = string.IsNullOrEmpty(dr["TurkeyWtg"].ToString()) ? (int?)null : Convert.ToInt32(dr["TurkeyWtg"].ToString());
                objFact.TurkMW = string.IsNullOrEmpty(dr["TurkeyMw"].ToString()) ? (int?)null : Convert.ToInt32(dr["TurkeyMw"].ToString());
                objFact.NicaWTG = string.IsNullOrEmpty(dr["NicarWtg"].ToString()) ? (int?)null : Convert.ToInt32(dr["NicarWtg"].ToString());
                objFact.NicarMW = string.IsNullOrEmpty(dr["NicarMw"].ToString()) ? (int?)null : Convert.ToInt32(dr["NicarMw"].ToString());
                objFact.FactId = Convert.ToInt64(dr["FactId"].ToString());
                objFact.EqvtToTree = dr["EqvtToTree"].ToString();
                objFact.EqvtToCars = dr["EqvtToCars"].ToString();
                objFact.EqvtToHousehold = dr["EqvtToHousehold"].ToString();
                objFact.EqvtToCoal = dr["EqvtToCoal"].ToString();
                objFact.EqvtToCo = dr["EqvtToCo"].ToString();
                objFact.FinacialYear = dr["FinacialYear"].ToString();
                objFact.Quarters = dr["Quarters"].ToString();
            }
            return objFact;
        }
        
        public int SubmitKeyFact(KeyFact _fac)
        {
            int res = 0;
            SqlConnection con = conn.GetConnection();
            con.Open();
            SqlTransaction sqlTrans = con.BeginTransaction();
            try
            {
                List<SqlParameter> lstparam = new List<SqlParameter>()
                    {
                        new SqlParameter() {ParameterName = "@FactId", SqlDbType =SqlDbType.BigInt, Value= _fac.FactId },
                        new SqlParameter() {ParameterName = "@FinacialYear", SqlDbType =SqlDbType.NVarChar, Value= _fac.FinacialYear },
                        new SqlParameter() {ParameterName = "@Quarter", SqlDbType = SqlDbType.NVarChar, Value= _fac.Quarters },
                        new SqlParameter() {ParameterName = "@TotalMw", SqlDbType = SqlDbType.Decimal , Value= _fac.TotalMw },
                        new SqlParameter() {ParameterName = "@WTGNo", SqlDbType =SqlDbType.Decimal, Value = _fac.WTGNo },
                        new SqlParameter() {ParameterName = "@InstalledPresence", SqlDbType = SqlDbType.Int, Value = _fac.InstalledPresence },
                        new SqlParameter() {ParameterName= "@ContriesPresence", SqlDbType= SqlDbType.Int, Value = _fac.ContriesPresence },
                        new SqlParameter() {ParameterName= "@CsAsia", SqlDbType= SqlDbType.Decimal, Value = _fac.CsAsia },
                        new SqlParameter() {ParameterName= "@CsNorthAmerica", SqlDbType= SqlDbType.Decimal, Value = _fac.CsNorthAmerica },
                        new SqlParameter() {ParameterName= "@CsSouthAmerica", SqlDbType= SqlDbType.Decimal, Value = _fac.CsSouthAmerica },
                        new SqlParameter() {ParameterName= "@CsAustralia", SqlDbType= SqlDbType.Decimal, Value = _fac.CsAustralia },
                        new SqlParameter() {ParameterName= "@CsEurope", SqlDbType= SqlDbType.Decimal, Value = _fac.CsEurope },
                        new SqlParameter() {ParameterName= "@CsAfrica", SqlDbType= SqlDbType.Decimal, Value = _fac.CsAfrica },
                        new SqlParameter() {ParameterName= "@InstalledCapcacity", SqlDbType= SqlDbType.Decimal, Value = _fac.InstalledCapcacity },
                        new SqlParameter() {ParameterName= "@TotalTurbineInd", SqlDbType= SqlDbType.Int, Value = _fac.TotalTurbineInd },
                        new SqlParameter() {ParameterName= "@CountryWiseInstallCap", SqlDbType= SqlDbType.Int, Value = _fac.CountryWiseInstallCap },
                        new SqlParameter() {ParameterName= "@IndStateWiseInstallCap", SqlDbType= SqlDbType.Int, Value = _fac.IndStateWiseInstallCap },
                        new SqlParameter() {ParameterName= "@AverageTurbineSize", SqlDbType= SqlDbType.Decimal, Value = _fac.AverageTurbineSize },
                        new SqlParameter() {ParameterName= "@PSSmallWtg", SqlDbType= SqlDbType.Decimal, Value = _fac.PSSmallWtg },
                        new SqlParameter() {ParameterName= "@PSMegawatt", SqlDbType= SqlDbType.Decimal, Value = _fac.PSMegawatt },
                        new SqlParameter() {ParameterName= "@PSMainStream", SqlDbType= SqlDbType.Decimal, Value = _fac.PSMainStream },
                        new SqlParameter() {ParameterName= "@GlobalHeadCount", SqlDbType= SqlDbType.Int, Value = _fac.GlobalHeadCount },
                        new SqlParameter() {ParameterName= "@ExitManufactureFac", SqlDbType= SqlDbType.Int, Value = _fac.ExitManufactureFac },
                        new SqlParameter() {ParameterName= "@ResearchDevelope", SqlDbType= SqlDbType.NVarChar, Value = _fac.ResearchDevelope },
                        new SqlParameter() {ParameterName= "@CustomerGlob", SqlDbType= SqlDbType.Int, Value = _fac.CustomerGlob },
                        new SqlParameter() {ParameterName= "@OrderBookPosition", SqlDbType= SqlDbType.Decimal, Value = _fac.OrderBookPosition },
                        new SqlParameter() {ParameterName= "@CentralAuction", SqlDbType= SqlDbType.Decimal, Value = _fac.CentralAuction },
                        new SqlParameter() {ParameterName= "@StateAuction", SqlDbType= SqlDbType.Decimal, Value = _fac.StateAuction },
                        new SqlParameter() {ParameterName= "@CapativeOrRetail", SqlDbType= SqlDbType.Decimal, Value = _fac.CapativeOrRetail },
                        new SqlParameter() {ParameterName= "@ValOrderBook", SqlDbType= SqlDbType.Decimal, Value = _fac.ValOrderBook },
                        new SqlParameter() {ParameterName= "@TotalMWSerivePortfolio", SqlDbType= SqlDbType.Decimal, Value = _fac.TotalMWSerivePortfolio },
                        new SqlParameter() {ParameterName= "@TurbineServicePortfolio", SqlDbType= SqlDbType.Decimal, Value = _fac.TurbineServicePortfolio },
                        new SqlParameter() {ParameterName= "@AvgMachineAvailable", SqlDbType= SqlDbType.Decimal, Value = _fac.AvgMachineAvailable },
                        new SqlParameter() {ParameterName= "@EquivalentTo", SqlDbType= SqlDbType.Int, Value = _fac.EquivalentTo },
                        new SqlParameter() {ParameterName= "@IndEmployee", SqlDbType= SqlDbType.Int, Value = _fac.IndianEmployee },
                        new SqlParameter() {ParameterName= "@Overseas", SqlDbType= SqlDbType.Int, Value = _fac.Overseas },
                        new SqlParameter() {ParameterName= "@WindBussness", SqlDbType= SqlDbType.Int, Value = _fac.WindBussuness },
                        new SqlParameter() {ParameterName= "@SEForge", SqlDbType= SqlDbType.Int, Value = _fac.SEForge },
                        new SqlParameter() {ParameterName= "@IndWtg", SqlDbType= SqlDbType.Int, Value = _fac.IndWTG },
                        new SqlParameter() {ParameterName= "@IndMW", SqlDbType= SqlDbType.Int, Value = _fac.IndMW },
                        new SqlParameter() {ParameterName= "@AusWtg", SqlDbType= SqlDbType.Int, Value = _fac.AusWTG },
                        new SqlParameter() {ParameterName= "@AusMw", SqlDbType= SqlDbType.Int, Value = _fac.AusMW },
                        new SqlParameter() {ParameterName= "@SlWtg", SqlDbType= SqlDbType.Int, Value = _fac.SLWTG },
                        new SqlParameter() {ParameterName= "@SlMw", SqlDbType= SqlDbType.Int, Value = _fac.SLMW },
                        new SqlParameter() {ParameterName= "@SAWtg", SqlDbType= SqlDbType.Int, Value = _fac.SAWTG },
                        new SqlParameter() {ParameterName= "@SAMw", SqlDbType= SqlDbType.Int, Value = _fac.SAMW },
                        new SqlParameter() {ParameterName= "@PtgWtg", SqlDbType= SqlDbType.Int, Value = _fac.PtgWTG },
                        new SqlParameter() {ParameterName= "@PtgMw", SqlDbType= SqlDbType.Int, Value = _fac.ptgMW },
                        new SqlParameter() {ParameterName= "@RomWtg", SqlDbType= SqlDbType.Int, Value = _fac.RomWTG },
                        new SqlParameter() {ParameterName= "@RomMw", SqlDbType= SqlDbType.Int, Value = _fac.RomMW },
                        new SqlParameter() {ParameterName= "@SpainWtg", SqlDbType= SqlDbType.Int, Value = _fac.SpainWTG },
                        new SqlParameter() {ParameterName= "@SpainMw", SqlDbType= SqlDbType.Int, Value = _fac.SpainMW },
                        new SqlParameter() {ParameterName= "@TurkeyWtg", SqlDbType= SqlDbType.Int, Value = _fac.TurkWTG },
                        new SqlParameter() {ParameterName= "@TurkeyMw", SqlDbType= SqlDbType.Int, Value = _fac.TurkWTG },
                        new SqlParameter() {ParameterName= "@NicorWtg", SqlDbType= SqlDbType.Int, Value = _fac.NicaWTG },
                        new SqlParameter() {ParameterName= "@NicorMw", SqlDbType= SqlDbType.Int, Value = _fac.NicarMW },
                        new SqlParameter() {ParameterName= "@EqvtToTree", SqlDbType= SqlDbType.NVarChar, Value = _fac.EqvtToTree },
                        new SqlParameter() {ParameterName= "@EqvtToCars", SqlDbType= SqlDbType.NVarChar, Value = _fac.EqvtToCars },
                        new SqlParameter() {ParameterName= "@EqvtToHousehold", SqlDbType= SqlDbType.NVarChar, Value = _fac.EqvtToHousehold },
                        new SqlParameter() {ParameterName= "@EqvtToCoal", SqlDbType= SqlDbType.NVarChar, Value = _fac.EqvtToCoal },
                        new SqlParameter() {ParameterName= "@EqvtToCo", SqlDbType= SqlDbType.NVarChar, Value = _fac.EqvtToCo },
                        new SqlParameter() {ParameterName= "@ActionBy", SqlDbType= SqlDbType.NVarChar, Value = _fac.ActionBy }
                    };
                _fac.FactId = conn.ExecuteScalar(con, sqlTrans, "Usp_InsUpd_CS_KeyFacts", lstparam);
                sqlTrans.Commit();
            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
                throw ex;
            }
            finally
            {
                con.Close();
            }
            return res;
        }

        public int uploadDoc(UploadModal _upload)
        {
            int res = 0;
            UserModel usr = (UserModel)HttpContext.Current.Session["__userDetails"];
            List<SqlParameter> param = new List<SqlParameter>()
            {
                new SqlParameter() { ParameterName="@FY", SqlDbType=SqlDbType.NVarChar, Value=_upload.FinancialYear },
                new SqlParameter() { ParameterName="@Quarter", SqlDbType=SqlDbType.NVarChar, Value=_upload.Quarter },
                new SqlParameter() { ParameterName="@DocName", SqlDbType=SqlDbType.NVarChar, Value=_upload.FileName },
                new SqlParameter() { ParameterName="@ActionBy", SqlDbType=SqlDbType.NVarChar, Value=usr.DomainID }
            };
            res = conn.ExecuteNonQuery("Usp_Ins_Cs_UploadDocuments", param);
            return res;
        }
        public List<UploadModal> GetUploadDocuments(UploadModal _upload)
        {
            List<UploadModal> lstDocs = new List<UploadModal>();
            UserModel usr = (UserModel)HttpContext.Current.Session["__userDetails"];
            List<SqlParameter> lstParam = new List<SqlParameter>()
            {
                new SqlParameter { ParameterName = "@FY", SqlDbType=SqlDbType.NVarChar, Value = _upload.FinancialYear },
                new SqlParameter { ParameterName = "@Quarter", SqlDbType = SqlDbType.NVarChar, Value = _upload.Quarter },
                new SqlParameter { ParameterName = "@DomainId", SqlDbType=SqlDbType.NVarChar, Value = usr.DomainID }
            };
            DataTable dt = conn.ExecuteReader("Usp_Get_Cs_UploadDocuments", lstParam);
            if (dt.Rows.Count > 0)
            {
                foreach(DataRow dr in dt.Rows)
                {
                    UploadModal doc = new UploadModal();
                    doc.DocId = Convert.ToInt64(dr["DocId"]);
                    doc.FinancialYear = dr["FY"].ToString();
                    doc.Quarter = dr["Quarter"].ToString();
                    doc.FileName = dr["DocName"].ToString();
                    doc.CreatedOn = Convert.ToDateTime(dr["CreatedOn"]);
                    doc.CreatedBy = dr["CreatedBy"].ToString();
                    lstDocs.Add(doc);
                }
            }
            return lstDocs;
        }

        public DataTable GetKeyFactInfo(long keyFactId)
        {
            KeyFact objFact = new KeyFact();
            List<SqlParameter> lstParam = new List<SqlParameter>()
            {
                new SqlParameter { ParameterName = "@FactId", SqlDbType=SqlDbType.Int, Value= keyFactId },
                new SqlParameter { ParameterName = "@FinacialYear", SqlDbType=SqlDbType.NVarChar, Value= DBNull.Value },
                new SqlParameter { ParameterName = "@Quarter", SqlDbType = SqlDbType.NVarChar, Value = DBNull.Value }
            };
            return conn.ExecuteReader("Usp_Get_CS_KeyFacts", lstParam);
        }

        public string GetKeyFactExcel(long keyFactId = 0)
        {
            DataTable dt = this.GetKeyFactInfo(keyFactId);

            string result = "";
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                string lastUpdate = string.IsNullOrEmpty(dr["ModifiedOn"].ToString()) ? "" : Convert.ToDateTime(dr["ModifiedOn"]).ToString("dd-MMM-yyyy");
                result += "<table border='1' borderColor='#aaaaaa' cellSpacing='0' cellPadding='0' width='100%' style='font-size:10.0pt; font-family:Calibri;'>";
                result += "<tr><td colspan='4' align='center' style='background-color:#C1F0F6;'>Suzlon Cheat Sheet<br/><span style='font-size:13.0pt;'><b>Key Fact</b></span><br/>Last Updated : " + lastUpdate + " </td></tr>";
                result += "<tr align='center'><td style='background-color:#00BEFE; color:#fff;'>Sr. no.</td><td style='background-color:#00BEFE; color:#fff;'>Perticular</td><td colspan='2' style='background-color:#00BEFE; color:#fff;'>Details</td></tr>";
                result += "<tr><td colspan='4' style='background-color:#FBF489; font-size:11.0pt;'>Suzlon Installed capacity and global presence</td></tr>";
                result += "<tr><td align='center'>1</td><td>Total MW installed (cumulative)</td><td colspan='2'>" + dr["TotalMw"].ToString() + " </td></tr>";
                result += "<tr><td align='center'>2</td><td>Total Nos. of WTG</td><td colspan='2'>" + dr["WTGNo"].ToString() + " </td></tr>";
                result += "<tr><td align='center'>3</td><td>Total No of Countries presence (installed presence)</td><td colspan='2'>" + dr["InstalledPresence"].ToString() + "</td></tr>";
                result += "<tr><td align='center'>4</td><td>Total No of Countries presence</td><td colspan='2'>" + dr["ContriesPresence"].ToString() + "</td></tr>";
                result += "<tr><td align='center'>5</td><td>Continental Spread</td><td colspan='2'>across six continents</td></tr>";
                result += "<tr><td align='center'></td><td>1.      Asia </td><td colspan='2'>" + dr["CsAsia"].ToString() + "</td></tr>";
                result += "<tr><td align='center'></td><td>2.      North America </td><td colspan='2'>" + dr["CsNorthAmerica"].ToString() + "</td></tr>";
                result += "<tr><td align='center'></td><td>3.      South America </td><td colspan='2'>" + dr["CsSouthAmerica"].ToString() + "</td></tr>";
                result += "<tr><td align='center'></td><td>4.      Australia </td><td colspan='2'> " + dr["CsAustralia"].ToString() + "</td></tr>";
                result += "<tr><td align='center'></td><td>5.      Europe </td><td colspan='2'>	" + dr["CsEurope"].ToString() + "</td></tr>";
                result += "<tr><td align='center'></td><td>6.      Africa </td><td colspan='2'>" + dr["CsAfrica"].ToString() + "</td></tr>";
                result += "<tr><td align='center'>6</td><td>Total installed capacity in India   </td><td colspan='2'> " + dr["InstalledCapcacity"].ToString() + "</td></tr>";
                result += "<tr><td align='center'>7</td><td>Total number of turbines installed in India </td><td colspan='2'>" + dr["TotalTurbineInd"].ToString() + " </td></tr>";
                result += "<tr><td align='center'>8</td><td> Average Turbine Size</td><td colspan='2'>" + dr["AverageTurbineSize"].ToString() + "</td></tr>";
                result += "<tr><td align='center'>9</td><td>Product Size (Range)</td><td colspan='2'>% of total MW installed</td></tr>";
                result += "<tr><td align='center'></td><td>Small WTGs < 750 kW </td><td colspan='2'>" + dr["PSSmallWtg"].ToString() + "</td></tr>";
                result += "<tr><td align='center'></td><td>Megawatt  < 750 – 1500 kW</td><td colspan='2'>" + dr["PSMegawatt"].ToString() + "</td></tr>";
                result += "<tr><td align='center'></td><td>Mainstream< 1501 – 2500 kW </td><td colspan='2'>" + dr["PSMainStream"].ToString() + "</td></tr>";
                result += "<tr><td colspan='4' style='background-color:#FBF489; font-size:11.0pt;'>Total no of employees</td></tr>";
                result += "<tr><td align='center'>10</td><td>Global Head Count for the group</td><td colspan='2'>" + dr["GlobalHeadCount"].ToString() + "</td></tr>";
                result += "<tr><td></td><td>India Employees</td><td colspan='2'>" + dr["IndEmployee"].ToString() + "</td></tr>";
                result += "<tr><td></td><td>1.      Wind Business</td><td colspan='2'>" + dr["WindBussiness"].ToString() + "</td></tr>";
                result += "<tr><td></td><td>2.      SEForge</td><td colspan='2'>" + dr["SEForge"].ToString() + "</td></tr>";
                result += "<tr><td></td><td>Overseas</td><td colspan='2'>" + dr["Overseas"].ToString() + "</td></tr>";
                result += "<tr><td colspan='4' style='background-color:#FBF489; font-size:11.0pt;'>Manufacturing and R&amd;D units</td></tr>";
                result += "<tr><td align='center'>11</td><td>Existing manufacturing facilities (Including SE Forge)</td><td colspan='2'>" + dr["ExitManufactureFac"].ToString() + "</td></tr>";
                result += "<tr><td align='center'>12</td><td>Research and Development</td><td colspan='2'>" + dr["ResearchDevelope"].ToString() + "</td></tr>";
                result += "<tr><td colspan='4' style='background-color:#FBF489; font-size:11.0pt;'>Suzlon OMS</td></tr>";
                result += "<tr><td align='center'>13</td><td>Total MW under service portfolio</td><td colspan='2'>" + dr["TotalMWSerivePortfolio"].ToString() + "</td></tr>";
                result += "<tr><td align='center'>14</td><td>Total no of turbine under service portfolio</td><td colspan='2'>" + dr["TurbineServicePortfolio"].ToString() + "</td></tr>";
                result += "<tr><td align='center'>15</td><td>Country wise service details</td><td align='center'>WTG</td><td align='center'>MW</td></tr>";
                result += "<tr><td align='center'></td><td>1.      India </td><td>" + dr["IndWtg"].ToString() + "</td><td>" + dr["IndMw"].ToString() + "</td></tr>";
                result += "<tr><td align='center'></td><td>2.      Sri Lanka </td><td>" + dr["SLWtg"].ToString() + "</td><td>" + dr["SLMw"].ToString() + "</td></tr>";
                result += "<tr><td align='center'></td><td>3.      Australia </td><td>" + dr["AusWtg"].ToString() + "</td><td>" + dr["AusMw"].ToString() + "</td></tr>";
                result += "<tr><td align='center'></td><td>4.      South Africa </td><td>" + dr["SAWtg"].ToString() + "</td><td>" + dr["SAMw"].ToString() + "</td></tr>";
                result += "<tr><td align='center'></td><td>5.      Portugal </td><td>" + dr["PtgWtg"].ToString() + "</td><td>" + dr["PtgMw"].ToString() + "</td></tr>";
                result += "<tr><td align='center'></td><td>6.      Romania </td><td>" + dr["RomWtg"].ToString() + "</td><td>" + dr["RomWtg"].ToString() + "</td></tr>";
                result += "<tr><td align='center'></td><td>7.      Spain </td><td>" + dr["SpainWtg"].ToString() + "</td><td>" + dr["SpainMw"].ToString() + "</td></tr>";
                result += "<tr><td align='center'></td><td>8.      Turkey </td><td>" + dr["TurkeyWtg"].ToString() + "</td><td>" + dr["TurkeyMw"].ToString() + "</td></tr>";
                result += "<tr><td align='center'></td><td>9.      Nicaragua </td><td>" + dr["NicarWtg"].ToString() + "</td><td>" + dr["NicarMw"].ToString() + "</td></tr>";
                result += "<tr><td align='center'>16</td><td>Avarage Machine availability</td><td align='center'></td><td align='center'>" + dr["AvgMachineAvailable"].ToString() + "</td></tr>";
                result += "<tr><td colspan='4' style='background-color:#FBF489; font-size:11.0pt;'>Order Book Position</td></tr>";
                result += "<tr><td align='center'>17</td><td>Order book position (MW)<br/>(SEFL and Service orders over and above this order book)</td><td align='center' colspan='2'>" + dr["OrderBookPosition"].ToString() + "</td></tr>";
                result += "<tr><td></td><td>Central Auctions</td><td align='center' colspan='2'>" + dr["CentralAuction"].ToString() + "</td></tr>";
                result += "<tr><td></td><td>State Auctions/PSU</td><td align='center' colspan='2'>" + dr["StateAuction"].ToString() + "</td></tr>";
                result += "<tr><td></td><td>Captive/Retail</td><td align='center' colspan='2'>" + dr["CapativeOrRetail"].ToString() + "</td></tr>";
                result += "<tr><td align='center'>18</td><td>Value of Order Book</td><td align='center' colspan='2'>" + dr["ValOrderBook"].ToString() + "</td></tr>";
                result += "<tr><td colspan='4' style='background-color:#FBF489; font-size:11.0pt;'>Global Customer</td></tr>";
                result += "<tr><td align='center'>19</td><td>Customers Globally (Including OMS)</td><td align='center' colspan='2'>" + dr["CustomerGlob"].ToString() + "</td></tr>";
                result += "<tr><td colspan='4' style='background-color:#FBF489; font-size:11.0pt;'>Green Facts</td></tr>";
                result += "<tr><td align='center'>20</td><td colspan='3'>Suzlon’s 18800+ MW wind energy installations are equivalent to:</td></tr>";
                result += "<tr><td align='center'></td><td>Trees absorbing CO2 per year</td><td colspan='2'>" + dr["EqvtToTree"].ToString() + "</td></tr>";
                result += "<tr><td align='center'></td><td>Cars taken off the road</td><td colspan='2'>" + dr["EqvtToCars"].ToString() + "</td></tr>";
                result += "<tr><td align='center'></td><td>Households powered</td><td colspan='2'>" + dr["EqvtToHousehold"].ToString() + "</td></tr>";
                result += "<tr><td align='center'></td><td>Tonnes of coal saved</td><td colspan='2'>" + dr["EqvtToCoal"].ToString() + "</td></tr>";
                result += "<tr><td align='center'></td><td>Tonnes of C02 emissions prevented</td><td colspan='2'>" + dr["EqvtToCo"].ToString() + "</td></tr>";

                result += "</table>";
            }
            return result;
        }

        public int uploadDocCS(UploadModal _upload)
        {
            int res = 0;
            UserModel usr = (UserModel)HttpContext.Current.Session["__userDetails"];
            List<SqlParameter> param = new List<SqlParameter>()
            {
                new SqlParameter() { ParameterName="@FY", SqlDbType=SqlDbType.NVarChar, Value=_upload.FinancialYear },
                new SqlParameter() { ParameterName="@Quarter", SqlDbType=SqlDbType.NVarChar, Value=_upload.Quarter },
                new SqlParameter() { ParameterName="@DocName", SqlDbType=SqlDbType.NVarChar, Value=_upload.FileName },
                new SqlParameter() { ParameterName="@ActionBy", SqlDbType=SqlDbType.NVarChar, Value=usr.DomainID }
            };
            res = conn.ExecuteNonQuery("Usp_Ins_Cs_UploadDocuments", param);
            return res;
        }
    }
}