using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class ItemQuantities
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [ForeignKey("MovementType")]
        [Display(Name = "نوع الحركة")]
        public int TypeID { get; set; }

        [Required]
        [ForeignKey("Item")]
        [Display(Name = "الصنف")]
        public long ItemId { get; set; }
         
        [Display(Name = "باركود")]
        public string BarCode { get; set; }

        [Display(Name = "الباركود الداخلي")]
        public string InternalCode { get; set; }

        [Display(Name = "محجوزة")]
        public Boolean IsReserved { get; set; }

        [Required]
        [ForeignKey("Warehouse")]
        [Display(Name = "المستودع")]
        public long WarehouseID { get; set; }

        [Required] 
        [Display(Name = "صاحب العهدة")]
        public string NationalID { get; set; }

        [Required] 
        [Display(Name = "الإدارة")]
        public int DepartmentID { get; set; }

        [Required]
        [Display(Name = "الجهة")]
        public int RegionID{ get; set; }

        [NotMapped]
        [Display(Name = "الكمية")]
        public int SumQuantiti { get; set; }


        [NotMapped]
        [Display(Name = "الموقع ")]
        public string LocationName { get; set; }

        [NotMapped]
        [Display(Name = "سعر الصنف")]
        public decimal PriceItem { get; set; }

        [NotMapped]
        [Display(Name = "رقم النموذج")]
        public string NoForm { get; set; }

        [NotMapped]
        [Display(Name = "الجهة المنصرف لها")]
        public string ForWhom { get; set; }
        [NotMapped]
        [Display(Name = "المنطقة")]
        public string RegionName { get; set; }
        [NotMapped]
        [Display(Name = "الادارة")]
        public string DepartmentName { get; set; }

        [NotMapped]
        [Display(Name = "االرصيد")]
        public long Balance { get; set; }

        [Required]
        [Display(Name = "وحدة التوريد")]
        [ForeignKey("Mensuration")]
        public int MensurationMovementID { get; set; }

        [Required]
        [Display(Name = "الكمية الداخلة بوحدة التوريد")]
        public long InsideQuantityMovementsUnit { get; set; }

        [Required]
        [Display(Name = "وحدة الصرف")]
        [ForeignKey("Mensuration2")]
        public int MensurationRequestsID { get; set; }


        [Required]
        [ForeignKey("ItemStatus")]
        [Display(Name = "حالة الصنف")]
        public int ItemStatusID { get; set; }

        [Required] 
        [Display(Name = "رقم العملية")]
        public int TransactionID { get; set; }

        [Required]
        [Display(Name = "الكمية الداخلة")]
        public long InsideQuantity { get; set; }
         

        [Display(Name = "الكمية الداخلة")]
        public long OldInsideQuantity { get; set; }

        [Required]
        [Display(Name = "الكمية الخارجة")]
        public long OutsideQuantity { get; set; }

        [Display(Name = "أرقام السمات")]
        public string AttributeIds { get; set; }

        [Display(Name = "السمات")]
        public string AttributeNames { get; set; }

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




        public MovementsType MovementType { get; set; }
        public Items Item { get; set; }
        public Warehouses Warehouse { get; set; } 
        public ItemsStatus ItemStatus { get; set; }
        public ItemDescription ItemDescription { get; set; }
        public Mensurations Mensurations { get; set; }
        public Mensurations Mensurations2 { get; set; }
    }
}
