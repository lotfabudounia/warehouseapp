using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class InventoryCommittee
    {
        [Key]
        public int ID { get; set; }

        [Display(Name = "هوية عضو اللجنة")]
        public string NationalID { get; set; }

        [Required]
        [ForeignKey("InventoryMaster")]
        public int InventoryMasterId { get; set; }

        [ForeignKey("InventoryCommitteeStatus")]
        [Display(Name = "قرار عضو اللجنة")]
        public int InventoryCommitteeStatusId { get; set; }

        [NotMapped]
        [Display(Name = "الرتبة")]
        public string LevelName { get; set; }
          
        [NotMapped]
        [Display(Name = "الإسم")]
        public string EmpName { get; set; }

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
        public InventoryCommitteeStatus InventoryCommitteeStatus { get; set; }
    }

}
