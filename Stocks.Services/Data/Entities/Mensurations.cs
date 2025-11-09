using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    //وحدة القياسات
    public class Mensurations
    {
        [Key]
        public int MensurationID { get; set; }
        public int SHAMELUnitID { get; set; }

        [Required]
        [Display(Name = "إسم الوحدة")]
        public string MensurationName { get; set; }

        [StringLength(250)] 
        [Display(Name = "وصف الوحدة")]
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
