using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class FormsNo
    {
        [Key]
        public int ID { get; set; }

        [Display(Name = "رقم الإجراء")]
        public long TransactionID { get; set; }

        [Display(Name = "رقم النموذج")]
        public int FormNo { get; set; }

        [Display(Name = "الرقم الخاص")]
        public int SerialNo { get; set; }

        [Display(Name = "نوع الإجراء")]
        public int Type { get; set; }

        [Display(Name = "السنة المالية")]
        public string FinanceYear { get; set; }

        [Display(Name = "CreationDate")]
        public DateTime CreationDate { get; set; }

        [StringLength(50)]
        [Display(Name = "CreatedBy")]
        public string CreatedBy { get; set; }
         
    }
}
