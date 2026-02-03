//using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Stocks.Services.Data.Entities
{
    //اللجان
    public class Committees
    {
        [Key]
        public int ID { get; set; }
        //[Remote(action: "ValidateEmployeeNo", controller: "Home")]
        //[Remote(action: "CheckExistingID", controller: "Committees", ErrorMessage = "المستخدم مسجل في الجنة")]
        [Required(ErrorMessage =" الرجاء ادخال هوية الموظف")]
        [MinLength(10,ErrorMessage = "الرجاء ادخال 10 ارقام")]
        [MaxLength(10,ErrorMessage = "الرجاء ادخال 10 ارقام")]
        [Display(Name = "رقم الهوية")]
        public string HR_EMP_NO { get; set; }
        public string EmpName { get; set; }
        [NotMapped]
        public string LevelName { get; set; }
        [ForeignKey("CommitteeResponsibilitie")]
        [Required(ErrorMessage = "الرجاء اختيار الوظيفة")]
        [Display(Name = "الوظيفة")]
        public int? CommitteeResponsibilitieId { get; set; }

        [Display(Name = "فعال")]
        public Boolean IsActive { get; set; }
        [ForeignKey("CommitteeEmpState")]
        [Required(ErrorMessage = "الرجاء اختيار الحالة")]
        [Display(Name = "الحالة")]
        public int? CommitteeEmpStateID { get; set; } = 1;
        [Display(Name = "المنطقة")]
        public int HR_MJR_ST_ID { get; set; }

        [NotMapped]
        [Display(Name = "المنطقة")]
        public string MJR_NAME { get; set; }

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


        public CommitteeResponsibilities CommitteeResponsibilitie { get; set; }
        public CommitteeEmpStates CommitteeEmpState { get; set; }

    }
}
