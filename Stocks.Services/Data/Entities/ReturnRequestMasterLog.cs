using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class ReturnRequestMasterLog
    {
        [Key]
        public int ID { get; set; }

        [ForeignKey("returnRequestMaster")]
        [Display(Name = "رقم الحركة")]
        public int ReturnRequestMasterID { get; set; }

        [Display(Name = "الحالة")]
        public int StatusID { get; set; }

        [Display(Name = "ملاحظات")]
        public string Notes { get; set; }

        [Display(Name = "رقم الهوية")]
        public string NationalID { get; set; }

        [Display(Name = "تاريخ")]
        public DateTime CreateDate { get; set; }

        [Display(Name = "سبب الرفض")]
        public string ReasonReject { get; set; }

        [Display(Name = "حالة الصيانة")]
        public int MaintenanceStatusID { get; set; }


        public ReturnRequestMaster returnRequestMaster { get; set; }
    }
}
