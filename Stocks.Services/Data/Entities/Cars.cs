using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class Cars
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [Display(Name = "إسم السيارة")]
        public string Name { get; set; }

        [Required]
        [ForeignKey("CarCompany")]
        [Display(Name = "الشركة")]
        public int CarCompanyId { get; set; }

        [Required]
        [ForeignKey("CategoryCars")]
        [Display(Name = "فئة المركبة")]
        public int CarCategoryId { get; set; }

        public CarsCompany CarCompany { get; set; }
        public CategoryCars CategoryCars { get; set; }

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
