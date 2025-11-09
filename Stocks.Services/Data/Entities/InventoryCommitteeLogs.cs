using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class InventoryCommitteeLogs
    {
        [Key]
        public int ID { get; set; }

        [ForeignKey("InventoryMaster")]
        [Display(Name = "رقم الجرد")]
        public int InventoryMasterID { get; set; }

        [ForeignKey("InventoryCommittee")]
        [Display(Name = "رقم العضو")]
        public int InventoryCommitteeID { get; set; }

        [ForeignKey("InventoryCommitteeStatus")]
        [Display(Name = "الحالة")]
        public int InventoryCommitteeStatusID { get; set; }

        [Display(Name = "رقم الهوية")]
        public string NationalID { get; set; }

        [Display(Name = "تاريخ")]
        public DateTime CreateDate { get; set; }


        public InventoryMaster InventoryMaster { get; set; }
        public InventoryCommittee InventoryCommittee { get; set; }
        public InventoryCommitteeStatus InventoryCommitteeStatus { get; set; }
         
    }
}
