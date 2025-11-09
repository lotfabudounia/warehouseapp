using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PgdPlatformSystems.Services
{
    public class SHAMELForm6
    {
        [Display(Name = "اسم مستودع")]
        public string DepartmentName { get; set; }

        [Display(Name = "التاريخ")]
        public string DocumentDate { get; set; }

        [Display(Name = "الجهة")]
        public string Entity { get; set; }

        [Display(Name = "اسم الصنف")]
        public string ItemName { get; set; }

        [Display(Name = "النوع وسنة الصنع")]
        public string ItemTypeManufacturedDate { get; set; }

        [Display(Name = "الرقم الخاص")]
        public string MainDocumentNumber { get; set; }

        [Display(Name = "ملاحظات")]
        public string Note { get; set; }

        [Display(Name = "رقم المبنى/الدور/الغرفة")]
        public string PremisesNumber { get; set; }

        [Display(Name = "الكمية")]
        public int Qty { get; set; }

        [Display(Name = "Recordkey")]
        public int Recordkey { get; set; }

        [Display(Name = "القسم")]
        public string Sector { get; set; }

        [Display(Name = "رقم القطعه")]
        public string SerialNumber { get; set; }

        [Display(Name = "مجموع القيمة")]
        public Decimal TotalAmount { get; set; }

        [Display(Name = "الوحدة")]
        public int UnitId { get; set; }

        [Display(Name = "سعر الوحدة")]
        public Decimal UnitPrice { get; set; }

        [Display(Name = "بموجب")]
        public string ApprovalDocumentType { get; set; }

        [Display(Name = "رقم الموجب")]
        public string ApprovalNumber { get; set; }

        [Display(Name = "تاريخ الموجب")]
        public string ApprovalDate { get; set; }

        [Display(Name = "الوارد من")]
        public string ApprovalSource { get; set; }

        [Display(Name = "تاريخ الاستلام")]
        public string ApprovalReceiveDate { get; set; }

        [Display(Name = "الجهة")]
        public string ApprovalDestination { get; set; }

        [Display(Name = "حالة الأصناف")]
        public string ApprovalStatus { get; set; }

        [Display(Name = "الاسم (عضو اللجنة1)")]
        public string ApprovalCommitteeName1 { get; set; }

        [Display(Name = "التوقيع (عضو اللجنة1)")]
        public string ApprovalCommitteeSignature1 { get; set; }

        [Display(Name = "الاسم (عضو اللجنة2)")]
        public string ApprovalCommitteeName2 { get; set; }

        [Display(Name = "التوقيع (عضو اللجنة2)")]
        public string ApprovalCommitteeSignature2 { get; set; }

        [Display(Name = "الاسم (عضو اللجنة3)")]
        public string ApprovalCommitteeName3 { get; set; }

        [Display(Name = "التوقيع (عضو اللجنة3)")]
        public string ApprovalCommitteeSignature3 { get; set; }

        [Display(Name = "الاسم (مأمور عهدة ساحة الاستلام)")]
        public string ApprovalWardenName { get; set; }

        [Display(Name = "التوقيع (مأمور عهدة ساحة الاستلام)")]
        public string ApprovalWardenSignature { get; set; }

        [Display(Name = "الاسم (رئيس اللجنة)")]
        public string ApprovalChiefName { get; set; }

        [Display(Name = "التوقيع (رئيس اللجنة)")]
        public string ApprovalChiefSignature { get; set; }
    }
}
