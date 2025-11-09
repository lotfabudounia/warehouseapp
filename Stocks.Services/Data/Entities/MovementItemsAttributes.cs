using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class MovementItemsAttributes
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [ForeignKey("MovementsItem")]
        [Display(Name = "المجموعة")]
        public int MovementsItemId { get; set; }

        [Required]
        [ForeignKey("AttributesValue")]
        [Display(Name = "المجموعة")]
        public long AttributesValueId { get; set; }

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

        public AttributesValues AttributesValue { get; set; }
        public MovementsItems MovementsItem { get; set; } 
    }
}
