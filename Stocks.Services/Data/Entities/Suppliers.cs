using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Stocks.Services.Data.Entities
{
    public class Suppliers
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [Display(Name = "الإسم")] 
        public string Name { get; set; }

        [Display(Name = "الإيميل")]
        public string Email { get; set; }

        [Display(Name = "رقم الجوال")]
        public string MobailNo { get; set; }

        [Display(Name = "العنوان")]
        public string Address { get; set; }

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
