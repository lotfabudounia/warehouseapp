using Microsoft.AspNetCore.Http;
using Stocks.Services.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class ApproveMovementComitPath
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [ForeignKey("Movment")]
        [Display(Name = "رقم الحركة")]
        public int MovementId { get; set; }

        [NotMapped]
        [Display(Name = "الاسم")]
        public string EmpName { get; set; }

        [Required]
        [Display(Name = "عضو اللجنة")]
        public string NationalIdApproved { get; set; }

        [Display(Name = "رئيس اللجنة")]
        public bool IsPresident { get; set; }

        [Display(Name = "قبول")]
        public bool IsApproves { get; set; }

        [Display(Name = "تحفظ")]
        public bool IsReservation { get; set; }

        [Display(Name = "سبب التحفظ")]
        public string ReservationReject { get; set; }

        [Display(Name = "فعال")]
        public bool IsActive { get; set; }

        [Display(Name = "سبب الرفض")]
        public string ResonReject { get; set; }

        [Display(Name = "تاريخ القرار ميلادي")]
        public DateTime DecisionDateG { get; set; }

        [Display(Name = "تاريخ القرار هجري")]
        public string DecisionDateH { get; set; }

        [Display(Name = "ترتيب")]
        public int Sort { get; set; }
        [Display(Name = "لم يوقع")]
        public bool IsNotSign { get; set; } = false;
        [Display(Name = "سبب عدم التوقيع")]
        public string ResonNotSign { get; set; }

        [Display(Name = "CreationDate")]
        public DateTime CreationDate { get; set; }

        [NotMapped]
        public string CreationDateAr { get { return StringExtensions.ConvertNumerals(CreationDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA")); } }

        [StringLength(50)]
        [Display(Name = "CreatedBy")]
        public string CreatedBy { get; set; }

        [Display(Name = "ModifiedDate")]
        public DateTime ModifiedDate { get; set; }

        [StringLength(50)]
        [Display(Name = "ModifiedBy")]
        public string ModifiedBy { get; set; }


        public Movments Movment { get; set; }
    }
}
