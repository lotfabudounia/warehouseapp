using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class TotalQuantities
    {
        [Key]
        public int ID { get; set; }
         
        [ForeignKey("Warehouse")]
        [Display(Name = "المستودع")]
        public long WarehouseId { get; set; }
         
        [ForeignKey("Item")]
        [Display(Name = "الصنف")]
        public long ItemID { get; set; }
         
        [Display(Name = "الباركود")]
        public string BarCode { get; set; }

        [Display(Name = "الباركود الداخلي")]
        public string InternalCode { get; set; }

        [ForeignKey("ItemsStatuss")]
        [Display(Name = "حالة الصنف")]
        public int ItemStatusID { get; set; }

        [Display(Name = "الكمية")]
        public long Quantitie { get; set; }

        [NotMapped]
        public int QuantitieIsBook { get; set; }
        [NotMapped]
        public int TotalQuantity { get; set; }
        [NotMapped]
        public int TotalIssueQuantity { get; set; }

        [Display(Name = "أرقام السمات")]
        public string AttributeIds { get; set; }

        [Display(Name = "السمات")]
        public string AttributeNames { get; set; }

        public DateTime LastUpdate { get; set; } 

        public string LastUserUpdate { get; set; }

         
        public Items Item { get; set; }
        public Warehouses Warehouse { get; set; }
        public ItemsStatus ItemsStatuss { get; set; }
    }
}
