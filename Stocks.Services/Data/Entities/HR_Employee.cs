using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    [Table("HR_EmployeeVW")]
    public class HR_Employee
    {
        [Key]
        public int hrempid { get; set; }
        public string nationalid { get; set; } 
        public string mobail { get; set; }
        public string name { get; set; }
        public int ctgryid { get; set; }
        public string ctgryname { get; set; }
        public int hrgrdid { get; set; }
        public string hrgrdname { get; set; }
        public string stts { get; set; }
        public string email { get; set; }
        public int stpstid { get; set; }
        public string stpstname { get; set; }
        public string stpstdesc { get; set; }
        public int? hrjbpstnid { get; set; }
        public string? hrjbpstnname { get; set; }
        public int stpstidlvl1 { get; set; }
        public string stpstnamelvl1 { get; set; }
        public int hrmjrstid { get; set; }

        public bool? ismanager { get; set; }

        [NotMapped]
        [Display(Name = "المستفيد من الطلب")]
        public int CountOfRequest { get; set; }

        [NotMapped]
        [Display(Name = "إسم المدير المباشر")]
        public string ManagerName { get; set; }

        [NotMapped]
        [Display(Name = "هوية المدير المباشر")]
        public string ManagerID { get; set; }

        [NotMapped]
        [Display(Name = "هل يوجد مدير مباشر")]
        public int ManagerFlage { get; set; }
    }
}
