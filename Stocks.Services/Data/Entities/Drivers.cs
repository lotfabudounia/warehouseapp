using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Stocks.Services.Data.Entities
{
    public class Drivers
    {
        [Key]
        public int ID { get; set; }

        [Required] 
        [Display(Name = "الهوية")]
        public string NationalID { get; set; }
         
        [Display(Name = "الاسم")]
        public string FullName { get; set; }

        [NotMapped]
        [Display(Name = "رقم الجوال")]
        public string Mobail { get; set; }

        [NotMapped]
        [Display(Name = "الرتبة")]
        public string LevelName { get; set; }

        [Display(Name = "هوية البديل")]
        public string AlternateDriverNationalId { get; set; }
         
        [Display(Name = "الاسم")]
        public string AlternateDriverFullName { get; set; }

        [NotMapped]
        [Display(Name = "رقم الجوال")]
        public string AlternateDriverMobail { get; set; }

        [NotMapped]
        [Display(Name = "الرتبة")]
        public string AlternateDriverLevelName { get; set; }

        [ForeignKey("Region")]
        [Required]
        [Display(Name = "المنطقة")]
        public int RegionId { get; set; }

        [ForeignKey("Car")]
        [Required]
        [Display(Name = "السيارة")]
        public int CarID { get; set; }
         
        [ForeignKey("CarColor")]
        [Required]
        [Display(Name = "لون السيارة")]
        public int CarColorId { get; set; }

        [Display(Name = "رقم اللوحة")]
        [Required]
        public int PlateNumber { get; set; }

        [Display(Name = "الحرف الأول")]
        [Required]
        public string Letter1 { get; set; }

        [Display(Name = "الحرف الثاني")]
        [Required]
        public string Letter2 { get; set; }

        [Display(Name = "الحرف الثالث")]
        [Required]
        public string Letter3 { get; set; }

        [Display(Name = "فعال / غير فعال")]
        public Boolean IsActive { get; set; } 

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


        public Cars Car { get; set; }
        public CarsColor CarColor { get; set; }
        public Regions Region { get; set; }
    }
}
