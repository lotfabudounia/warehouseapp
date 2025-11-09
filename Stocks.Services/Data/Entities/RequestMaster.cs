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
    public class RequestMaster
    {
		[Key]
		public int Id { get; set; }

		[Required]
		[ForeignKey("RequestStatuss")]
		[Display(Name = "حالة الطلب")]
		public int StatusID { get; set; }
		 
		[Required]
		[ForeignKey("RequestBeneficiarys")]
		[Display(Name = "مقدم الطلب")]
		public int RequestBeneficiaryID { get; set; }

		[Display(Name = "الإدراة المسؤولة عن صرف الطلب")]
		public int SupplyDepartmentsID { get; set; }

        [ForeignKey("ItemsGroup")]
        [Display(Name = "المجموعة")]
        public int GroupID { get; set; } = 2;   // القيمة الافتراضية 2
		[NotMapped]
		[Display(Name = "مسمى المجموعة")]
		public string ItemsGroupName { get; set; }

        [Display(Name = "هوية مقدم الطلب")]
		public string NationalID { get; set; }

		[Display(Name = "هوية المدير المباشر")]
		public string ManagerNationalID{ get; set; }

		[Display(Name = "إسم المدير المباشر")]
		public string ManagerName { get; set; }

		[Display(Name = "الإدارة")]
		public int DepartmentID { get; set; }

        [Display(Name = "الإدارة 1")]
        public int DepartmentID1 { get; set; }

        [Display(Name = "الإدارة 1")]
        public string DepartmentName1 { get; set; }

        [Display(Name = "الإدارة 2")]
        public int DepartmentID2 { get; set; }

        [Display(Name = "الإدارة 2")]
        public string DepartmentName2 { get; set; }

        [Display(Name = "الإدارة 3")]
        public int DepartmentID3 { get; set; }

        [Display(Name = "الإدارة 3")]
        public string DepartmentName3 { get; set; }

        [Display(Name = "الإدارة 4")]
        public int DepartmentID4 { get; set; }

        [Display(Name = "الإدارة 4")]
        public string DepartmentName4 { get; set; }

        [Display(Name = "الإدارة 5")]
        public int DepartmentID5 { get; set; }

        [Display(Name = "الإدارة 5")]
        public string DepartmentName5 { get; set; }

        [Display(Name = "الإدارة المسؤوله")]
		public int DepartmentIDLVL1 { get; set; }

		[Display(Name = "الرتبة")]
		public int LevelId { get; set; }
		 
		[Display(Name = "المسمى الوظيفي")]
		public int HR_JB_PSTN_ID { get; set; }

		[StringLength(10)]
		[Display(Name = "رقم الجوال")]
		public string Mobail { get; set; }


        [Display(Name = "هوية المستلم")]
        public string NationalIDRecipient { get; set; }


        [Display(Name = "إسم المستلم")]
        public string NameRecipient { get; set; }

        [StringLength(10)]
        [Display(Name = "رقم جوال المستلم")]
        public string MobailRecipient { get; set; }


        [Display(Name = "من المستودع")]
		[ForeignKey("FromWarehouse")]
		public long WarehouseID { get; set; }

		[NotMapped]
		[Display(Name = "من المستودع")]
		public string WarehouseName { get; set; }


		[Display(Name = "الطلب  لمستودع")] 
		public long ToWarehouseID { get; set; }

		[NotMapped]
		[Display(Name = "الطلب المستودع")]
		public string ToWarehouseName { get; set; }


		[Display(Name = "كورد التحقق")]
		public string ActivateCode { get; set; }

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

		[NotMapped]
		[Display(Name = "المستفيد من الطلب")]
		public string RequestBeneficiaryName { get; set; } 

		[NotMapped] 
		public string SendSMS { get; set; }

		[NotMapped]
		[Display(Name = "الإدارة")]
		public string SinMng { get; set; }

		[NotMapped]
		[Display(Name = "الإدارة")]
		public string SinMngWarehouse { get; set; }

		[NotMapped]
		[Display(Name = "الإدارة")]
		public string SinAmeenWarehouse { get; set; }

		[NotMapped]
		[Display(Name = "إسم الجهة الطالبة")]
		public string NameOfOwner { get; set; }

		[NotMapped]
		[Display(Name = "الإدارة")]
		public string SinRecive { get; set; }

        [StringLength(500)]
        [Display(Name = "مبرر الطلب")]
        public string ReasonRequest { get; set; }

        [Display(Name = "إرفاق ملف")]
        public string UploadAttach { get; set; }
		
        [NotMapped]
        [Display(Name = "Upload File")]
        public IFormFile ImageFile { get; set; }

        [StringLength(500)]
		[Display(Name = "سبب الرفض")]
		public string ReasonRefuse { get; set; }

		[Required]  
		[Display(Name = "من البوابة أم النظام")]
		public int RequestType { get; set; }

		[Display(Name = "السنة المالية")]
		public int FinanceYear { get; set; }
		 
		[Display(Name = "رقم نموذج 7")]
		public string NoForm7 { get; set; }

		[Display(Name = "تاريخ نموذج رقم 7")]
		public DateTime DateForm7 { get; set; }


		[NotMapped] 
		public string DateForm7S { get; set; }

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

		 
		public Warehouses FromWarehouse { get; set; } 
		public RequestStatus RequestStatuss { get; set; }
		public RequestBeneficiary RequestBeneficiarys { get; set; }
        [NotMapped]
        public DateTime ProcessingDate { get; set; }

        ////بيانات المستلم
         [NotMapped]
		[Display(Name = "إلى")]
        public string ToNationalID { get; set; }

        [NotMapped]
        [Display(Name = "أسم المستلم")]
        public string FullNameTo { get; set; }
        [NotMapped]
        [Display(Name = "رتبة المستلم")]
        public string LevelNameTo { get; set; }

        [NotMapped]
        [Display(Name = "المسمى الوظيفي")]
        public string HR_JB_PSTN_NameTo { get; set; }

        [NotMapped]
        [Display(Name = "رقم جوال المستلم")]
        public string MobileTo { get; set; }
        public ItemsGroups ItemsGroup { get; set; }
    }
}
