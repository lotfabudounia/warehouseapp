using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Stocks.Services.Data.Entities
{
    public class RequestDetail
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("RequestMasters")]
        [Display(Name = "الطلب")]
        public int RequestID { get; set; }

        [Required]
        [ForeignKey("RequestStatusDetails")]
        [Display(Name = "حالة الطلب")]
        public int StatusID { get; set; }
         
        [ForeignKey("ItemsGroup")]
        [Display(Name = "المجموعة")]
        public int GroupID { get; set; }
          
        [Required]
        [ForeignKey("Item")]
        [Display(Name = "الصنف")]
        public long ItemID { get; set; } 

        [StringLength(500)]
        [Display(Name = "وصف الصنف")]
        public string Description { get; set; }

        [ForeignKey("Mensuration")]
        [Display(Name = "الوحدة")]
        public int UnitID { get; set; }

        [Required]
        [Display(Name = "الكمية")]
        public long Quantity { get; set; }
         
        [Display(Name = "الكمية المقبولة")]
        public long QuantityApproved { get; set; }

        [Display(Name = "الكمية المجرودة")]
        public long QuantityInventory { get; set; }

        [Display(Name = "الباركود")]
        public string BarCode { get; set; }

        [Display(Name = "الباركود الداخلي")]
        public string InternalCode { get; set; }

        [Display(Name = "حالة الحجز")]
        public Boolean FlageBook { get; set; }

        [Display(Name = "أرقام السمات")]
        public string AttributeIds { get; set; }

        [Display(Name = "السمات")]
        public string AttributeNames { get; set; }

        [Display(Name = "أرقام السمات المقبولة")]
        public string AttributeApprIds { get; set; }

        [Display(Name = "السمات المقبولة")]
        public string AttributeApprNames { get; set; }

        [Display(Name = "ملاحظات")]
        public string Notes { get; set; }

        [Display(Name = "ملاحظات مسؤول الصرف")]
        public string Notes2 { get; set; }

        [StringLength(500)]
        [Display(Name = "سبب الرفض")]
        public string ReasonRefuse { get; set; }

        [StringLength(500)]
        [Display(Name = "سبب الرفض")]
        [ForeignKey("ReasonsRefuse")]
        public int ReasonRefuseID { get; set; }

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

        [NotMapped]
        [Display(Name = "الكمية الموجودة في جميع المستودعات")]
        public long ItemsQuantitiesInAllWarehouse { get; set; }
         
        [NotMapped]
        [Display(Name = "الكمية الموجودة في المستودع المحدد")]
        public long ItemsQuantitiesInWarehouse { get; set; }

        [NotMapped]
        [Display(Name = "الكمية الموجودة في المستودع الطالب")]
        public long QuantitieInReqWarehouse { get; set; }

        [NotMapped]
        [Display(Name = "الكمية المصروفة له خلال السنة الحالية")]
        public long ItemsQuantitiesByYear{ get; set; }

        [NotMapped]
        [Display(Name = "أصناف لديها ملحقات")]
        public int HeveParent { get; set; }


        public RequestMaster RequestMasters { get; set; }
        public RequestStatusDetail RequestStatusDetails { get; set; }
        public Mensurations Mensuration { get; set; }
        public ItemsGroups ItemsGroup { get; set; }
        public Items Item { get; set; }
        public ReasonsRefuse ReasonsRefuse { get; set; }
    }
}
