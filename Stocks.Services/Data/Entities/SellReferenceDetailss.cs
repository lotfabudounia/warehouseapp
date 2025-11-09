using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class SellReferenceDetailss
    {
        [Key]
        public long ID { get; set; }

        [ForeignKey("SellReferenceMastersss")]
        public long SellReferenceItemsMasterID { get; set; }

        [ForeignKey("SellReferenceDetailsStatusss")]
        [Display(Name = "حالة الطلب")]
        public int SellReferenceDetailsStatusID { get; set; }

        [ForeignKey("Custdys")]
        [Display(Name = "رقم العهدة")]
        public int CustdyId { get; set; }

        [Display(Name = "توضيح بالحجز للبيع")]
        public long FlagForSell { get; set; }

        [Display(Name = "رقم جدول بيانات البيع الأساسي")]
        public long SellOrGiftMasterID { get; set; }

        [Display(Name = "هوية المستخدم الذي أكمل عملية الحجز")]
        public string WhoBookingNationalID { get; set; }

        [Display(Name = "الجرد")]
        public long FlagInventory { get; set; }

        [Display(Name = "CreationDate")]
        public DateTime CreationDate { get; set; }

        [StringLength(50)]
        [Display(Name = "CreatedBy")]
        public string CreatedBy { get; set; }

        [Display(Name = "ModifiedDate")]
        public DateTime ModifiedDate { get; set; }

        [StringLength(50)]
        [Display(Name = "ModifiedBy")]
        public string ModifiedBy { get; set; }


        public SellReferenceMasterss SellReferenceMastersss { get; set; }
        public Custdy Custdys { get; set; }
        public SellReferenceDetailsStatuss SellReferenceDetailsStatusss { get; set; }
    }
}
