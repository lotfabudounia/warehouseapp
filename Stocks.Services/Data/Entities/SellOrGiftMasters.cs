using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class SellOrGiftMasters
    {
        public long Id { get; set; }

        [Display(Name = "النوع")]
        [ForeignKey("SellOrGiftMasterTypes")]
        public int SellOrGiftMasterTypeId { get; set; }

        [Display(Name = "السعر")]
        public long Amount { get; set; }

        [Display(Name = "الجهة")]
        public string PlaceName { get; set; }

        [Display(Name = "إسم المستلم")]
        public string DelegateName { get; set; }

        [Display(Name = "جوال المستلم")]
        public string DelegateMobail { get; set; }

        [Display(Name = "إيميل المستلم")]
        public string DelegateEmail { get; set; }

        [Display(Name = "كود التحقق")]
        public string Code { get; set; }

        [Display(Name = "خطاب الجهة الطالبة")]
        public string FileEntity { get; set; }

        [Display(Name = "نموذج رقم 7 مختوم")]
        public string FileForm7 { get; set; }

        [Display(Name = "الكمية")]
        public long Quantity { get; set; }

        [Display(Name = "حالة الطلب")]
        [ForeignKey("SellOrGiftMasterStatuss")]
        public int SellOrGiftMasterStatusId { get; set; } 


        public string CreatedBy { get; set; }
        public DateTime CreationDate { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }



        public virtual SellOrGiftMasterStatuss SellOrGiftMasterStatuss { get; set; }
        public virtual SellOrGiftMasterTypes SellOrGiftMasterTypes { get; set; }
    }
}
