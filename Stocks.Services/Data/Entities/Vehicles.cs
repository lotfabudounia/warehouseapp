using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Stocks.Services.Data.Entities
{
    public class Vehicles
    {
        [Key]
        public int ID { get; set; }

        [ForeignKey("Item")]
        [Display(Name = "الصنف")]
        public long ItemID { get; set; }
         
        [Display(Name = "المستودع")]
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "يجب اختيار مستودع")]
        public long WarehouseID { get; set; }

        [Display(Name = "الهوية")]
        public string NationalID { get; set; }

        [ForeignKey("VehiclesStatus")]
        [Display(Name = "حالة المركبة")]
        public int StatusID { get; set; }

        [Display(Name = "متاحة لصرف")]
        public bool Available { get; set; }

        [Display(Name = "رقم الوريد")]
        public long MovementItemId { get; set; }

        [Display(Name = "جرد الوريد")]
        public int inventoryCount { get; set; }

        [Display(Name = "إتمام التوريد")]
        public bool IsMovementDone { get; set; }

        [ForeignKey("VehicleUseTypes")]
        [Display(Name = "طبيعة الاستخدام")]
        public int TypeOfUseID { get; set; }

        [Display(Name = "رقم السجون")]
        public long PrisonNo { get; set; } 

        [ForeignKey("Car")]
       // [Required]
        //[Display(Name = "السيارة")]
        //[Range(1, int.MaxValue, ErrorMessage = "يجب اختيار سيارة")]
        public int? CarID { get; set; }

        [ForeignKey("CarColor")]
        [Required]
        [Display(Name = "اللون")]
        public int CarColorId { get; set; } 
         
        [ForeignKey("YearsTBB")]
        [Display(Name = "سنة الصنع")]
        public int YearsID { get; set; }

        [Display(Name = "رقم اللوحة")]
        [Required]
        public string PlateNumber { get; set; }

        [Display(Name = "الحرف الأول عربي")]
        [Required]
        public string Letter1 { get; set; }

        [Display(Name = "الحرف الثاني عربي")]
        [Required]
        public string Letter2 { get; set; }

        [Display(Name = "الحرف الثالث عربي")]
        [Required]
        public string Letter3 { get; set; }

        [Display(Name = "الحرف الأول إنجليزي")]
        [Required]
        public string LetterE1 { get; set; }

        [Display(Name = "الحرف الثاني إنجليزي")]
        [Required]
        public string LetterE2 { get; set; }

        [Display(Name = "الحرف الثالث إنجليزي")]
        [Required]
        public string LetterE3 { get; set; }

        [Display(Name = "رقم الهيكل")]
        [Required]
        public string ChassisNumber { get; set; }

        [Display(Name = "رقم الإستمارة")]
        [Required]
        public string SerialNumber { get; set; }

        [Display(Name = "صورة الإستمارة")]
        public string ImageItems { get; set; }

        [NotMapped]
        [Display(Name = "Upload File")]
        public IFormFile ImageFile { get; set; }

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
       // [Required]
        [ForeignKey("CategoryCars")]
        [Display(Name = "فئة المركبة")]
        public int? CarCategoryId { get; set; }
      //  [Required]
        [ForeignKey("CarCompany")]
        [Display(Name = "الشركة")]
        public int? CarCompanyId { get; set; }
        public bool? isconfirm { get; set; }
         
        public Items Item { get; set; }
        public Cars Car { get; set; }
        public CarsColor CarColor { get; set; }
        public YearsTB YearsTBB { get; set; }
        public VehiclesState VehiclesStatus { get; set; }
        public VehicleUseType VehicleUseTypes { get; set; }

        public CategoryCars CategoryCars { get; set; }
        public CarsCompany CarCompany { get; set; }
    }
}
