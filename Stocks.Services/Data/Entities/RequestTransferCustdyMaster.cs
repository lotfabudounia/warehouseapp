using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class RequestTransferCustdyMaster
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("RequestTransferCustdyMasterStatus")]
        [Display(Name = "حالة الطلب")]
        public int StatusID { get; set; }

        [Display(Name = "من")]
        public string FromNationalID { get; set; }

        [NotMapped]
        [Display(Name = "الاسم")]
        public string FullNameFrom { get; set; }
        [NotMapped]
        [Display(Name = "الرتبة")]
        public string LevelNameFrom { get; set; }

        [NotMapped]
        [Display(Name = "المسمى الوظيفي")]
        public string HR_JB_PSTN_NameFrom { get; set; }


        [Display(Name = "رقم الجوال")]
        public string MobileFrom { get; set; }

        [Display(Name = "سبب الرفض")]
        public string ReasonRefuse { get; set; }

        [Display(Name = "إلى")]
        public string ToNationalID { get; set; }

        [NotMapped]
        [Display(Name = "الاسم")]
        public string FullNameTo { get; set; }
        [NotMapped]
        [Display(Name = "الرتبة")]
        public string LevelNameTo { get; set; }

        [NotMapped]
        [Display(Name = "المسمى الوظيفي")]
        public string HR_JB_PSTN_NameTo { get; set; }


        [Display(Name = "رقم الجوال")]
        public string MobileTo { get; set; }

        [Display(Name = "رقم التحقق")]
        public string ACtiveCode { get; set; }

        [NotMapped]
        [Display(Name = "توقيع المسلم")]
        public string SinFrom { get; set; }

        [NotMapped]
        [Display(Name = "توقيع المستلم")]
        public string SinTo { get; set; }

        [NotMapped]
        [Display(Name = "توقيع المستلم")]
        public string SinToH { get; set; }

        [NotMapped]
        [Display(Name = "توقيع المدير")]
        public string SinMng { get; set; }


        [Display(Name = "هوية المدير المباشر")]
        public string FromManagerNationalID { get; set; }

        [Display(Name = "المدير المباشر")]
        public string FromManagerName { get; set; }

        [Display(Name = "هوية المدير المباشر")]
        public string ToManagerNationalID { get; set; }

        [Display(Name = "المدير المباشر")]
        public string ToManagerName { get; set; }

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


        public RequestTransferCustdyMasterStatus RequestTransferCustdyMasterStatus { get; set; }
    }
}
