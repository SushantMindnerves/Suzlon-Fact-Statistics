using CheatSheet.ActionFilters;
using CheatSheet.DAL;
using CheatSheet.Models;
using Excel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CheatSheet.Controllers
{
    [LoginActionFilter]
    public class UploadController : Controller
    {
        KeyFactDAL objFact = null;
        public UploadController()
        {
            objFact = new KeyFactDAL();
        }
        // GET: Upload
        public ActionResult Index()
        {
            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }
            UploadModal file = new UploadModal();
            ViewBag.FYears = objFact.GetFinancialYears();
            file.FinancialYear = Helper.CurrentFY;
            ViewBag.lstDocs = objFact.GetUploadDocuments(file);
            file.Quarter = Helper.CurrentQuater;
            return View(file);
        }
        private System.Data.DataTable Sync_Import_To_GridNew(string FilePath, string Extension)
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            try
            {
                var Stream = new FileStream(new FileInfo(FilePath).ToString(), FileMode.Open, FileAccess.Read);
                var ExcelReader = string.Equals(Extension, "xlsx")
                    ? ExcelReaderFactory.CreateOpenXmlReader(Stream)
                    : ExcelReaderFactory.CreateBinaryReader(Stream);
                //ExcelReader.IsFirstRowAsColumnNames = true;
                if (ExcelReader != null)
                {
                    var excelNew = ExcelReader.AsDataSet();
                    if (excelNew != null && excelNew.Tables.Count > 0 && excelNew.Tables[0] != null)
                    {
                        dt = excelNew.Tables[0];
                    }
                }
            }
            catch (Exception exp)
            {

                //lblMessage.Text = "Invalid File !";
            }
            return dt;
        }
        public ActionResult UploadDoc(UploadModal _upload)
        {
            UserModel uObj = (UserModel)Session["__userDetails"];
            ClsResponse objRes = new ClsResponse();
            string _FileName = String.Empty;
            KeyFactDAL objDAL = new KeyFactDAL();
            try
            {
                if (ModelState.IsValid)
                {
                    if (Request.Files.Count > 0)
                    {
                        HttpFileCollectionBase Mfiles = Request.Files;
                        HttpPostedFileBase upload = Mfiles[0]; ;
                        Stream stream = upload.InputStream;
                        _FileName = Path.GetFileName(upload.FileName);
                        

                        if(_upload.FactType== "Overview")
                        {
                            _upload.FileName = "Overview.pdf";
                        }
                        else if (_upload.FactType == "Suzlon Leadership")
                        {
                            _upload.FileName = "Leadership.pdf";
                        }
                        else if (_upload.FactType == "Installed Capacity")
                        {
                            _upload.FileName = "InstalledCapacity.pdf";
                        }
                        else if (_upload.FactType == "CSR Out reach")
                        {
                            _upload.FileName = "CSR.pdf";
                        }
                        else if (_upload.FactType == "Product and R&D")
                        {
                            _upload.FileName = "Product.pdf";
                        }
                        else if (_upload.FactType == "Manufacturing Locations")
                        {
                            _upload.FileName = "Manufacturing.pdf";
                        }
                        

                        //string currentPath = System.IO.Path.Combine(System.Web.Hosting.HostingEnvironment.ApplicationPhysicalPath, "HtmlExport_files");
                        string currentPath = ConfigurationManager.AppSettings["CSUploadDocument"].ToString(); 
                        string _path = Path.Combine(currentPath, _upload.FileName);

                        if (System.IO.File.Exists(_path))
                        {
                            upload.SaveAs(_path);
                        }


                        long res = objDAL.uploadDocCS(_upload);
                        if (res > 0)
                        {
                            objRes.IsSuccess = true;
                            objRes.Msg = "File Uploaded Sucessfully !!";
                        }
                        else
                        {
                            objRes.IsSuccess = false;
                            objRes.Msg = " Error Occured . please Try Again!";
                        }






                    }
                    else
                    {
                        objRes.IsWarn = true;
                        objRes.Msg = "File Not Found";
                    }
                }
                else
                {
                    objRes.IsWarn = true;
                    objRes.Msg = "modal is not valid";
                }
            }
            catch (Exception ex)
            {
                objRes.Msg = ex.Message;
                throw;
            }
            TempData["ResultMessage"] = objRes;
            return RedirectToAction("Index");
        }
        public ActionResult UploadDoc_Old(UploadModal _upload)
        {
            UserModel uObj = (UserModel)Session["__userDetails"];
            ClsResponse objRes = new ClsResponse();
            string SpName = String.Empty;
            DataTable MasterTable = new DataTable();
            DataTable SlaveTable = new DataTable();
            List<SqlParameter> paramss = new List<SqlParameter>();
            SqlParameter para1 = new SqlParameter();
            SqlParameter para2 = new SqlParameter();
            SqlParameter para3 = new SqlParameter();
            DBConnection db = new DBConnection();

            string SheetName = String.Empty;
            string Remarks = String.Empty;
            string LastUpdatedBy = String.Empty;
            string _FileName = String.Empty;


            MasterTable.Columns.AddRange(new DataColumn[10] { new DataColumn("Sheet"), new DataColumn("CreatedDate"), new DataColumn("CreatedBy") ,
                         new DataColumn("Version"), new DataColumn("IsActive"), new DataColumn("LastUpdated"),new DataColumn("FileName"),
                         new DataColumn("FinancialYear"), new DataColumn("Quarter"),new DataColumn("CreatedByName")});
            try
            {
                if (ModelState.IsValid)
                {
                    if (Request.Files.Count > 0)
                    {


                        HttpFileCollectionBase Mfiles = Request.Files;
                        HttpPostedFileBase upload = Mfiles[0]; ;
                        Stream stream = upload.InputStream;
                        _FileName = Path.GetFileName(upload.FileName);

                        string currentPath = System.IO.Path.Combine(System.Web.Hosting.HostingEnvironment.ApplicationPhysicalPath, "FileUpload");
                        string _path = Path.Combine(currentPath, _FileName);

                        if (!System.IO.File.Exists(_path))
                        {
                            upload.SaveAs(_path);
                        }
                        DataTable dt = Sync_Import_To_GridNew(_path, upload.FileName.ToString().Split('.')[upload.FileName.ToString().Split('.').Length - 1]);

                        bool IsLeaderShipFile = false;
                        bool IsManufacturingFile = false;
                        bool IsCSRFile = false;
                        bool IsRandDFile = false;
                        bool KeyAndFactsFile = false;
                        bool IsRemarks = false;
                        bool IsCommity = false;
                        bool IsStartRead = false;

                        bool IsBoardOfDirectors = false;
                        bool IsTopLeadership = false;
                        bool IsExceutive = false;


                        if (dt.TableName.Trim() == "Leadership Team")
                        {
                            IsLeaderShipFile = true;
                            SpName = "saveExcelData";
                            SlaveTable.Columns.AddRange(new DataColumn[5] { new DataColumn("ContentFor"), new DataColumn("Name"), new DataColumn("Possition") ,
                             new DataColumn("Commity"), new DataColumn("Remarks")});
                        }

                        if (dt.TableName.Trim() == "Manufacturing")
                        {
                            IsManufacturingFile = true;
                            SpName = "saveManufaturing";
                            SlaveTable.Columns.AddRange(new DataColumn[5] { new DataColumn("Location"), new DataColumn("Products"), new DataColumn("Year") ,
                             new DataColumn("Side"), new DataColumn("Remarks")});
                        }

                        if (dt.TableName.Trim() == "R&D and Products")
                        {
                            IsRandDFile = true;
                            SpName = "saveRandDProducts";
                            SlaveTable.Columns.AddRange(new DataColumn[4] { new DataColumn("Country"), new DataColumn("Unit"), new DataColumn("FocusArea"),
                             new DataColumn("Article")});
                        }

                        if (dt.TableName.Trim() == "Suzlon Key Facts")
                        {
                            KeyAndFactsFile = true;
                            SpName = "saveSuzlonKeyFacts";
                            SlaveTable.Columns.AddRange(new DataColumn[5] { new DataColumn("sno"), new DataColumn("particular"), new DataColumn("details") ,
                             new DataColumn("details2"), new DataColumn("dataUpdationBy")});
                        }


                        if (dt.TableName.Trim() == "CSR Out reach")
                        {
                            IsCSRFile = true;
                            SpName = "saveCSRReachOutData";
                            SlaveTable.Columns.AddRange(new DataColumn[4] { new DataColumn("sno"), new DataColumn("particular"), new DataColumn("csrResearch") ,
                             new DataColumn("figure")});
                        }

                        SheetName = dt.TableName.Trim();
                        bool IsFirst = true;
                        foreach (DataRow dr in dt.Rows)
                        {

                            bool IsSkip = false;
                            if (IsLeaderShipFile)
                            {
                                if (IsFirst)
                                {
                                    IsFirst = false;
                                    LastUpdatedBy = dr[4].ToString().Trim();
                                }

                                if (dr[0].ToString().Trim() == "Top Leadership")
                                {
                                    IsSkip = true;
                                    IsTopLeadership = true;
                                    IsExceutive = false;
                                    IsCommity = false;
                                    IsBoardOfDirectors = false;
                                }
                                if (dr[0].ToString().Trim() == "Board Of Directors")
                                {
                                    IsSkip = true;
                                    IsBoardOfDirectors = true;
                                    IsTopLeadership = false;
                                    IsExceutive = false;
                                    IsCommity = false;
                                }
                                if (dr[0].ToString().Trim() == "Executive Group:")
                                {
                                    IsSkip = true;
                                    IsExceutive = true;
                                    IsBoardOfDirectors = false;
                                    IsTopLeadership = false;
                                    IsCommity = false;
                                }
                                if (dr[3].ToString().Trim() == "Committees Of Board")
                                {
                                    IsSkip = true;
                                    IsStartRead = true;
                                }
                                if (dr[0].ToString().Trim() == "Remarks:")
                                {
                                    IsSkip = true;
                                    IsRemarks = true;
                                    IsStartRead = false;
                                }

                                if (IsTopLeadership && !IsSkip)
                                    if (dr[0].ToString() != "" || dr[1].ToString() != "")
                                        SlaveTable.Rows.Add("Top Leadership", dr[0].ToString(), dr[1].ToString(), "", "");

                                if (IsBoardOfDirectors && !IsSkip)
                                    if (dr[0].ToString() != "" || dr[1].ToString() != "")
                                        SlaveTable.Rows.Add("Board Of Directors", dr[0].ToString(), dr[1].ToString(), "", "");

                                if (IsExceutive && !IsSkip)
                                    if (dr[0].ToString() != "" || dr[1].ToString() != "")
                                        SlaveTable.Rows.Add("Executive Group:", dr[0].ToString(), dr[1].ToString(), "", "");
                                if (IsStartRead && !IsSkip)
                                    if (dr[3].ToString() != "" || dr[4].ToString() != "")
                                        SlaveTable.Rows.Add("Committees Of Board", dr[4].ToString(), "", dr[3].ToString(), "");
                                if (IsRemarks && !IsSkip)
                                    if (dr[0].ToString() != "")
                                        Remarks = dr[0].ToString();

                            }
                            //manufacturing

                            else if (IsManufacturingFile)
                            {
                                bool isrStart = false;
                                if (IsFirst)
                                {
                                    IsFirst = false;
                                    LastUpdatedBy = dr[5].ToString().Trim();
                                }


                                if (dr[0].ToString().Trim() == "Location" && dr[1].ToString().Trim() == "Year" && dr[2].ToString().Trim() == "Products")
                                {
                                    IsSkip = true;
                                    IsStartRead = true;
                                }
                                if (dr[4].ToString() == "Remarks:")
                                {
                                    isrStart = true;
                                    IsRemarks = true;

                                }

                                if (IsStartRead && !IsSkip)
                                {
                                    if (dr[0].ToString() != "" || dr[1].ToString() != "" || dr[2].ToString() != "")
                                        SlaveTable.Rows.Add(dr[0].ToString() != "" ? dr[0].ToString() : "--", dr[2].ToString() != "" ? dr[2].ToString() : "--", dr[1].ToString() != "" ? dr[1].ToString() : "--", "1", "");
                                    if (!IsRemarks)
                                    {
                                        if (dr[4].ToString() != "" || dr[5].ToString() != "" || dr[6].ToString() != "")
                                            SlaveTable.Rows.Add(dr[4].ToString() != "" ? dr[4].ToString() : "--", dr[6].ToString() != "" ? dr[6].ToString() : "--", dr[5].ToString() != "" ? dr[5].ToString() : "--", "2", "");
                                    }
                                }


                                if (IsRemarks && !isrStart)
                                    if (dr[4].ToString() != "")
                                        Remarks = dr[4].ToString();

                            }

                            //csr
                            else if (IsCSRFile)
                            {

                                if (IsFirst)
                                {
                                    IsFirst = false;
                                    LastUpdatedBy = dr[2].ToString().Trim();
                                }


                                if (dr[0].ToString().Trim() == "Sr. no." && dr[1].ToString().Trim() == "Particular")
                                {
                                    IsSkip = true;
                                    IsStartRead = true;
                                }
                                if (dr[0].ToString() == "Remarks:")
                                {

                                    IsRemarks = true;
                                    IsStartRead = false;
                                    IsSkip = true;

                                }

                                if (IsStartRead && !IsSkip)
                                {
                                    if (dr[0].ToString() != "" || dr[1].ToString() != "" || dr[2].ToString() != "" || dr[3].ToString() != "")
                                        SlaveTable.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString());

                                }


                                if (IsRemarks && !IsSkip)
                                    if (dr[0].ToString() != "")
                                        Remarks = dr[0].ToString();

                            }
                            //Suzjlon key Fact

                            else if (KeyAndFactsFile)
                            {

                                if (IsFirst)
                                {
                                    IsFirst = false;
                                    LastUpdatedBy = dr[3].ToString().Trim();
                                }


                                if (dr[0].ToString().Trim() == "Sr. no." && dr[1].ToString().Trim() == "Particular")
                                {
                                    IsSkip = true;
                                    IsStartRead = true;
                                }


                                if (IsStartRead && !IsSkip)
                                {
                                    if (dr[0].ToString() != "" || dr[1].ToString() != "" || dr[2].ToString() != "" || dr[4].ToString() != "")
                                        SlaveTable.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString());

                                }
                            }

                            //RnD

                            else if (IsRandDFile)
                            {
                                bool isReadArticle = false;
                                if (IsFirst)
                                {
                                    IsFirst = false;
                                    LastUpdatedBy = dr[3].ToString().Trim();
                                }

                                if (dr[0].ToString().Trim() == "Research and Development")
                                {
                                    isReadArticle = true;
                                }
                                if (dr[0].ToString().Trim() == "Country" && dr[1].ToString().Trim() == "Unit" && dr[2].ToString().Trim() == "Focus Area")
                                {
                                    IsSkip = true;
                                    IsStartRead = true;
                                }
                                if (isReadArticle)
                                {
                                    if (dr[3].ToString() != "")
                                        SlaveTable.Rows.Add("", "", "", dr[3].ToString());
                                    isReadArticle = false;

                                }

                                if (dr[0].ToString().Trim() == "Remarks:")
                                {
                                    IsRemarks = true;
                                    IsSkip = true;
                                    IsStartRead = false;
                                }

                                if (IsStartRead && !IsSkip)
                                {
                                    if (dr[0].ToString() != "" || dr[1].ToString() != "" || dr[2].ToString() != "")
                                        SlaveTable.Rows.Add(dr[0].ToString() != "" ? dr[0].ToString() : "--", dr[1].ToString() != "" ? dr[1].ToString() : "--", dr[2].ToString() != "" ? dr[2].ToString() : "--", "");

                                }
                                if (IsRemarks && !IsSkip)
                                {
                                    if (dr[0].ToString() != "")
                                    {
                                        Remarks = dr[0].ToString();
                                    }
                                }
                            }





                        }

                        DataView dv = SlaveTable.DefaultView;
                        if (IsLeaderShipFile)
                            dv.Sort = "ContentFor ASC";
                        if (IsManufacturingFile)
                            dv.Sort = "Side ASC";
                        SlaveTable = dv.ToTable();

                        MasterTable.Rows.Add(SheetName, DateTime.Now, uObj.DomainID, 1, true, LastUpdatedBy, _FileName, _upload.FinancialYear, _upload.Quarter, uObj.Name);

                        para1.ParameterName = "data";
                        para1.Value = MasterTable;

                        para2.ParameterName = "dataLine";
                        para2.Value = SlaveTable;

                        para3.ParameterName = "dataFor";
                        para3.Value = SheetName;

                        paramss.Add(para1);
                        paramss.Add(para2);
                        paramss.Add(para3);
                        //Save By procedure
                        try
                        {
                            db.ExecuteReader(SpName, paramss);
                            objRes.IsSuccess = true;
                            objRes.Msg = "File Upload Suceessfully!!";

                        }
                        catch (Exception ex)
                        {

                            objRes.Msg = ex.Message;
                        }

                    }
                    else
                    {
                        objRes.IsWarn = true;
                        objRes.Msg = "File Not Found";
                    }
                }
                else
                {
                    objRes.IsWarn = true;
                    objRes.Msg = "modal is not valid";
                }
            }
            catch (Exception ex)
            {
                objRes.Msg = ex.Message;
                throw;
            }
            TempData["ResultMessage"] = objRes;
            return RedirectToAction("Index");
        }

        public FileResult Download(string filename)
        {
            string filepath = ConfigurationManager.AppSettings["UploadDocumentPath"].ToString();
            string combinePath = Path.Combine(filepath, filename);
            var stream = new FileStream(combinePath, FileMode.Open);
            return File(stream, System.Net.Mime.MediaTypeNames.Application.Octet, filename);
        }
    }
}