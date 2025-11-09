using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class InventoryDetails
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [ForeignKey("InventoryMaster")] 
        public int InventoryMasterId { get; set; }

        [Required]
        [ForeignKey("Items")]
        public long ItemsId { get; set; }

        [Display(Name = "تم الجرد")]
        public bool FlagInventory { get; set; }

        [Display(Name = "بجميع السمات")]
        public bool FlagAllAttributes { get; set; }

        [Display(Name = "أرقام السمات")]
        public string AttributeIds { get; set; }

        [Display(Name = "السمات")]
        public string AttributeNames { get; set; }

        [Display(Name = "الكمية الفعلية")]
        public long TotalItemsCount { get; set; }

        [Display(Name = "الكمية التي تم جردها")]
        public long TotalInventoryItemsCount { get; set; }

        [Display(Name = "الكمية المتبقية")]
        public long RemainingItemsCount { get; set; }

        [NotMapped]
        [Display(Name = "رقم الصنف")]
        public string ItemID { get; set; }

        [NotMapped]
        [Display(Name = "الكمية الفعلية")]
        public string TotalItemsCountAR { get; set; }

        [NotMapped]
        [Display(Name = "الكمية التي تم جردها")]
        public string TotalInventoryItemsCountAR { get; set; }

        [NotMapped]
        [Display(Name = "الكمية المتبقية")]
        public string RemainingItemsCountARP { get; set; }

        [NotMapped]
        [Display(Name = "الكمية المتبقية")]
        public string RemainingItemsCountARM { get; set; }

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

        public InventoryMaster InventoryMaster { get; set; }
        public Items Items { get; set; }
    }
}
