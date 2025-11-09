using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class Items
    {
        [Key]
        public long ID { get; set; }

        [Required]
        [Display(Name = "BarCode")]
        public long BarCode { get; set; }

        [Required]
        [Display(Name = "CompanyBarCode")]
        public long CompanyBarCode { get; set; }

        [StringLength(250)]
        [Required]
        [Display(Name = "Name")]
        public string Name { get; set; }

        [StringLength(500)]
        [Display(Name = "Description")]
        public string Description { get; set; }

        [Required]
        [ForeignKey("ItemsGroup")]
        [Display(Name = "GroupId")]
        public int GroupId { get; set; }

        [Required]
        [ForeignKey("ItemsType")]
        [Display(Name = "TypeId")]
        public int TypeId { get; set; }

        [Display(Name = "Mensuration")]
        public string mensuration { get; set; }

        [Display(Name = "Price")]
        public decimal Price { get; set; }
        public bool IsActive { get; set; }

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

        [NotMapped]
        public string Paging { get; set; }



        public ItemsGroups ItemsGroup { get; set; }
        public ItemsTypes ItemsType { get; set; }


    }
}
