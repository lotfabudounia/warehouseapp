namespace Main.Services.Models
{
    public class MovementsEnums
    {
        public enum MovementsStatus
        {
            WaitingFeaturesSerialNumber = 1, //بإنتظار السمات و الأرقام التسلسلية
            WaitingAppointmentConfirmation = 2, //بإنتظار تأكيد الموعد
            AwaitingTemporaryReceipt = 3, //بإنتظار الإستلام المؤقت
            ExaminationInspection = 4, //الفحص و المعاينة     
            WaitingFeaturesSerialNumbers = 5, //بإنتظار السمات و الأرقام التسلسلية
            TemporaryReceiptAfterExamination = 6, //إستلام مؤقت بعد الفحص
            MngWarehouseInsallation1 = 25, //مدير ساحة الاستلام التصديق على نموذج رقم (1)
            Storekeeper = 7, //أمين المستودع
            SupplyDone = 8, //تم التوريد
            WaitingCommitteeManegerAccept = 10, //إنتظار قبول رئيس اللجنة
            AwaitingDistribution = 11, //بإنتظار التوزيع
            RejectedProvisionalReceipt = 12, //تم الرفض عند الإستلام المؤقت
            RejectedProvisionalReceiptAfterExamination = 13, //تم الرفض عند الإستلام المؤقت بعد الفحص
            RejectedReceiptWarehouse = 14, //تم رفض الطلب عند إستلام في المستودع
            RequisitionCncelled = 15, //تم إلغاء طلب التوريد
            WaitingFeatureSerialNumber = 16, //بإنتظار السمات و الأرقام التسلسلية
            WarehouseManager = 17, //لدى مدير المستودع
            RejectedExaminationCommittee = 18, //تم الرفض من قبل لجنة الفحص
            WaitingTechnicale = 19, //بإنتظار إجراء العضو الفني
            MngWaitingTechnicale = 20, //بإنتظار إجراء المدير المباشر للعضو الفني
            MngWarehouseInsallation = 21, //بإنتظار إجراء مدير ساحة الإستلام
            Recipient = 22, //بإنتظار الإستلام
            InstllationDone = 23, //تم التسليم
            InstallationRecipientMng = 24, //مدير الجهة المستلمة
            PermissionsUser = 26, //صاحب الصلاحية
        }
        public enum CommiteEmpStatus 
        {
        active=1,//حاضر
        Mission=2,//مهمة
        vaction=3//اجازة
        }
    }
}