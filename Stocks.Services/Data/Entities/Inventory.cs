using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    //الأصناف
    public class Inventory
    {
        [Key]
        public long ID { get; set; }

        [Display(Name = "الصنف")]
        public int ItemsId { get; set; }    
        
        [Display(Name = "الحركة")]
        public int MovmentId { get; set; }

        [Display(Name = "حركة الصنف")]
        public int MovmentItemId { get; set; }

        [Display(Name = "الكمية")]
        public long Qty { get; set; }

        [ForeignKey("InventoryTypes")]
        [Display(Name = "نوع الجرد")]
        public int InventoryTypeId { get; set; }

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

        public InventoryType InventoryTypes { get; set; }



    }
}
