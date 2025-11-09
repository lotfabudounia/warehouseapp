using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class RequestTransferCustdyMasterLogs
    {
        [Key]
        public int ID { get; set; }
         
        [Display(Name = "رقم الحركة")]
        public int RequestTransferCustdyMasterID { get; set; }

        [Display(Name = "الحالة القديمة")]
        public int OldStatusID { get; set; }

        [Display(Name = "الحالة")]
        public int StatusID { get; set; }

        [Display(Name = "ملاحظات")]
        public string Notes { get; set; }

        [Display(Name = "رقم الهوية")]
        public string NationalID { get; set; }

        [Display(Name = "تاريخ")]
        public DateTime CreateDate { get; set; } 
    }
}
