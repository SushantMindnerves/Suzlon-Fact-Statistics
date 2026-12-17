using CheatSheet.DAL;
using CheatSheet.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace CheatSheet.DAL
{
    public class UserDAL
    {
        DBConnection objDb = null;
        public UserDAL()
        {
            objDb = new DBConnection();
        }

        public UserModel GetLoggedUserInfo(string DomainId)
        {
            UserModel usr = new UserModel();
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.NVarChar, Value=DomainId }
            };
            var dt = objDb.ExecuteReader("Usp_Get_CS_Users", lstparam);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                usr.DomainID = dr["DomainId"].ToString();
                usr.Name = dr["UserName"].ToString();
                usr.EMailId = dr["EmailId"].ToString();
                usr.IsAdmin = Convert.ToBoolean(dr["IsAdmin"]);
                usr.DeptId = string.IsNullOrEmpty(dr["DeptId"].ToString()) ? (int?)null : Convert.ToInt32(dr["DeptId"].ToString());
            }
            return usr;
        }
    }
}