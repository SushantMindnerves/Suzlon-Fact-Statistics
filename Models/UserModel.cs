using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CheatSheet.Models
{
    public class UserModel
    {
        [Required(ErrorMessage = "Please enter password ")]
        public string Password { get; set; }
        public string EMailId { get; set; }
        public bool IsAdmin { get; set; }
        public string Name { get; set; }
        public int? DeptId { get; set; }
        [Display(Name = "User Name")]
        [Required(ErrorMessage = "Please enter user name ")]
        public string DomainID { get; set; }
        public string Designation { get; set; }
        public string Manager { get; set; }
        public string Department { get; set; }
        public string Mobile { get; set; }
        public string EmpCode { get; set; }
        public string Telephone { get; set; }
        public string Grade { get; set; }
        public string location { get; set; }
    }
}