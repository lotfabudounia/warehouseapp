using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//قيم السمات
//إرتباطها يكون مع مجموعات المستودع
namespace Stocks.Services.Data.Entities
{
    public class AttributesValues
    {
        [Key]
        public long AttributesValueID { get; set; }

        [Required]
        [Display(Name = "قيمة السمة")]
        public string AttributeValueName { get; set; }

        [Required]
        [ForeignKey("Attribute")]
        [Display(Name = "السمة")]
        public int AttributeID { get; set; }

        [StringLength(250)] 
        [Display(Name = "الوصف")]
        public string Description { get; set; }

        [Display(Name = "فعال")]
        public bool IsActive { get; set; }

        [NotMapped]
        public string passMIDs { get; set; }

        [NotMapped] 
        public string PassIDs { get; set; }

        [NotMapped] 
        public string PAssNames { get; set; }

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
         
        public Attributes Attribute { get; set; } 
    }
}
