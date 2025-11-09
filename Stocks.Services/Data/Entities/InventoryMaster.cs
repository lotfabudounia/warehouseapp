using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class InventoryMaster
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [ForeignKey("Warehouses")]
        [Display(Name = "المستودع")]
        public long WarehouseId { get; set; }

        [Required]
        [ForeignKey("InventoryMasterType")]
        [Display(Name = "نوع الجرد")]
        public int InventoryTypeId { get; set; }

        [Required]
        [ForeignKey("InventoryMasterStatus")]
        [Display(Name = "حالة طلب الجرد")]
        public int InventoryMasterStatusId { get; set; }

        [Required]
        [Display(Name = "موعد الجرد ميلادي")]
        [DisplayFormat(DataFormatString = "{0:yyyy/MM/dd}", ApplyFormatInEditMode = true)]
        public DateTime InventoryDateG { get; set; }

        [Display(Name = "موعد الجرد هجري")]
        public string InventoryDateH { get; set; }

        [NotMapped]
        [Display(Name = "موعد الجرد")]
        public string InventoryDate { get; set; }

        [NotMapped]
        [Display(Name = "تاريخ نهاية الجرد")]
        public string InventoryEndDate { get; set; }

        [Display(Name = "إجمالي الأصناف المطلوب جردها")]
        public int TotalItemsCount { get; set; }

        [Display(Name = "الأصناف التي تم جردها")]
        public int TotalInventoryItemsCount { get; set; }

        [Display(Name = "الأصناف المتبقية")]
        public int RemainingItemsCount { get; set; }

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


        public Warehouses Warehouses { get; set; }
        public InventoryMasterStatus InventoryMasterStatus { get; set; }
        public InventoryMasterType InventoryMasterType { get; set; }

    }
}
