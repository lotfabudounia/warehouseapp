using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 
namespace Stocks.Services.Data.Entities
{
    public class ItemDescription
    {
        [Key]
        public long ID { get; set; }

        [Display(Name = "الوصف")]
        public string Description { get; set; }

        [ForeignKey("Item")]
        [Display(Name = "الصنف")]
        public long ItemID { get; set; }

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

        public Items Item { get; set; }
    }
}
