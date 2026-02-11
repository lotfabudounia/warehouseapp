
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Stocks.Services.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Stocks.Services.Data
{
    public class StocksDbContext : DbContext
    {
        public StocksDbContext(DbContextOptions<StocksDbContext> options)
            : base(options)
        {
            this.Database.SetCommandTimeout(180); // 180 ثانية
        }
        public DbSet<Items> Item { get; set; }
        public DbSet<ItemsGroups> ItemsGroup { get; set; }
        public DbSet<ItemsTypes> ItemsType { get; set; }
        public DbSet<Warehouses> Warehouse { get; set; }
        public DbSet<WarehouseNatures> WarehouseNature { get; set; }
        public DbSet<WarehouseOfficials> WarehouseOfficial { get; set; }
        public DbSet<WarehouseOfficialTypes> WarehouseOfficialType { get; set; }
        public DbSet<WarehousesCategorys> WarehousesCategory { get; set; }
        public DbSet<Attributes> Attribute { get; set; }
        public DbSet<AttributesValues> AttributesValue { get; set; }
        public DbSet<GroupCategorys> GroupCategory { get; set; }
        public DbSet<Mensurations> Mensuration { get; set; }
        public DbSet<Movments> Movment { get; set; }
        public DbSet<Regions> Region { get; set; }
        public DbSet<MovementsItems> MovementsItem { get; set; }
        public DbSet<MovementsStatus> MovementStatus { get; set; }
        public DbSet<MovementsType> MovementType { get; set; }
        public DbSet<Suppliers> Supplier { get; set; }
        public DbSet<Committees> Committee { get; set; }
        public DbSet<CommitteeResponsibilities> CommitteeResponsibilitie { get; set; }
        public DbSet<CommitteeEmpStates> CommitteeEmpState { get; set; }
        public DbSet<HR_Employee> HR_Employees { get; set; }
        public DbSet<OldCustdy> OldCustdys { get; set; }
        public DbSet<ApproveMovementComitPath> ApproveMovementComitPaths { get; set; }
        public DbSet<Inventory> Inventorys { get; set; }
        public DbSet<InventoryType> InventoryTypes { get; set; }
        public DbSet<ItemQuantities> ItemsQuantities { get; set; }
        public DbSet<ItemsStatus> ItemStatus { get; set; }
        public DbSet<RequestMaster> RequestMasters { get; set; }
        public DbSet<RequestDetail> RequestDetail { get; set; }
        public DbSet<RequestMasterLog> RequestMasterLogs { get; set; }
        public DbSet<RequestDetailsLog> RequestDetailsLogs { get; set; }
        public DbSet<RequestStatus> RequestStatuss { get; set; }
        public DbSet<RequestBeneficiary> RequestBeneficiarys { get; set; }
        public DbSet<RequestStatusDetail> RequestStatusDetails { get; set; }
        public DbSet<MovementLogs> MovementLog { get; set; }
        public DbSet<Custdy> Custdys { get; set; }
        public DbSet<CustdysBy> CustdyBy { get; set; }
        public DbSet<TotalQuantities> TotalQuantitie { get; set; }
        public DbSet<TotalQuantitiesLogs> TotalQuantitiesLog { get; set; }
        public DbSet<MovementAllocationItems> MovementAllocationItem { get; set; }
        public DbSet<HR_MJR_ST> HR_MJR_STS { get; set; }
        public DbSet<Drivers> Driver { get; set; }
        public DbSet<CarsCompany> CarCompany { get; set; }
        public DbSet<Cars> Cars { get; set; }
        public DbSet<CarsColor> CarColor { get; set; }
        public DbSet<MovementAllocationItemsDelevriy> MovementAllocationItemsDelevriys { get; set; }
        public DbSet<MovementAllocationItemsStatus> MovementAllocationItemsStatuss { get; set; }
        public DbSet<StatusDelevriy> StatusDelevriys { get; set; }
        public DbSet<ItemDescription> ItemDescriptions { get; set; }
        public DbSet<STP_ST> STP_STVW { get; set; }
        public DbSet<STP_PRISN> STP_PRISN_VW { get; set; }
        public DbSet<SerialNumberToMovementItems> SerialNumberToMovementItem { get; set; }
        public DbSet<Vehicles> Vehicle { get; set; }
        public DbSet<CategoryCars> CategoryCar { get; set; }
        public DbSet<YearsTB> YearsTB { get; set; }
        public DbSet<VehiclesState> VehiclesStatus { get; set; }
        public DbSet<VehicleUseType> VehicleUseTypes { get; set; }
        public DbSet<MovementItemsAttributes> MovementItemsAttribute { get; set; }
        public DbSet<ItemsAttribute> ItemsAttributes { get; set; }
        public DbSet<ItemsAttributesValue> ItemsAttributesValue { get; set; }
        public DbSet<SupplyDepartments> SupplyDepartments { get; set; }
        public DbSet<ReturnRequestMaster> ReturnRequestMaster { get; set; }
        public DbSet<ReturnRequestDetails> ReturnRequestDetails { get; set; }
        public DbSet<ReturnRequestMasterStatus> ReturnRequestMasterStatus { get; set; }
        public DbSet<ReturnRequestDetailsStatus> ReturnRequestDetailsStatus { get; set; }
        public DbSet<ReasonsReturn> ReasonsReturn { get; set; }
        public DbSet<ReturnRequestMasterLog> ReturnRequestMasterLogs { get; set; }
        public DbSet<ReturnRequestDetailsLog> ReturnRequestDetailsLogs { get; set; }
        public DbSet<HoursTable> HoursTable { get; set; }
        public DbSet<HowReturn> HowReturn { get; set; }
        public DbSet<InventoryMaster> InventoryMaster { get; set; }
        public DbSet<InventoryCommittee> InventoryCommittee { get; set; }
        public DbSet<InventoryDetails> InventoryDetails { get; set; }
        public DbSet<InventoryMasterStatus> InventoryMasterStatus { get; set; }
        public DbSet<InventoryCommitteeStatus> InventoryCommitteeStatus { get; set; }
        public DbSet<InventoryMasterType> InventoryMasterType { get; set; }
        public DbSet<InventoryMasterLogs> InventoryMasterLogs { get; set; }
        public DbSet<InventoryCommitteeLogs> InventoryCommitteeLogs { get; set; }
        public DbSet<ReturnToWarehouse> ReturnToWarehouse { get; set; }
        public DbSet<ReturnToWarehouseStatus> ReturnToWarehouseStatus { get; set; }
        public DbSet<ReturnToWarehouseDetails> ReturnToWarehouseDetails { get; set; }
        public DbSet<ReturnToWarehouseLogs> ReturnToWarehouseLogs { get; set; }
        public DbSet<OpeningBalance> OpeningBalance { get; set; }
        public DbSet<SellReferenceDetailss> SellReferenceDetailss { get; set; }
        public DbSet<SellReferenceDetailsLogss> SellReferenceDetailsLogss { get; set; }
        public DbSet<SellReferenceDetailsStatuss> SellReferenceDetailsStatuss { get; set; }
        public DbSet<SellReferenceMasterss> SellReferenceMasterss { get; set; }
        public DbSet<SellReferenceMasterLogss> SellReferenceMasterLogss { get; set; }
        public DbSet<MaintenanceMasterStatuss> MaintenanceMasterStatuss { get; set; }
        public DbSet<MaintenanceDetailsStatus> MaintenanceDetailsStatus { get; set; }
        public DbSet<SellOrGiftMasters> SellOrGiftMasters { get; set; }
        public DbSet<SellOrGiftMasterStatuss> SellOrGiftMasterStatuss { get; set; }
        public DbSet<SellOrGiftMasterTypes> SellOrGiftMasterTypes { get; set; }
        public DbSet<ReasonsRefuse> ReasonsRefuse { get; set; }
        public DbSet<CustodyOn> CustodyOn { get; set; }
        public DbSet<VehicleRequestMaster> VehicleRequestMaster { get; set; }
        public DbSet<VehicleRequestMasterLogs> VehicleRequestMasterLogs { get; set; }
        public DbSet<VehicleRequestOfficialMasterStatus> VehicleRequestOfficialMasterStatus { get; set; }
        public DbSet<VehicleRequestCivilianMasterStatus> VehicleRequestCivilianMasterStatus { get; set; }
        public DbSet<VehicleRequestDetails> VehicleRequestDetails { get; set; }
        public DbSet<VehicleRequestDetailsLogs> VehicleRequestDetailsLogs { get; set; }
        public DbSet<VehiclesCivilCommittee> VehiclesCivilCommittee { get; set; }
        public DbSet<VehiclesDecisionCivilCommittee> VehiclesDecisionCivilCommittee { get; set; }
        public DbSet<VehiclesCivilCommitteeFrom> VehiclesCivilCommitteeFroms { get; set; }
        public DbSet<VehicleCustdyRejectedFromEmp> VehicleCustdyRejectedFromEmp { get; set; }
        public DbSet<VehicleRequestWarehousesMasterStatus> VehicleRequestWarehousesMasterStatus { get; set; }
        public DbSet<WarehouseExchangeOfficer> WarehouseExchangeOfficer { get; set; }
        public DbSet<ItemsOfDepartment> ItemsOfDepartment { get; set; }
        public DbSet<RequestTransferCustdyMaster> RequestTransferCustdyMaster { get; set; }
        public DbSet<RequestTransferCustdyMasterStatus> RequestTransferCustdyMasterStatus { get; set; }
        public DbSet<RequestTransferCustdyMasterLogs> RequestTransferCustdyMasterLogs { get; set; }
        public DbSet<RequestTransferCustdyDetails> RequestTransferCustdyDetails { get; set; }
        public DbSet<RequestTransferCustdyDetailsLogs> RequestTransferCustdyDetailsLogs { get; set; }
        public DbSet<RequestTransferCustdyDetailsStatus> RequestTransferCustdyDetailsStatus { get; set; }
        public DbSet<ReasonsTransfer> ReasonsTransfer { get; set; }
        public DbSet<MovementSupplyType> MovementSupplyType { get; set; }
        public DbSet<FormsNo> FormsNo { get; set; }
        public DbSet<City> City { get; set; }
        public DbSet<TaxValues> TaxValues { get; set; }
        public DbSet<MovementItemTerms> MovementItemTerms { get; set; }
        public DbSet<ReturnRequestCommittee> ReturnRequestCommittee { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<STP_ST>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("STP_ST_VW");
            });
            this.SeedLookups(builder);
        }

        private void SeedLookups(ModelBuilder builder)
        {
            List<CommitteeResponsibilities> CommitteeResponsibilitie = new List<CommitteeResponsibilities>();
            CommitteeResponsibilitie.Add(new CommitteeResponsibilities { ID = 1, Name = "رئيس اللجنة" });
            CommitteeResponsibilitie.Add(new CommitteeResponsibilities { ID = 2, Name = "عضو لجنة" });
            builder.Entity<CommitteeResponsibilities>().HasData(CommitteeResponsibilitie);

            List<CommitteeEmpStates> CommitteeEmpState = new List<CommitteeEmpStates>();
            CommitteeEmpState.Add(new CommitteeEmpStates { ID = 1, Name = "حاضر" });
            CommitteeEmpState.Add(new CommitteeEmpStates { ID = 2, Name = "مهمة" });
            CommitteeEmpState.Add(new CommitteeEmpStates { ID = 3, Name = "اجازة" });
            builder.Entity<CommitteeEmpStates>().HasData(CommitteeEmpState);


            //List<SupplyDepartments> supplyDepartments = new List<SupplyDepartments>();
            //supplyDepartments.Add(new SupplyDepartments { ID = 1, Name = "المساعد للشؤون الإدارية " });
            //supplyDepartments.Add(new SupplyDepartments { ID = 2, Name = "المساعد للشؤون الفنية" });
            //supplyDepartments.Add(new SupplyDepartments { ID = 3, Name = "المساعد للتأهيل والإصلاح" });
            //supplyDepartments.Add(new SupplyDepartments { ID = 4, Name = "الإدارة العامة لتقنية المعلومات" });
            //supplyDepartments.Add(new SupplyDepartments { ID = 5, Name = "الإدارة العامة للإتصالات" });
            //supplyDepartments.Add(new SupplyDepartments { ID = 6, Name = "إدارة الأمن السيبراني" });
            //builder.Entity<SupplyDepartments>().HasData(supplyDepartments);


            //List<CustdysBy> custdysBy = new List<CustdysBy>();
            //custdysBy.Add(new CustdysBy { ID = 1, Name = "توريد" });
            //custdysBy.Add(new CustdysBy { ID = 2, Name = "طلب صرف" });
            //custdysBy.Add(new CustdysBy { ID = 3, Name = "مناقلة" });
            //custdysBy.Add(new CustdysBy { ID = 4, Name = "نقل أصناف موزعة" });
            //custdysBy.Add(new CustdysBy { ID = 6, Name = "رجيع" });
            //custdysBy.Add(new CustdysBy { ID = 7, Name = "رصيد إفتتاحي" });
            //custdysBy.Add(new CustdysBy { ID = 8, Name = "صيانة" }); 
            //builder.Entity<CustdysBy>().HasData(custdysBy);

            //List<RequestStatus> requestStatus = new List<RequestStatus>();
            //requestStatus.Add(new RequestStatus { Id = 1, StatusName = "لدى مدير الإدارة" });
            //requestStatus.Add(new RequestStatus { Id = 2, StatusName = "لدى مراقبة المخزون" });
            //requestStatus.Add(new RequestStatus { Id = 3, StatusName = "لدى أمين المستودع" });
            //requestStatus.Add(new RequestStatus { Id = 4, StatusName = "طلب مناقلة من مستودع لآخر" });
            //requestStatus.Add(new RequestStatus { Id = 5, StatusName = "رفض الطلب من قبل مراقبة المخزون" });
            //requestStatus.Add(new RequestStatus { Id = 6, StatusName = "تم الصرف" });
            //requestStatus.Add(new RequestStatus { Id = 7, StatusName = "تم الرفض من قبل مدير الإدارة" });
            //requestStatus.Add(new RequestStatus { Id = 8, StatusName = "تم تجهيز الأصناف" });
            //requestStatus.Add(new RequestStatus { Id = 9, StatusName = "لدى صاحب الصلاحية" });
            //requestStatus.Add(new RequestStatus { Id = 10, StatusName = "تم إلغاء الطلب" }); 
            //builder.Entity<RequestStatus>().HasData(requestStatus);


            //List<MovementsType> MovementsTypes = new List<MovementsType>();
            //MovementsTypes.Add(new MovementsType { ID = 1, Name = "توريد" });
            //MovementsTypes.Add(new MovementsType { ID = 2, Name = "صرف" });
            //MovementsTypes.Add(new MovementsType { ID = 3, Name = "رجيع" });
            //MovementsTypes.Add(new MovementsType { ID = 4, Name = "رصيد إفتتاحي" });
            //MovementsTypes.Add(new MovementsType { ID = 5, Name = "صيانة" });
            //builder.Entity<MovementsType>().HasData(MovementsTypes);


            //List<GroupCategorys> GroupCategory = new List<GroupCategorys>();
            //GroupCategory.Add(new GroupCategorys { GroupCategoryId = 3, GroupCategoryName = "مستودعي" });
            //GroupCategory.Add(new GroupCategorys { GroupCategoryId = 4, GroupCategoryName = "خدمة" });
            //GroupCategory.Add(new GroupCategorys { GroupCategoryId = 5, GroupCategoryName = "قياسي" });
            //GroupCategory.Add(new GroupCategorys { GroupCategoryId = 6, GroupCategoryName = "تجريبي" });
            //builder.Entity<GroupCategorys>().HasData(GroupCategory);


            //List<WarehouseNatures> warehouseNatures = new List<WarehouseNatures>();
            //warehouseNatures.Add(new WarehouseNatures { WarehouseNatureID = 2, WarehouseNatureName = "مستودع نظامي" });
            //warehouseNatures.Add(new WarehouseNatures { WarehouseNatureID = 3, WarehouseNatureName = "ساحة إستلام" });
            //warehouseNatures.Add(new WarehouseNatures { WarehouseNatureID = 4, WarehouseNatureName = "مستودع رجيع" });
            //warehouseNatures.Add(new WarehouseNatures { WarehouseNatureID = 6, WarehouseNatureName = "غير نظامي" });
            //builder.Entity<WarehouseNatures>().HasData(warehouseNatures);


            //List<RequestBeneficiary> RequestBeneficiarys = new List<RequestBeneficiary>();
            //RequestBeneficiarys.Add(new RequestBeneficiary { Id = 1, BeneficiaryName = "موظف" });
            //RequestBeneficiarys.Add(new RequestBeneficiary { Id = 2, BeneficiaryName = "إدارة" });
            //RequestBeneficiarys.Add(new RequestBeneficiary { Id = 3, BeneficiaryName = "مستودع" });
            //builder.Entity<RequestBeneficiary>().HasData(RequestBeneficiarys);


            //List<InventoryMasterType> InventoryMasterTypes = new List<InventoryMasterType>();
            //InventoryMasterTypes.Add(new InventoryMasterType { ID = 1, Name = "كلي" });
            //InventoryMasterTypes.Add(new InventoryMasterType { ID = 2, Name = "جزئي" });
            //builder.Entity<InventoryMasterType>().HasData(InventoryMasterTypes);


            //List<VehicleUseType> VehicleUseTypes = new List<VehicleUseType>();
            //VehicleUseTypes.Add(new VehicleUseType { ID = 1, Name = "رسمية" });
            //VehicleUseTypes.Add(new VehicleUseType { ID = 2, Name = "مدنية" });
            //builder.Entity<VehicleUseType>().HasData(VehicleUseTypes);

            //List<InventoryType> InventoryTypes = new List<InventoryType>();
            //InventoryTypes.Add(new InventoryType { Id = 1, InventoryTypeName = "جرد لإستلام مؤقت تحت الفحص لمأمور الساحة" });
            //InventoryTypes.Add(new InventoryType { Id = 2, InventoryTypeName = "جرد لإستلام مؤقت بعد الفحص لمأمور الساحة" });
            //InventoryTypes.Add(new InventoryType { Id = 3, InventoryTypeName = "جرد امين المستودع" });
            //builder.Entity<InventoryType>().HasData(InventoryTypes);


            //List<WarehouseOfficialTypes> warehouseOfficialTypes = new List<WarehouseOfficialTypes>();
            //warehouseOfficialTypes.Add(new WarehouseOfficialTypes { WarehouseOfficialTypeID = 4, WarehouseOfficialTypeName = "مدير المستودع" });
            //warehouseOfficialTypes.Add(new WarehouseOfficialTypes { WarehouseOfficialTypeID = 5, WarehouseOfficialTypeName = "أمين مستودع" });
            //warehouseOfficialTypes.Add(new WarehouseOfficialTypes { WarehouseOfficialTypeID = 6, WarehouseOfficialTypeName = "مأمور ساحة إستلام" });
            //warehouseOfficialTypes.Add(new WarehouseOfficialTypes { WarehouseOfficialTypeID = 10, WarehouseOfficialTypeName = "بديل أمين المستودع" });
            //warehouseOfficialTypes.Add(new WarehouseOfficialTypes { WarehouseOfficialTypeID = 12, WarehouseOfficialTypeName = "مدير الصيانة في مستودع الرجيع" });
            //warehouseOfficialTypes.Add(new WarehouseOfficialTypes { WarehouseOfficialTypeID = 14, WarehouseOfficialTypeName = "مسؤول الصرف" });
            //warehouseOfficialTypes.Add(new WarehouseOfficialTypes { WarehouseOfficialTypeID = 17, WarehouseOfficialTypeName = "صاحب الصلاحية" });
            //warehouseOfficialTypes.Add(new WarehouseOfficialTypes { WarehouseOfficialTypeID = 19, WarehouseOfficialTypeName = "مراقب مخزون" });
            //builder.Entity<WarehouseOfficialTypes>().HasData(warehouseOfficialTypes);


            //List<ItemsTypes> itemsTypes = new List<ItemsTypes>();
            //itemsTypes.Add(new ItemsTypes { Id = 8, Name = "مستديم" });
            //itemsTypes.Add(new ItemsTypes { Id = 9, Name = "مستهلك" });
            //itemsTypes.Add(new ItemsTypes { Id = 10, Name = "طارئ" });
            //builder.Entity<ItemsTypes>().HasData(itemsTypes);



            //List<ReturnToWarehouseStatus> returnToWarehouseStatus = new List<ReturnToWarehouseStatus>();
            //returnToWarehouseStatus.Add(new ReturnToWarehouseStatus { ID = 1, Name = "تم إختيار المستودع والأصناف" });
            //returnToWarehouseStatus.Add(new ReturnToWarehouseStatus { ID = 2, Name = "تم تسليم الأصناف بنجاح" });
            //builder.Entity<ReturnToWarehouseStatus>().HasData(returnToWarehouseStatus);

            //List<InventoryCommitteeStatus> inventoryCommitteeStatus = new List<InventoryCommitteeStatus>();
            //inventoryCommitteeStatus.Add(new InventoryCommitteeStatus { ID = 1, Name = "تحت الإجراء" });
            //inventoryCommitteeStatus.Add(new InventoryCommitteeStatus { ID = 2, Name = "تم الجرد" });
            //inventoryCommitteeStatus.Add(new InventoryCommitteeStatus { ID = 3, Name = "رفض الجرد" });
            //builder.Entity<InventoryCommitteeStatus>().HasData(inventoryCommitteeStatus);

            //List<InventoryMasterStatus> inventoryMasterStatus = new List<InventoryMasterStatus>();
            //inventoryMasterStatus.Add(new InventoryMasterStatus { ID = 1, Name = "تم تحديد موعد الجرد" });
            //inventoryMasterStatus.Add(new InventoryMasterStatus { ID = 2, Name = "تم الجرد و بإنتظار موافقة أعضاء لجنة الجرد" });
            //inventoryMasterStatus.Add(new InventoryMasterStatus { ID = 3, Name = "تم الجرد و بإنتظار إعتماد أمين المستودع" });
            //inventoryMasterStatus.Add(new InventoryMasterStatus { ID = 4, Name = "تم الجرد" });
            //builder.Entity<InventoryMasterStatus>().HasData(InventoryMasterStatus);

            //List<ReturnRequestDetailsStatus> returnRequestDetailsStatus = new List<ReturnRequestDetailsStatus>();
            //returnRequestDetailsStatus.Add(new ReturnRequestDetailsStatus { ID = 1, Name = "تحت الإجراء" });
            //returnRequestDetailsStatus.Add(new ReturnRequestDetailsStatus { ID = 2, Name = "صالحة" });
            //returnRequestDetailsStatus.Add(new ReturnRequestDetailsStatus { ID = 3, Name = "صيانة" });
            //returnRequestDetailsStatus.Add(new ReturnRequestDetailsStatus { ID = 4, Name = "بيع" });
            //returnRequestDetailsStatus.Add(new ReturnRequestDetailsStatus { ID = 5, Name = "تالف" });
            //builder.Entity<ReturnRequestDetailsStatus>().HasData(returnRequestDetailsStatus);


            //List<ReturnRequestMasterStatus> returnRequestMasterStatus = new List<ReturnRequestMasterStatus>();
            //returnRequestMasterStatus.Add(new ReturnRequestMasterStatus { ID = 1, Name = "لدى مدير الجهة المرجعة" });
            //returnRequestMasterStatus.Add(new ReturnRequestMasterStatus { ID = 2, Name = "بإنتظار تحديد موعد لفحص الأصناف" });
            //returnRequestMasterStatus.Add(new ReturnRequestMasterStatus { ID = 3, Name = "بإنتظار تحديد لجنة الفحص" });
            //returnRequestMasterStatus.Add(new ReturnRequestMasterStatus { ID = 4, Name = "لدى مسؤول لجنة الفحص" });
            //returnRequestMasterStatus.Add(new ReturnRequestMasterStatus { ID = 5, Name = "تم إصدار قرار لجنة الفحص للأصناف" });
            //returnRequestMasterStatus.Add(new ReturnRequestMasterStatus { ID = 6, Name = "رفض من قبل مدير الإدارة" });
            //returnRequestMasterStatus.Add(new ReturnRequestMasterStatus { ID = 7, Name = "تم رفض الطلب من قبل أمين المستودع" });
            //returnRequestMasterStatus.Add(new ReturnRequestMasterStatus { ID = 8, Name = "تم رفض الطلب من قبل لجنة الفحص" });
            //returnRequestMasterStatus.Add(new ReturnRequestMasterStatus { ID = 9, Name = "تم إدخال الأصناف لمستودع الرجيع" });
            //returnRequestMasterStatus.Add(new ReturnRequestMasterStatus { ID = 10, Name = "لدى أعضاء لجنة الفحص" });
            //returnRequestMasterStatus.Add(new ReturnRequestMasterStatus { ID = 11, Name = "تم رفض الطلب من قبل أعضاء لجنة الفحص" });
            //builder.Entity<ReturnRequestMasterStatus>().HasData(returnRequestMasterStatus);



            //List<VehiclesState> VehiclesStates = new List<VehiclesState>();
            //VehiclesStates.Add(new VehiclesState { ID = 1, Name = "جديد" });
            //VehiclesStates.Add(new VehiclesState { ID = 2, Name = "مستخدم" });
            //VehiclesStates.Add(new VehiclesState { ID = 3, Name = "متعطل" });
            //builder.Entity<VehiclesState>().HasData(VehiclesStates);

            //List<StatusDelevriy> StatusDelevriys = new List<StatusDelevriy>();
            //StatusDelevriys.Add(new StatusDelevriy { Id = 1, StatusName = "تم الإسناد للسائق" });
            //StatusDelevriys.Add(new StatusDelevriy { Id = 2, StatusName = "في إنتظار إستلام الأصناف من المستودع" });
            //StatusDelevriys.Add(new StatusDelevriy { Id = 3, StatusName = "تم الإستلام من المستودع المنقول منه" });
            //StatusDelevriys.Add(new StatusDelevriy { Id = 4, StatusName = "تم التسليم للمستودع المنقول إليه" });
            //builder.Entity<StatusDelevriy>().HasData(StatusDelevriys);


            //List<MovementAllocationItemsStatus> movementAllocationItemsStatus = new List<MovementAllocationItemsStatus>();
            //movementAllocationItemsStatus.Add(new MovementAllocationItemsStatus { ID = 2, Name = "جاهزة لإسناد الصنف للسائقين" });
            //movementAllocationItemsStatus.Add(new MovementAllocationItemsStatus { ID = 3, Name = "تم إسناد الأصناف للسائقين" });
            //builder.Entity<MovementAllocationItemsStatus>().HasData(movementAllocationItemsStatus);


            //List<ItemsStatus> itemsStatus = new List<ItemsStatus>();
            //itemsStatus.Add(new ItemsStatus { ID = 1, Name = "جديد" });
            //itemsStatus.Add(new ItemsStatus { ID = 2, Name = "رجيع" });
            //itemsStatus.Add(new ItemsStatus { ID = 3, Name = "صيانة" });
            //itemsStatus.Add(new ItemsStatus { ID = 4, Name = "مستعمل" });
            //itemsStatus.Add(new ItemsStatus { ID = 5, Name = "بيع" });
            //itemsStatus.Add(new ItemsStatus { ID = 6, Name = "تالف" });
            //itemsStatus.Add(new ItemsStatus { ID = 7, Name = "مجدد" });
            //itemsStatus.Add(new ItemsStatus { ID = 8, Name = "تم الإتلاف" });
            //itemsStatus.Add(new ItemsStatus { ID = 9, Name = "تم البيع" });
            //itemsStatus.Add(new ItemsStatus { ID = 10, Name = "تم هبة الصنف لجهة أخرى" });
            //builder.Entity<ItemsStatus>().HasData(itemsStatus);


            //List<MovementsStatus> movementsStatus = new List<MovementsStatus>();
            //movementsStatus.Add(new MovementsStatus { ID = 1, Name = "بإنتظار السمات و الأرقام التسلسلية", SortID = 1 });
            //movementsStatus.Add(new MovementsStatus { ID = 2, Name = "بإنتظار تأكيد الموعد", SortID = 3 });
            //movementsStatus.Add(new MovementsStatus { ID = 3, Name = "بإنتظار الإستلام المؤقت", SortID = 4 });
            //movementsStatus.Add(new MovementsStatus { ID = 4, Name = "الفحص و المعاينة", SortID = 5 });
            //movementsStatus.Add(new MovementsStatus { ID = 5, Name = "بإنتظار السمات و الأرقام التسلسلية", SortID = 6 });
            //movementsStatus.Add(new MovementsStatus { ID = 6, Name = "إستلام مؤقت بعد الفحص", SortID = 8 });
            //movementsStatus.Add(new MovementsStatus { ID = 7, Name = "أمين المستودع", SortID = 9 });
            //movementsStatus.Add(new MovementsStatus { ID = 8, Name = "تم التوريد", SortID = 10 });
            //movementsStatus.Add(new MovementsStatus { ID = 10, Name = "إنتظار قبول رئيس اللجنة", SortID = 7 });
            //movementsStatus.Add(new MovementsStatus { ID = 11, Name = "بإنتظار التوزيع", SortID = 2 });
            //movementsStatus.Add(new MovementsStatus { ID = 12, Name = "تم الرفض عند الإستلام المؤقت", SortID = 14 });
            //movementsStatus.Add(new MovementsStatus { ID = 13, Name = "تم الرفض عند الإستلام المؤقت بعد الفحص", SortID = 15 });
            //movementsStatus.Add(new MovementsStatus { ID = 14, Name = "تم رفض الطلب عند إستلام في المستودع", SortID = 15 });
            //movementsStatus.Add(new MovementsStatus { ID = 15, Name = "تم إلغاء طلب التوريد", SortID = 12 });
            //movementsStatus.Add(new MovementsStatus { ID = 16, Name = "بإنتظار السمات و الأرقام التسلسلية", SortID = 11 });
            //movementsStatus.Add(new MovementsStatus { ID = 17, Name = "لدى مدير المستودع", SortID = 13 });
            //movementsStatus.Add(new MovementsStatus { ID = 18, Name = "تم الرفض من قبل لجنة الفحص", SortID = 16 });
            //movementsStatus.Add(new MovementsStatus { ID = 19, Name = "بإنتظار إجراء العضو الفني", SortID = 8 });
            //movementsStatus.Add(new MovementsStatus { ID = 20, Name = "بإنتظار إجراء المدير المباشر للعضو الفني", SortID = 9 });
            //movementsStatus.Add(new MovementsStatus { ID = 21, Name = "بإنتظار إجراء مدير ساحة الإستلام", SortID = 10 });
            //movementsStatus.Add(new MovementsStatus { ID = 22, Name = "بإنتظار الإستلام", SortID = 12 });
            //movementsStatus.Add(new MovementsStatus { ID = 23, Name = "تم إستلام التوريد", SortID = 13 });
            //movementsStatus.Add(new MovementsStatus { ID = 24, Name = "بإنتظار موافقة مدير الجهة المستلمة", SortID = 11 });
            //builder.Entity<MovementsStatus>().HasData(movementsStatus);


            List<Mensurations> Mensuration = new List<Mensurations>();
            Mensuration.Add(new Mensurations { MensurationID = 1, MensurationName = "Pice" }); 
            builder.Entity<Mensurations>().HasData(Mensuration);

            List<RequestStatusDetail> requestStatusDetail = new List<RequestStatusDetail>();
            requestStatusDetail.Add(new RequestStatusDetail { Id = 1, StatusName = "قيد الإجراء" });
            requestStatusDetail.Add(new RequestStatusDetail { Id = 2, StatusName = "تم قبول الطلب" });
            requestStatusDetail.Add(new RequestStatusDetail { Id = 3, StatusName = "تم قبول الطلب مع تغيير الكمية" });
            requestStatusDetail.Add(new RequestStatusDetail { Id = 4, StatusName = "تم رفض الطلب" });
            builder.Entity<RequestStatusDetail>().HasData(requestStatusDetail);

            List<RequestTransferCustdyMasterStatus> requestTransferCustdyMasterStatus = new List<RequestTransferCustdyMasterStatus>();
            requestTransferCustdyMasterStatus.Add(new RequestTransferCustdyMasterStatus { Id = 1, StatusName = "في إنتظار قرار المدير المباشر" });
            requestTransferCustdyMasterStatus.Add(new RequestTransferCustdyMasterStatus { Id = 2, StatusName = "تم الرفض من قبل المدير المباشر" });
            requestTransferCustdyMasterStatus.Add(new RequestTransferCustdyMasterStatus { Id = 3, StatusName = "في إنتظار تسليم العهدة" });
            requestTransferCustdyMasterStatus.Add(new RequestTransferCustdyMasterStatus { Id = 4, StatusName = "تم رفض إستلام العهدة" });
            requestTransferCustdyMasterStatus.Add(new RequestTransferCustdyMasterStatus { Id = 5, StatusName = "تم نقل العهدة" });
            builder.Entity<RequestTransferCustdyMasterStatus>().HasData(requestTransferCustdyMasterStatus);

            List<RequestTransferCustdyDetailsStatus> requestTransferCustdyDetailsStatus = new List<RequestTransferCustdyDetailsStatus>();
            requestTransferCustdyDetailsStatus.Add(new RequestTransferCustdyDetailsStatus { Id = 1, StatusName = "تحت الإجراء" });
            requestTransferCustdyDetailsStatus.Add(new RequestTransferCustdyDetailsStatus { Id = 2, StatusName = "تم الرفض" });
            requestTransferCustdyDetailsStatus.Add(new RequestTransferCustdyDetailsStatus { Id = 3, StatusName = "تم القبول" });
            builder.Entity<RequestTransferCustdyDetailsStatus>().HasData(requestTransferCustdyDetailsStatus);

            List<VehicleRequestWarehousesMasterStatus> vehicleRequestWarehousesMasterStatus = new List<VehicleRequestWarehousesMasterStatus>();
            vehicleRequestWarehousesMasterStatus.Add(new VehicleRequestWarehousesMasterStatus { Id = 1, Name = "مدير المستودعات" });
            vehicleRequestWarehousesMasterStatus.Add(new VehicleRequestWarehousesMasterStatus { Id = 2, Name = "تم رفض الطلب من قبل مدير المستودعات" });
            vehicleRequestWarehousesMasterStatus.Add(new VehicleRequestWarehousesMasterStatus { Id = 3, Name = "مدير التموين في قيادة القوات" });
            vehicleRequestWarehousesMasterStatus.Add(new VehicleRequestWarehousesMasterStatus { Id = 4, Name = "تم رفض الطلب من قبل قيادة القوات" });
            vehicleRequestWarehousesMasterStatus.Add(new VehicleRequestWarehousesMasterStatus { Id = 5, Name = "أمين المستودع" });
            vehicleRequestWarehousesMasterStatus.Add(new VehicleRequestWarehousesMasterStatus { Id = 6, Name = "تم الصرف" });
            builder.Entity<VehicleRequestWarehousesMasterStatus>().HasData(vehicleRequestWarehousesMasterStatus);

            List<VehiclesCivilCommitteeFrom> VehiclesCivilCommitteeFroms = new List<VehiclesCivilCommitteeFrom>();
            VehiclesCivilCommitteeFroms.Add(new VehiclesCivilCommitteeFrom { Id = 1, Name = "سكرتير" });
            VehiclesCivilCommitteeFroms.Add(new VehiclesCivilCommitteeFrom { Id = 2, Name = "عضو من الأمن والحماية" });
            VehiclesCivilCommitteeFroms.Add(new VehiclesCivilCommitteeFrom { Id = 3, Name = "عضو من الحركة والنقل" });
            VehiclesCivilCommitteeFroms.Add(new VehiclesCivilCommitteeFrom { Id = 4, Name = "عضو من الشؤون الإدارية" });
            VehiclesCivilCommitteeFroms.Add(new VehiclesCivilCommitteeFrom { Id = 5, Name = "نائب المدير العام" });
            builder.Entity<VehiclesCivilCommitteeFrom>().HasData(VehiclesCivilCommitteeFroms);

            List<VehicleRequestCivilianMasterStatus> vehicleRequestCivilianMasterStatus = new List<VehicleRequestCivilianMasterStatus>();
            vehicleRequestCivilianMasterStatus.Add(new VehicleRequestCivilianMasterStatus { Id = 1, Name = "لدى مدير الجهة" });
            vehicleRequestCivilianMasterStatus.Add(new VehicleRequestCivilianMasterStatus { Id = 2, Name = "تم رفض الطلب من قبل مدير الجهة" });
            vehicleRequestCivilianMasterStatus.Add(new VehicleRequestCivilianMasterStatus { Id = 3, Name = "لدى مدير الشؤون الإدارية" });
            vehicleRequestCivilianMasterStatus.Add(new VehicleRequestCivilianMasterStatus { Id = 4, Name = "تم رفض الطلب من قبل مدير الشؤون الإدارية" });
            vehicleRequestCivilianMasterStatus.Add(new VehicleRequestCivilianMasterStatus { Id = 5, Name = "لدى اللجنة" });
            vehicleRequestCivilianMasterStatus.Add(new VehicleRequestCivilianMasterStatus { Id = 6, Name = "تم رفض الطلب من قبل اللجنة" });
            vehicleRequestCivilianMasterStatus.Add(new VehicleRequestCivilianMasterStatus { Id = 7, Name = "لدى مراقب المخزون" });
            vehicleRequestCivilianMasterStatus.Add(new VehicleRequestCivilianMasterStatus { Id = 8, Name = "تم إقتراح المركبة" });
            vehicleRequestCivilianMasterStatus.Add(new VehicleRequestCivilianMasterStatus { Id = 9, Name = "تم رفض المركبة المقترحة 3 مرات و بذلك إلغي الطلب" });
            vehicleRequestCivilianMasterStatus.Add(new VehicleRequestCivilianMasterStatus { Id = 10, Name = "لدى مدير المستودع" });
            vehicleRequestCivilianMasterStatus.Add(new VehicleRequestCivilianMasterStatus { Id = 11, Name = "لدى أمين المستودع" });
            vehicleRequestCivilianMasterStatus.Add(new VehicleRequestCivilianMasterStatus { Id = 12, Name = "تم الصرف" });
            builder.Entity<VehicleRequestCivilianMasterStatus>().HasData(vehicleRequestCivilianMasterStatus);

            List<VehicleRequestOfficialMasterStatus> vehicleRequestOfficialMasterStatus = new List<VehicleRequestOfficialMasterStatus>();
            vehicleRequestOfficialMasterStatus.Add(new VehicleRequestOfficialMasterStatus { Id = 1, Name = "لدى مدير الجهة" });
            vehicleRequestOfficialMasterStatus.Add(new VehicleRequestOfficialMasterStatus { Id = 2, Name = "تم رفض الطلب من قبل مدير الجهة" });
            vehicleRequestOfficialMasterStatus.Add(new VehicleRequestOfficialMasterStatus { Id = 3, Name = "لدى مدير الشؤون الإدارية" });
            vehicleRequestOfficialMasterStatus.Add(new VehicleRequestOfficialMasterStatus { Id = 4, Name = "تم رفض الطلب من قبل مدير الشؤون الإدارية" });
            vehicleRequestOfficialMasterStatus.Add(new VehicleRequestOfficialMasterStatus { Id = 5, Name = "لدى مدير التموين" });
            vehicleRequestOfficialMasterStatus.Add(new VehicleRequestOfficialMasterStatus { Id = 6, Name = "تم رفض الطلب من قبل مدير التموين" });
            vehicleRequestOfficialMasterStatus.Add(new VehicleRequestOfficialMasterStatus { Id = 7, Name = "لدى أمين المستودع" });
            vehicleRequestOfficialMasterStatus.Add(new VehicleRequestOfficialMasterStatus { Id = 8, Name = "تم الصرف" });
            builder.Entity<VehicleRequestOfficialMasterStatus>().HasData(vehicleRequestOfficialMasterStatus);

            List<MaintenanceDetailsStatus> MaintenanceDetailsStatu = new List<MaintenanceDetailsStatus>();
            MaintenanceDetailsStatu.Add(new MaintenanceDetailsStatus { Id = 1, Name = "اختر" });
            MaintenanceDetailsStatu.Add(new MaintenanceDetailsStatus { Id = 2, Name = "تم إسناد الصنف للمختص الفني" });
            MaintenanceDetailsStatu.Add(new MaintenanceDetailsStatus { Id = 3, Name = "إكتمال الصيانة من المختص الفني" });
            MaintenanceDetailsStatu.Add(new MaintenanceDetailsStatus { Id = 4, Name = "إرجاع الصنف من مدير الصيانة" });
            MaintenanceDetailsStatu.Add(new MaintenanceDetailsStatus { Id = 5, Name = "تم إكمال الصيانة" });
            builder.Entity<MaintenanceDetailsStatus>().HasData(MaintenanceDetailsStatu);

            List<MaintenanceMasterStatuss> MaintenanceMasterStatus = new List<MaintenanceMasterStatuss>();
            MaintenanceMasterStatus.Add(new MaintenanceMasterStatuss { Id = 1, Name = "اختر" });
            MaintenanceMasterStatus.Add(new MaintenanceMasterStatuss { Id = 2, Name = "تم الإستلام من قبل مدير الصيانة" });
            MaintenanceMasterStatus.Add(new MaintenanceMasterStatuss { Id = 3, Name = "تم توجيه الأصناف لمختصين الصيانة" });
            MaintenanceMasterStatus.Add(new MaintenanceMasterStatuss { Id = 4, Name = "تمت الصيانة" });
            builder.Entity<MaintenanceMasterStatuss>().HasData(MaintenanceMasterStatus);


            List<SellOrGiftMasterTypes> SellOrGiftMasterType = new List<SellOrGiftMasterTypes>();
            SellOrGiftMasterType.Add(new SellOrGiftMasterTypes { Id = 1, TypeName = "هبة" });
            SellOrGiftMasterType.Add(new SellOrGiftMasterTypes { Id = 2, TypeName = "بيع" });
            builder.Entity<SellOrGiftMasterTypes>().HasData(SellOrGiftMasterType);

            List<SellOrGiftMasterStatuss> SellOrGiftMasterStatus = new List<SellOrGiftMasterStatuss>();
            SellOrGiftMasterStatus.Add(new SellOrGiftMasterStatuss { Id = 1, StatusName = "بإنتظار التسليم" });
            SellOrGiftMasterStatus.Add(new SellOrGiftMasterStatuss { Id = 2, StatusName = "تم التسليم" });
            builder.Entity<SellOrGiftMasterStatuss>().HasData(SellOrGiftMasterStatus);


            List<SellReferenceDetailsStatuss> SellReferenceDetailsStatus = new List<SellReferenceDetailsStatuss>();
            SellReferenceDetailsStatus.Add(new SellReferenceDetailsStatuss { ID = 1, Name = "عرض للهبة" });
            SellReferenceDetailsStatus.Add(new SellReferenceDetailsStatuss { ID = 2, Name = "هبة" });
            SellReferenceDetailsStatus.Add(new SellReferenceDetailsStatuss { ID = 3, Name = "بيع" });
            builder.Entity<SellReferenceDetailsStatuss>().HasData(SellReferenceDetailsStatus);


            List<ReasonsRefuse> ReasonsRefuses = new List<ReasonsRefuse>();
            ReasonsRefuses.Add(new ReasonsRefuse { ID = 1, Name = "إختر" });
            ReasonsRefuses.Add(new ReasonsRefuse { ID = 2, Name = "لعدم توفر الكمية" });
            ReasonsRefuses.Add(new ReasonsRefuse { ID = 3, Name = "تم الصرف مسبقا" });
            builder.Entity<ReasonsRefuse>().HasData(ReasonsRefuses);


            List<CustodyOn> CustodyOns = new List<CustodyOn>();
            CustodyOns.Add(new CustodyOn { ID = 1, Name = "عهدة إدارة" });
            CustodyOns.Add(new CustodyOn { ID = 2, Name = "عهدة موظف" });
            builder.Entity<CustodyOn>().HasData(CustodyOns);
        }


    }
}
