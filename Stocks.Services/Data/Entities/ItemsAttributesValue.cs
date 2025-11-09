using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Stocks.Services.Data.Entities
{
    public class ItemsAttributesValue
    {
        [Key]
        public long ID { get; set; }

        [Required]
        [ForeignKey("Item")]
        [Display(Name = "الصنف")]
        public long ItemID { get; set; }

        [Required]
        [ForeignKey("Attribute")]
        [Display(Name = "السمة")]
        public int AttributeID { get; set; }

        [Required]
        [ForeignKey("AttributesValue")]
        [Display(Name = "قيمة السمة")]
        public long AttributeValueID { get; set; }

        [Display(Name = "التفعيل")]
        public bool IsActive { get; set; }

        [Display(Name = "إجباري عند طلب الصرف")]
        public bool IsMandatoryChoice { get; set; }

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
        public Attributes Attribute { get; set; }
        public AttributesValues AttributesValue { get; set; }
    }
}
