using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class MovementItemTerms
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [ForeignKey("MovementsItems")]
        [Display(Name = "الصنف")]
        public int MovementsItemID { get; set; }

        [Display(Name = "الشرط")]
        public string TermNote { get; set; }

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
         


        public MovementsItems MovementsItems { get; set; }
    }
}
