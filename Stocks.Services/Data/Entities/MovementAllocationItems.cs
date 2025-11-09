using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class MovementAllocationItems
    {

        [Key]
        public int ID { get; set; }
         
        [Display(Name = "الجهة")]
        [ForeignKey("Region")]
        public int RegionId { get; set; }

        [Display(Name = "طلب التوريد")]
        [ForeignKey("Movment")]
        public int MovementId { get; set; }

        [Display(Name = "طلب التوريد")]
        [ForeignKey("MovementsItem")]
        public int MovementItemsId { get; set; }

        [Display(Name = "الصنف")]
        [ForeignKey("Item")]
        public long ItemId { get; set; }
          
        [Display(Name = "الباركود")] 
        public string BarCode { get; set; }

        [Display(Name = "الكمية")]
        public long Quantitie { get; set; }

        [Display(Name = "الحالة")]
        [ForeignKey("MovementAllocationItemsStatus")]
        public int StatusID { get; set; }

        [NotMapped]
        [Display(Name = "من المنطقة")]
        public int FromRegionId { get; set; }

        [NotMapped]
        [Display(Name = "من المنطقة")]
        public string FromRegionName { get; set; }

        [NotMapped]
        [Display(Name = "كمية لم يتم إسنادها لسائقين")]
        public long QuantitieRemainder { get; set; }

        [NotMapped]
        [Display(Name = "الكمية التي تم إسنادها لسائقين")]
        public long QuantitieTotal { get; set; }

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

         
        public Movments Movment { get; set; }
        public MovementsItems MovementsItem { get; set; }
        public Items Item { get; set; }
        public Regions Region { get; set; }
        public MovementAllocationItemsStatus MovementAllocationItemsStatuss { get; set; } 
    }
}
