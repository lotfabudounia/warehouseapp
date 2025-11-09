using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    //طبيعة المستودع
    public class WarehouseNatures
    {
        [Key]
        public long WarehouseNatureID { get; set; }

        [Required]
        [Display(Name = "طبيعة المستودع")]
        public string WarehouseNatureName { get; set; }

        [StringLength(250)] 
        [Display(Name = "الوصف")]
        public string Description { get; set; }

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
    }
}
