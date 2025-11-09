using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Stocks.Services.Migrations
{
    public partial class NewProject : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Attribute",
                columns: table => new
                {
                    AttributeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AttributeName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attribute", x => x.AttributeID);
                });

            migrationBuilder.CreateTable(
                name: "CarColor",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarColor", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "CarCompany",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarCompany", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "CategoryCar",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoryCar", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "CommitteeResponsibilitie",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommitteeResponsibilitie", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "CustdyBy",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustdyBy", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "CustodyOn",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustodyOn", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "FormsNo",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionID = table.Column<long>(type: "bigint", nullable: false),
                    FormNo = table.Column<int>(type: "int", nullable: false),
                    SerialNo = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    FinanceYear = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormsNo", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "GroupCategory",
                columns: table => new
                {
                    GroupCategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupCategoryName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupCategory", x => x.GroupCategoryId);
                });

            migrationBuilder.CreateTable(
                name: "HoursTable",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HoursTable", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "HowReturn",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HowReturn", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "HR_EmployeeVW",
                columns: table => new
                {
                    hrempid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nationalid = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    mobail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ctgryid = table.Column<int>(type: "int", nullable: false),
                    ctgryname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    hrgrdid = table.Column<int>(type: "int", nullable: false),
                    hrgrdname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    stts = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    stpstid = table.Column<int>(type: "int", nullable: false),
                    stpstname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    stpstdesc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    hrjbpstnid = table.Column<int>(type: "int", nullable: true),
                    hrjbpstnname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    stpstidlvl1 = table.Column<int>(type: "int", nullable: false),
                    stpstnamelvl1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    hrmjrstid = table.Column<int>(type: "int", nullable: false),
                    ismanager = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HR_EmployeeVW", x => x.hrempid);
                });

            migrationBuilder.CreateTable(
                name: "HR_MJR_ST_VW",
                columns: table => new
                {
                    STP_ST_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HR_MJR_ST_ID = table.Column<int>(type: "int", nullable: false),
                    Sec_unt_Nm = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Sec_unt_Ext_Nm = table.Column<int>(type: "int", nullable: false),
                    IsVisible = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HR_MJR_ST_VW", x => x.STP_ST_ID);
                });

            migrationBuilder.CreateTable(
                name: "InventoryCommitteeStatus",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryCommitteeStatus", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "InventoryMasterStatus",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryMasterStatus", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "InventoryMasterType",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryMasterType", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "InventoryTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InventoryTypeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ItemStatus",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DESC = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemStatus", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "ItemsType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Order = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemsType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceDetailsStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceDetailsStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceMasterStatuss",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceMasterStatuss", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Mensuration",
                columns: table => new
                {
                    MensurationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SHAMELUnitID = table.Column<int>(type: "int", nullable: false),
                    MensurationName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mensuration", x => x.MensurationID);
                });

            migrationBuilder.CreateTable(
                name: "MovementAllocationItemsStatuss",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovementAllocationItemsStatuss", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "MovementStatus",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SortID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovementStatus", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "MovementSupplyType",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovementSupplyType", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "MovementType",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovementType", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "OldCustdy_VW",
                columns: table => new
                {
                    SC_CSTDY_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LevelName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Workstate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MJR_ST_Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DepartmentName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GroupName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    No = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SER_NO = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OldCustdy_VW", x => x.SC_CSTDY_ID);
                });

            migrationBuilder.CreateTable(
                name: "ReasonsRefuse",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReasonsRefuse", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "ReasonsReturn",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReasonsReturn", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "ReasonsTransfer",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReasonsTransfer", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Region",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SHAMELId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MJR_ST_Code = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Region", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RequestBeneficiarys",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BeneficiaryName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestBeneficiarys", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RequestDetailsLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestMasterID = table.Column<int>(type: "int", nullable: false),
                    RequestDetailsID = table.Column<int>(type: "int", nullable: false),
                    NationalID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StatusIDOld = table.Column<int>(type: "int", nullable: false),
                    StatusID = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestDetailsLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RequestMasterLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestID = table.Column<int>(type: "int", nullable: false),
                    NationalID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StatusIDOld = table.Column<int>(type: "int", nullable: false),
                    StatusID = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestMasterLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RequestStatusDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestStatusDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RequestStatuss",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestStatuss", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RequestTransferCustdyDetailsLogs",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestTransferCustdyDetailsID = table.Column<int>(type: "int", nullable: false),
                    OldStatusID = table.Column<int>(type: "int", nullable: false),
                    StatusID = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestTransferCustdyDetailsLogs", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "RequestTransferCustdyDetailsStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestTransferCustdyDetailsStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RequestTransferCustdyMasterLogs",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestTransferCustdyMasterID = table.Column<int>(type: "int", nullable: false),
                    OldStatusID = table.Column<int>(type: "int", nullable: false),
                    StatusID = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestTransferCustdyMasterLogs", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "RequestTransferCustdyMasterStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestTransferCustdyMasterStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReturnRequestDetailsStatus",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StatusCode = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReturnRequestDetailsStatus", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "ReturnRequestMasterStatus",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReturnRequestMasterStatus", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "ReturnToWarehouseLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestID = table.Column<int>(type: "int", nullable: false),
                    NationalID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StatusIDOld = table.Column<int>(type: "int", nullable: false),
                    StatusID = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReturnToWarehouseLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReturnToWarehouseStatus",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReturnToWarehouseStatus", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "SellOrGiftMasterStatuss",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SellOrGiftMasterStatuss", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SellOrGiftMasterTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SellOrGiftMasterTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SellReferenceDetailsLogss",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MasterID = table.Column<long>(type: "bigint", nullable: false),
                    DetailsID = table.Column<long>(type: "bigint", nullable: false),
                    NationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SellReferenceDetailsLogss", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "SellReferenceDetailsStatuss",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SellReferenceDetailsStatuss", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "SellReferenceMasterLogss",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MasterID = table.Column<long>(type: "bigint", nullable: false),
                    NationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SellReferenceMasterLogss", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "StatusDelevriys",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StatusDelevriys", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "STP_PRISN_VW",
                columns: table => new
                {
                    STP_PRISN_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PRNT_PRISN_ID = table.Column<int>(type: "int", nullable: false),
                    CD = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NM_A = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NM_L = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DESC_A = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DESC_L = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LVL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SEC_UNT_ID = table.Column<int>(type: "int", nullable: false),
                    PRISN_TP = table.Column<int>(type: "int", nullable: false),
                    active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_STP_PRISN_VW", x => x.STP_PRISN_ID);
                });

            migrationBuilder.CreateTable(
                name: "STP_ST_VW",
                columns: table => new
                {
                    STP_ST_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PRNT_ST_ID = table.Column<int>(type: "int", nullable: true),
                    STP_PRISN_ID = table.Column<int>(type: "int", nullable: true),
                    CD = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TYP = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NM_A = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DESC_A = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LVL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HR_MJR_ST_ID = table.Column<int>(type: "int", nullable: false),
                    VSBL = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_STP_ST_VW", x => x.STP_ST_ID);
                });

            migrationBuilder.CreateTable(
                name: "Supplier",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobailNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Supplier", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "SupplyDepartments",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STP_ST_ID = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplyDepartments", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TaxValues",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaxValue = table.Column<int>(type: "int", nullable: false),
                    Avtive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaxValues", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TotalQuantitiesLog",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TotalQuantitiesId = table.Column<int>(type: "int", nullable: false),
                    OldQuantitie = table.Column<long>(type: "bigint", nullable: false),
                    NewQuantitie = table.Column<long>(type: "bigint", nullable: false),
                    LastDateUpdate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TotalQuantitiesLog", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "VehicleRequestCivilianMasterStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleRequestCivilianMasterStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehicleRequestDetailsLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VehicleRequestDetailsId = table.Column<long>(type: "bigint", nullable: false),
                    OldQuantity = table.Column<long>(type: "bigint", nullable: false),
                    NewQuantity = table.Column<long>(type: "bigint", nullable: false),
                    VehicleRequestStatusId = table.Column<long>(type: "bigint", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleRequestDetailsLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehicleRequestMasterLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VehicleRequestMasterId = table.Column<long>(type: "bigint", nullable: false),
                    VehicleRequestMasterStatusId = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleRequestMasterLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehicleRequestOfficialMasterStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleRequestOfficialMasterStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehicleRequestWarehousesMasterStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleRequestWarehousesMasterStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehiclesCivilCommitteeFroms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehiclesCivilCommitteeFroms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehiclesStatus",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehiclesStatus", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "VehicleUseTypes",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleUseTypes", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "WarehouseNature",
                columns: table => new
                {
                    WarehouseNatureID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WarehouseNatureName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WarehouseNature", x => x.WarehouseNatureID);
                });

            migrationBuilder.CreateTable(
                name: "WarehouseOfficialType",
                columns: table => new
                {
                    WarehouseOfficialTypeID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WarehouseOfficialTypeName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WarehouseOfficialType", x => x.WarehouseOfficialTypeID);
                });

            migrationBuilder.CreateTable(
                name: "WarehousesCategory",
                columns: table => new
                {
                    WarehousesCategoryID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SHAMELCategoryID = table.Column<long>(type: "bigint", nullable: false),
                    WarehousesCategoryName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WarehousesCategory", x => x.WarehousesCategoryID);
                });

            migrationBuilder.CreateTable(
                name: "YearsTB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YearsTB", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "AttributesValue",
                columns: table => new
                {
                    AttributesValueID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AttributeValueName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AttributeID = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttributesValue", x => x.AttributesValueID);
                    table.ForeignKey(
                        name: "FK_AttributesValue_Attribute_AttributeID",
                        column: x => x.AttributeID,
                        principalTable: "Attribute",
                        principalColumn: "AttributeID");
                });

            migrationBuilder.CreateTable(
                name: "Cars",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CarCompanyId = table.Column<int>(type: "int", nullable: false),
                    CarCategoryId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cars", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Cars_CarCompany_CarCompanyId",
                        column: x => x.CarCompanyId,
                        principalTable: "CarCompany",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Cars_CategoryCar_CarCategoryId",
                        column: x => x.CarCategoryId,
                        principalTable: "CategoryCar",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "Committee",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HR_EMP_NO = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    EmpName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CommitteeResponsibilitieId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    HR_MJR_ST_ID = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Committee", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Committee_CommitteeResponsibilitie_CommitteeResponsibilitieId",
                        column: x => x.CommitteeResponsibilitieId,
                        principalTable: "CommitteeResponsibilitie",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "ItemsGroup",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ItemsGroupName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GroupCategoryId = table.Column<int>(type: "int", nullable: false),
                    TypeGroup = table.Column<bool>(type: "bit", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Mechanisms = table.Column<bool>(type: "bit", nullable: false),
                    SpareParts = table.Column<bool>(type: "bit", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemsGroup", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemsGroup_GroupCategory_GroupCategoryId",
                        column: x => x.GroupCategoryId,
                        principalTable: "GroupCategory",
                        principalColumn: "GroupCategoryId");
                });

            migrationBuilder.CreateTable(
                name: "Inventorys",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemsId = table.Column<int>(type: "int", nullable: false),
                    MovmentId = table.Column<int>(type: "int", nullable: false),
                    MovmentItemId = table.Column<int>(type: "int", nullable: false),
                    Qty = table.Column<long>(type: "bigint", nullable: false),
                    InventoryTypeId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inventorys", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Inventorys_InventoryTypes_InventoryTypeId",
                        column: x => x.InventoryTypeId,
                        principalTable: "InventoryTypes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "City",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SHAMELID = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegionID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_City", x => x.ID);
                    table.ForeignKey(
                        name: "FK_City_Region_RegionID",
                        column: x => x.RegionID,
                        principalTable: "Region",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RequestTransferCustdyMaster",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusID = table.Column<int>(type: "int", nullable: false),
                    FromNationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileFrom = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReasonRefuse = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ToNationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileTo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ACtiveCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FromManagerNationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FromManagerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ToManagerNationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ToManagerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestTransferCustdyMaster", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RequestTransferCustdyMaster_RequestTransferCustdyMasterStatus_StatusID",
                        column: x => x.StatusID,
                        principalTable: "RequestTransferCustdyMasterStatus",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SellOrGiftMasters",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SellOrGiftMasterTypeId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<long>(type: "bigint", nullable: false),
                    PlaceName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DelegateName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DelegateMobail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DelegateEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileEntity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileForm7 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Quantity = table.Column<long>(type: "bigint", nullable: false),
                    SellOrGiftMasterStatusId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SellOrGiftMasters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SellOrGiftMasters_SellOrGiftMasterStatuss_SellOrGiftMasterStatusId",
                        column: x => x.SellOrGiftMasterStatusId,
                        principalTable: "SellOrGiftMasterStatuss",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SellOrGiftMasters_SellOrGiftMasterTypes_SellOrGiftMasterTypeId",
                        column: x => x.SellOrGiftMasterTypeId,
                        principalTable: "SellOrGiftMasterTypes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "VehiclesCivilCommittee",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LevelID = table.Column<int>(type: "int", nullable: false),
                    VehiclesCivilCommitteeFromID = table.Column<int>(type: "int", nullable: false),
                    LevelName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MJR_ST_ID = table.Column<int>(type: "int", nullable: false),
                    MJR_ST_NAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehiclesCivilCommittee", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehiclesCivilCommittee_VehiclesCivilCommitteeFroms_VehiclesCivilCommitteeFromID",
                        column: x => x.VehiclesCivilCommitteeFromID,
                        principalTable: "VehiclesCivilCommitteeFroms",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "VehicleRequestMaster",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VehicleUseTypesID = table.Column<int>(type: "int", nullable: false),
                    VehicleRequestOfficialMasterStatusID = table.Column<int>(type: "int", nullable: false),
                    VehicleRequestCivilianMasterStatusID = table.Column<int>(type: "int", nullable: false),
                    VehicleRequestWarehousesMasterStatusID = table.Column<int>(type: "int", nullable: false),
                    NoForm7 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateForm7 = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CountAccept = table.Column<int>(type: "int", nullable: false),
                    CountReject = table.Column<int>(type: "int", nullable: false),
                    CountRejectFromEmp = table.Column<int>(type: "int", nullable: false),
                    ReasonRefuse = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ManagerNationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ManagerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LevelID = table.Column<int>(type: "int", nullable: false),
                    LevelName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MJR_ST_ID = table.Column<int>(type: "int", nullable: false),
                    MJR_ST_NAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Mobail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STP_ST_ID_LVL1 = table.Column<int>(type: "int", nullable: false),
                    STP_ST_Name_LVL1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STP_ST_ID = table.Column<int>(type: "int", nullable: false),
                    STP_ST_Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequestForWarehouse = table.Column<bool>(type: "bit", nullable: false),
                    ToWarehouseID = table.Column<long>(type: "bigint", nullable: false),
                    FromWarehouseID = table.Column<long>(type: "bigint", nullable: false),
                    TransferRequest = table.Column<bool>(type: "bit", nullable: false),
                    ActivateCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleRequestMaster", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehicleRequestMaster_VehicleUseTypes_VehicleUseTypesID",
                        column: x => x.VehicleUseTypesID,
                        principalTable: "VehicleUseTypes",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "Driver",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NationalID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AlternateDriverNationalId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AlternateDriverFullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegionId = table.Column<int>(type: "int", nullable: false),
                    CarID = table.Column<int>(type: "int", nullable: false),
                    CarColorId = table.Column<int>(type: "int", nullable: false),
                    PlateNumber = table.Column<int>(type: "int", nullable: false),
                    Letter1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Letter2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Letter3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Driver", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Driver_CarColor_CarColorId",
                        column: x => x.CarColorId,
                        principalTable: "CarColor",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Driver_Cars_CarID",
                        column: x => x.CarID,
                        principalTable: "Cars",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Driver_Region_RegionId",
                        column: x => x.RegionId,
                        principalTable: "Region",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Item",
                columns: table => new
                {
                    ItemID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ImageItems = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GroupId = table.Column<int>(type: "int", nullable: false),
                    TypeId = table.Column<int>(type: "int", nullable: false),
                    MensurationMovementID = table.Column<int>(type: "int", nullable: false),
                    MensurationRequestsID = table.Column<int>(type: "int", nullable: false),
                    PrntID = table.Column<int>(type: "int", nullable: false),
                    CustdysByid = table.Column<int>(type: "int", nullable: false),
                    VirtualReceivingUnitId = table.Column<int>(type: "int", nullable: false),
                    VirtualExchangeUnitId = table.Column<int>(type: "int", nullable: false),
                    Custody = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Maximum = table.Column<long>(type: "bigint", nullable: false),
                    Minimum = table.Column<long>(type: "bigint", nullable: false),
                    MaximumOneWarehouse = table.Column<long>(type: "bigint", nullable: false),
                    MinimumOneWarehouse = table.Column<long>(type: "bigint", nullable: false),
                    MinimumAllWarehouseSupply = table.Column<long>(type: "bigint", nullable: false),
                    MinimumOneWarehouseSupply = table.Column<long>(type: "bigint", nullable: false),
                    STP_ST_ID = table.Column<int>(type: "int", nullable: false),
                    DefaultDuration = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Item", x => x.ItemID);
                    table.ForeignKey(
                        name: "FK_Item_CustodyOn_CustdysByid",
                        column: x => x.CustdysByid,
                        principalTable: "CustodyOn",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Item_ItemsGroup_GroupId",
                        column: x => x.GroupId,
                        principalTable: "ItemsGroup",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Item_ItemsType_TypeId",
                        column: x => x.TypeId,
                        principalTable: "ItemsType",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Item_Mensuration_MensurationMovementID",
                        column: x => x.MensurationMovementID,
                        principalTable: "Mensuration",
                        principalColumn: "MensurationID");
                    table.ForeignKey(
                        name: "FK_Item_Mensuration_MensurationRequestsID",
                        column: x => x.MensurationRequestsID,
                        principalTable: "Mensuration",
                        principalColumn: "MensurationID");
                });

            migrationBuilder.CreateTable(
                name: "Warehouse",
                columns: table => new
                {
                    WarehouseID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WarehouseName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    WarehousesCategoryID = table.Column<long>(type: "bigint", nullable: false),
                    Mechanisms = table.Column<bool>(type: "bit", nullable: false),
                    InMain = table.Column<bool>(type: "bit", nullable: false),
                    Stp_ST_ID = table.Column<int>(type: "int", nullable: false),
                    HR_MJR_ST_ID = table.Column<int>(type: "int", nullable: false),
                    CityID = table.Column<int>(type: "int", nullable: false),
                    PRISN_ID = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    WarehouseNatureID = table.Column<long>(type: "bigint", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Warehouse", x => x.WarehouseID);
                    table.ForeignKey(
                        name: "FK_Warehouse_City_CityID",
                        column: x => x.CityID,
                        principalTable: "City",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Warehouse_WarehouseNature_WarehouseNatureID",
                        column: x => x.WarehouseNatureID,
                        principalTable: "WarehouseNature",
                        principalColumn: "WarehouseNatureID");
                    table.ForeignKey(
                        name: "FK_Warehouse_WarehousesCategory_WarehousesCategoryID",
                        column: x => x.WarehousesCategoryID,
                        principalTable: "WarehousesCategory",
                        principalColumn: "WarehousesCategoryID");
                });

            migrationBuilder.CreateTable(
                name: "VehicleRequestDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VehicleRequestMasterId = table.Column<long>(type: "bigint", nullable: false),
                    CategoryCarsId = table.Column<int>(type: "int", nullable: false),
                    CarCompanyId = table.Column<int>(type: "int", nullable: false),
                    CarId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<long>(type: "bigint", nullable: false),
                    QuantityApproved = table.Column<long>(type: "bigint", nullable: false),
                    VehicleRequestDetailsStatusID = table.Column<int>(type: "int", nullable: false),
                    ReasonRefuse = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleRequestDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehicleRequestDetails_CarCompany_CarCompanyId",
                        column: x => x.CarCompanyId,
                        principalTable: "CarCompany",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_VehicleRequestDetails_Cars_CarId",
                        column: x => x.CarId,
                        principalTable: "Cars",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_VehicleRequestDetails_CategoryCar_CategoryCarsId",
                        column: x => x.CategoryCarsId,
                        principalTable: "CategoryCar",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_VehicleRequestDetails_RequestStatusDetails_VehicleRequestDetailsStatusID",
                        column: x => x.VehicleRequestDetailsStatusID,
                        principalTable: "RequestStatusDetails",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_VehicleRequestDetails_VehicleRequestMaster_VehicleRequestMasterId",
                        column: x => x.VehicleRequestMasterId,
                        principalTable: "VehicleRequestMaster",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "VehiclesDecisionCivilCommittee",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VehicleRequestMasterID = table.Column<long>(type: "bigint", nullable: false),
                    VehiclesCivilCommitteeID = table.Column<long>(type: "bigint", nullable: false),
                    Approved = table.Column<bool>(type: "bit", nullable: false),
                    Reject = table.Column<bool>(type: "bit", nullable: false),
                    ReasonReject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehiclesDecisionCivilCommittee", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehiclesDecisionCivilCommittee_VehicleRequestMaster_VehicleRequestMasterID",
                        column: x => x.VehicleRequestMasterID,
                        principalTable: "VehicleRequestMaster",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_VehiclesDecisionCivilCommittee_VehiclesCivilCommittee_VehiclesCivilCommitteeID",
                        column: x => x.VehiclesCivilCommitteeID,
                        principalTable: "VehiclesCivilCommittee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ItemDescriptions",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemID = table.Column<long>(type: "bigint", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemDescriptions", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ItemDescriptions_Item_ItemID",
                        column: x => x.ItemID,
                        principalTable: "Item",
                        principalColumn: "ItemID");
                });

            migrationBuilder.CreateTable(
                name: "ItemsAttributes",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemID = table.Column<long>(type: "bigint", nullable: false),
                    AttributeID = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemsAttributes", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ItemsAttributes_Attribute_AttributeID",
                        column: x => x.AttributeID,
                        principalTable: "Attribute",
                        principalColumn: "AttributeID");
                    table.ForeignKey(
                        name: "FK_ItemsAttributes_Item_ItemID",
                        column: x => x.ItemID,
                        principalTable: "Item",
                        principalColumn: "ItemID");
                });

            migrationBuilder.CreateTable(
                name: "ItemsAttributesValue",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemID = table.Column<long>(type: "bigint", nullable: false),
                    AttributeID = table.Column<int>(type: "int", nullable: false),
                    AttributeValueID = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsMandatoryChoice = table.Column<bool>(type: "bit", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemsAttributesValue", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ItemsAttributesValue_Attribute_AttributeID",
                        column: x => x.AttributeID,
                        principalTable: "Attribute",
                        principalColumn: "AttributeID");
                    table.ForeignKey(
                        name: "FK_ItemsAttributesValue_AttributesValue_AttributeValueID",
                        column: x => x.AttributeValueID,
                        principalTable: "AttributesValue",
                        principalColumn: "AttributesValueID");
                    table.ForeignKey(
                        name: "FK_ItemsAttributesValue_Item_ItemID",
                        column: x => x.ItemID,
                        principalTable: "Item",
                        principalColumn: "ItemID");
                });

            migrationBuilder.CreateTable(
                name: "ItemsOfDepartment",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemID = table.Column<long>(type: "bigint", nullable: false),
                    SupplyDepartmentsID = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemsOfDepartment", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ItemsOfDepartment_Item_ItemID",
                        column: x => x.ItemID,
                        principalTable: "Item",
                        principalColumn: "ItemID");
                    table.ForeignKey(
                        name: "FK_ItemsOfDepartment_SupplyDepartments_SupplyDepartmentsID",
                        column: x => x.SupplyDepartmentsID,
                        principalTable: "SupplyDepartments",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "Vehicle",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemID = table.Column<long>(type: "bigint", nullable: false),
                    WarehouseID = table.Column<long>(type: "bigint", nullable: false),
                    NationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusID = table.Column<int>(type: "int", nullable: false),
                    Available = table.Column<bool>(type: "bit", nullable: false),
                    MovementItemId = table.Column<long>(type: "bigint", nullable: false),
                    inventoryCount = table.Column<int>(type: "int", nullable: false),
                    IsMovementDone = table.Column<bool>(type: "bit", nullable: false),
                    TypeOfUseID = table.Column<int>(type: "int", nullable: false),
                    PrisonNo = table.Column<long>(type: "bigint", nullable: false),
                    CarID = table.Column<int>(type: "int", nullable: false),
                    CarColorId = table.Column<int>(type: "int", nullable: false),
                    YearsID = table.Column<int>(type: "int", nullable: false),
                    PlateNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Letter1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Letter2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Letter3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LetterE1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LetterE2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LetterE3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChassisNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SerialNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageItems = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehicle", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Vehicle_CarColor_CarColorId",
                        column: x => x.CarColorId,
                        principalTable: "CarColor",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Vehicle_Cars_CarID",
                        column: x => x.CarID,
                        principalTable: "Cars",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Vehicle_Item_ItemID",
                        column: x => x.ItemID,
                        principalTable: "Item",
                        principalColumn: "ItemID");
                    table.ForeignKey(
                        name: "FK_Vehicle_VehiclesStatus_StatusID",
                        column: x => x.StatusID,
                        principalTable: "VehiclesStatus",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Vehicle_VehicleUseTypes_TypeOfUseID",
                        column: x => x.TypeOfUseID,
                        principalTable: "VehicleUseTypes",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Vehicle_YearsTB_YearsID",
                        column: x => x.YearsID,
                        principalTable: "YearsTB",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "InventoryMaster",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WarehouseId = table.Column<long>(type: "bigint", nullable: false),
                    InventoryTypeId = table.Column<int>(type: "int", nullable: false),
                    InventoryMasterStatusId = table.Column<int>(type: "int", nullable: false),
                    InventoryDateG = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InventoryDateH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalItemsCount = table.Column<int>(type: "int", nullable: false),
                    TotalInventoryItemsCount = table.Column<int>(type: "int", nullable: false),
                    RemainingItemsCount = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryMaster", x => x.ID);
                    table.ForeignKey(
                        name: "FK_InventoryMaster_InventoryMasterStatus_InventoryMasterStatusId",
                        column: x => x.InventoryMasterStatusId,
                        principalTable: "InventoryMasterStatus",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_InventoryMaster_InventoryMasterType_InventoryTypeId",
                        column: x => x.InventoryTypeId,
                        principalTable: "InventoryMasterType",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_InventoryMaster_Warehouse_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouse",
                        principalColumn: "WarehouseID");
                });

            migrationBuilder.CreateTable(
                name: "Movment",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ReasonReject = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsVehicles = table.Column<bool>(type: "bit", nullable: false),
                    MovementTypeId = table.Column<int>(type: "int", nullable: false),
                    MovementStatusId = table.Column<int>(type: "int", nullable: false),
                    SupplyDepartmentId = table.Column<int>(type: "int", nullable: false),
                    WarehouseId = table.Column<long>(type: "bigint", nullable: false),
                    WarehouseId2 = table.Column<long>(type: "bigint", nullable: false),
                    TaxValue = table.Column<int>(type: "int", nullable: false),
                    Duration = table.Column<int>(type: "int", nullable: false),
                    DeliveryDateG = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeliveryDateH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDistributed = table.Column<bool>(type: "bit", nullable: false),
                    Isbatches = table.Column<bool>(type: "bit", nullable: false),
                    ConfermationNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConfermationDateH = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConfermationDateG = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TenderNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TendersName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SupplierName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DelegateName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DelegateMobail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DelegateIDNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DelegateEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DelegateNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CommunicationsOfficerID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FinanceYear = table.Column<int>(type: "int", nullable: false),
                    NoForm1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateForm1 = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NoForm7 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateForm7 = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NoForm2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateForm2 = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NoForm6 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateForm6 = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MovementSupplyTypeId = table.Column<int>(type: "int", nullable: false),
                    InstallationDepartmentID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InstallationPRISN_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InstallationTechnicaleNationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InstallationManegarTechnicaleNationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActivateCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InstallationRecipientNationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InstallationRecipientMnglID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InstallationBuilding = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InstallationNote = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movment", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Movment_MovementStatus_MovementStatusId",
                        column: x => x.MovementStatusId,
                        principalTable: "MovementStatus",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Movment_MovementSupplyType_MovementSupplyTypeId",
                        column: x => x.MovementSupplyTypeId,
                        principalTable: "MovementSupplyType",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Movment_MovementType_MovementTypeId",
                        column: x => x.MovementTypeId,
                        principalTable: "MovementType",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Movment_SupplyDepartments_SupplyDepartmentId",
                        column: x => x.SupplyDepartmentId,
                        principalTable: "SupplyDepartments",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Movment_Warehouse_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouse",
                        principalColumn: "WarehouseID");
                });

            migrationBuilder.CreateTable(
                name: "OpeningBalance",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WarehouseId = table.Column<long>(type: "bigint", nullable: false),
                    ItemId = table.Column<long>(type: "bigint", nullable: false),
                    MensurationID = table.Column<int>(type: "int", nullable: false),
                    BarCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InternalCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Quantity = table.Column<long>(type: "bigint", nullable: false),
                    AttributeValueID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AttributeValueName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OpeningBalance", x => x.ID);
                    table.ForeignKey(
                        name: "FK_OpeningBalance_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemID");
                    table.ForeignKey(
                        name: "FK_OpeningBalance_Mensuration_MensurationID",
                        column: x => x.MensurationID,
                        principalTable: "Mensuration",
                        principalColumn: "MensurationID");
                    table.ForeignKey(
                        name: "FK_OpeningBalance_Warehouse_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouse",
                        principalColumn: "WarehouseID");
                });

            migrationBuilder.CreateTable(
                name: "RequestMasters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusID = table.Column<int>(type: "int", nullable: false),
                    RequestBeneficiaryID = table.Column<int>(type: "int", nullable: false),
                    SupplyDepartmentsID = table.Column<int>(type: "int", nullable: false),
                    NationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ManagerNationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ManagerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DepartmentID = table.Column<int>(type: "int", nullable: false),
                    DepartmentIDLVL1 = table.Column<int>(type: "int", nullable: false),
                    LevelId = table.Column<int>(type: "int", nullable: false),
                    HR_JB_PSTN_ID = table.Column<int>(type: "int", nullable: false),
                    Mobail = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    WarehouseID = table.Column<long>(type: "bigint", nullable: false),
                    ToWarehouseID = table.Column<long>(type: "bigint", nullable: false),
                    ActivateCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReasonRefuse = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RequestType = table.Column<int>(type: "int", nullable: false),
                    FinanceYear = table.Column<int>(type: "int", nullable: false),
                    NoForm7 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateForm7 = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestMasters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RequestMasters_RequestBeneficiarys_RequestBeneficiaryID",
                        column: x => x.RequestBeneficiaryID,
                        principalTable: "RequestBeneficiarys",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RequestMasters_RequestStatuss_StatusID",
                        column: x => x.StatusID,
                        principalTable: "RequestStatuss",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RequestMasters_Warehouse_WarehouseID",
                        column: x => x.WarehouseID,
                        principalTable: "Warehouse",
                        principalColumn: "WarehouseID");
                });

            migrationBuilder.CreateTable(
                name: "ReturnRequestMaster",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ManagerNationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ManagerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STP_ST_ID = table.Column<int>(type: "int", nullable: false),
                    WarehouseID = table.Column<long>(type: "bigint", nullable: false),
                    RequestBeneficiaryID = table.Column<int>(type: "int", nullable: false),
                    DepartmentIDLVL1 = table.Column<int>(type: "int", nullable: false),
                    LevelId = table.Column<int>(type: "int", nullable: false),
                    HR_JB_PSTN_ID = table.Column<int>(type: "int", nullable: false),
                    Mobail = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ReturnDateG = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReturnDateH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusID = table.Column<int>(type: "int", nullable: false),
                    ItemsGroupID = table.Column<int>(type: "int", nullable: false),
                    FromHourID = table.Column<int>(type: "int", nullable: true),
                    ToHourID = table.Column<int>(type: "int", nullable: true),
                    HowReturnID = table.Column<int>(type: "int", nullable: true),
                    ReasonReject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReasonRefuse = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NationalIdCommittee = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameCommittee = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaintenanceMasterStatusId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReturnRequestMaster", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ReturnRequestMaster_HoursTable_FromHourID",
                        column: x => x.FromHourID,
                        principalTable: "HoursTable",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReturnRequestMaster_HoursTable_ToHourID",
                        column: x => x.ToHourID,
                        principalTable: "HoursTable",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReturnRequestMaster_HowReturn_HowReturnID",
                        column: x => x.HowReturnID,
                        principalTable: "HowReturn",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReturnRequestMaster_ItemsGroup_ItemsGroupID",
                        column: x => x.ItemsGroupID,
                        principalTable: "ItemsGroup",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReturnRequestMaster_MaintenanceMasterStatuss_MaintenanceMasterStatusId",
                        column: x => x.MaintenanceMasterStatusId,
                        principalTable: "MaintenanceMasterStatuss",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReturnRequestMaster_RequestBeneficiarys_RequestBeneficiaryID",
                        column: x => x.RequestBeneficiaryID,
                        principalTable: "RequestBeneficiarys",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReturnRequestMaster_ReturnRequestMasterStatus_StatusID",
                        column: x => x.StatusID,
                        principalTable: "ReturnRequestMasterStatus",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_ReturnRequestMaster_Warehouse_WarehouseID",
                        column: x => x.WarehouseID,
                        principalTable: "Warehouse",
                        principalColumn: "WarehouseID");
                });

            migrationBuilder.CreateTable(
                name: "ReturnToWarehouse",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FromWarehousesID = table.Column<long>(type: "bigint", nullable: false),
                    ToWarehousesID = table.Column<long>(type: "bigint", nullable: false),
                    ReturnToWarehouseStatusID = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReturnToWarehouse", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ReturnToWarehouse_ReturnToWarehouseStatus_ReturnToWarehouseStatusID",
                        column: x => x.ReturnToWarehouseStatusID,
                        principalTable: "ReturnToWarehouseStatus",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_ReturnToWarehouse_Warehouse_FromWarehousesID",
                        column: x => x.FromWarehousesID,
                        principalTable: "Warehouse",
                        principalColumn: "WarehouseID");
                    table.ForeignKey(
                        name: "FK_ReturnToWarehouse_Warehouse_ToWarehousesID",
                        column: x => x.ToWarehousesID,
                        principalTable: "Warehouse",
                        principalColumn: "WarehouseID");
                });

            migrationBuilder.CreateTable(
                name: "SellReferenceMasterss",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StartDateG = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartDateH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EndDateG = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDateH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileApprovedOfDewan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AreaName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ManagerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ManagerMobail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ManagerEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FromWarehousesID = table.Column<long>(type: "bigint", nullable: false),
                    ItemID = table.Column<long>(type: "bigint", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SellReferenceMasterss", x => x.ID);
                    table.ForeignKey(
                        name: "FK_SellReferenceMasterss_Item_ItemID",
                        column: x => x.ItemID,
                        principalTable: "Item",
                        principalColumn: "ItemID");
                    table.ForeignKey(
                        name: "FK_SellReferenceMasterss_Warehouse_FromWarehousesID",
                        column: x => x.FromWarehousesID,
                        principalTable: "Warehouse",
                        principalColumn: "WarehouseID");
                });

            migrationBuilder.CreateTable(
                name: "TotalQuantitie",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WarehouseId = table.Column<long>(type: "bigint", nullable: false),
                    ItemID = table.Column<long>(type: "bigint", nullable: false),
                    BarCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InternalCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemStatusID = table.Column<int>(type: "int", nullable: false),
                    Quantitie = table.Column<long>(type: "bigint", nullable: false),
                    AttributeIds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AttributeNames = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUserUpdate = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TotalQuantitie", x => x.ID);
                    table.ForeignKey(
                        name: "FK_TotalQuantitie_Item_ItemID",
                        column: x => x.ItemID,
                        principalTable: "Item",
                        principalColumn: "ItemID");
                    table.ForeignKey(
                        name: "FK_TotalQuantitie_ItemStatus_ItemStatusID",
                        column: x => x.ItemStatusID,
                        principalTable: "ItemStatus",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_TotalQuantitie_Warehouse_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouse",
                        principalColumn: "WarehouseID");
                });

            migrationBuilder.CreateTable(
                name: "WarehouseExchangeOfficer",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WarehousesId = table.Column<long>(type: "bigint", nullable: false),
                    SupplyDepartmentId = table.Column<int>(type: "int", nullable: false),
                    NationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WarehouseExchangeOfficer", x => x.ID);
                    table.ForeignKey(
                        name: "FK_WarehouseExchangeOfficer_SupplyDepartments_SupplyDepartmentId",
                        column: x => x.SupplyDepartmentId,
                        principalTable: "SupplyDepartments",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_WarehouseExchangeOfficer_Warehouse_WarehousesId",
                        column: x => x.WarehousesId,
                        principalTable: "Warehouse",
                        principalColumn: "WarehouseID");
                });

            migrationBuilder.CreateTable(
                name: "WarehouseOfficial",
                columns: table => new
                {
                    WarehouseOfficialID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WarehouseID = table.Column<long>(type: "bigint", nullable: false),
                    HR_EMP_ID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WarehouseOfficialTypeID = table.Column<long>(type: "bigint", nullable: false),
                    StartDateG = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDateG = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartDateH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EndDateH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WarehouseOfficial", x => x.WarehouseOfficialID);
                    table.ForeignKey(
                        name: "FK_WarehouseOfficial_Warehouse_WarehouseID",
                        column: x => x.WarehouseID,
                        principalTable: "Warehouse",
                        principalColumn: "WarehouseID");
                    table.ForeignKey(
                        name: "FK_WarehouseOfficial_WarehouseOfficialType_WarehouseOfficialTypeID",
                        column: x => x.WarehouseOfficialTypeID,
                        principalTable: "WarehouseOfficialType",
                        principalColumn: "WarehouseOfficialTypeID");
                });

            migrationBuilder.CreateTable(
                name: "ItemsQuantities",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeID = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<long>(type: "bigint", nullable: false),
                    BarCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InternalCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsReserved = table.Column<bool>(type: "bit", nullable: false),
                    WarehouseID = table.Column<long>(type: "bigint", nullable: false),
                    NationalID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DepartmentID = table.Column<int>(type: "int", nullable: false),
                    RegionID = table.Column<int>(type: "int", nullable: false),
                    MensurationMovementID = table.Column<int>(type: "int", nullable: false),
                    InsideQuantityMovementsUnit = table.Column<long>(type: "bigint", nullable: false),
                    MensurationRequestsID = table.Column<int>(type: "int", nullable: false),
                    ItemStatusID = table.Column<int>(type: "int", nullable: false),
                    TransactionID = table.Column<int>(type: "int", nullable: false),
                    InsideQuantity = table.Column<long>(type: "bigint", nullable: false),
                    OldInsideQuantity = table.Column<long>(type: "bigint", nullable: false),
                    OutsideQuantity = table.Column<long>(type: "bigint", nullable: false),
                    AttributeIds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AttributeNames = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ItemDescriptionID = table.Column<long>(type: "bigint", nullable: true),
                    MensurationsMensurationID = table.Column<int>(type: "int", nullable: true),
                    Mensurations2MensurationID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemsQuantities", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ItemsQuantities_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemID");
                    table.ForeignKey(
                        name: "FK_ItemsQuantities_ItemDescriptions_ItemDescriptionID",
                        column: x => x.ItemDescriptionID,
                        principalTable: "ItemDescriptions",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemsQuantities_ItemStatus_ItemStatusID",
                        column: x => x.ItemStatusID,
                        principalTable: "ItemStatus",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_ItemsQuantities_Mensuration_Mensurations2MensurationID",
                        column: x => x.Mensurations2MensurationID,
                        principalTable: "Mensuration",
                        principalColumn: "MensurationID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemsQuantities_Mensuration_MensurationsMensurationID",
                        column: x => x.MensurationsMensurationID,
                        principalTable: "Mensuration",
                        principalColumn: "MensurationID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemsQuantities_MovementType_TypeID",
                        column: x => x.TypeID,
                        principalTable: "MovementType",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_ItemsQuantities_Warehouse_WarehouseID",
                        column: x => x.WarehouseID,
                        principalTable: "Warehouse",
                        principalColumn: "WarehouseID");
                });

            migrationBuilder.CreateTable(
                name: "Custdys",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DepartmentID = table.Column<int>(type: "int", nullable: false),
                    SupplyDepartmentId = table.Column<int>(type: "int", nullable: false),
                    MovementSupplyTypeID = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RequestBeneficiaryID = table.Column<int>(type: "int", nullable: false),
                    BarCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BarCodeInternal = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    InternalCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CustdyById = table.Column<int>(type: "int", nullable: false),
                    ItemStatusID = table.Column<int>(type: "int", nullable: false),
                    TransactionID = table.Column<long>(type: "bigint", nullable: false),
                    WarehouseID = table.Column<long>(type: "bigint", nullable: false),
                    ToRegionID = table.Column<int>(type: "int", nullable: false),
                    FiscalYear = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsReserved = table.Column<bool>(type: "bit", nullable: false),
                    ItemID = table.Column<long>(type: "bigint", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TaxValue = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<long>(type: "bigint", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReservedForExchange = table.Column<bool>(type: "bit", nullable: false),
                    VehiclesTableID = table.Column<int>(type: "int", nullable: true),
                    VehicleRequestDetailsID = table.Column<long>(type: "bigint", nullable: false),
                    IsVehicles = table.Column<bool>(type: "bit", nullable: false),
                    BookVehicles = table.Column<bool>(type: "bit", nullable: false),
                    ResForExchRequestDetailID = table.Column<int>(type: "int", nullable: false),
                    ResForExchRequestMasterID = table.Column<int>(type: "int", nullable: false),
                    ItemsQuantitiesID = table.Column<int>(type: "int", nullable: true),
                    MovementsItemsID = table.Column<int>(type: "int", nullable: false),
                    SerialNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AttributeIds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AttributeNames = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FlagReturn = table.Column<int>(type: "int", nullable: false),
                    FlagForSell = table.Column<int>(type: "int", nullable: false),
                    BookForSaleByNationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SellReferenceMasterID = table.Column<long>(type: "bigint", nullable: false),
                    ReasonsReturnID = table.Column<int>(type: "int", nullable: false),
                    FlagTransfer = table.Column<int>(type: "int", nullable: false),
                    ReasonsTransferID = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Custdys", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Custdys_CustdyBy_CustdyById",
                        column: x => x.CustdyById,
                        principalTable: "CustdyBy",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Custdys_Item_ItemID",
                        column: x => x.ItemID,
                        principalTable: "Item",
                        principalColumn: "ItemID");
                    table.ForeignKey(
                        name: "FK_Custdys_ItemStatus_ItemStatusID",
                        column: x => x.ItemStatusID,
                        principalTable: "ItemStatus",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Custdys_Vehicle_VehiclesTableID",
                        column: x => x.VehiclesTableID,
                        principalTable: "Vehicle",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InventoryCommittee",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InventoryMasterId = table.Column<int>(type: "int", nullable: false),
                    InventoryCommitteeStatusId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryCommittee", x => x.ID);
                    table.ForeignKey(
                        name: "FK_InventoryCommittee_InventoryCommitteeStatus_InventoryCommitteeStatusId",
                        column: x => x.InventoryCommitteeStatusId,
                        principalTable: "InventoryCommitteeStatus",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_InventoryCommittee_InventoryMaster_InventoryMasterId",
                        column: x => x.InventoryMasterId,
                        principalTable: "InventoryMaster",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "InventoryDetails",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InventoryMasterId = table.Column<int>(type: "int", nullable: false),
                    ItemsId = table.Column<long>(type: "bigint", nullable: false),
                    FlagInventory = table.Column<bool>(type: "bit", nullable: false),
                    FlagAllAttributes = table.Column<bool>(type: "bit", nullable: false),
                    AttributeIds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AttributeNames = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalItemsCount = table.Column<long>(type: "bigint", nullable: false),
                    TotalInventoryItemsCount = table.Column<long>(type: "bigint", nullable: false),
                    RemainingItemsCount = table.Column<long>(type: "bigint", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryDetails", x => x.ID);
                    table.ForeignKey(
                        name: "FK_InventoryDetails_InventoryMaster_InventoryMasterId",
                        column: x => x.InventoryMasterId,
                        principalTable: "InventoryMaster",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_InventoryDetails_Item_ItemsId",
                        column: x => x.ItemsId,
                        principalTable: "Item",
                        principalColumn: "ItemID");
                });

            migrationBuilder.CreateTable(
                name: "InventoryMasterLogs",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InventoryMasterID = table.Column<int>(type: "int", nullable: false),
                    InventoryMasterStatusID = table.Column<int>(type: "int", nullable: false),
                    NationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryMasterLogs", x => x.ID);
                    table.ForeignKey(
                        name: "FK_InventoryMasterLogs_InventoryMaster_InventoryMasterID",
                        column: x => x.InventoryMasterID,
                        principalTable: "InventoryMaster",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_InventoryMasterLogs_InventoryMasterStatus_InventoryMasterStatusID",
                        column: x => x.InventoryMasterStatusID,
                        principalTable: "InventoryMasterStatus",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "ApproveMovementComitPaths",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MovementId = table.Column<int>(type: "int", nullable: false),
                    NationalIdApproved = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsPresident = table.Column<bool>(type: "bit", nullable: false),
                    IsApproves = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ResonReject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DecisionDateG = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DecisionDateH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Sort = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApproveMovementComitPaths", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ApproveMovementComitPaths_Movment_MovementId",
                        column: x => x.MovementId,
                        principalTable: "Movment",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "MovementLog",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MovmentID = table.Column<int>(type: "int", nullable: false),
                    StatusID = table.Column<int>(type: "int", nullable: false),
                    ResonReject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovementLog", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MovementLog_Movment_MovmentID",
                        column: x => x.MovmentID,
                        principalTable: "Movment",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "MovementsItem",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MovementId = table.Column<int>(type: "int", nullable: false),
                    BarCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InternalCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsVehicles = table.Column<bool>(type: "bit", nullable: false),
                    CompanyBarCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemId = table.Column<long>(type: "bigint", nullable: false),
                    MensurationMovementID = table.Column<int>(type: "int", nullable: false),
                    MensurationRequestsID = table.Column<int>(type: "int", nullable: false),
                    QuantityforMovementUnit = table.Column<long>(type: "bigint", nullable: false),
                    Quantity = table.Column<long>(type: "bigint", nullable: false),
                    Quantitybatches = table.Column<long>(type: "bigint", nullable: false),
                    QuantitybatchesTotal = table.Column<long>(type: "bigint", nullable: false),
                    SuppliedQuantity = table.Column<long>(type: "bigint", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TaxValue = table.Column<int>(type: "int", nullable: false),
                    HaveReleaseAndExpiryDate = table.Column<bool>(type: "bit", nullable: false),
                    ReleaseDateG = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiryDateG = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HaveWarrantDate = table.Column<bool>(type: "bit", nullable: false),
                    Isbatches = table.Column<bool>(type: "bit", nullable: false),
                    WarrantyDateG = table.Column<DateTime>(type: "datetime2", nullable: false),
                    WarrantyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageItems = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDistributed = table.Column<bool>(type: "bit", nullable: false),
                    IsSerialNumber = table.Column<bool>(type: "bit", nullable: false),
                    AttributeIds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AttributeNames = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovementsItem", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MovementsItem_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemID");
                    table.ForeignKey(
                        name: "FK_MovementsItem_Movment_MovementId",
                        column: x => x.MovementId,
                        principalTable: "Movment",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "RequestDetail",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestID = table.Column<int>(type: "int", nullable: false),
                    StatusID = table.Column<int>(type: "int", nullable: false),
                    GroupID = table.Column<int>(type: "int", nullable: false),
                    ItemID = table.Column<long>(type: "bigint", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    UnitID = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<long>(type: "bigint", nullable: false),
                    QuantityApproved = table.Column<long>(type: "bigint", nullable: false),
                    QuantityInventory = table.Column<long>(type: "bigint", nullable: false),
                    BarCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InternalCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FlageBook = table.Column<bool>(type: "bit", nullable: false),
                    AttributeIds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AttributeNames = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AttributeApprIds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AttributeApprNames = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReasonRefuse = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ReasonRefuseID = table.Column<int>(type: "int", maxLength: 500, nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RequestDetail_Item_ItemID",
                        column: x => x.ItemID,
                        principalTable: "Item",
                        principalColumn: "ItemID");
                    table.ForeignKey(
                        name: "FK_RequestDetail_ItemsGroup_GroupID",
                        column: x => x.GroupID,
                        principalTable: "ItemsGroup",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RequestDetail_Mensuration_UnitID",
                        column: x => x.UnitID,
                        principalTable: "Mensuration",
                        principalColumn: "MensurationID");
                    table.ForeignKey(
                        name: "FK_RequestDetail_ReasonsRefuse_ReasonRefuseID",
                        column: x => x.ReasonRefuseID,
                        principalTable: "ReasonsRefuse",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_RequestDetail_RequestMasters_RequestID",
                        column: x => x.RequestID,
                        principalTable: "RequestMasters",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RequestDetail_RequestStatusDetails_StatusID",
                        column: x => x.StatusID,
                        principalTable: "RequestStatusDetails",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ReturnRequestCommittee",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LevelName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Mobail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReturnRequestMastersID = table.Column<int>(type: "int", nullable: false),
                    Approved = table.Column<bool>(type: "bit", nullable: false),
                    Rejected = table.Column<bool>(type: "bit", nullable: false),
                    ReasonRejected = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReturnRequestCommittee", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ReturnRequestCommittee_ReturnRequestMaster_ReturnRequestMastersID",
                        column: x => x.ReturnRequestMastersID,
                        principalTable: "ReturnRequestMaster",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "ReturnRequestMasterLogs",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReturnRequestMasterID = table.Column<int>(type: "int", nullable: false),
                    StatusID = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReasonReject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaintenanceStatusID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReturnRequestMasterLogs", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ReturnRequestMasterLogs_ReturnRequestMaster_ReturnRequestMasterID",
                        column: x => x.ReturnRequestMasterID,
                        principalTable: "ReturnRequestMaster",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "RequestTransferCustdyDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MasterID = table.Column<int>(type: "int", nullable: false),
                    StatusID = table.Column<int>(type: "int", nullable: false),
                    CustdyID = table.Column<int>(type: "int", nullable: false),
                    ReasonsTransferID = table.Column<int>(type: "int", nullable: false),
                    ReasonRefuse = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestTransferCustdyDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RequestTransferCustdyDetails_Custdys_CustdyID",
                        column: x => x.CustdyID,
                        principalTable: "Custdys",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_RequestTransferCustdyDetails_ReasonsTransfer_ReasonsTransferID",
                        column: x => x.ReasonsTransferID,
                        principalTable: "ReasonsTransfer",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_RequestTransferCustdyDetails_RequestTransferCustdyDetailsStatus_StatusID",
                        column: x => x.StatusID,
                        principalTable: "RequestTransferCustdyDetailsStatus",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RequestTransferCustdyDetails_RequestTransferCustdyMaster_MasterID",
                        column: x => x.MasterID,
                        principalTable: "RequestTransferCustdyMaster",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ReturnRequestDetails",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustdyID = table.Column<int>(type: "int", nullable: false),
                    ReturnRequestMastersID = table.Column<int>(type: "int", nullable: false),
                    ReasonReturnID = table.Column<int>(type: "int", nullable: false),
                    StatusID = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FlagInventoryWarehouse = table.Column<bool>(type: "bit", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ApproximatePrice = table.Column<long>(type: "bigint", nullable: false),
                    RepairCost = table.Column<long>(type: "bigint", nullable: false),
                    RepairDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShelfLife = table.Column<long>(type: "bigint", nullable: false),
                    TechnicalSpecialistNationalId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FlagInventoryMaintenance = table.Column<bool>(type: "bit", nullable: true),
                    MaintenanceDetailsStatusId = table.Column<int>(type: "int", nullable: false),
                    FlagTechnicalSpecialist = table.Column<bool>(type: "bit", nullable: true),
                    DateRepairDone = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateSendToTechnical = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateReject = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RejectReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CustdyId2 = table.Column<int>(type: "int", nullable: false),
                    DestroyDetailsStatusId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReturnRequestDetails", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ReturnRequestDetails_Custdys_CustdyID",
                        column: x => x.CustdyID,
                        principalTable: "Custdys",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_ReturnRequestDetails_MaintenanceDetailsStatus_MaintenanceDetailsStatusId",
                        column: x => x.MaintenanceDetailsStatusId,
                        principalTable: "MaintenanceDetailsStatus",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReturnRequestDetails_ReasonsReturn_ReasonReturnID",
                        column: x => x.ReasonReturnID,
                        principalTable: "ReasonsReturn",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_ReturnRequestDetails_ReturnRequestDetailsStatus_StatusID",
                        column: x => x.StatusID,
                        principalTable: "ReturnRequestDetailsStatus",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_ReturnRequestDetails_ReturnRequestMaster_ReturnRequestMastersID",
                        column: x => x.ReturnRequestMastersID,
                        principalTable: "ReturnRequestMaster",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "ReturnToWarehouseDetails",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustdyID = table.Column<int>(type: "int", nullable: false),
                    ReturnToWarehouseID = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FlagInventoryWarehouse = table.Column<bool>(type: "bit", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReturnToWarehouseDetails", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ReturnToWarehouseDetails_Custdys_CustdyID",
                        column: x => x.CustdyID,
                        principalTable: "Custdys",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_ReturnToWarehouseDetails_ReturnToWarehouse_ReturnToWarehouseID",
                        column: x => x.ReturnToWarehouseID,
                        principalTable: "ReturnToWarehouse",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "SellReferenceDetailss",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SellReferenceItemsMasterID = table.Column<long>(type: "bigint", nullable: false),
                    SellReferenceDetailsStatusID = table.Column<int>(type: "int", nullable: false),
                    CustdyId = table.Column<int>(type: "int", nullable: false),
                    FlagForSell = table.Column<long>(type: "bigint", nullable: false),
                    SellOrGiftMasterID = table.Column<long>(type: "bigint", nullable: false),
                    WhoBookingNationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FlagInventory = table.Column<long>(type: "bigint", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SellReferenceDetailss", x => x.ID);
                    table.ForeignKey(
                        name: "FK_SellReferenceDetailss_Custdys_CustdyId",
                        column: x => x.CustdyId,
                        principalTable: "Custdys",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_SellReferenceDetailss_SellReferenceDetailsStatuss_SellReferenceDetailsStatusID",
                        column: x => x.SellReferenceDetailsStatusID,
                        principalTable: "SellReferenceDetailsStatuss",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_SellReferenceDetailss_SellReferenceMasterss_SellReferenceItemsMasterID",
                        column: x => x.SellReferenceItemsMasterID,
                        principalTable: "SellReferenceMasterss",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "VehicleCustdyRejectedFromEmp",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustdyId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleCustdyRejectedFromEmp", x => x.ID);
                    table.ForeignKey(
                        name: "FK_VehicleCustdyRejectedFromEmp_Custdys_CustdyId",
                        column: x => x.CustdyId,
                        principalTable: "Custdys",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "InventoryCommitteeLogs",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InventoryMasterID = table.Column<int>(type: "int", nullable: false),
                    InventoryCommitteeID = table.Column<int>(type: "int", nullable: false),
                    InventoryCommitteeStatusID = table.Column<int>(type: "int", nullable: false),
                    NationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryCommitteeLogs", x => x.ID);
                    table.ForeignKey(
                        name: "FK_InventoryCommitteeLogs_InventoryCommittee_InventoryCommitteeID",
                        column: x => x.InventoryCommitteeID,
                        principalTable: "InventoryCommittee",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_InventoryCommitteeLogs_InventoryCommitteeStatus_InventoryCommitteeStatusID",
                        column: x => x.InventoryCommitteeStatusID,
                        principalTable: "InventoryCommitteeStatus",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_InventoryCommitteeLogs_InventoryMaster_InventoryMasterID",
                        column: x => x.InventoryMasterID,
                        principalTable: "InventoryMaster",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "MovementAllocationItem",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RegionId = table.Column<int>(type: "int", nullable: false),
                    MovementId = table.Column<int>(type: "int", nullable: false),
                    MovementItemsId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<long>(type: "bigint", nullable: false),
                    BarCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Quantitie = table.Column<long>(type: "bigint", nullable: false),
                    StatusID = table.Column<int>(type: "int", nullable: false),
                    AttributeIds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AttributeNames = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MovementAllocationItemsStatussID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovementAllocationItem", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MovementAllocationItem_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemID");
                    table.ForeignKey(
                        name: "FK_MovementAllocationItem_MovementAllocationItemsStatuss_MovementAllocationItemsStatussID",
                        column: x => x.MovementAllocationItemsStatussID,
                        principalTable: "MovementAllocationItemsStatuss",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MovementAllocationItem_MovementsItem_MovementItemsId",
                        column: x => x.MovementItemsId,
                        principalTable: "MovementsItem",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_MovementAllocationItem_Movment_MovementId",
                        column: x => x.MovementId,
                        principalTable: "Movment",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_MovementAllocationItem_Region_RegionId",
                        column: x => x.RegionId,
                        principalTable: "Region",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MovementItemsAttribute",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MovementsItemId = table.Column<int>(type: "int", nullable: false),
                    AttributesValueId = table.Column<long>(type: "bigint", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovementItemsAttribute", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MovementItemsAttribute_AttributesValue_AttributesValueId",
                        column: x => x.AttributesValueId,
                        principalTable: "AttributesValue",
                        principalColumn: "AttributesValueID");
                    table.ForeignKey(
                        name: "FK_MovementItemsAttribute_MovementsItem_MovementsItemId",
                        column: x => x.MovementsItemId,
                        principalTable: "MovementsItem",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "MovementItemTerms",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MovementsItemID = table.Column<int>(type: "int", nullable: false),
                    TermNote = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovementItemTerms", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MovementItemTerms_MovementsItem_MovementsItemID",
                        column: x => x.MovementsItemID,
                        principalTable: "MovementsItem",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "SerialNumberToMovementItem",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MovementsItemsID = table.Column<int>(type: "int", nullable: false),
                    SerialNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FlagDone = table.Column<bool>(type: "bit", nullable: false),
                    InventoryFlag = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SerialNumberToMovementItem", x => x.ID);
                    table.ForeignKey(
                        name: "FK_SerialNumberToMovementItem_MovementsItem_MovementsItemsID",
                        column: x => x.MovementsItemsID,
                        principalTable: "MovementsItem",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "ReturnRequestDetailsLogs",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReturnRequestDetailsID = table.Column<int>(type: "int", nullable: false),
                    StatusID = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaintenanceStatussId = table.Column<int>(type: "int", nullable: false),
                    ApproximatePrice = table.Column<long>(type: "bigint", nullable: false),
                    RepairCost = table.Column<long>(type: "bigint", nullable: false),
                    RepairDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShelfLife = table.Column<long>(type: "bigint", nullable: false),
                    TechnicalSpecialistNationalId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReturnRequestDetailsLogs", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ReturnRequestDetailsLogs_ReturnRequestDetails_ReturnRequestDetailsID",
                        column: x => x.ReturnRequestDetailsID,
                        principalTable: "ReturnRequestDetails",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "MovementAllocationItemsDelevriys",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MovementID = table.Column<int>(type: "int", nullable: false),
                    MovementItemsID = table.Column<int>(type: "int", nullable: false),
                    MovementAllocationItemsID = table.Column<int>(type: "int", nullable: false),
                    DriverID = table.Column<int>(type: "int", nullable: false),
                    RegionID = table.Column<int>(type: "int", nullable: false),
                    Quantities = table.Column<long>(type: "bigint", nullable: false),
                    QuantitiesCheck = table.Column<long>(type: "bigint", nullable: false),
                    WarehouseID = table.Column<long>(type: "bigint", nullable: false),
                    StatuseID = table.Column<int>(type: "int", nullable: false),
                    StartDateDelevriyG = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartDateDelevriyH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EndDateDelevriyG = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDateDelevriyH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovementAllocationItemsDelevriys", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MovementAllocationItemsDelevriys_Driver_DriverID",
                        column: x => x.DriverID,
                        principalTable: "Driver",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_MovementAllocationItemsDelevriys_MovementAllocationItem_MovementAllocationItemsID",
                        column: x => x.MovementAllocationItemsID,
                        principalTable: "MovementAllocationItem",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_MovementAllocationItemsDelevriys_MovementsItem_MovementItemsID",
                        column: x => x.MovementItemsID,
                        principalTable: "MovementsItem",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_MovementAllocationItemsDelevriys_Movment_MovementID",
                        column: x => x.MovementID,
                        principalTable: "Movment",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_MovementAllocationItemsDelevriys_Region_RegionID",
                        column: x => x.RegionID,
                        principalTable: "Region",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MovementAllocationItemsDelevriys_StatusDelevriys_StatuseID",
                        column: x => x.StatuseID,
                        principalTable: "StatusDelevriys",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MovementAllocationItemsDelevriys_Warehouse_WarehouseID",
                        column: x => x.WarehouseID,
                        principalTable: "Warehouse",
                        principalColumn: "WarehouseID");
                });

            migrationBuilder.InsertData(
                table: "CommitteeResponsibilitie",
                columns: new[] { "ID", "Name" },
                values: new object[,]
                {
                    { 1, "رئيس اللجنة" },
                    { 2, "عضو لجنة" }
                });

            migrationBuilder.InsertData(
                table: "CustodyOn",
                columns: new[] { "ID", "Name" },
                values: new object[,]
                {
                    { 1, "عهدة إدارة" },
                    { 2, "عهدة موظف" }
                });

            migrationBuilder.InsertData(
                table: "MaintenanceDetailsStatus",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "اختر" },
                    { 2, "تم إسناد الصنف للمختص الفني" },
                    { 3, "إكتمال الصيانة من المختص الفني" },
                    { 4, "إرجاع الصنف من مدير الصيانة" },
                    { 5, "تم إكمال الصيانة" }
                });

            migrationBuilder.InsertData(
                table: "MaintenanceMasterStatuss",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "اختر" },
                    { 2, "تم الإستلام من قبل مدير الصيانة" },
                    { 3, "تم توجيه الأصناف لمختصين الصيانة" },
                    { 4, "تمت الصيانة" }
                });

            migrationBuilder.InsertData(
                table: "Mensuration",
                columns: new[] { "MensurationID", "CreatedBy", "CreationDate", "Description", "MensurationName", "ModifiedBy", "ModifiedDate", "SHAMELUnitID" },
                values: new object[] { 1, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Pice", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 });

            migrationBuilder.InsertData(
                table: "ReasonsRefuse",
                columns: new[] { "ID", "Name" },
                values: new object[,]
                {
                    { 2, "لعدم توفر الكمية" },
                    { 3, "تم الصرف مسبقا" },
                    { 1, "إختر" }
                });

            migrationBuilder.InsertData(
                table: "RequestStatusDetails",
                columns: new[] { "Id", "StatusName" },
                values: new object[,]
                {
                    { 1, "قيد الإجراء" },
                    { 2, "تم قبول الطلب" },
                    { 3, "تم قبول الطلب مع تغيير الكمية" },
                    { 4, "تم رفض الطلب" }
                });

            migrationBuilder.InsertData(
                table: "RequestTransferCustdyDetailsStatus",
                columns: new[] { "Id", "StatusName" },
                values: new object[,]
                {
                    { 1, "تحت الإجراء" },
                    { 2, "تم الرفض" },
                    { 3, "تم القبول" }
                });

            migrationBuilder.InsertData(
                table: "RequestTransferCustdyMasterStatus",
                columns: new[] { "Id", "StatusName" },
                values: new object[,]
                {
                    { 1, "في إنتظار قرار المدير المباشر" },
                    { 2, "تم الرفض من قبل المدير المباشر" },
                    { 3, "في إنتظار تسليم العهدة" },
                    { 4, "تم رفض إستلام العهدة" },
                    { 5, "تم نقل العهدة" }
                });

            migrationBuilder.InsertData(
                table: "SellOrGiftMasterStatuss",
                columns: new[] { "Id", "StatusName" },
                values: new object[,]
                {
                    { 1, "بإنتظار التسليم" },
                    { 2, "تم التسليم" }
                });

            migrationBuilder.InsertData(
                table: "SellOrGiftMasterTypes",
                columns: new[] { "Id", "TypeName" },
                values: new object[,]
                {
                    { 2, "بيع" },
                    { 1, "هبة" }
                });

            migrationBuilder.InsertData(
                table: "SellReferenceDetailsStatuss",
                columns: new[] { "ID", "Name" },
                values: new object[,]
                {
                    { 3, "بيع" },
                    { 1, "عرض للهبة" },
                    { 2, "هبة" }
                });

            migrationBuilder.InsertData(
                table: "VehicleRequestCivilianMasterStatus",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 8, "تم إقتراح المركبة" },
                    { 1, "لدى مدير الجهة" },
                    { 2, "تم رفض الطلب من قبل مدير الجهة" },
                    { 3, "لدى مدير الشؤون الإدارية" },
                    { 4, "تم رفض الطلب من قبل مدير الشؤون الإدارية" },
                    { 5, "لدى اللجنة" }
                });

            migrationBuilder.InsertData(
                table: "VehicleRequestCivilianMasterStatus",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 6, "تم رفض الطلب من قبل اللجنة" },
                    { 7, "لدى مراقب المخزون" },
                    { 9, "تم رفض المركبة المقترحة 3 مرات و بذلك إلغي الطلب" },
                    { 10, "لدى مدير المستودع" },
                    { 11, "لدى أمين المستودع" },
                    { 12, "تم الصرف" }
                });

            migrationBuilder.InsertData(
                table: "VehicleRequestOfficialMasterStatus",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 7, "لدى أمين المستودع" },
                    { 3, "لدى مدير الشؤون الإدارية" },
                    { 8, "تم الصرف" },
                    { 6, "تم رفض الطلب من قبل مدير التموين" },
                    { 1, "لدى مدير الجهة" },
                    { 4, "تم رفض الطلب من قبل مدير الشؤون الإدارية" },
                    { 2, "تم رفض الطلب من قبل مدير الجهة" },
                    { 5, "لدى مدير التموين" }
                });

            migrationBuilder.InsertData(
                table: "VehicleRequestWarehousesMasterStatus",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 6, "تم الصرف" },
                    { 1, "مدير المستودعات" },
                    { 2, "تم رفض الطلب من قبل مدير المستودعات" },
                    { 3, "مدير التموين في قيادة القوات" },
                    { 4, "تم رفض الطلب من قبل قيادة القوات" },
                    { 5, "أمين المستودع" }
                });

            migrationBuilder.InsertData(
                table: "VehiclesCivilCommitteeFroms",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 3, "عضو من الحركة والنقل" },
                    { 4, "عضو من الشؤون الإدارية" },
                    { 1, "سكرتير" },
                    { 2, "عضو من الأمن والحماية" },
                    { 5, "نائب المدير العام" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ApproveMovementComitPaths_MovementId",
                table: "ApproveMovementComitPaths",
                column: "MovementId");

            migrationBuilder.CreateIndex(
                name: "IX_AttributesValue_AttributeID",
                table: "AttributesValue",
                column: "AttributeID");

            migrationBuilder.CreateIndex(
                name: "IX_Cars_CarCategoryId",
                table: "Cars",
                column: "CarCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Cars_CarCompanyId",
                table: "Cars",
                column: "CarCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_City_RegionID",
                table: "City",
                column: "RegionID");

            migrationBuilder.CreateIndex(
                name: "IX_Committee_CommitteeResponsibilitieId",
                table: "Committee",
                column: "CommitteeResponsibilitieId");

            migrationBuilder.CreateIndex(
                name: "IX_Custdys_CustdyById",
                table: "Custdys",
                column: "CustdyById");

            migrationBuilder.CreateIndex(
                name: "IX_Custdys_ItemID",
                table: "Custdys",
                column: "ItemID");

            migrationBuilder.CreateIndex(
                name: "IX_Custdys_ItemStatusID",
                table: "Custdys",
                column: "ItemStatusID");

            migrationBuilder.CreateIndex(
                name: "IX_Custdys_VehiclesTableID",
                table: "Custdys",
                column: "VehiclesTableID");

            migrationBuilder.CreateIndex(
                name: "IX_Driver_CarColorId",
                table: "Driver",
                column: "CarColorId");

            migrationBuilder.CreateIndex(
                name: "IX_Driver_CarID",
                table: "Driver",
                column: "CarID");

            migrationBuilder.CreateIndex(
                name: "IX_Driver_RegionId",
                table: "Driver",
                column: "RegionId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryCommittee_InventoryCommitteeStatusId",
                table: "InventoryCommittee",
                column: "InventoryCommitteeStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryCommittee_InventoryMasterId",
                table: "InventoryCommittee",
                column: "InventoryMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryCommitteeLogs_InventoryCommitteeID",
                table: "InventoryCommitteeLogs",
                column: "InventoryCommitteeID");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryCommitteeLogs_InventoryCommitteeStatusID",
                table: "InventoryCommitteeLogs",
                column: "InventoryCommitteeStatusID");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryCommitteeLogs_InventoryMasterID",
                table: "InventoryCommitteeLogs",
                column: "InventoryMasterID");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryDetails_InventoryMasterId",
                table: "InventoryDetails",
                column: "InventoryMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryDetails_ItemsId",
                table: "InventoryDetails",
                column: "ItemsId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryMaster_InventoryMasterStatusId",
                table: "InventoryMaster",
                column: "InventoryMasterStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryMaster_InventoryTypeId",
                table: "InventoryMaster",
                column: "InventoryTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryMaster_WarehouseId",
                table: "InventoryMaster",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryMasterLogs_InventoryMasterID",
                table: "InventoryMasterLogs",
                column: "InventoryMasterID");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryMasterLogs_InventoryMasterStatusID",
                table: "InventoryMasterLogs",
                column: "InventoryMasterStatusID");

            migrationBuilder.CreateIndex(
                name: "IX_Inventorys_InventoryTypeId",
                table: "Inventorys",
                column: "InventoryTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Item_CustdysByid",
                table: "Item",
                column: "CustdysByid");

            migrationBuilder.CreateIndex(
                name: "IX_Item_GroupId",
                table: "Item",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Item_MensurationMovementID",
                table: "Item",
                column: "MensurationMovementID");

            migrationBuilder.CreateIndex(
                name: "IX_Item_MensurationRequestsID",
                table: "Item",
                column: "MensurationRequestsID");

            migrationBuilder.CreateIndex(
                name: "IX_Item_TypeId",
                table: "Item",
                column: "TypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemDescriptions_ItemID",
                table: "ItemDescriptions",
                column: "ItemID");

            migrationBuilder.CreateIndex(
                name: "IX_ItemsAttributes_AttributeID",
                table: "ItemsAttributes",
                column: "AttributeID");

            migrationBuilder.CreateIndex(
                name: "IX_ItemsAttributes_ItemID",
                table: "ItemsAttributes",
                column: "ItemID");

            migrationBuilder.CreateIndex(
                name: "IX_ItemsAttributesValue_AttributeID",
                table: "ItemsAttributesValue",
                column: "AttributeID");

            migrationBuilder.CreateIndex(
                name: "IX_ItemsAttributesValue_AttributeValueID",
                table: "ItemsAttributesValue",
                column: "AttributeValueID");

            migrationBuilder.CreateIndex(
                name: "IX_ItemsAttributesValue_ItemID",
                table: "ItemsAttributesValue",
                column: "ItemID");

            migrationBuilder.CreateIndex(
                name: "IX_ItemsGroup_GroupCategoryId",
                table: "ItemsGroup",
                column: "GroupCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemsOfDepartment_ItemID",
                table: "ItemsOfDepartment",
                column: "ItemID");

            migrationBuilder.CreateIndex(
                name: "IX_ItemsOfDepartment_SupplyDepartmentsID",
                table: "ItemsOfDepartment",
                column: "SupplyDepartmentsID");

            migrationBuilder.CreateIndex(
                name: "IX_ItemsQuantities_ItemDescriptionID",
                table: "ItemsQuantities",
                column: "ItemDescriptionID");

            migrationBuilder.CreateIndex(
                name: "IX_ItemsQuantities_ItemId",
                table: "ItemsQuantities",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemsQuantities_ItemStatusID",
                table: "ItemsQuantities",
                column: "ItemStatusID");

            migrationBuilder.CreateIndex(
                name: "IX_ItemsQuantities_Mensurations2MensurationID",
                table: "ItemsQuantities",
                column: "Mensurations2MensurationID");

            migrationBuilder.CreateIndex(
                name: "IX_ItemsQuantities_MensurationsMensurationID",
                table: "ItemsQuantities",
                column: "MensurationsMensurationID");

            migrationBuilder.CreateIndex(
                name: "IX_ItemsQuantities_TypeID",
                table: "ItemsQuantities",
                column: "TypeID");

            migrationBuilder.CreateIndex(
                name: "IX_ItemsQuantities_WarehouseID",
                table: "ItemsQuantities",
                column: "WarehouseID");

            migrationBuilder.CreateIndex(
                name: "IX_MovementAllocationItem_ItemId",
                table: "MovementAllocationItem",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MovementAllocationItem_MovementAllocationItemsStatussID",
                table: "MovementAllocationItem",
                column: "MovementAllocationItemsStatussID");

            migrationBuilder.CreateIndex(
                name: "IX_MovementAllocationItem_MovementId",
                table: "MovementAllocationItem",
                column: "MovementId");

            migrationBuilder.CreateIndex(
                name: "IX_MovementAllocationItem_MovementItemsId",
                table: "MovementAllocationItem",
                column: "MovementItemsId");

            migrationBuilder.CreateIndex(
                name: "IX_MovementAllocationItem_RegionId",
                table: "MovementAllocationItem",
                column: "RegionId");

            migrationBuilder.CreateIndex(
                name: "IX_MovementAllocationItemsDelevriys_DriverID",
                table: "MovementAllocationItemsDelevriys",
                column: "DriverID");

            migrationBuilder.CreateIndex(
                name: "IX_MovementAllocationItemsDelevriys_MovementAllocationItemsID",
                table: "MovementAllocationItemsDelevriys",
                column: "MovementAllocationItemsID");

            migrationBuilder.CreateIndex(
                name: "IX_MovementAllocationItemsDelevriys_MovementID",
                table: "MovementAllocationItemsDelevriys",
                column: "MovementID");

            migrationBuilder.CreateIndex(
                name: "IX_MovementAllocationItemsDelevriys_MovementItemsID",
                table: "MovementAllocationItemsDelevriys",
                column: "MovementItemsID");

            migrationBuilder.CreateIndex(
                name: "IX_MovementAllocationItemsDelevriys_RegionID",
                table: "MovementAllocationItemsDelevriys",
                column: "RegionID");

            migrationBuilder.CreateIndex(
                name: "IX_MovementAllocationItemsDelevriys_StatuseID",
                table: "MovementAllocationItemsDelevriys",
                column: "StatuseID");

            migrationBuilder.CreateIndex(
                name: "IX_MovementAllocationItemsDelevriys_WarehouseID",
                table: "MovementAllocationItemsDelevriys",
                column: "WarehouseID");

            migrationBuilder.CreateIndex(
                name: "IX_MovementItemsAttribute_AttributesValueId",
                table: "MovementItemsAttribute",
                column: "AttributesValueId");

            migrationBuilder.CreateIndex(
                name: "IX_MovementItemsAttribute_MovementsItemId",
                table: "MovementItemsAttribute",
                column: "MovementsItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MovementItemTerms_MovementsItemID",
                table: "MovementItemTerms",
                column: "MovementsItemID");

            migrationBuilder.CreateIndex(
                name: "IX_MovementLog_MovmentID",
                table: "MovementLog",
                column: "MovmentID");

            migrationBuilder.CreateIndex(
                name: "IX_MovementsItem_ItemId",
                table: "MovementsItem",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MovementsItem_MovementId",
                table: "MovementsItem",
                column: "MovementId");

            migrationBuilder.CreateIndex(
                name: "IX_Movment_MovementStatusId",
                table: "Movment",
                column: "MovementStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Movment_MovementSupplyTypeId",
                table: "Movment",
                column: "MovementSupplyTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Movment_MovementTypeId",
                table: "Movment",
                column: "MovementTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Movment_SupplyDepartmentId",
                table: "Movment",
                column: "SupplyDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Movment_WarehouseId",
                table: "Movment",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_OpeningBalance_ItemId",
                table: "OpeningBalance",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_OpeningBalance_MensurationID",
                table: "OpeningBalance",
                column: "MensurationID");

            migrationBuilder.CreateIndex(
                name: "IX_OpeningBalance_WarehouseId",
                table: "OpeningBalance",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestDetail_GroupID",
                table: "RequestDetail",
                column: "GroupID");

            migrationBuilder.CreateIndex(
                name: "IX_RequestDetail_ItemID",
                table: "RequestDetail",
                column: "ItemID");

            migrationBuilder.CreateIndex(
                name: "IX_RequestDetail_ReasonRefuseID",
                table: "RequestDetail",
                column: "ReasonRefuseID");

            migrationBuilder.CreateIndex(
                name: "IX_RequestDetail_RequestID",
                table: "RequestDetail",
                column: "RequestID");

            migrationBuilder.CreateIndex(
                name: "IX_RequestDetail_StatusID",
                table: "RequestDetail",
                column: "StatusID");

            migrationBuilder.CreateIndex(
                name: "IX_RequestDetail_UnitID",
                table: "RequestDetail",
                column: "UnitID");

            migrationBuilder.CreateIndex(
                name: "IX_RequestMasters_RequestBeneficiaryID",
                table: "RequestMasters",
                column: "RequestBeneficiaryID");

            migrationBuilder.CreateIndex(
                name: "IX_RequestMasters_StatusID",
                table: "RequestMasters",
                column: "StatusID");

            migrationBuilder.CreateIndex(
                name: "IX_RequestMasters_WarehouseID",
                table: "RequestMasters",
                column: "WarehouseID");

            migrationBuilder.CreateIndex(
                name: "IX_RequestTransferCustdyDetails_CustdyID",
                table: "RequestTransferCustdyDetails",
                column: "CustdyID");

            migrationBuilder.CreateIndex(
                name: "IX_RequestTransferCustdyDetails_MasterID",
                table: "RequestTransferCustdyDetails",
                column: "MasterID");

            migrationBuilder.CreateIndex(
                name: "IX_RequestTransferCustdyDetails_ReasonsTransferID",
                table: "RequestTransferCustdyDetails",
                column: "ReasonsTransferID");

            migrationBuilder.CreateIndex(
                name: "IX_RequestTransferCustdyDetails_StatusID",
                table: "RequestTransferCustdyDetails",
                column: "StatusID");

            migrationBuilder.CreateIndex(
                name: "IX_RequestTransferCustdyMaster_StatusID",
                table: "RequestTransferCustdyMaster",
                column: "StatusID");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnRequestCommittee_ReturnRequestMastersID",
                table: "ReturnRequestCommittee",
                column: "ReturnRequestMastersID");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnRequestDetails_CustdyID",
                table: "ReturnRequestDetails",
                column: "CustdyID");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnRequestDetails_MaintenanceDetailsStatusId",
                table: "ReturnRequestDetails",
                column: "MaintenanceDetailsStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnRequestDetails_ReasonReturnID",
                table: "ReturnRequestDetails",
                column: "ReasonReturnID");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnRequestDetails_ReturnRequestMastersID",
                table: "ReturnRequestDetails",
                column: "ReturnRequestMastersID");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnRequestDetails_StatusID",
                table: "ReturnRequestDetails",
                column: "StatusID");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnRequestDetailsLogs_ReturnRequestDetailsID",
                table: "ReturnRequestDetailsLogs",
                column: "ReturnRequestDetailsID");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnRequestMaster_FromHourID",
                table: "ReturnRequestMaster",
                column: "FromHourID");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnRequestMaster_HowReturnID",
                table: "ReturnRequestMaster",
                column: "HowReturnID");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnRequestMaster_ItemsGroupID",
                table: "ReturnRequestMaster",
                column: "ItemsGroupID");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnRequestMaster_MaintenanceMasterStatusId",
                table: "ReturnRequestMaster",
                column: "MaintenanceMasterStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnRequestMaster_RequestBeneficiaryID",
                table: "ReturnRequestMaster",
                column: "RequestBeneficiaryID");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnRequestMaster_StatusID",
                table: "ReturnRequestMaster",
                column: "StatusID");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnRequestMaster_ToHourID",
                table: "ReturnRequestMaster",
                column: "ToHourID");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnRequestMaster_WarehouseID",
                table: "ReturnRequestMaster",
                column: "WarehouseID");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnRequestMasterLogs_ReturnRequestMasterID",
                table: "ReturnRequestMasterLogs",
                column: "ReturnRequestMasterID");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnToWarehouse_FromWarehousesID",
                table: "ReturnToWarehouse",
                column: "FromWarehousesID");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnToWarehouse_ReturnToWarehouseStatusID",
                table: "ReturnToWarehouse",
                column: "ReturnToWarehouseStatusID");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnToWarehouse_ToWarehousesID",
                table: "ReturnToWarehouse",
                column: "ToWarehousesID");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnToWarehouseDetails_CustdyID",
                table: "ReturnToWarehouseDetails",
                column: "CustdyID");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnToWarehouseDetails_ReturnToWarehouseID",
                table: "ReturnToWarehouseDetails",
                column: "ReturnToWarehouseID");

            migrationBuilder.CreateIndex(
                name: "IX_SellOrGiftMasters_SellOrGiftMasterStatusId",
                table: "SellOrGiftMasters",
                column: "SellOrGiftMasterStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_SellOrGiftMasters_SellOrGiftMasterTypeId",
                table: "SellOrGiftMasters",
                column: "SellOrGiftMasterTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SellReferenceDetailss_CustdyId",
                table: "SellReferenceDetailss",
                column: "CustdyId");

            migrationBuilder.CreateIndex(
                name: "IX_SellReferenceDetailss_SellReferenceDetailsStatusID",
                table: "SellReferenceDetailss",
                column: "SellReferenceDetailsStatusID");

            migrationBuilder.CreateIndex(
                name: "IX_SellReferenceDetailss_SellReferenceItemsMasterID",
                table: "SellReferenceDetailss",
                column: "SellReferenceItemsMasterID");

            migrationBuilder.CreateIndex(
                name: "IX_SellReferenceMasterss_FromWarehousesID",
                table: "SellReferenceMasterss",
                column: "FromWarehousesID");

            migrationBuilder.CreateIndex(
                name: "IX_SellReferenceMasterss_ItemID",
                table: "SellReferenceMasterss",
                column: "ItemID");

            migrationBuilder.CreateIndex(
                name: "IX_SerialNumberToMovementItem_MovementsItemsID",
                table: "SerialNumberToMovementItem",
                column: "MovementsItemsID");

            migrationBuilder.CreateIndex(
                name: "IX_TotalQuantitie_ItemID",
                table: "TotalQuantitie",
                column: "ItemID");

            migrationBuilder.CreateIndex(
                name: "IX_TotalQuantitie_ItemStatusID",
                table: "TotalQuantitie",
                column: "ItemStatusID");

            migrationBuilder.CreateIndex(
                name: "IX_TotalQuantitie_WarehouseId",
                table: "TotalQuantitie",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicle_CarColorId",
                table: "Vehicle",
                column: "CarColorId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicle_CarID",
                table: "Vehicle",
                column: "CarID");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicle_ItemID",
                table: "Vehicle",
                column: "ItemID");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicle_StatusID",
                table: "Vehicle",
                column: "StatusID");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicle_TypeOfUseID",
                table: "Vehicle",
                column: "TypeOfUseID");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicle_YearsID",
                table: "Vehicle",
                column: "YearsID");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleCustdyRejectedFromEmp_CustdyId",
                table: "VehicleCustdyRejectedFromEmp",
                column: "CustdyId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleRequestDetails_CarCompanyId",
                table: "VehicleRequestDetails",
                column: "CarCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleRequestDetails_CarId",
                table: "VehicleRequestDetails",
                column: "CarId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleRequestDetails_CategoryCarsId",
                table: "VehicleRequestDetails",
                column: "CategoryCarsId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleRequestDetails_VehicleRequestDetailsStatusID",
                table: "VehicleRequestDetails",
                column: "VehicleRequestDetailsStatusID");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleRequestDetails_VehicleRequestMasterId",
                table: "VehicleRequestDetails",
                column: "VehicleRequestMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleRequestMaster_VehicleUseTypesID",
                table: "VehicleRequestMaster",
                column: "VehicleUseTypesID");

            migrationBuilder.CreateIndex(
                name: "IX_VehiclesCivilCommittee_VehiclesCivilCommitteeFromID",
                table: "VehiclesCivilCommittee",
                column: "VehiclesCivilCommitteeFromID");

            migrationBuilder.CreateIndex(
                name: "IX_VehiclesDecisionCivilCommittee_VehicleRequestMasterID",
                table: "VehiclesDecisionCivilCommittee",
                column: "VehicleRequestMasterID");

            migrationBuilder.CreateIndex(
                name: "IX_VehiclesDecisionCivilCommittee_VehiclesCivilCommitteeID",
                table: "VehiclesDecisionCivilCommittee",
                column: "VehiclesCivilCommitteeID");

            migrationBuilder.CreateIndex(
                name: "IX_Warehouse_CityID",
                table: "Warehouse",
                column: "CityID");

            migrationBuilder.CreateIndex(
                name: "IX_Warehouse_WarehouseNatureID",
                table: "Warehouse",
                column: "WarehouseNatureID");

            migrationBuilder.CreateIndex(
                name: "IX_Warehouse_WarehousesCategoryID",
                table: "Warehouse",
                column: "WarehousesCategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseExchangeOfficer_SupplyDepartmentId",
                table: "WarehouseExchangeOfficer",
                column: "SupplyDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseExchangeOfficer_WarehousesId",
                table: "WarehouseExchangeOfficer",
                column: "WarehousesId");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseOfficial_WarehouseID",
                table: "WarehouseOfficial",
                column: "WarehouseID");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseOfficial_WarehouseOfficialTypeID",
                table: "WarehouseOfficial",
                column: "WarehouseOfficialTypeID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApproveMovementComitPaths");

            migrationBuilder.DropTable(
                name: "Committee");

            migrationBuilder.DropTable(
                name: "FormsNo");

            migrationBuilder.DropTable(
                name: "HR_EmployeeVW");

            migrationBuilder.DropTable(
                name: "HR_MJR_ST_VW");

            migrationBuilder.DropTable(
                name: "InventoryCommitteeLogs");

            migrationBuilder.DropTable(
                name: "InventoryDetails");

            migrationBuilder.DropTable(
                name: "InventoryMasterLogs");

            migrationBuilder.DropTable(
                name: "Inventorys");

            migrationBuilder.DropTable(
                name: "ItemsAttributes");

            migrationBuilder.DropTable(
                name: "ItemsAttributesValue");

            migrationBuilder.DropTable(
                name: "ItemsOfDepartment");

            migrationBuilder.DropTable(
                name: "ItemsQuantities");

            migrationBuilder.DropTable(
                name: "MovementAllocationItemsDelevriys");

            migrationBuilder.DropTable(
                name: "MovementItemsAttribute");

            migrationBuilder.DropTable(
                name: "MovementItemTerms");

            migrationBuilder.DropTable(
                name: "MovementLog");

            migrationBuilder.DropTable(
                name: "OldCustdy_VW");

            migrationBuilder.DropTable(
                name: "OpeningBalance");

            migrationBuilder.DropTable(
                name: "RequestDetail");

            migrationBuilder.DropTable(
                name: "RequestDetailsLogs");

            migrationBuilder.DropTable(
                name: "RequestMasterLogs");

            migrationBuilder.DropTable(
                name: "RequestTransferCustdyDetails");

            migrationBuilder.DropTable(
                name: "RequestTransferCustdyDetailsLogs");

            migrationBuilder.DropTable(
                name: "RequestTransferCustdyMasterLogs");

            migrationBuilder.DropTable(
                name: "ReturnRequestCommittee");

            migrationBuilder.DropTable(
                name: "ReturnRequestDetailsLogs");

            migrationBuilder.DropTable(
                name: "ReturnRequestMasterLogs");

            migrationBuilder.DropTable(
                name: "ReturnToWarehouseDetails");

            migrationBuilder.DropTable(
                name: "ReturnToWarehouseLogs");

            migrationBuilder.DropTable(
                name: "SellOrGiftMasters");

            migrationBuilder.DropTable(
                name: "SellReferenceDetailsLogss");

            migrationBuilder.DropTable(
                name: "SellReferenceDetailss");

            migrationBuilder.DropTable(
                name: "SellReferenceMasterLogss");

            migrationBuilder.DropTable(
                name: "SerialNumberToMovementItem");

            migrationBuilder.DropTable(
                name: "STP_PRISN_VW");

            migrationBuilder.DropTable(
                name: "STP_ST_VW");

            migrationBuilder.DropTable(
                name: "Supplier");

            migrationBuilder.DropTable(
                name: "TaxValues");

            migrationBuilder.DropTable(
                name: "TotalQuantitie");

            migrationBuilder.DropTable(
                name: "TotalQuantitiesLog");

            migrationBuilder.DropTable(
                name: "VehicleCustdyRejectedFromEmp");

            migrationBuilder.DropTable(
                name: "VehicleRequestCivilianMasterStatus");

            migrationBuilder.DropTable(
                name: "VehicleRequestDetails");

            migrationBuilder.DropTable(
                name: "VehicleRequestDetailsLogs");

            migrationBuilder.DropTable(
                name: "VehicleRequestMasterLogs");

            migrationBuilder.DropTable(
                name: "VehicleRequestOfficialMasterStatus");

            migrationBuilder.DropTable(
                name: "VehicleRequestWarehousesMasterStatus");

            migrationBuilder.DropTable(
                name: "VehiclesDecisionCivilCommittee");

            migrationBuilder.DropTable(
                name: "WarehouseExchangeOfficer");

            migrationBuilder.DropTable(
                name: "WarehouseOfficial");

            migrationBuilder.DropTable(
                name: "CommitteeResponsibilitie");

            migrationBuilder.DropTable(
                name: "InventoryCommittee");

            migrationBuilder.DropTable(
                name: "InventoryTypes");

            migrationBuilder.DropTable(
                name: "ItemDescriptions");

            migrationBuilder.DropTable(
                name: "Driver");

            migrationBuilder.DropTable(
                name: "MovementAllocationItem");

            migrationBuilder.DropTable(
                name: "StatusDelevriys");

            migrationBuilder.DropTable(
                name: "AttributesValue");

            migrationBuilder.DropTable(
                name: "ReasonsRefuse");

            migrationBuilder.DropTable(
                name: "RequestMasters");

            migrationBuilder.DropTable(
                name: "ReasonsTransfer");

            migrationBuilder.DropTable(
                name: "RequestTransferCustdyDetailsStatus");

            migrationBuilder.DropTable(
                name: "RequestTransferCustdyMaster");

            migrationBuilder.DropTable(
                name: "ReturnRequestDetails");

            migrationBuilder.DropTable(
                name: "ReturnToWarehouse");

            migrationBuilder.DropTable(
                name: "SellOrGiftMasterStatuss");

            migrationBuilder.DropTable(
                name: "SellOrGiftMasterTypes");

            migrationBuilder.DropTable(
                name: "SellReferenceDetailsStatuss");

            migrationBuilder.DropTable(
                name: "SellReferenceMasterss");

            migrationBuilder.DropTable(
                name: "RequestStatusDetails");

            migrationBuilder.DropTable(
                name: "VehicleRequestMaster");

            migrationBuilder.DropTable(
                name: "VehiclesCivilCommittee");

            migrationBuilder.DropTable(
                name: "WarehouseOfficialType");

            migrationBuilder.DropTable(
                name: "InventoryCommitteeStatus");

            migrationBuilder.DropTable(
                name: "InventoryMaster");

            migrationBuilder.DropTable(
                name: "MovementAllocationItemsStatuss");

            migrationBuilder.DropTable(
                name: "MovementsItem");

            migrationBuilder.DropTable(
                name: "Attribute");

            migrationBuilder.DropTable(
                name: "RequestStatuss");

            migrationBuilder.DropTable(
                name: "RequestTransferCustdyMasterStatus");

            migrationBuilder.DropTable(
                name: "Custdys");

            migrationBuilder.DropTable(
                name: "MaintenanceDetailsStatus");

            migrationBuilder.DropTable(
                name: "ReasonsReturn");

            migrationBuilder.DropTable(
                name: "ReturnRequestDetailsStatus");

            migrationBuilder.DropTable(
                name: "ReturnRequestMaster");

            migrationBuilder.DropTable(
                name: "ReturnToWarehouseStatus");

            migrationBuilder.DropTable(
                name: "VehiclesCivilCommitteeFroms");

            migrationBuilder.DropTable(
                name: "InventoryMasterStatus");

            migrationBuilder.DropTable(
                name: "InventoryMasterType");

            migrationBuilder.DropTable(
                name: "Movment");

            migrationBuilder.DropTable(
                name: "CustdyBy");

            migrationBuilder.DropTable(
                name: "ItemStatus");

            migrationBuilder.DropTable(
                name: "Vehicle");

            migrationBuilder.DropTable(
                name: "HoursTable");

            migrationBuilder.DropTable(
                name: "HowReturn");

            migrationBuilder.DropTable(
                name: "MaintenanceMasterStatuss");

            migrationBuilder.DropTable(
                name: "RequestBeneficiarys");

            migrationBuilder.DropTable(
                name: "ReturnRequestMasterStatus");

            migrationBuilder.DropTable(
                name: "MovementStatus");

            migrationBuilder.DropTable(
                name: "MovementSupplyType");

            migrationBuilder.DropTable(
                name: "MovementType");

            migrationBuilder.DropTable(
                name: "SupplyDepartments");

            migrationBuilder.DropTable(
                name: "Warehouse");

            migrationBuilder.DropTable(
                name: "CarColor");

            migrationBuilder.DropTable(
                name: "Cars");

            migrationBuilder.DropTable(
                name: "Item");

            migrationBuilder.DropTable(
                name: "VehiclesStatus");

            migrationBuilder.DropTable(
                name: "VehicleUseTypes");

            migrationBuilder.DropTable(
                name: "YearsTB");

            migrationBuilder.DropTable(
                name: "City");

            migrationBuilder.DropTable(
                name: "WarehouseNature");

            migrationBuilder.DropTable(
                name: "WarehousesCategory");

            migrationBuilder.DropTable(
                name: "CarCompany");

            migrationBuilder.DropTable(
                name: "CategoryCar");

            migrationBuilder.DropTable(
                name: "CustodyOn");

            migrationBuilder.DropTable(
                name: "ItemsGroup");

            migrationBuilder.DropTable(
                name: "ItemsType");

            migrationBuilder.DropTable(
                name: "Mensuration");

            migrationBuilder.DropTable(
                name: "Region");

            migrationBuilder.DropTable(
                name: "GroupCategory");
        }
    }
}
