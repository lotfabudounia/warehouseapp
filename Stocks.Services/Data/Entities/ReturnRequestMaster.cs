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
    public class ReturnRequestMaster
    {
        [Key]
        public int ID { get; set; }

        [Display(Name = "هوية المدير المباشر")]
        public string ManagerNationalID { get; set; }

        [Display(Name = "إسم المدير المباشر")]
        public string ManagerName { get; set; }

        [Display(Name = "رقم الهوية")]
        public string NationalID { get; set; }

        [Display(Name = "الإدارة")]
        public int STP_ST_ID { get; set; }

        [ForeignKey("Warehouse")]
        [Display(Name = "مستودع الرجيع")]
        public long WarehouseID { get; set; }

        [ForeignKey("RequestBeneficiarys")]
        [Display(Name = "المستفيد من الطلب")]
        public int RequestBeneficiaryID { get; set; }

        [Display(Name = "الإدارة المسؤوله")]
        public int DepartmentIDLVL1 { get; set; }

        [Display(Name = "الرتبة")]
        public int LevelId { get; set; }

        [Display(Name = "المسمى الوظيفي")]
        public int HR_JB_PSTN_ID { get; set; }

        [StringLength(10)]
        [Display(Name = "رقم الجوال")]
        public string Mobail { get; set; }

        [Required]
        [Display(Name = "موعد الإرجاع ميلادي")]
        [DisplayFormat(DataFormatString = "{0:yyyy/MM/dd}", ApplyFormatInEditMode = true)]
        public DateTime ReturnDateG { get; set; }

        [Display(Name = "موعد الإرجاع هجري")]
        public string ReturnDateH { get; set; }

        [NotMapped]
        [Display(Name = "السعر الإجمالي")]
        public string TotalPriceForAll { get; set; }

        [NotMapped]
        [Display(Name = "موعد الإرجاع")]
        public string ReturnDate { get; set; }

        [ForeignKey("returnRequestMasterStatus")]
        [Display(Name = "حالة الطلب")]
        public int StatusID { get; set; }

        [ForeignKey("ItemsGroup")]
        [Display(Name = "المجموعة")]
        public int ItemsGroupID { get; set; }

        [ForeignKey("HoursTable")]
        [Display(Name = "من الساعة")]
        public Nullable<int> FromHourID { get; set; }

        [ForeignKey("HoursTable2")]
        [Display(Name = "إلى الساعة")]
        public Nullable<int> ToHourID { get; set; }

        [ForeignKey("HowReturn")]
        [Display(Name = "طريقة الإرجاع")]
        public Nullable<int> HowReturnID { get; set; }

        [Display(Name = "سبب الرفض")]
        public string ReasonReject { get; set; }

        [NotMapped]
        [Display(Name = "عدد الموافقين من لجنة الفحص")]
        public int ApprovedCount { get; set; }

        [NotMapped]
        [Display(Name = "الإدارة")]
        public string DepartmentName { get; set; }

        [NotMapped]
        [Display(Name = "الاسم")]
        public string FullName { get; set; }
        [NotMapped]
        [Display(Name = "الرتبة")]
        public string LevelName { get; set; }

        [NotMapped]
        [Display(Name = "المسمى الوظيفي")]
        public string HR_JB_PSTN_Name { get; set; }

        [NotMapped]
        [Display(Name = "الإيميل")]
        public string Email { get; set; }

        [NotMapped]
        [Display(Name = "حالة الطلب")]
        public string StatusName { get; set; }

        [StringLength(500)]
        [Display(Name = "سبب الرفض")]
        public string ReasonRefuse { get; set; }

        [Display(Name = "مسؤول لجنة الفحص")]
        public string NationalIdCommittee { get; set; }

        [Display(Name = "إسم مسؤول لجنة الفحص")]
        public string NameCommittee { get; set; }

        [NotMapped]
        [Display(Name = "مسؤول لجنة الفحص")]
        public string NationalNameCommittee { get; set; }

        [NotMapped]
        [Display(Name = "المسئول في الجهة المرجعة")]
        public string SinMngRequester { get; set; }

        [NotMapped]
        [Display(Name = "توقيع المستلم ")]
        public string SinRecived { get; set; }

        [NotMapped]
        [Display(Name = "توقيع مدير المستودع")]
        public string SinMngWarehouse { get; set; }

        [NotMapped]
        [Display(Name = "توقيع صاحب الصلاحية")]
        public string SinAuthority { get; set; }

        [NotMapped]
        [Display(Name = "توقيع مسؤول لجنة الفحص")]
        public string SinNameCommittee { get; set; }

        [Display(Name = "حالة الصيانة")]
        [ForeignKey("MaintenanceMasterStatuss")]
        public int MaintenanceMasterStatusId { get; set; }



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


        public Warehouses Warehouse { get; set; }
        public ItemsGroups ItemsGroup { get; set; }
        public RequestBeneficiary RequestBeneficiarys { get; set; }
        public ReturnRequestMasterStatus returnRequestMasterStatus { get; set; }
        public HoursTable HoursTable { get; set; }
        public HoursTable HoursTable2 { get; set; }
        public HowReturn HowReturn { get; set; }
        public MaintenanceMasterStatuss MaintenanceMasterStatuss { get; set; }


    }
}
