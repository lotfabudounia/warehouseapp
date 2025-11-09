using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class SerialNumberToMovementItems
    {
        [Key]
        public int ID { get; set; }

        [ForeignKey("MovementsItem")]
        public int MovementsItemsID { get; set; }

        [Required]
        [Display(Name = "الرقم التسلسلي")]
        public string SerialNumber { get; set; }

        [Display(Name = "تم التوريد")]
        public Boolean FlagDone { get; set; }

        [Display(Name = "الجرد")]
        public int InventoryFlag { get; set; }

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

        public MovementsItems MovementsItem { get; set; }
    }
}
