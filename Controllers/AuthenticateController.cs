using CheatSheet.DAL;
using CheatSheet.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.DirectoryServices;
using System.Linq;
using System.Security.Principal;
using System.Web;
using System.Web.Mvc;

namespace CheatSheet.Controllers
{
    public class AuthenticateController : Controller
    {
        // GET: Authenticate
        public ActionResult Index(string DomainId)
        {
             DomainId = "33890";

            string url = string.Empty;
            if (!string.IsNullOrEmpty(DomainId))
            {
                UserDAL objusr = new UserDAL();
                var user = objusr.GetLoggedUserInfo(DomainId);
                if (string.IsNullOrEmpty(user.EMailId))
                {
                    user = ValidateADUser(DomainId);
                    Session["__userDetails"] = user;
                    return RedirectToAction("Index", "Dashboard");
                }
                else
                {
                    Session["__userDetails"] = user;
                    return RedirectToAction("Index", "Dashboard");
                }
            }
            else 
            {

                var userDetails = HttpContext.User.Identity as WindowsIdentity;

                if (userDetails != null)
                {
                    UserDAL objusr = new UserDAL();
                    var domain = userDetails.Name.Split('\\')[1];
                    var user = objusr.GetLoggedUserInfo(domain);
                    if (string.IsNullOrEmpty(user.EMailId))
                    {
                        user = ValidateADUser(domain);
                        Session["__userDetails"] = user;
                        return RedirectToAction("Index", "Dashboard");
                    }
                    else
                    {
                        Session["__userDetails"] = user;
                        return RedirectToAction("Index", "Dashboard");
                    }
                }
                else
                {
                    url = ConfigurationManager.AppSettings["redirectToHome"].ToString();
                }

            }

            return Content(url);
        }

        private UserModel ValidateADUser(string DomainId, string Password = "unique@123")
        {
            UserModel _user = new UserModel();
            // validate AD authentication
            DirectoryEntry entry = new DirectoryEntry(ConfigurationManager.AppSettings["LDAPPath"].ToString());
            if (ConfigurationManager.AppSettings["ExtMstPwd"].ToString().Equals(Password))
            {
                entry.Username = ConfigurationManager.AppSettings["LDAPUser"].ToString();
                entry.Password = ConfigurationManager.AppSettings["LDAPPwd"].ToString();
            }
            else
            {
                entry.Username = DomainId;
                entry.Password = Password;
            }
            try
            {
                //Search for account name
                string strSearch = "(samaccountname=" + DomainId.Trim().ToLower() + ")";
                DirectorySearcher dsSystem = new DirectorySearcher(entry, strSearch);

                //Find the user data
                SearchResult srResult = dsSystem.FindOne();
                _user.DomainID = DomainId;
                _user.EMailId = (srResult.Properties["mail"][0].ToString() == string.Empty ? "" : srResult.Properties["mail"][0].ToString());
                _user.Name = (srResult.Properties["displayName"][0].ToString() == string.Empty ? "" : srResult.Properties["displayName"][0].ToString());
                if (srResult.Properties.Contains("title"))
                    _user.Designation = (srResult.Properties["title"][0].ToString() == string.Empty ? "" : srResult.Properties["title"][0].ToString());
                if (srResult.Properties.Contains("manager"))
                    _user.Manager = (srResult.Properties["manager"][0].ToString() == string.Empty ? "" : srResult.Properties["manager"][0].ToString().Split(',')[0].Trim().Replace("CN=", ""));
                if (srResult.Properties.Contains("department"))
                    _user.Department = (srResult.Properties["department"][0].ToString() == string.Empty ? "" : srResult.Properties["department"][0].ToString());
                if (srResult.Properties.Contains("mobile"))
                    _user.Mobile = (srResult.Properties["mobile"][0].ToString() == string.Empty ? "" : srResult.Properties["mobile"][0].ToString());
                if (srResult.Properties.Contains("employeeid"))
                    _user.EmpCode = (srResult.Properties["employeeid"][0].ToString() == string.Empty ? "" : srResult.Properties["employeeid"][0].ToString());
                if (srResult.Properties.Contains("telephonenumber"))
                    _user.Telephone = (srResult.Properties["telephonenumber"][0].ToString() == string.Empty ? "" : srResult.Properties["telephonenumber"][0].ToString());
                if (srResult.Properties.Contains("employeetype"))
                    _user.Grade = (srResult.Properties["employeetype"][0].ToString() == string.Empty ? "" : srResult.Properties["employeetype"][0].ToString());
                if (srResult.Properties.Contains("physicalDeliveryOfficeName"))
                    _user.location = (srResult.Properties["physicalDeliveryOfficeName"][0].ToString() == string.Empty ? "" : srResult.Properties["physicalDeliveryOfficeName"][0].ToString());
            }
            catch { }
            return _user;
        }


        public ActionResult Logout()
        {
            Session["__userDetails"] = null;
            return RedirectToAction("Index","Home");
        }
    }
}