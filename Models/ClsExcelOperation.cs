using GemBox.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;

namespace CheatSheet.Models
{
    public class ClsExcelOperation
    {
        public void CrtHtmlFileForCurQuater(List<UploadModal> lst)
        {
            if (lst.Count > 0)
            {
                foreach (var item in lst)
                {
                    this.ConvertXlsxToHtml(item.FileName);
                }
            }
        }
        private void ConvertXlsxToHtml(string FileName)
        {
            string FilePath = ConfigurationManager.AppSettings["UploadDocumentPath"].ToString();
            SpreadsheetInfo.SetLicense("FREE-LIMITED-KEY");
            SpreadsheetInfo.FreeLimitReached += (sender, e) => e.FreeLimitReachedAction = FreeLimitReachedAction.Stop;
            string file = FilePath + FileName;
            var workbook = ExcelFile.Load(file);
            var worksheet = workbook.Worksheets[0];
            worksheet.PrintOptions.PrintHeadings = true;
            worksheet.PrintOptions.PrintGridlines = true;
            //worksheet.NamedRanges.SetPrintArea(worksheet.Cells.GetSubrange("A1", "J42"));
            var options = new HtmlSaveOptions()
            {
                HtmlType = HtmlType.Html,
                SelectionType = SelectionType.EntireFile
            };
            var OptFile = Path.Combine(HttpContext.Current.Server.MapPath("~/images/"), "HtmlExport.html");
            workbook.Save(OptFile, options);

            string oldcombinePath = Path.Combine(HttpContext.Current.Server.MapPath("~/images/HtmlExport_files/"), "sheet001.html");
            string newcombinePath = string.Empty;
            if (FileName.Contains("Installed Capacity"))
                newcombinePath = Path.Combine(HttpContext.Current.Server.MapPath("~/images/HtmlExport_files/"), "InstalledCapacity.html");
            else if (FileName.Contains("Manufacturing"))
                newcombinePath = Path.Combine(HttpContext.Current.Server.MapPath("~/images/HtmlExport_files/"), "Manufacturing.html");
            else if (FileName.Contains("CSR"))
                newcombinePath = Path.Combine(HttpContext.Current.Server.MapPath("~/images/HtmlExport_files/"), "CSR.html");
            else if (FileName.Contains("Product"))
                newcombinePath = Path.Combine(HttpContext.Current.Server.MapPath("~/images/HtmlExport_files/"), "Product.html");
            else if (FileName.Contains("Leadership"))
                newcombinePath = Path.Combine(HttpContext.Current.Server.MapPath("~/images/HtmlExport_files/"), "Leadership.html");
            if (File.Exists(oldcombinePath))
            {
                File.Copy(oldcombinePath, newcombinePath, true);
            }
        }
    }
}