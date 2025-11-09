using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class VehicleRequestMaster
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "النوع")]
        [ForeignKey("VehicleUseTypes")]
        public int VehicleUseTypesID { get; set; }

        [Display(Name = "حالة الطلب")]
        public int VehicleRequestOfficialMasterStatusID { get; set; }

        [Display(Name = "حالة الطلب")]
        public int VehicleRequestCivilianMasterStatusID { get; set; }
         
        [Display(Name = "حالة الطلب")]
        public int VehicleRequestWarehousesMasterStatusID { get; set; }

        [Display(Name = "رقم نموذج 7")]
        public string NoForm7 { get; set; }

        [Display(Name = "تاريخ نموذج رقم 7")]
        public DateTime DateForm7 { get; set; } 


        [Display(Name = "عدد القبول من اللجنة")]
        public int CountAccept { get; set; }

        [Display(Name = "عدد الرفض من اللجنة")]
        public int CountReject { get; set; }

        [Display(Name = "عدد الرفض من صاحب الطلب")]
        public int CountRejectFromEmp { get; set; }

        [NotMapped]
        [Display(Name = "حالة الطلب")]
        public string StatusName { get; set; }

        [Display(Name = "سبب الرفض")]
        public string ReasonRefuse { get; set; }

        [Display(Name = "هوية المدير المباشر")]
        public string ManagerNationalID { get; set; }

        [Display(Name = "إسم المدير المباشر")]
        public string ManagerName { get; set; }


        [Display(Name = "هوية مقدم الطلب")]
        public string NationalID { get; set; }

        [Display(Name = "إسم مقدم الطلب")]
        public string FullName { get; set; }

        [Display(Name = "رتبة مقدم الطلب")]
        public int LevelID { get; set; }

        [Display(Name = "رتبة مقدم الطلب")]
        public string LevelName { get; set; }

        [Display(Name = "المنطقة")]
        public int MJR_ST_ID { get; set; }

        [Display(Name = "المنطقة")]
        public string MJR_ST_NAME { get; set; }

        [Display(Name = "رقم الجوال")]
        public string Mobail { get; set; }

        [Display(Name = "الإدارة الرئيسية")]
        public int STP_ST_ID_LVL1 { get; set; }

        [Display(Name = "الإدارة الرئيسية")]
        public string STP_ST_Name_LVL1 { get; set; }

        [Display(Name = "الإدارة")]
        public int STP_ST_ID { get; set; }

        [Display(Name = "الإدارة")]
        public string STP_ST_Name { get; set; }

        [Display(Name = "الطلب لمستودع")]
        public bool RequestForWarehouse { get; set; }

        [Display(Name = "المستودع")]
        public long ToWarehouseID { get; set; }

        [NotMapped]
        [Display(Name = "المستودع الطالب")]
        public string ToWarehouseName { get; set; }

        [Display(Name = "من المستودع")]
        public long FromWarehouseID { get; set; }

        [NotMapped]
        [Display(Name = "من المستودع")]
        public string FromWarehouseName { get; set; }

        [NotMapped]
        [Display(Name = "قرار عضو اللجنة")]
        public bool CommitDone { get; set; }

        [Display(Name = "تحويل الطلب للجهاز الرئيسي")]
        public bool TransferRequest { get; set; }

        [Display(Name = "كورد التحقق")]
        public string ActivateCode { get; set; }

        public string CreatedBy { get; set; }
        public DateTime CreationDate { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }

        [NotMapped]
        [Display(Name = "تاريخ قبول المدير المباشر")]
        public string SinMng { get; set; }

        [NotMapped]
        [Display(Name = "تاريخ التسليم")]
        public string SinReceipt { get; set; }

        [NotMapped]
        [Display(Name = "تاريخ قبول مدير الشؤون الإدارية")]
        public string SinMngManegment { get; set; }

        public VehicleUseType VehicleUseTypes { get; set; }
    }
}
