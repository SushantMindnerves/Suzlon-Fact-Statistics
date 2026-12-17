using CheatSheet.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CheatSheet.ActionFilters
{
    public class LoginActionFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;

            if (HttpContext.Current.Session["__userDetails"] != null)
            {
                base.OnActionExecuting(filterContext);
            }
            else
            {
                if (request.IsAjaxRequest())
                    response.StatusCode = 509;

                else
                    filterContext.Result = new RedirectResult("https://ses.suzlon.com/Login.aspx");
            }
        }
    }

    public class AuthorizationAttribute : ActionFilterAttribute
    {
        public string Roles { get; set; }
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            UserModel objloginModel = (UserModel)HttpContext.Current.Session["__userDetails"];
            if (Roles.Contains(objloginModel.DeptId.ToString()))
            {
                base.OnActionExecuting(filterContext);
            }
            else {
                filterContext.Result = new RedirectResult("~/Error/AccessDenied");
            }
        }
    }
}