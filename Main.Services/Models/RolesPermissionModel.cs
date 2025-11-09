using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main.Services.Models
{
   public class RolesPermissionModel
    {
        public int Id { get; set; }
        public string RoleId { get; set; }
        [Display(Name = "الشاشة")]
        public int PageId { get; set; }
        public string PageName { get; set; }
        public bool IsAdmin { get; set; }
        public bool AllowSave { get; set; }
        public bool AllowEdit { get; set; }
        public bool AllowDelete { get; set; }
        public bool AllowQuery { get; set; }
        public bool AllowPrint { get; set; }

    }
}
