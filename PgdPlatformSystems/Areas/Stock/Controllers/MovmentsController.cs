using Dapper;
using EmployeeInfo.Models;
using Main.Services.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PgdPlatformSystems.Areas.Stock.Models;
using PgdPlatformSystems.Models;
using PgdPlatformSystems.Services;
using Stocks.Services.Commn;
using Stocks.Services.Data;
using Stocks.Services.Data.Entities;
using Stocks.Services.IServices;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static Main.Services.Models.MovementsEnums;

namespace PgdPlatformSystems.Areas.Stock.Controllers
{
    [Area("Stock")]
    [Authorize]
    public class MovmentsController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IStockService _stockService;
        private readonly StocksDbContext _context;
        private readonly IOptions<AppSettings> appSettings;

        MovementsEnums MovementsEnum = new MovementsEnums();

        [Route("/HealthCheck"), AllowAnonymous]
        public IActionResult HealthCheck()
        {
            return Ok();
        }
        public MovmentsController(StocksDbContext context, IHttpContextAccessor httpContextAccessor, IStockService stockService, IOptions<AppSettings> app)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
            _stockService = stockService;
            appSettings = app;
        }

        // GET: Stock/Movments
        public async Task<IActionResult> Index()
        {
            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }
        public IActionResult ReceiptItem(int id, int StatusId)
        {
            var data = _context.Movment.Include(a => a.Warehouse).FirstOrDefault(a => a.ID == id);
            ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.HR_MJR_ST_ID == data.Warehouse.HR_MJR_ST_ID && x.WarehouseNatureID == 2 && x.Mechanisms == data.IsVehicles && x.SupplyDepartmentID == data.SupplyDepartmentId), "WarehouseID", "WarehouseName");

            return View(data);
        }

        public IActionResult ReceiptItemPermissionsUser(int id, int StatusId)
        {
            var data = _context.Movment.Include(a => a.Warehouse).FirstOrDefault(a => a.ID == id);
            ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.HR_MJR_ST_ID == data.Warehouse.HR_MJR_ST_ID && x.WarehouseNatureID == 2 && x.Mechanisms == data.IsVehicles), "WarehouseID", "WarehouseName");

            return View(data);
        }

        public IActionResult ReceiptItemDone(int id, int StatusId)
        {
            var data = _context.Movment.FirstOrDefault(a => a.ID == id && a.MovementStatusId == StatusId);

            return View(data);
        }

        public IActionResult ReceiptItemTemporary(string ConfermationNo, int StatusId, int id)
        {
            var data = _context.Movment.FirstOrDefault(a => a.ID == id);

            return View(data);
        }

        public IActionResult DeliveryItems()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        public IActionResult DeliveryToWarehouseItems()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }


        public async Task<IActionResult> Receipt6CommitteeDecisionsList(int id)
        {
            var data = _context.ApproveMovementComitPaths.Where(t => t.MovementId == id && t.IsActive == true).ToList();

            foreach (var item2 in data)
            {
                try
                {
                    item2.EmpName = _context.HR_Employees.Where(a => a.nationalid == item2.NationalIdApproved).Select(i => i.name).FirstOrDefault();
                }
                catch (Exception e)
                {
                }

            }
            return View(data);
        }

        public async Task<IActionResult> OrderToTechnicaleDetailsList(int id)
        {
            var data = await _context.MovementsItem.Include(t => t.Movement).Where(x => x.MovementId == id).Include(t => t.Item).ToListAsync();
            return View(data);
        }

        public async Task<IActionResult> OrderToRecipientDetailsList(int id)
        {
            var data = await _context.MovementsItem.Include(t => t.Movement).Where(x => x.MovementId == id).Include(t => t.Item).ToListAsync();
            return View(data);
        }

        public async Task<IActionResult> OrderToMngTechnicaleDetailsList(int id)
        {
            var data = await _context.MovementsItem.Include(t => t.Movement).Where(x => x.MovementId == id).Include(t => t.Item).ToListAsync();
            return View(data);
        }

        public async Task<IActionResult> OrderToMngWareHouseDetailsList(int id)
        {
            var data = await _context.MovementsItem.Include(t => t.Movement).Where(x => x.MovementId == id).Include(t => t.Item).ToListAsync();
            return View(data);
        }

        public async Task<IActionResult> OrderToMngRecipientDetailsList(int id)
        {
            var data = await _context.MovementsItem.Include(t => t.Movement).Where(x => x.MovementId == id).Include(t => t.Item).ToListAsync();
            return View(data);
        }



        public async Task<IActionResult> OrderToTechnicaleList(string ConfermationNo, int id)
        {
            var data = _context.Movment.Include(t => t.Warehouse).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => (t.InstallationTechnicaleNationalID == User.Identity.GetUserName() || User.Identity.GetUserName() == "1111111111") && t.MovementStatusId == (int)MovementsEnums.MovementsStatus.WaitingTechnicale).ToList();

            if (ConfermationNo != "" && ConfermationNo is not null)
            {
                data = _context.Movment.Include(t => t.Warehouse).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.ConfermationNo == ConfermationNo && t.MovementStatusId == (int)MovementsEnums.MovementsStatus.WaitingTechnicale && (t.InstallationTechnicaleNationalID == User.Identity.GetUserName() || User.Identity.GetUserName() == "1111111111")).ToList();
            }

            if (id != 0)
            {
                data = _context.Movment.Include(t => t.Warehouse).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.ID == id && t.MovementStatusId == (int)MovementsEnums.MovementsStatus.WaitingTechnicale && (t.InstallationTechnicaleNationalID == User.Identity.GetUserName() || User.Identity.GetUserName() == "1111111111")).ToList();
            }

            return View(data);
        }

        public async Task<IActionResult> OrderToRecipientList(string ConfermationNo, int id)
        {
            long[] WarehouseIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.WarehouseOfficialTypeID == 6 && a.Active == true).Select(a => a.WarehouseID).ToArray();


            var data = _context.Movment.Include(t => t.Warehouse).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => (WarehouseIDs.Contains(t.WarehouseId.GetValueOrDefault()) || User.Identity.GetUserName() == "1111111111") && t.MovementStatusId == (int)MovementsEnums.MovementsStatus.Recipient).ToList();

            if (ConfermationNo != "" && ConfermationNo is not null)
            {
                data = _context.Movment.Include(t => t.Warehouse).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.ConfermationNo == ConfermationNo && t.MovementStatusId == (int)MovementsEnums.MovementsStatus.Recipient && (WarehouseIDs.Contains(t.WarehouseId.GetValueOrDefault()) || User.Identity.GetUserName() == "1111111111")).ToList();
            }

            if (id != 0)
            {
                data = _context.Movment.Include(t => t.Warehouse).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.ID == id && t.MovementStatusId == (int)MovementsEnums.MovementsStatus.Recipient && (WarehouseIDs.Contains(t.WarehouseId.GetValueOrDefault()) || User.Identity.GetUserName() == "1111111111")).ToList();
            }

            return View(data);
        }

        public async Task<IActionResult> OrderToMngTechnicaleList(string ConfermationNo, int id)
        {
            var data = _context.Movment.Include(t => t.Warehouse).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => (t.InstallationManegarTechnicaleNationalID == User.Identity.GetUserName() || User.Identity.GetUserName() == "1111111111") && t.MovementStatusId == (int)MovementsEnums.MovementsStatus.MngWaitingTechnicale).ToList();

            if (ConfermationNo != "" && ConfermationNo is not null)
            {
                data = _context.Movment.Include(t => t.Warehouse).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.ConfermationNo == ConfermationNo && t.MovementStatusId == (int)MovementsEnums.MovementsStatus.MngWaitingTechnicale && (t.InstallationManegarTechnicaleNationalID == User.Identity.GetUserName() || User.Identity.GetUserName() == "1111111111")).ToList();
            }

            if (id != 0)
            {
                data = _context.Movment.Include(t => t.Warehouse).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.ID == id && t.MovementStatusId == (int)MovementsEnums.MovementsStatus.MngWaitingTechnicale && (t.InstallationManegarTechnicaleNationalID == User.Identity.GetUserName() || User.Identity.GetUserName() == "1111111111")).ToList();
            }

            return View(data);
        }


        public async Task<IActionResult> OrderToMngRecipientList(string ConfermationNo, int id)
        {
            var data = _context.Movment.Include(t => t.Warehouse).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.InstallationRecipientMnglID == User.Identity.GetUserName() && t.MovementStatusId == (int)MovementsEnums.MovementsStatus.InstallationRecipientMng).ToList();

            if (ConfermationNo != "" && ConfermationNo is not null)
            {
                data = _context.Movment.Include(t => t.Warehouse).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.ConfermationNo == ConfermationNo && t.InstallationRecipientMnglID == User.Identity.GetUserName() && t.MovementStatusId == (int)MovementsEnums.MovementsStatus.InstallationRecipientMng).ToList();
            }

            if (id != 0)
            {
                data = _context.Movment.Include(t => t.Warehouse).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.ID == id && t.InstallationRecipientMnglID == User.Identity.GetUserName() && t.MovementStatusId == (int)MovementsEnums.MovementsStatus.InstallationRecipientMng).ToList();
            }

            return View(data);
        }

        public async Task<IActionResult> OrderToMngWareHouseList(string ConfermationNo, int id)
        {

            long[] WarehouseIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.WarehouseOfficialTypeID == 4 && a.Active == true).Select(a => a.WarehouseID).ToArray();

            var data = _context.Movment.Include(t => t.Warehouse).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => WarehouseIDs.Contains(t.WarehouseId.GetValueOrDefault()) && t.MovementStatusId == 25).ToList();

            if (ConfermationNo != "" && ConfermationNo is not null)
            {
                data = _context.Movment.Include(t => t.Warehouse).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.ConfermationNo == ConfermationNo && WarehouseIDs.Contains(t.WarehouseId.GetValueOrDefault()) && t.MovementStatusId == 25).ToList();
            }

            if (id != 0)
            {
                data = _context.Movment.Include(t => t.Warehouse).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.ID == id && WarehouseIDs.Contains(t.WarehouseId.GetValueOrDefault()) && t.MovementStatusId == 25).ToList();
            }

            return View(data);
        }

        public async Task<IActionResult> ReceiptOrder(string ConfermationNo, int StatusID, int id)
        {
            var IDMngAllWarehouse = _context.HR_Employees.Where(a => a.stpstid == 1026 && a.ismanager == true && User.Identity.GetUserName() == a.nationalid).Select(a => a.nationalid).FirstOrDefault();
            long[] WarehouseID = null;
            var data1 = _context.WarehouseOfficial.Where(a => (a.HR_EMP_ID == User.Identity.GetUserName() && (a.WarehouseOfficialTypeID == 5 || a.WarehouseOfficialTypeID == 10)) || (User.Identity.GetUserName() == "1111111111")).Select(a => a.WarehouseID).ToList();
            WarehouseID = data1.ToArray();

            long[] PerWarehouseID = null;
            var data5 = _context.WarehouseOfficial.Where(a => (a.HR_EMP_ID == User.Identity.GetUserName() && (a.WarehouseOfficialTypeID == 17)) || (User.Identity.GetUserName() == "1111111111")).Select(a => a.WarehouseID).ToList();
            PerWarehouseID = data5.ToArray();

            long[] ManagerWarehouseID = null;
            var data2 = _context.WarehouseOfficial.Where(a => (a.HR_EMP_ID == User.Identity.GetUserName() && a.WarehouseOfficialTypeID == 4) || (User.Identity.GetUserName() == "1111111111")).Select(a => a.WarehouseID).ToList();
            ManagerWarehouseID = data2.ToArray();


            long[] ManagerRecievWarehouseID = null;
            var data3 = _context.WarehouseOfficial.Where(a => (a.HR_EMP_ID == User.Identity.GetUserName() && a.WarehouseOfficialTypeID == 6) || (User.Identity.GetUserName() == "1111111111")).Select(a => a.WarehouseID).ToList();
            ManagerRecievWarehouseID = data3.ToArray();


            int[] CommitteesMJR_ST_ID = null;
            var data4 = _context.Committee.Where(a => (a.HR_EMP_NO == User.Identity.GetUserName() || User.Identity.GetUserName() == "1111111111")).Select(a => a.HR_MJR_ST_ID).ToList();
            CommitteesMJR_ST_ID = data4.ToArray();

            var data = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementSupplyType).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.MovementStatusId == StatusID && (WarehouseID == null || WarehouseID.Contains(t.WarehouseId.GetValueOrDefault())) && t.MovementStatusId != (int)MovementsEnums.MovementsStatus.WaitingFeatureSerialNumber && t.MovementStatusId != (int)MovementsEnums.MovementsStatus.WaitingAppointmentConfirmation && t.MovementStatusId != (int)MovementsEnums.MovementsStatus.AwaitingDistribution).ToList();

            if (ConfermationNo == "ReceiptDoneReceipt6" && StatusID == 8)
            {
                data = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementSupplyType).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.MovementStatusId > (int)MovementsEnums.MovementsStatus.ExaminationInspection && t.MovementStatusId != (int)MovementsEnums.MovementsStatus.AwaitingDistribution).ToList();
            }
            else if (StatusID == 8)
            {
                if (IDMngAllWarehouse is not null && User.Identity.GetUserName() == IDMngAllWarehouse)
                {
                    data1 = _context.WarehouseOfficial.Where(a => (a.WarehouseOfficialTypeID == 5 || a.WarehouseOfficialTypeID == 10)).Select(a => a.WarehouseID).ToList();
                    WarehouseID = data1.ToArray();
                }

                if (ConfermationNo != null)
                {
                    data = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementSupplyType).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => (t.MovementStatusId == (int)MovementsEnums.MovementsStatus.SupplyDone || t.MovementStatusId == (int)MovementsEnums.MovementsStatus.InstllationDone) && (id == 0 || t.ID == id) && ((ManagerWarehouseID == null || t.CreatedBy == User.Identity.GetUserName() || ManagerWarehouseID.Contains(t.WarehouseId2) || ManagerWarehouseID.Contains(t.WarehouseId.GetValueOrDefault())) || (WarehouseID == null || WarehouseID.Contains(t.WarehouseId2))) && t.ConfermationNo == ConfermationNo).ToList();
                }
                else
                {
                    data = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementSupplyType).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => (t.MovementStatusId == (int)MovementsEnums.MovementsStatus.SupplyDone || t.MovementStatusId == (int)MovementsEnums.MovementsStatus.InstllationDone) && (id == 0 || t.ID == id) && ((ManagerWarehouseID == null || t.CreatedBy == User.Identity.GetUserName() || ManagerWarehouseID.Contains(t.WarehouseId2) || ManagerWarehouseID.Contains(t.WarehouseId.GetValueOrDefault())) || (WarehouseID == null || WarehouseID.Contains(t.WarehouseId2)))).ToList();
                }
            }
            else if (StatusID == 6)
            {
                data = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementSupplyType).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.MovementStatusId == (int)MovementsEnums.MovementsStatus.TemporaryReceiptAfterExamination && (id == 0 || t.ID == id) && ((ManagerRecievWarehouseID == null || ManagerRecievWarehouseID.Contains(t.WarehouseId.GetValueOrDefault())))).ToList();
            }
            else if (StatusID == 3)
            {
                bool ReceivingYardOfficer = User.IsInRole("ReceivingYardOfficer");
                bool ReceiveRoleAssignDateByIdentity = User.IsInRole("TechnicalRoleAssignDateByIdentity");

                data = _context.Movment
                    .Where(x => x.MovementStatusId == (int)MovementsEnums.MovementsStatus.AwaitingTemporaryReceipt && (id == 0 || x.ID == id)
                    && (ReceivingYardOfficer ?
                    ReceiveRoleAssignDateByIdentity ? (x.MovementSupplyTypeId == 2 && x.WarehouseId == null && x.InstallationTechnicaleNationalID == User.Identity.GetUserName())
                    || x.MovementSupplyTypeId != 2 && x.WarehouseId != null && (ManagerRecievWarehouseID == null || ManagerRecievWarehouseID.Contains(x.WarehouseId.GetValueOrDefault())) : x.MovementSupplyTypeId != 2
                 : ReceiveRoleAssignDateByIdentity ? (x.MovementSupplyTypeId == 2 && x.WarehouseId == null && x.InstallationTechnicaleNationalID == User.Identity.GetUserName()) : 1 != 1))
                    .Include(t => t.Warehouse).Include(t => t.MovementSupplyType).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).ToList();
            }
            else if (StatusID == 25)
            {
                data = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementSupplyType).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.MovementStatusId == (int)MovementsEnums.MovementsStatus.MngWarehouseInsallation1 && (id == 0 || t.ID == id) && (ManagerWarehouseID == null || ManagerWarehouseID.Contains(t.WarehouseId.GetValueOrDefault()))).ToList();
            }
            else if (StatusID == 26)
            {
                data = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementSupplyType).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.MovementStatusId == (int)MovementsEnums.MovementsStatus.PermissionsUser && (id == 0 || t.ID == id) && ((PerWarehouseID == null || PerWarehouseID.Contains(t.WarehouseId.GetValueOrDefault())))).ToList();
            }
            else if (StatusID == 17)
            {
                data = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementSupplyType).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.MovementStatusId == (int)MovementsEnums.MovementsStatus.WarehouseManager && (id == 0 || t.ID == id) && (ManagerWarehouseID == null || ManagerWarehouseID.Contains(t.WarehouseId2))).ToList();
            }
            else if (id != 0 && StatusID != 7)
            {
                if (StatusID == 4)
                {
                    data = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementSupplyType).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.ID == id).ToList();
                }
                else
                {
                    data = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementSupplyType).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.ID == id && (WarehouseID == null || WarehouseID.Contains(t.WarehouseId.GetValueOrDefault()))).ToList();
                }
            }
            else if (StatusID == 0)
            {
                data = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementSupplyType).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.MovementStatusId != (int)MovementsEnums.MovementsStatus.WaitingFeatureSerialNumber && t.MovementStatusId != (int)MovementsEnums.MovementsStatus.WaitingAppointmentConfirmation && t.MovementStatusId != (int)MovementsEnums.MovementsStatus.AwaitingDistribution).ToList();
            }
            else if (StatusID == 7 && id != 0)
            {
                data = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementSupplyType).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.MovementStatusId == StatusID && t.ID == id && (WarehouseID == null || WarehouseID.Contains(t.WarehouseId2))).ToList();
            }
            else if (StatusID == 7)
            {
                data = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementSupplyType).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.MovementStatusId == StatusID && (WarehouseID == null || WarehouseID.Contains(t.WarehouseId2))).ToList();
            }
            else if (StatusID == 4 && ConfermationNo != null)
            {
                data = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementSupplyType).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => CommitteesMJR_ST_ID.Contains(t.Warehouse.HR_MJR_ST_ID) && (t.MovementStatusId == (int)MovementsEnums.MovementsStatus.ExaminationInspection || t.MovementStatusId == (int)MovementsEnums.MovementsStatus.WaitingCommitteeManegerAccept) && t.ConfermationNo == ConfermationNo).ToList();
            }
            else if (StatusID == 4)
            {
                data = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementSupplyType).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => CommitteesMJR_ST_ID.Contains(t.Warehouse.HR_MJR_ST_ID) && (t.MovementStatusId == (int)MovementsEnums.MovementsStatus.WaitingCommitteeManegerAccept || t.MovementStatusId == (int)MovementsEnums.MovementsStatus.ExaminationInspection)).ToList();
            }
            else if (ConfermationNo != null && ConfermationNo != "")
            {
                data = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementSupplyType).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.ConfermationNo == ConfermationNo).ToList();
            }


            return View(data);
        }

        public IActionResult SerialNumberAttributesMAster(int id, string ConfermationNo, int StatusID)
        {
            var data = _context.Movment.Include(t => t.Warehouse).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.MovementStatusId == StatusID && (t.CommunicationsOfficerID == User.Identity.GetUserName() || User.Identity.GetUserName() == "1111111111")).ToList();
            if (id != 0)
            {
                data = _context.Movment.Include(t => t.Warehouse).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.ID == id && (t.CommunicationsOfficerID == User.Identity.GetUserName() || User.Identity.GetUserName() == "1111111111")).ToList();
                return View(data);
            }
            else
            {
                if (ConfermationNo != null)
                {
                    data = _context.Movment.Include(t => t.Warehouse).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.ConfermationNo == ConfermationNo && (t.CommunicationsOfficerID == User.Identity.GetUserName() || User.Identity.GetUserName() == "1111111111")).ToList();
                }
                else if (StatusID == 0)
                {
                    data = _context.Movment.Include(t => t.Warehouse).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.CommunicationsOfficerID == User.Identity.GetUserName() || User.Identity.GetUserName() == "1111111111").ToList();
                }
            }
            return View(data);
        }

        public IActionResult AllocationItemsMaster(int id, string ConfermationNo, int StatusID)
        {
            var data = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.MovementStatusId == StatusID && (t.CommunicationsOfficerID == User.Identity.GetUserName() || User.Identity.GetUserName() == "1111111111")).ToList();

            if (id != 0)
            {
                data = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.ID == id && (t.CommunicationsOfficerID == User.Identity.GetUserName() || User.Identity.GetUserName() == "1111111111")).ToList();
                return View(data);
            }
            else
            {
                if (ConfermationNo != null)
                {
                    data = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.ConfermationNo == ConfermationNo && (t.CommunicationsOfficerID == User.Identity.GetUserName() || User.Identity.GetUserName() == "1111111111")).ToList();
                }
                else if (StatusID == 0)
                {
                    data = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.CommunicationsOfficerID == User.Identity.GetUserName() || User.Identity.GetUserName() == "1111111111").ToList();
                }
            }
            return View(data);
        }

        public IActionResult MoveItemsToDrivers(string ConfermationNo, int StatusId)
        {
            ViewData["ItemId"] = new SelectList(_context.Item.Where(a => a.IsActive == true), "ItemID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup.Where(a => a.IsActive == true), "Id", "ItemsGroupName");
            ViewData["RegionID"] = new SelectList(_context.Region, "Id", "Name");
            ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseNatureID == 1), "WarehouseID", "WarehouseName");
            var data2 = _context.Movment.FirstOrDefault(a => a.ConfermationNo == ConfermationNo && a.MovementStatusId == StatusId);

            return View(data2);
        }

        public IActionResult AllocationItemsDetails(int id, int StatusId)
        {
            ViewData["ItemId"] = new SelectList(_context.Item.Where(a => a.IsActive == true), "ItemID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup.Where(a => a.IsActive == true), "Id", "ItemsGroupName");
            ViewData["RegionID"] = new SelectList(_context.Region, "Id", "Name");
            ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseNatureID == 2), "WarehouseID", "WarehouseName");
            var data2 = _context.Movment.FirstOrDefault(a => a.ID == id);

            return View(data2);
        }

        public IActionResult SerialNumberDetails(int id, int StatusId)
        {

            var data2 = _context.Movment.FirstOrDefault(a => a.ID == id && a.MovementStatusId == StatusId);
            ViewData["ItemId"] = new SelectList(_context.Item.Where(a => a.IsActive == true), "ItemID", "Name");
            return View(data2);
        }

        public IActionResult VehiclesDetails(int id, int StatusId)
        {

            var data2 = _context.Movment.FirstOrDefault(a => a.ID == id && a.MovementStatusId == StatusId);
            ViewData["ItemId"] = new SelectList(_context.Item.Where(a => a.IsActive == true), "ItemID", "Name");

            ViewData["CarCompanyId"] = new SelectList(_context.CarCompany, "ID", "Name");
            ViewData["CarID"] = new SelectList(_context.Cars, "ID", "Name");
            ViewData["VehiclesStatusId"] = new SelectList(_context.VehiclesStatus, "ID", "Name");
            ViewData["VehicleUseTypeId"] = new SelectList(_context.VehicleUseTypes, "ID", "Name");
            ViewData["YearsTBId"] = new SelectList(_context.YearsTB.OrderByDescending(a => a.Name), "ID", "Name");
            ViewData["CarColorId"] = new SelectList(_context.CarColor, "ID", "Name");
            ViewData["CategoryId"] = new SelectList(_context.CategoryCar, "ID", "Name");

            return View(data2);
        }

        public IActionResult Vehicles(int id)
        {
            var MovementsItems = _context.MovementsItem.Include(a => a.Item.ItemsGroup).Where(a => a.ID == id).FirstOrDefault();
            var data = _context.Vehicle.Include(x => x.VehicleUseTypes).Include(x => x.Item).Include(x => x.CategoryCars).Include(x => x.CarCompany).Include(x => x.CarColor).Where(x => x.MovementItemId == id).ToList();

            ViewData["CarCompanyId"] = new SelectList(_context.CarCompany, "ID", "Name");
            ViewData["VehiclesStatusId"] = new SelectList(_context.VehiclesStatus, "ID", "Name");
            ViewData["VehicleUseTypeId"] = new SelectList(_context.VehicleUseTypes, "ID", "Name");
            ViewData["YearsTBId"] = new SelectList(_context.YearsTB, "ID", "Name");
            ViewData["CarID"] = new SelectList(_context.Cars, "ID", "Name");
            ViewData["CarColorId"] = new SelectList(_context.CarColor, "ID", "Name");
            ViewData["CategoryId"] = new SelectList(_context.CategoryCar, "ID", "Name");

            return View(data);
        }

        public IActionResult VehiclesDetailsList(int id)
        {
            //var data = _context.MovementsItem.Include(t => t.Movement).Include(t => t.Item).Include(t => t.Mensuration).Include(t => t.Mensuration2).Where(a => a.MovementId == id && a.IsVehicles == true).ToList();
            var data = _context.MovementsItem.Include(t => t.Movement).Include(t => t.Item).Where(a => a.MovementId == id && a.IsVehicles == true).ToList();
            foreach (var item in data)
            {
                item.CountSerialNumber = _context.Vehicle.Where(x => x.MovementItemId == item.ID).Count();
            }
            return View(data);
        }

        public IActionResult MovementItemsAttributes(int id)
        {
            var MovementsItems = _context.MovementsItem.Include(a => a.Item.ItemsGroup).Where(a => a.ID == id).FirstOrDefault();

            var data = _context.MovementItemsAttribute.Include(t => t.MovementsItem.Item).Include(t => t.AttributesValue.Attribute).Include(a => a.AttributesValue).Where(a => a.MovementsItemId == id);
            ViewData["AttributesID"] = new SelectList(_context.ItemsAttributesValue.Where(x => x.ItemID == MovementsItems.ItemId), "AttributeID", "AttributeID");

            return View(data);
        }

        public IActionResult AllocationItemsDetailsList(int id)
        {
            //var data = _context.MovementsItem.Include(t => t.Movement).Include(t => t.Item).Include(t => t.Mensuration).Include(t => t.Mensuration2).Where(a => a.MovementId == id);
            var data = _context.MovementsItem.Include(t => t.Movement).Include(t => t.Item).Where(a => a.MovementId == id);
            return View(data);
        }

        public IActionResult SerialNumberDetailsList(int id)
        {
            //var data = _context.MovementsItem.Include(t => t.Movement).Include(t => t.Item).Include(t => t.Mensuration).Include(t => t.Mensuration2).Where(a => a.MovementId == id && a.IsVehicles == false).ToList();
            var data = _context.MovementsItem.Include(t => t.Movement).Include(t => t.Item).Where(a => a.MovementId == id && a.IsVehicles == false).ToList();
            foreach (var item in data)
            {
                item.CountSerialNumber = _context.SerialNumberToMovementItem.Where(x => x.MovementsItemsID == item.ID).Count();
                item.CountSerialNumber = _context.SerialNumberToMovementItem.Where(x => x.MovementsItemsID == item.ID).Count();
            }
            return View(data);
        }

        public IActionResult ItemsTermsList(int id)
        {
            var data = _context.MovementItemTerms.Include(x => x.MovementsItems).Include(x => x.MovementsItems.Item).Where(x => x.MovementsItems.MovementId == id).OrderBy(x => x.MovementsItemID);
            return View(data);
        }

        public JsonResult CheckDataOfVehicles(int id)
        {
            var data = _context.MovementsItem.Include(t => t.Movement).Include(t => t.Item).Where(a => a.MovementId == id).ToList();
            var success = 1;

            foreach (var item in data)
            {
                var CountVehicle = _context.Vehicle.Where(x => x.MovementItemId == item.ID).Count();


                if (CountVehicle != item.SuppliedQuantity)
                {
                    success = 2;
                }

                var MovementItemTermsCount = _context.MovementItemTerms.Where(x => x.MovementsItemID == item.ID).Count();

                if (MovementItemTermsCount < 1)
                {
                    success = 3;
                }

            }

            return Json(new { success });
        }

        public JsonResult CheckSerialNumber(int id)
        {
            var data = _context.MovementsItem.Include(t => t.Movement).Include(t => t.Item).Where(a => a.MovementId == id && a.IsSerialNumber == true).ToList();
            var success = 1;

            foreach (var item in data)
            {
                var CountSeial = _context.SerialNumberToMovementItem.Where(x => x.MovementsItemsID == item.ID).Count();


                if (CountSeial != (item.SuppliedQuantity * item.QuantityforMovementUnit))
                {
                    success = 2;
                }

            }

            var data2 = _context.MovementsItem.Include(t => t.Movement).Include(t => t.Item).Where(a => a.MovementId == id).ToList();

            foreach (var item2 in data2)
            {
                var CountAttr = _context.MovementItemsAttribute.Where(x => x.MovementsItemId == item2.ID).Count();
                if (CountAttr < 1)
                {
                    success = 3;
                }

                var MovementItemTermsCount = _context.MovementItemTerms.Where(x => x.MovementsItemID == item2.ID).Count();

                if (MovementItemTermsCount < 1)
                {
                    success = 4;
                }
            }

            return Json(new { success });
        }


        public JsonResult CheckVehicles(int id, int CategoryId, int TypeOfUseID, int CarColorId, int StatusID, int YearsID, string ChassisNumber, string SerialNumber, string PlateNumber, string Letter1, string Letter2, string Letter3, string LetterE1, string LetterE2, string LetterE3,int CompanyId)
        {
            var MovementsItem = _context.MovementsItem.Where(a => a.ID == id).FirstOrDefault();
            var VehiclesCount = _context.Vehicle.Where(a => a.MovementItemId == id).Count();
            var HaveChassisNumber = _context.Vehicle.Where(a => a.ChassisNumber == ChassisNumber).Count();
            var HaveSerialNumber = _context.Vehicle.Where(a => a.SerialNumber == SerialNumber).Count();
            var HavePlateNumber = _context.Vehicle.Where(a => a.PlateNumber == PlateNumber && a.Letter1 == Letter1 && a.Letter2 == Letter2 && a.Letter3 == Letter3 && a.LetterE1 == LetterE1 && a.LetterE2 == LetterE2 && a.LetterE3 == LetterE3).Count();

            var success = 1;

            if (HaveChassisNumber > 0)
            {
                success = 2;
            }
            if (HaveSerialNumber > 0)
            {
                success = 3;
            }
            if (HavePlateNumber > 0)
            {
                success = 4;
            }

            if (VehiclesCount >= MovementsItem.SuppliedQuantity)
            {
                success = 5;
            }

            if (success == 1)
            {
                try
                {
                    var AttributesValueID = CategoryId.ToString() + "-" + YearsID.ToString();

                    var CategoryName = _context.CategoryCar.Where(a => a.ID == CategoryId).Select(a => a.Name).FirstOrDefault();
                    var YearsTBName = _context.YearsTB.Where(a => a.ID == YearsID).Select(a => a.Name).FirstOrDefault();
                    var AttributesValueNames = CategoryName + "-" + YearsTBName;

                    if (AttributesValueID != "")
                    {
                        Regex nymber = new Regex(@"^\d+");
                        var sp = AttributesValueID.Split('-').OrderBy(x => Convert.ToInt32(nymber.Match(x).Value)).ThenBy(x => nymber.Replace(x, ""));

                        AttributesValueID = "";
                        foreach (var t in sp)
                        {
                            var AttName = _context.AttributesValue.Include(x => x.Attribute).Where(x => x.AttributesValueID == Convert.ToInt32(t)).Select(x => x.AttributeValueName + '/' + x.Attribute.AttributeName).FirstOrDefault();
                            if (AttributesValueID == "")
                            {
                                AttributesValueID = t;
                            }
                            else
                            {
                                AttributesValueID = AttributesValueID + "-" + t;
                            }
                        }
                    }

                    var InternalCode = MovementsItem.ItemId.ToString() + AttributesValueID.Replace("-", "");
                    MovementsItem.InternalCode = InternalCode;
                    MovementsItem.AttributeIds = AttributesValueID;
                    MovementsItem.AttributeNames = AttributesValueNames;
                    Vehicles Vehicle = new Vehicles();
                    Vehicle.MovementItemId = id;
                    Vehicle.ItemID = MovementsItem.ItemId;
                    Vehicle.CarCategoryId = CategoryId;
                    Vehicle.CarCompanyId = CompanyId;
                    Vehicle.TypeOfUseID = TypeOfUseID;
                    Vehicle.CarColorId = CarColorId;
                    Vehicle.StatusID = StatusID;
                    Vehicle.YearsID = YearsID;
                    Vehicle.ChassisNumber = ChassisNumber;
                    Vehicle.SerialNumber = SerialNumber;
                    Vehicle.PlateNumber = PlateNumber;
                    Vehicle.Letter1 = Letter1;
                    Vehicle.Letter2 = Letter2;
                    Vehicle.Letter3 = Letter3;
                    Vehicle.LetterE1 = LetterE1;
                    Vehicle.LetterE2 = LetterE2;
                    Vehicle.LetterE3 = LetterE3;
                    Vehicle.PrisonNo = 0;
                    Vehicle.CreatedBy = User.Identity.GetUserName();
                    Vehicle.CreationDate = DateTime.Now;
                    _context.Vehicle.Add(Vehicle);
                    _context.SaveChanges();
                }
                catch (Exception e)
                {

                }
            }
            return Json(new { success });
        }

        public IActionResult AllocationItemsDriversDetails(string ConfermationNo, int StatusId)
        {
            ViewData["ItemId"] = new SelectList(_context.Item.Where(a => a.IsActive == true), "ItemID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup.Where(a => a.IsActive == true), "Id", "ItemsGroupName");
            ViewData["RegionID"] = new SelectList(_context.Region, "Id", "Name");
            ViewData["DriversId"] = new SelectList(_context.Driver, "ID", "NationalID");
            ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseNatureID == 1), "WarehouseID", "WarehouseName");
            var data2 = _context.Movment.FirstOrDefault(a => a.ConfermationNo == ConfermationNo && a.MovementStatusId == StatusId);

            return View(data2);
        }

        public IActionResult AllocationItemsDriversList(int id)
        {
            var data = _context.MovementAllocationItem.Include(t => t.Item).Include(t => t.Region).Include(t => t.Movment).Where(a => a.MovementId == id);
            return View(data);
        }

        public IActionResult AllocationItemsDriversTable(int id)
        {
            var data = _context.MovementAllocationItemsDelevriys.Include(t => t.Movment).Include(t => t.MovementsItem).Include(t => t.MovementsItem.Item).Include(t => t.Warehouse).Include(t => t.Driver).Include(t => t.Driver.Car).Include(t => t.Region).Include(t => t.StatusDelevriys).Where(a => a.MovementAllocationItemsID == id);
            return View(data);
        }




        public JsonResult ActionToWarehouse(int id)
        {

            var DelevriysADD = _context.MovementAllocationItemsDelevriys.Include(t => t.MovementsItem).Include(t => t.Driver).Where(x => x.ID == id).FirstOrDefault();

            var Movment = _context.Movment.Where(a => a.ID == DelevriysADD.MovementID).FirstOrDefault();
            var MovementsItem = _context.MovementsItem.Where(a => a.ID == DelevriysADD.MovementItemsID).FirstOrDefault();

            var FlagDone = true;
            if (DelevriysADD.TotalQuantityMovementUnit != DelevriysADD.QuantitiesCheck)
            {
                FlagDone = false;
            }

            if (FlagDone == true)
            {
                DelevriysADD.StatuseID = 4;
                DelevriysADD.CreationDate = DateTime.Now;
                DelevriysADD.CreatedBy = User.Identity.GetUserName();

                var WarehouseOfficials3 = _context.WarehouseOfficial.Where(a => a.WarehouseID == DelevriysADD.WarehouseID && (a.WarehouseOfficialTypeID == 5 || a.WarehouseOfficialTypeID == 10) && a.Active == true).FirstOrDefault();

                ItemQuantities ItemQuantitie = new ItemQuantities();
                ItemQuantitie.InternalCode = MovementsItem.InternalCode;
                ItemQuantitie.TypeID = 1;
                ItemQuantitie.ItemId = Convert.ToInt32(MovementsItem.ItemId);
                ItemQuantitie.AttributeIds = MovementsItem.AttributeIds;
                ItemQuantitie.AttributeNames = MovementsItem.AttributeNames;
                ItemQuantitie.WarehouseID = DelevriysADD.WarehouseID;
                ItemQuantitie.NationalID = WarehouseOfficials3.HR_EMP_ID;
                ItemQuantitie.DepartmentID = 0;
                ItemQuantitie.ItemStatusID = 1;
                ItemQuantitie.TransactionID = Movment.ID;
                ItemQuantitie.InsideQuantity = DelevriysADD.QuantitiesCheck;
                ItemQuantitie.BarCode = MovementsItem.BarCode;
                ItemQuantitie.OutsideQuantity = 0;
                ItemQuantitie.IsReserved = false;
                ItemQuantitie.CreatedBy = User.Identity.GetUserName();
                ItemQuantitie.CreationDate = DateTime.Now;
                _context.ItemsQuantities.Add(ItemQuantitie);
                _context.SaveChanges();

                for (int i = 0; i < DelevriysADD.QuantitiesCheck; i++)
                {
                    Custdy Custdys = new Custdy();
                    var CustdyOld = _context.Custdys.Where(a => a.ItemID == Convert.ToInt32(MovementsItem.ItemId) && a.AttributeIds == MovementsItem.AttributeIds && a.BarCode == MovementsItem.BarCode && a.Active == true && a.TransactionID == DelevriysADD.ID).FirstOrDefault();

                    CustdyOld.Active = false;
                    CustdyOld.EndDate = DateTime.Now;
                    CustdyOld.ModifiedDate = DateTime.Now;
                    CustdyOld.ModifiedBy = User.Identity.GetUserName();

                    //Custdys.ItemsQuantitiesID = ItemQuantitie.ID;
                    Custdys.InternalCode = CustdyOld.InternalCode;
                    Custdys.TaxValue = CustdyOld.TaxValue;
                    Custdys.Price = CustdyOld.Price;
                    Custdys.MovementsItemsID = CustdyOld.MovementsItemsID;
                    Custdys.BarCodeInternal = CustdyOld.BarCodeInternal;
                    Custdys.SerialNumber = CustdyOld.SerialNumber;
                    Custdys.FiscalYear = MovementsItem.Movement.ConfermationDateG.Year.ToString();
                    Custdys.NationalID = WarehouseOfficials3.HR_EMP_ID;
                    Custdys.ItemID = Convert.ToInt32(MovementsItem.ItemId);
                    Custdys.Quantity = 1;
                    Custdys.BarCode = MovementsItem.BarCode;
                    Custdys.Description = MovementsItem.Description;
                    Custdys.ItemStatusID = 1;
                    Custdys.AttributeIds = MovementsItem.AttributeIds;
                    Custdys.AttributeNames = MovementsItem.AttributeNames;
                    Custdys.WarehouseID = DelevriysADD.WarehouseID;
                    Custdys.CustdyById = 1;
                    Custdys.RequestBeneficiaryID = 3;
                    Custdys.TransactionID = Movment.ID;
                    Custdys.IsReserved = false;
                    Custdys.ToRegionID = DelevriysADD.RegionID;
                    Custdys.Active = true;
                    Custdys.StartDate = DateTime.Now;
                    Custdys.CreationDate = DateTime.Now;
                    Custdys.CreatedBy = User.Identity.GetUserName();
                    _context.Add(Custdys);
                    _context.SaveChanges();
                }

                var TotalQuantitieOld = _context.TotalQuantitie.Where(a => a.ItemID == Convert.ToInt32(MovementsItem.ItemId) && a.WarehouseId == DelevriysADD.WarehouseID && a.InternalCode == MovementsItem.InternalCode).FirstOrDefault();

                if (TotalQuantitieOld != null)
                {
                    TotalQuantitiesLogs TotalQuantitiesLog = new TotalQuantitiesLogs();
                    TotalQuantitiesLog.TotalQuantitiesId = TotalQuantitieOld.ID;
                    TotalQuantitiesLog.OldQuantitie = TotalQuantitieOld.Quantitie;

                    TotalQuantitieOld.Quantitie = TotalQuantitieOld.Quantitie + DelevriysADD.QuantitiesCheck;

                    TotalQuantitiesLog.NewQuantitie = TotalQuantitieOld.Quantitie;
                    TotalQuantitiesLog.LastDateUpdate = DateTime.Now;

                    _context.Add(TotalQuantitiesLog);
                }
                else
                {
                    TotalQuantities TotalQuantitie = new TotalQuantities();
                    TotalQuantitie.ItemID = Convert.ToInt32(MovementsItem.ItemId);

                    TotalQuantitie.AttributeIds = MovementsItem.AttributeIds;
                    TotalQuantitie.AttributeNames = MovementsItem.AttributeNames;
                    TotalQuantitie.InternalCode = MovementsItem.InternalCode;

                    TotalQuantitie.WarehouseId = DelevriysADD.WarehouseID;
                    TotalQuantitie.BarCode = MovementsItem.BarCode;
                    TotalQuantitie.Quantitie = DelevriysADD.QuantitiesCheck;
                    TotalQuantitie.ItemStatusID = 1;
                    TotalQuantitie.LastUpdate = DateTime.Now;
                    TotalQuantitie.LastUserUpdate = User.Identity.GetUserName();
                    _context.Add(TotalQuantitie);
                    _context.SaveChanges();

                    TotalQuantitiesLogs TotalQuantitiesLog = new TotalQuantitiesLogs();
                    TotalQuantitiesLog.TotalQuantitiesId = TotalQuantitie.ID;
                    TotalQuantitiesLog.OldQuantitie = 0;
                    TotalQuantitiesLog.NewQuantitie = DelevriysADD.QuantitiesCheck;
                    TotalQuantitiesLog.LastDateUpdate = DateTime.Now;

                    _context.Add(TotalQuantitiesLog);
                }

                _context.SaveChanges();
                return Json(new { success = 1 });
            }
            else
            {
                return Json(new { success = 2 });
            }
        }



        public JsonResult CheckBarcode(string barcodeno, int id)
        {
            var RequestDetailUpdated = _context.RequestDetail.Where(x => x.RequestID == id && x.BarCode == barcodeno).FirstOrDefault();
            var MovementAllocationItemsDelevriysUpdated = _context.MovementAllocationItemsDelevriys.Include(t => t.Movment).Include(t => t.MovementsItem).Where(x => x.ID == id && x.MovementsItem.BarCode == barcodeno).FirstOrDefault();

            if (MovementAllocationItemsDelevriysUpdated == null)
            {
                return Json(new { success = 0 });
            }
            else
            {
                return Json(new { success = MovementAllocationItemsDelevriysUpdated.Movment.WarehouseId2 });
            }

        }


        public IActionResult AllocationItemsDriversTableCustdy(int Pages, int Takes, int searchText, string searchval, long warehouseid)
        {

            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.Custdys.Include(t => t.Item).Where(x => x.BarCode.Contains(searchval.Trim()) && x.IsReserved == true && x.CustdyById == 1 && x.ReservedForExchange == false && x.WarehouseID == warehouseid).Count();
                var data = _context.Custdys.Include(t => t.Item).Where(x => x.BarCode.Contains(searchval.Trim()) && x.IsReserved == true && x.CustdyById == 1 && x.ReservedForExchange == false && x.WarehouseID == warehouseid).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToList();

                return View(data);
            }
            else if (searchText == 2)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.Custdys.Include(t => t.Item).Where(x => x.ResForExchRequestMasterID == Convert.ToInt32(searchval.Trim()) && x.IsReserved == true && x.CustdyById == 1 && x.ReservedForExchange == true).Count();
                var data = _context.Custdys.Include(t => t.Item).Where(x => x.ResForExchRequestMasterID == Convert.ToInt32(searchval.Trim()) && x.IsReserved == true && x.CustdyById == 1 && x.ReservedForExchange == true).OrderByDescending(x => x.ItemID).Skip(skip).Take(Takes).ToList();

                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.Custdys.Include(t => t.Item).Where(x => x.ReservedForExchange == false && x.IsReserved == false && x.CustdyById == 1 && x.WarehouseID == warehouseid).Count();
                var data = _context.Custdys.Include(t => t.Item).Where(x => x.ReservedForExchange == false && x.IsReserved == false && x.CustdyById == 1 && x.WarehouseID == warehouseid).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToList();
                return View(data);
            }
        }

        public async Task<IActionResult> CheckForDrvers(int id, string Barcode)
        {
            var MovementAllocationItemsDelevriysUpdated = _context.MovementAllocationItemsDelevriys.Include(t => t.MovementsItem).Where(x => x.ID == id && x.MovementsItem.BarCode == Barcode).FirstOrDefault();
            if (MovementAllocationItemsDelevriysUpdated != null)
            {
                if ((int)MovementAllocationItemsDelevriysUpdated.Quantities != (int)MovementAllocationItemsDelevriysUpdated.QuantitiesCheck)
                {
                    MovementAllocationItemsDelevriysUpdated.QuantitiesCheck = MovementAllocationItemsDelevriysUpdated.QuantitiesCheck + 1;
                    await _context.SaveChangesAsync();
                }
            }
            var data = await _context.MovementAllocationItemsDelevriys.Include(t => t.Movment).Include(t => t.MovementsItem).Include(t => t.MovementsItem.Item).Include(t => t.Warehouse).Include(t => t.Driver).Include(t => t.Driver.Car).Include(t => t.Region).Include(t => t.StatusDelevriys).Where(a => a.ID == id).ToListAsync();
            return View(data);
        }

        public JsonResult selectionItemByInternalCode(int id, string Barcode, int Custdyid)
        {
            var CustdysSelection2 = _context.Custdys.Where(x => x.ID == Custdyid && x.BarCode == Barcode).FirstOrDefault();

            var MovementAllocationItemsDelevriysUpdated = _context.MovementAllocationItemsDelevriys.Include(t => t.MovementsItem).Where(x => x.ID == id && x.MovementsItem.BarCode == Barcode && x.MovementsItem.ItemId == CustdysSelection2.ItemID && x.MovementsItem.AttributeIds == CustdysSelection2.AttributeIds).FirstOrDefault();
            if (MovementAllocationItemsDelevriysUpdated != null)
            {
                if ((int)MovementAllocationItemsDelevriysUpdated.QuantitiesCheck != (int)(MovementAllocationItemsDelevriysUpdated.Quantities * MovementAllocationItemsDelevriysUpdated.MovementsItem.QuantityforMovementUnit))
                {
                    MovementAllocationItemsDelevriysUpdated.QuantitiesCheck = MovementAllocationItemsDelevriysUpdated.QuantitiesCheck + 1;

                    var CustdysSelection = _context.Custdys.Where(y => y.ID == Custdyid && y.BarCode == Barcode).FirstOrDefault();

                    CustdysSelection.ReservedForExchange = true;
                    CustdysSelection.ResForExchRequestDetailID = MovementAllocationItemsDelevriysUpdated.ID;
                    CustdysSelection.ResForExchRequestMasterID = MovementAllocationItemsDelevriysUpdated.MovementID;

                    _context.SaveChangesAsync();
                    return Json(new { success = 1 });
                }
                else
                {
                    return Json(new { success = 3 });
                }
            }
            else
            {
                return Json(new { success = 2 });
            }

            var RequestDetailUpdated = _context.RequestDetail.Where(x => x.RequestID == id && x.BarCode == Barcode && x.ItemID == CustdysSelection2.ItemID && x.AttributeApprIds == CustdysSelection2.AttributeIds).FirstOrDefault();
            if (RequestDetailUpdated != null)
            {
                if ((int)RequestDetailUpdated.QuantityInventory != (int)RequestDetailUpdated.QuantityApproved)
                {
                    RequestDetailUpdated.QuantityInventory = RequestDetailUpdated.QuantityInventory + 1;

                    var CustdysSelection = _context.Custdys.Where(y => y.ID == Custdyid && y.BarCode == Barcode).FirstOrDefault();

                    CustdysSelection.ReservedForExchange = true;
                    CustdysSelection.ResForExchRequestDetailID = RequestDetailUpdated.Id;
                    CustdysSelection.ResForExchRequestMasterID = RequestDetailUpdated.RequestID;

                    _context.SaveChangesAsync();
                    return Json(new { success = 1 });
                }
                else
                {
                    return Json(new { success = 3 });
                }
            }
            else
            {
                return Json(new { success = 2 });
            }
        }

        public JsonResult ActionToDrvers(int id)
        {

            var DelevriysADD = _context.MovementAllocationItemsDelevriys.Include(t => t.MovementsItem).Include(t => t.Driver).Where(x => x.ID == id).FirstOrDefault();

            var Movment = _context.Movment.Where(a => a.ID == DelevriysADD.MovementID).FirstOrDefault();
            var MovementsItem = _context.MovementsItem.Where(a => a.ID == DelevriysADD.MovementItemsID).FirstOrDefault();

            var FlagDone = true;
            if (DelevriysADD.TotalQuantityMovementUnit != DelevriysADD.QuantitiesCheck)
            {
                FlagDone = false;
            }

            if (FlagDone == true)
            {
                DelevriysADD.StatuseID = 3;
                DelevriysADD.CreationDate = DateTime.Now;
                DelevriysADD.CreatedBy = User.Identity.GetUserName();

                var ItemQuantitie = _context.ItemsQuantities.Where(a => a.TransactionID == DelevriysADD.MovementID && a.WarehouseID == Movment.WarehouseId2 && a.ItemId == MovementsItem.ItemId && a.RegionID == DelevriysADD.RegionID && a.BarCode == MovementsItem.BarCode).FirstOrDefault();

                //التأكد بأن الكمية المصروفة لا تتجاوز الكمية الموزعه لهذه المنطقة
                if ((DelevriysADD.QuantitiesCheck + ItemQuantitie.OutsideQuantity) <= ItemQuantitie.InsideQuantity)
                {
                    ItemQuantitie.OutsideQuantity = ItemQuantitie.OutsideQuantity + DelevriysADD.QuantitiesCheck;
                    ItemQuantitie.CreatedBy = User.Identity.GetUserName();
                    ItemQuantitie.CreationDate = DateTime.Now;
                }
                else
                {
                    return Json(new { success = 3 });
                }

                for (int i = 0; i < DelevriysADD.QuantitiesCheck; i++)
                {
                    Custdy Custdys = new Custdy();
                    var CustdyOld = _context.Custdys.Where(a => a.ItemID == Convert.ToInt32(MovementsItem.ItemId) && a.AttributeIds == MovementsItem.AttributeIds && a.BarCode == MovementsItem.BarCode && a.Active == true && a.TransactionID == MovementsItem.Movement.ID).FirstOrDefault();

                    CustdyOld.Active = false;
                    CustdyOld.EndDate = DateTime.Now;
                    CustdyOld.ModifiedDate = DateTime.Now;
                    CustdyOld.ModifiedBy = User.Identity.GetUserName();


                    Custdys.InternalCode = CustdyOld.InternalCode;
                    Custdys.TaxValue = CustdyOld.TaxValue;
                    Custdys.Price = CustdyOld.Price;
                    Custdys.BarCodeInternal = CustdyOld.BarCodeInternal;
                    Custdys.MovementsItemsID = CustdyOld.MovementsItemsID;
                    Custdys.SerialNumber = CustdyOld.SerialNumber;
                    Custdys.FiscalYear = MovementsItem.Movement.ConfermationDateG.Year.ToString();
                    Custdys.NationalID = DelevriysADD.Driver.NationalID;
                    Custdys.ItemID = Convert.ToInt32(MovementsItem.ItemId);
                    Custdys.Quantity = 1;
                    Custdys.BarCode = MovementsItem.BarCode;
                    Custdys.Description = MovementsItem.Description;
                    Custdys.ItemStatusID = 1;
                    Custdys.WarehouseID = DelevriysADD.WarehouseID;
                    Custdys.AttributeIds = MovementsItem.AttributeIds;
                    Custdys.AttributeNames = MovementsItem.AttributeNames;
                    Custdys.CustdyById = 4;
                    Custdys.RequestBeneficiaryID = 3;
                    Custdys.TransactionID = DelevriysADD.ID;
                    Custdys.ItemsQuantitiesID = ItemQuantitie.ID;
                    Custdys.IsReserved = true;
                    Custdys.ToRegionID = DelevriysADD.RegionID;
                    Custdys.Active = true;
                    Custdys.StartDate = DateTime.Now;
                    Custdys.CreationDate = DateTime.Now;
                    Custdys.CreatedBy = User.Identity.GetUserName();
                    _context.Add(Custdys);
                    _context.SaveChanges();
                }

                _context.SaveChanges();
                return Json(new { success = 1 });
            }
            else
            {
                return Json(new { success = 2 });
            }
        }

        public IActionResult AllocationItemsDriversTableCheck(int id)
        {
            //var data = _context.MovementAllocationItemsDelevriys.Include(t => t.MovementsItem.Mensuration2).Include(t => t.MovementsItem.Mensuration).Include(t => t.Movment).Include(t => t.MovementsItem).Include(t => t.MovementsItem.Item).Include(t => t.Warehouse).Include(t => t.Driver).Include(t => t.Driver.Car).Include(t => t.Region).Include(t => t.StatusDelevriys).Where(a => a.ID == id);
            var data = _context.MovementAllocationItemsDelevriys.Include(t => t.Movment).Include(t => t.MovementsItem).Include(t => t.MovementsItem.Item).Include(t => t.Warehouse).Include(t => t.Driver).Include(t => t.Driver.Car).Include(t => t.Region).Include(t => t.StatusDelevriys).Where(a => a.ID == id);
            return View(data);
        }

        public JsonResult ActionDeleteAllocationDrivers(int id)
        {
            _context.MovementAllocationItemsDelevriys.Remove(_context.MovementAllocationItemsDelevriys.Where(a => a.ID == id).FirstOrDefault());
            _context.SaveChangesAsync();

            var success = 1;
            return Json(new { success });
        }

        public JsonResult ActionSendAllocationDrivers(int id)
        {
            var success = 1;

            var MovementAllocationItemsDelevriyss = _context.MovementAllocationItemsDelevriys.Where(a => a.ID == id).FirstOrDefault();

            MovementAllocationItemsDelevriyss.StatuseID = 2;
            MovementAllocationItemsDelevriyss.ModifiedDate = DateTime.Now;
            MovementAllocationItemsDelevriyss.ModifiedBy = User.Identity.GetUserName();


            _context.SaveChanges();

            var MovementAllocationItems = _context.MovementAllocationItem.Where(a => a.ID == MovementAllocationItemsDelevriyss.MovementAllocationItemsID).FirstOrDefault();

            var s = _context.MovementAllocationItemsDelevriys.Where(a => a.MovementAllocationItemsID == MovementAllocationItemsDelevriyss.MovementAllocationItemsID && a.StatuseID != 1).Sum(i => i.Quantities);

            if (MovementAllocationItems.Quantitie == s)
            {
                MovementAllocationItems.StatusID = 3;
                _context.SaveChanges();
                success = 2;
            }
            return Json(new { success });
        }

        public JsonResult OpenDetailsDrivers(int id)
        {
            var Data = _context.MovementAllocationItem.Include(t => t.Item).Include(t => t.Item.Mensuration).Include(t => t.Region).Include(t => t.Movment).Where(a => a.ID == id).FirstOrDefault();

            Data.QuantitieTotal = _context.MovementAllocationItemsDelevriys.Where(a => a.MovementAllocationItemsID == id).Sum(i => i.Quantities);

            Data.QuantitieRemainder = Data.Quantitie - Data.QuantitieTotal;

            var Data2 = _context.Warehouse.Where(a => a.WarehouseID == Data.Movment.WarehouseId2).FirstOrDefault();

            Data2.Stp_ST_Name = _context.STP_STVW.Where(a => a.STP_ST_ID == Data2.Stp_ST_ID).Select(i => i.NM_A).FirstOrDefault();


            Data.FromRegionId = Data2.Stp_ST_ID;
            Data.FromRegionName = Data2.Stp_ST_Name;


            return Json(Data);
        }

        public JsonResult ActionAllocationItemsToDrivers(int MovementAllocationItemID, int DriversId, long Quantitie, long WarehouseId, string StartDateDelevriyH, string EndDateDelevriyH)
        {

            MovementAllocationItemsDelevriy MovementAllocationItemsDelevriys = new MovementAllocationItemsDelevriy();

            var success = 1;
            var MovementAllocationItem = _context.MovementAllocationItem.Where(a => a.ID == MovementAllocationItemID).FirstOrDefault();
            var MovementsItem = _context.MovementsItem.Where(a => a.ID == MovementAllocationItem.MovementItemsId).FirstOrDefault();
            var Movment = _context.Movment.Where(a => a.ID == MovementAllocationItem.MovementId).FirstOrDefault();
            var Warehouse = _context.Warehouse.Where(a => a.WarehouseID == WarehouseId).FirstOrDefault();

            var StartDateDelevriyG = Convert.ToDateTime(AppHelper.GetGregorianDateString(StartDateDelevriyH));
            var EndDateDelevriyG = Convert.ToDateTime(AppHelper.GetGregorianDateString(EndDateDelevriyH));

            var MovementAllocationItemsDelevriysByDate = _context.MovementAllocationItemsDelevriys.Where(a => a.DriverID == DriversId && ((a.StartDateDelevriyG >= StartDateDelevriyG && a.StartDateDelevriyG <= EndDateDelevriyG) || (a.EndDateDelevriyG >= StartDateDelevriyG && a.EndDateDelevriyG <= EndDateDelevriyG))).Count();

            if (MovementAllocationItemsDelevriysByDate == 0)
            {
                MovementAllocationItemsDelevriys.StartDateDelevriyG = Convert.ToDateTime(AppHelper.GetGregorianDateString(StartDateDelevriyH));
                MovementAllocationItemsDelevriys.EndDateDelevriyG = Convert.ToDateTime(AppHelper.GetGregorianDateString(EndDateDelevriyH));
                MovementAllocationItemsDelevriys.StartDateDelevriyH = StartDateDelevriyH;
                MovementAllocationItemsDelevriys.EndDateDelevriyH = EndDateDelevriyH;

                MovementAllocationItemsDelevriys.MovementID = MovementAllocationItem.MovementId;
                MovementAllocationItemsDelevriys.MovementItemsID = MovementAllocationItem.MovementItemsId;
                MovementAllocationItemsDelevriys.MovementAllocationItemsID = MovementAllocationItemID;
                MovementAllocationItemsDelevriys.Quantities = Quantitie;
                MovementAllocationItemsDelevriys.DriverID = DriversId;
                MovementAllocationItemsDelevriys.WarehouseID = WarehouseId;
                MovementAllocationItemsDelevriys.StatuseID = 1;
                MovementAllocationItemsDelevriys.RegionID = Warehouse.Stp_ST_ID;
                MovementAllocationItemsDelevriys.WarehouseID = WarehouseId;
                MovementAllocationItemsDelevriys.CreationDate = DateTime.Now;
                MovementAllocationItemsDelevriys.CreatedBy = User.Identity.GetUserName();
                _context.Add(MovementAllocationItemsDelevriys);
                _context.SaveChanges();
                success = 1;
            }
            else
            {
                success = 2;
            }

            return Json(new { success });
        }

        public IActionResult AllocationItemsTable(int id)
        {
            var data = _context.MovementAllocationItem.Include(t => t.Movment).Include(t => t.Item).Include(t => t.Region).Where(a => a.MovementItemsId == id);
            return View(data);
        }


        public IActionResult SerialNumberTable(int id)
        {
            var data = _context.SerialNumberToMovementItem.Include(t => t.MovementsItem.Movement).Include(t => t.MovementsItem.Item).Where(a => a.MovementsItemsID == id);
            return View(data);
        }

        public IActionResult MovementItemTermsTable(int id)
        {
            var data = _context.MovementItemTerms.Include(t => t.MovementsItems.Item).Where(a => a.MovementsItemID == id);
            return View(data);
        }



        public JsonResult AddAttachment(int ID, string ImageItem)
        {


            var data2 = _context.Movment.Where(a => a.ID == ID).FirstOrDefault();

            data2.UploadAttach = ImageItem;
            _context.SaveChanges();
            var success = 1;
            return Json(new { success });
        }

        public JsonResult ActionAddItemTerms(int idDetail, string termNote)
        {
            MovementItemTerms MovementItemTerm = new MovementItemTerms();

            var success = 1;

            MovementItemTerm.TermNote = termNote;
            MovementItemTerm.MovementsItemID = idDetail;
            MovementItemTerm.CreationDate = DateTime.Now;
            MovementItemTerm.CreatedBy = User.Identity.GetUserName();
            _context.Add(MovementItemTerm);
            _context.SaveChanges();

            return Json(new { success });
        }

        public JsonResult UploadFile(IFormFile ImageFile)
        {
            var nvc = HttpContext.Request.Form.Files;
            string ImageItems = "";

            foreach (var item in nvc)
            {
                ImageItems = DateTime.Now.ToString("MMddHHmmffff") + item.FileName;
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Attachments\\" + ImageItems);

                using (System.IO.Stream stream = new FileStream(path, FileMode.Create))
                {
                    item.CopyTo(stream);
                }
            }

            return Json(ImageItems);
        }

        public JsonResult ActionDeleteAllocationItem(int id)
        {
            var data2 = _context.MovementAllocationItem.Include(t => t.Item).Include(t => t.Region).Where(a => a.ID == id).FirstOrDefault();

            var MovementItemsId = data2.MovementItemsId;
            var MovementAllocationItemDelete = _context.MovementAllocationItem.FindAsync(id);
            _context.MovementAllocationItem.Remove(_context.MovementAllocationItem.Where(a => a.ID == id).FirstOrDefault());
            _context.SaveChangesAsync();

            var success = 1;
            return Json(new { success });
        }

        public JsonResult ActionDeleteTerm(int id)
        {
            _context.MovementItemTerms.Remove(_context.MovementItemTerms.Where(a => a.ID == id).FirstOrDefault());
            _context.SaveChangesAsync();

            var success = 1;
            return Json(new { success });
        }


        public JsonResult ActionDeleteSerialNumber(int id)
        {
            _context.SerialNumberToMovementItem.Remove(_context.SerialNumberToMovementItem.Where(a => a.ID == id).FirstOrDefault());
            _context.SaveChangesAsync();

            var success = 1;
            return Json(new { success });
        }

        public JsonResult ActionAddAttribute(int idDetail, int attributesValueID, int attributesID)
        {
            MovementItemsAttributes MovementItemsAttribute = new MovementItemsAttributes();

            var success = 1;
            var movementItemsAttribute = _context.MovementItemsAttribute.Where(a => a.MovementsItemId == idDetail && a.AttributesValue.AttributeID == attributesID).Count();
            var SerialNumberToMovementItemCount = _context.SerialNumberToMovementItem.Where(a => a.MovementsItemsID == idDetail).Count();
            var MovementsItems = _context.MovementsItem.Where(a => a.ID == idDetail).FirstOrDefault();

            if (movementItemsAttribute > 0)
            {
                success = 2;
            }
            else
            {
                MovementItemsAttribute.AttributesValueId = attributesValueID;
                MovementItemsAttribute.MovementsItemId = idDetail;
                MovementItemsAttribute.CreationDate = DateTime.Now;
                MovementItemsAttribute.CreatedBy = User.Identity.GetUserName();
                _context.Add(MovementItemsAttribute);
                _context.SaveChanges();
                success = 1;
            }

            var movementItemsAttributeList = _context.MovementItemsAttribute.Include(a => a.AttributesValue.Attribute).Include(a => a.AttributesValue).Where(a => a.MovementsItemId == idDetail).ToList();
            string AttributeListID = "";
            string AttributeListName = "";

            foreach (var item in movementItemsAttributeList)
            {
                if (AttributeListID == "")
                {
                    AttributeListID = item.AttributesValueId.ToString();
                }
                else
                {
                    AttributeListID = AttributeListID + "-" + item.AttributesValueId.ToString();
                }
                if (AttributeListName == "")
                {
                    AttributeListName = item.AttributesValue.Attribute.AttributeName + "/" + item.AttributesValue.AttributeValueName;
                }
                else
                {
                    AttributeListName = AttributeListName + "-" + item.AttributesValue.Attribute.AttributeName + "/" + item.AttributesValue.AttributeValueName;
                }
            }

            if (AttributeListID != "")
            {
                Regex nymber = new Regex(@"^\d+");
                var sp = AttributeListID.Split('-').OrderBy(x => Convert.ToInt32(nymber.Match(x).Value)).ThenBy(x => nymber.Replace(x, ""));

                AttributeListID = "";
                AttributeListName = "";
                foreach (var t in sp)
                {
                    var AttName = _context.AttributesValue.Include(x => x.Attribute).Where(x => x.AttributesValueID == Convert.ToInt32(t)).Select(x => x.AttributeValueName + '/' + x.Attribute.AttributeName).FirstOrDefault();

                    if (AttributeListID == "")
                    {
                        AttributeListID = t;
                        AttributeListName = AttName;
                    }
                    else
                    {
                        AttributeListID = AttributeListID + "-" + t;
                        AttributeListName = AttributeListName + "-" + AttName;
                    }
                }
            }
            var movementsItems = _context.MovementsItem.Where(a => a.ID == idDetail).FirstOrDefault();

            movementsItems.AttributeIds = AttributeListID;
            movementsItems.AttributeNames = AttributeListName;
            _context.SaveChanges();

            return Json(new { success });
        }



        public JsonResult ActionSerialNumbertems(int idDetail, string ImageItems)
        {

            //var nvc = HttpContext.Request.Form.Files;
            string filename = "/wwwroot/Attachments/" + ImageItems;
            //List<string> SerialNumbers = ExcelService.GetRange("A1:A500000", "/wwwroot/Attachments/" + ImageItems);
            List<string> SerialNumbers = ExcelService.GetRange("A1:A500000", $"{Environment.CurrentDirectory}/{filename}");


            var success = 1;
            var SerialNumberToMovementItemCount = _context.SerialNumberToMovementItem.Where(a => a.MovementsItemsID == idDetail).Count();
            var MovementsItems = _context.MovementsItem.Where(a => a.ID == idDetail).FirstOrDefault();
            string havemumber = "";

            if (SerialNumbers.Count == MovementsItems.SuppliedQuantity)
            {
                if ((MovementsItems.SuppliedQuantity * MovementsItems.QuantityforMovementUnit) == (SerialNumberToMovementItemCount))
                {
                    success = 2;
                }
                else
                {
                    foreach (var item in SerialNumbers)
                    {
                        var SerialNumberToMovementItem1 = _context.SerialNumberToMovementItem.Where(a => a.SerialNumber == item && a.MovementsItem.Movement.MovementStatusId != (int)MovementsEnums.MovementsStatus.RequisitionCncelled).Count();
                        if (SerialNumberToMovementItem1 > 0)
                        {
                            havemumber = item;
                            success = 4;
                            break;
                        }
                    }
                    if (success != 4)
                    {
                        foreach (var item in SerialNumbers)
                        {
                            SerialNumberToMovementItems SerialNumberToMovementItem = new SerialNumberToMovementItems();
                            SerialNumberToMovementItem.MovementsItemsID = idDetail;
                            SerialNumberToMovementItem.SerialNumber = item;
                            SerialNumberToMovementItem.FlagDone = false;
                            SerialNumberToMovementItem.CreationDate = DateTime.Now;
                            SerialNumberToMovementItem.CreatedBy = User.Identity.GetUserName();
                            _context.Add(SerialNumberToMovementItem);
                            success = 1;
                        }
                    }

                    _context.SaveChanges();

                    TempData["test"] = SerialNumbers;
                }
            }
            else
            {
                TempData["test"] = SerialNumbers;
                success = 3;
            }
            return Json(new { success, havemumber });
        }
        //public JsonResult ActionSerialNumbertems(int idDetail, string SerialNO)
        //{
        //    SerialNumberToMovementItems SerialNumberToMovementItem = new SerialNumberToMovementItems();

        //    var success = 1;
        //    var SerialNumberToMovementItem1 = _context.SerialNumberToMovementItem.Where(a => a.SerialNumber == SerialNO && a.MovementsItem.Movement.MovementStatusId != (int)MovementsEnums.MovementsStatus.RequisitionCncelled).Count();
        //    var SerialNumberToMovementItemCount = _context.SerialNumberToMovementItem.Where(a => a.MovementsItemsID == idDetail).Count();
        //    var MovementsItems = _context.MovementsItem.Where(a => a.ID == idDetail).FirstOrDefault();

        //    if (SerialNumberToMovementItem1 > 0)
        //    {
        //        success = 2;
        //    }
        //    else if ((MovementsItems.SuppliedQuantity * MovementsItems.QuantityforMovementUnit) < (SerialNumberToMovementItemCount + 1))
        //    {
        //        success = 3;
        //    }
        //    else
        //    {
        //        SerialNumberToMovementItem.MovementsItemsID = idDetail;
        //        SerialNumberToMovementItem.SerialNumber = SerialNO;
        //        SerialNumberToMovementItem.FlagDone = false;
        //        SerialNumberToMovementItem.CreationDate = DateTime.Now;
        //        SerialNumberToMovementItem.CreatedBy = User.Identity.GetUserName();
        //        _context.Add(SerialNumberToMovementItem);
        //        _context.SaveChanges();
        //        success = 1;

        //        var SerialNumberToMovementItemCount2 = _context.SerialNumberToMovementItem.Where(a => a.MovementsItemsID == idDetail).Count();

        //        if(SerialNumberToMovementItemCount2 == (MovementsItems.SuppliedQuantity * MovementsItems.QuantityforMovementUnit))
        //        {
        //            success = 4;
        //        } 
        //    } 
        //    return Json(new { success });
        //}

        public JsonResult ActionAllocationItems(int idDetail, int RegionId, long SuppliedQuantity, long Quantitie, int ItemId)
        {
            MovementAllocationItems MovementAllocationItem = new MovementAllocationItems();

            var success = 1;
            var MovementsItem = _context.MovementsItem.Where(a => a.ID == idDetail).FirstOrDefault();
            var Movment = _context.Movment.Where(a => a.ID == MovementsItem.MovementId).FirstOrDefault();

            var AllocationItemQuantitie = _context.MovementAllocationItem.Where(a => a.MovementItemsId == idDetail && a.ItemId == ItemId).Sum(i => i.Quantitie);
            var AllocationItemCount = _context.MovementAllocationItem.Where(a => a.MovementItemsId == idDetail && a.ItemId == ItemId && a.RegionId == RegionId).Count();

            if (AllocationItemCount > 0)
            {
                success = 2;
            }
            else if ((SuppliedQuantity) < (AllocationItemQuantitie + Quantitie))
            {
                success = 3;
            }
            else
            {
                MovementAllocationItem.RegionId = RegionId;
                MovementAllocationItem.Quantitie = Quantitie;
                MovementAllocationItem.ItemId = ItemId;
                MovementAllocationItem.AttributeIds = MovementsItem.AttributeIds;
                MovementAllocationItem.AttributeNames = MovementsItem.AttributeNames;
                MovementAllocationItem.MovementItemsId = idDetail;
                MovementAllocationItem.MovementId = MovementsItem.MovementId;
                MovementAllocationItem.BarCode = MovementsItem.BarCode;
                MovementAllocationItem.CreationDate = DateTime.Now;
                MovementAllocationItem.CreatedBy = User.Identity.GetUserName();
                _context.Add(MovementAllocationItem);
                _context.SaveChanges();
                success = 1;
            }
            //var Data = _context.RequestDetail.Where(a => a.Id == idDetail).FirstOrDefault();
            //return Json(Data);

            return Json(new { success });
        }

        public JsonResult MovementCheckBarCode(string BarCode, int ItemID)
        {
            var Custdy = _context.Custdys.Where(x => x.BarCode == BarCode && x.ItemID != ItemID).Count();
            var success = 1;

            if (Custdy > 0)
            {
                success = 2;
            }
            return Json(new { success });
        }

        public JsonResult AllocationItemsDetailsStatus(int id)
        {
            var Data = _context.Movment.Where(a => a.ID == id).FirstOrDefault();

            return Json(Data);
        }

        public JsonResult OpenDetailsItem(int id)
        {
            var Data = _context.MovementsItem.Include(t => t.Movement).Include(t => t.Item).Include(t => t.Item.Mensuration).Where(a => a.ID == id).FirstOrDefault();

            Data.QuantitieTotal = _context.MovementAllocationItem.Where(a => a.MovementItemsId == id).Sum(i => i.Quantitie);

            Data.QuantitieRemainder = Data.SuppliedQuantity - Data.QuantitieTotal;

            if (Data.IsVehicles == true && Data.AttributeIds is not null)
            {
                Data.VehicleCarID = (int)_context.Vehicle.Where(a => a.MovementItemId == id).Select(a => a.CarCategoryId).FirstOrDefault();
                Data.YearsID = _context.Vehicle.Where(a => a.MovementItemId == id).Select(a => a.YearsID).FirstOrDefault();
                Data.VehicleCarCompanyId = _context.Cars.Where(a => a.ID == Data.VehicleCarID).Select(a => a.CarCompanyId).FirstOrDefault();
                Data.HaveVehicle = 1;
            }
            else if (Data.IsVehicles == true && Data.AttributeIds is null)
            {
                ViewData["YearsTBId"] = new SelectList(_context.YearsTB, "ID", "Name");
                ViewData["CarCompanyId"] = new SelectList(_context.CarCompany, "ID", "Name");
                ViewData["CategoryId"] = new SelectList(_context.CategoryCar, "ID", "Name");
                Data.HaveVehicle = 0;
            }

            return Json(Data);
        }

        public IActionResult ReceiptItemList(int id, string type, string Barcode, int InvTypeId, int Qty)
        {
            //ReceiptItemListFinally
            //ViewBag.WarehouseId = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName");
            ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseNatureID == 2), "WarehouseID", "WarehouseName");

            var MovmentByID = _context.Movment.Where(a => a.ID == id).FirstOrDefault();
            if (type != "0")
            {
                if (MovmentByID.IsVehicles == false)
                {
                    var HaveSerialNO = _context.SerialNumberToMovementItem.Include(a => a.MovementsItem.Movement).Where(a => a.InventoryFlag == 0 && a.SerialNumber == Barcode && a.MovementsItem.MovementId == id).FirstOrDefault();

                    if (HaveSerialNO is not null)
                    {
                        var InventorysSerialNO = _context.Inventorys.Where(a => a.ItemsId == Convert.ToInt32(HaveSerialNO.MovementsItem.ItemId) && a.MovmentItemId == Convert.ToInt32(HaveSerialNO.MovementsItem.ID) && a.MovmentId == id && a.InventoryTypeId == InvTypeId).ToList();

                        if (InventorysSerialNO.Count() == HaveSerialNO.MovementsItem.SuppliedQuantity)
                        {

                        }
                        else if (InventorysSerialNO.Count > 0)
                        {

                            var inventory = _context.Inventorys.Where(a => a.ItemsId == Convert.ToInt32(HaveSerialNO.MovementsItem.ItemId) && a.MovmentItemId == Convert.ToInt32(HaveSerialNO.MovementsItem.ID) && a.MovmentId == id && a.InventoryTypeId == InvTypeId).FirstOrDefault();
                            inventory.MovmentId = id;
                            inventory.ItemsId = Convert.ToInt32(HaveSerialNO.MovementsItem.ItemId);
                            inventory.MovmentItemId = Convert.ToInt32(HaveSerialNO.MovementsItem.ID);
                            inventory.Qty = inventory.Qty + 1;
                            inventory.InventoryTypeId = InvTypeId;

                            if (inventory.Qty > HaveSerialNO.MovementsItem.SuppliedQuantity)
                            {

                            }
                            else
                            {
                                HaveSerialNO.InventoryFlag = 1;
                                _context.SaveChanges();
                            }
                        }
                        else
                        {
                            HaveSerialNO.InventoryFlag = 1;
                            Inventory inventory = new Inventory();
                            inventory.MovmentId = id;
                            inventory.ItemsId = Convert.ToInt32(HaveSerialNO.MovementsItem.ItemId);
                            inventory.MovmentItemId = Convert.ToInt32(HaveSerialNO.MovementsItem.ID);
                            inventory.Qty = inventory.Qty + 1;
                            inventory.InventoryTypeId = InvTypeId;
                            inventory.CreatedBy = User.Identity.GetUserName();
                            inventory.CreationDate = DateTime.Now;
                            _context.Inventorys.Add(inventory);
                            _context.SaveChanges();
                        }
                    }
                    else
                    {
                        var MovementsItems = _context.MovementsItem.Where(a => a.BarCode == Barcode && a.MovementId == id && a.IsSerialNumber == false).FirstOrDefault();
                        if (MovementsItems is not null)
                        {

                            var Inventorys = _context.Inventorys.Where(a => a.ItemsId == Convert.ToInt32(MovementsItems.ItemId) && a.MovmentItemId == Convert.ToInt32(MovementsItems.ID) && a.MovmentId == id && a.InventoryTypeId == InvTypeId).ToList();

                            if (Qty != MovementsItems.SuppliedQuantity)
                            {

                            }
                            else if (Inventorys.Count > 0)
                            {
                                var inventory = _context.Inventorys.Where(a => a.ItemsId == Convert.ToInt32(MovementsItems.ItemId) && a.MovmentItemId == Convert.ToInt32(MovementsItems.ID) && a.MovmentId == id && a.InventoryTypeId == InvTypeId).FirstOrDefault();
                                inventory.MovmentId = id;
                                inventory.ItemsId = Convert.ToInt32(MovementsItems.ItemId);
                                inventory.MovmentItemId = Convert.ToInt32(MovementsItems.ID);
                                inventory.Qty = Qty;
                                inventory.InventoryTypeId = InvTypeId;
                                if (inventory.Qty > MovementsItems.SuppliedQuantity)
                                {

                                }
                                else
                                {
                                    _context.SaveChanges();
                                }
                            }
                            else
                            {
                                Inventory inventory = new Inventory();
                                inventory.MovmentId = id;
                                inventory.ItemsId = Convert.ToInt32(MovementsItems.ItemId);
                                inventory.MovmentItemId = Convert.ToInt32(MovementsItems.ID);
                                inventory.Qty = Qty;
                                inventory.InventoryTypeId = InvTypeId;
                                inventory.CreatedBy = User.Identity.GetUserName();
                                inventory.CreationDate = DateTime.Now;
                                _context.Inventorys.Add(inventory);
                                _context.SaveChanges();
                            }
                        }
                    }
                }
                else
                {
                    var vehicles = _context.Vehicle.Where(a => a.ChassisNumber == Barcode && a.inventoryCount == 0).FirstOrDefault();
                    if (vehicles is not null)
                    {

                        var MovementsItemsVehicle = _context.MovementsItem.Where(a => a.MovementId == id && a.ID == vehicles.MovementItemId).FirstOrDefault();

                        var InventorysVehicle = _context.Inventorys.Where(a => a.ItemsId == Convert.ToInt32(MovementsItemsVehicle.ItemId) && a.MovmentItemId == Convert.ToInt32(MovementsItemsVehicle.ID) && a.MovmentId == id && a.InventoryTypeId == InvTypeId).ToList();

                        if (InventorysVehicle.Count > 0)
                        {
                            var inventory = _context.Inventorys.Where(a => a.ItemsId == Convert.ToInt32(MovementsItemsVehicle.ItemId) && a.MovmentItemId == Convert.ToInt32(MovementsItemsVehicle.ID) && a.MovmentId == id && a.InventoryTypeId == InvTypeId).FirstOrDefault();
                            inventory.MovmentId = id;
                            inventory.ItemsId = Convert.ToInt32(MovementsItemsVehicle.ItemId);
                            inventory.MovmentItemId = Convert.ToInt32(MovementsItemsVehicle.ID);
                            inventory.Qty = inventory.Qty + 1;
                            inventory.InventoryTypeId = InvTypeId;
                            if (inventory.Qty > MovementsItemsVehicle.SuppliedQuantity)
                            {

                            }
                            else
                            {
                                vehicles.inventoryCount = 1;
                                _context.SaveChanges();
                            }
                        }
                        else
                        {
                            Inventory inventory = new Inventory();
                            inventory.MovmentId = id;
                            inventory.ItemsId = Convert.ToInt32(MovementsItemsVehicle.ItemId);
                            inventory.MovmentItemId = Convert.ToInt32(MovementsItemsVehicle.ID);
                            inventory.Qty = 1;
                            inventory.InventoryTypeId = InvTypeId;
                            inventory.CreatedBy = User.Identity.GetUserName();
                            inventory.CreationDate = DateTime.Now;
                            _context.Inventorys.Add(inventory);
                            vehicles.inventoryCount = 1;
                            _context.SaveChanges();
                        }
                    }
                }
            }
            var data = _stockService.GetInventoryView(id, InvTypeId);
            return View(data);
        }

        public IActionResult ReceiptItemFinally(int id)
        {
            var data = _context.Movment.FirstOrDefault(a => a.ID == id && a.MovementStatusId == (int)MovementsEnums.MovementsStatus.Storekeeper);

            return View(data);
        }

        public IActionResult OrderToTechnicaleDetails(int id)
        {
            var data = _context.Movment.FirstOrDefault(a => a.ID == id && a.MovementStatusId == (int)MovementsEnums.MovementsStatus.WaitingTechnicale);

            return View(data);
        }

        public IActionResult OrderToRecipientDetails(int id)
        {
            var data = _context.Movment.FirstOrDefault(a => a.ID == id && a.MovementStatusId == (int)MovementsEnums.MovementsStatus.Recipient);

            return View(data);
        }


        public IActionResult OrderToMngTechnicaleDetails(int id)
        {
            var data = _context.Movment.FirstOrDefault(a => a.ID == id && a.MovementStatusId == (int)MovementsEnums.MovementsStatus.MngWaitingTechnicale);

            return View(data);
        }

        public IActionResult OrderToMngWareHouseDetails(int id)
        {
            var data = _context.Movment.FirstOrDefault(a => a.ID == id && a.MovementStatusId == (int)MovementsEnums.MovementsStatus.MngWarehouseInsallation);

            return View(data);
        }

        public IActionResult OrderToMngRecipientDetails(int id)
        {
            var data = _context.Movment.FirstOrDefault(a => a.ID == id && a.MovementStatusId == (int)MovementsEnums.MovementsStatus.InstallationRecipientMng);

            return View(data);
        }

        public IActionResult ReceiptConfirmItem(int id)
        {
            var data = _context.Movment.FirstOrDefault(a => a.ID == id && a.MovementStatusId == (int)MovementsEnums.MovementsStatus.WarehouseManager);

            return View(data);
        }
        public IActionResult ReceiptConfirmItems(int id)
        {
            var data = _context.Movment.FirstOrDefault(a => a.ID == id && a.MovementStatusId == (int)MovementsEnums.MovementsStatus.WarehouseManager);

            return View(data);
        }
        public IActionResult ReceiptConfirmItemsTemporary(int id)
        {
            var data = _context.Movment.FirstOrDefault(a => a.ID == id && a.MovementStatusId == (int)MovementsEnums.MovementsStatus.MngWarehouseInsallation1);

            return View(data);
        }

        public IActionResult Test()
        {
            var data = _context.Movment.FirstOrDefault(a => a.ID == 1311 && a.MovementStatusId == (int)MovementsEnums.MovementsStatus.WarehouseManager);

            return View(data);
        }

        public IActionResult ReceiptItemListFinally(int id, string type, string Barcode, int InvTypeId, int Qty)
        {

            var MovmentByID = _context.Movment.Where(a => a.ID == id).FirstOrDefault();
            if (type != "0")
            {
                if (MovmentByID.IsVehicles == false)
                {
                    var MovementsItems = _context.MovementsItem.Where(a => a.BarCode == Barcode && a.MovementId == id).FirstOrDefault();
                    var Inventorys = _context.Inventorys.Where(a => a.ItemsId == Convert.ToInt32(MovementsItems.ItemId) && a.MovmentItemId == MovementsItems.ID && a.InventoryTypeId == InvTypeId).ToList();

                    if (Qty != MovementsItems.SuppliedQuantity)
                    {

                    }
                    else if (Inventorys.Count > 0)
                    {
                        var inventory = _context.Inventorys.Where(a => a.ItemsId == Convert.ToInt32(MovementsItems.ItemId) && a.MovmentId == id && a.InventoryTypeId == InvTypeId).FirstOrDefault();
                        inventory.MovmentId = id;
                        inventory.ItemsId = Convert.ToInt32(MovementsItems.ItemId);
                        inventory.Qty = Qty;
                        inventory.InventoryTypeId = InvTypeId;
                        if (inventory.Qty > MovementsItems.SuppliedQuantity)
                        {

                        }
                        else
                        {
                            _context.SaveChanges();
                        }

                    }
                    else
                    {
                        Inventory inventory = new Inventory();
                        inventory.MovmentId = id;
                        inventory.ItemsId = Convert.ToInt32(MovementsItems.ItemId);
                        inventory.MovmentItemId = Convert.ToInt32(MovementsItems.ID);
                        inventory.Qty = Qty;
                        inventory.InventoryTypeId = InvTypeId;
                        inventory.CreatedBy = User.Identity.GetUserName();
                        inventory.CreationDate = DateTime.Now;
                        _context.Inventorys.Add(inventory);
                        _context.SaveChanges();
                    }
                }
                else
                {
                    var vehicles = _context.Vehicle.Where(a => a.ChassisNumber == Barcode && a.inventoryCount == 2).FirstOrDefault();
                    if (vehicles is not null)
                    {

                        var MovementsItemsVehicle = _context.MovementsItem.Where(a => a.MovementId == id && a.ID == vehicles.MovementItemId).FirstOrDefault();

                        var InventorysVehicle = _context.Inventorys.Where(a => a.ItemsId == Convert.ToInt32(MovementsItemsVehicle.ItemId) && a.MovmentItemId == Convert.ToInt32(MovementsItemsVehicle.ID) && a.MovmentId == id && a.InventoryTypeId == InvTypeId).ToList();

                        if (InventorysVehicle.Count > 0)
                        {
                            var inventory = _context.Inventorys.Where(a => a.ItemsId == Convert.ToInt32(MovementsItemsVehicle.ItemId) && a.MovmentItemId == Convert.ToInt32(MovementsItemsVehicle.ID) && a.MovmentId == id && a.InventoryTypeId == InvTypeId).FirstOrDefault();
                            inventory.MovmentId = id;
                            inventory.ItemsId = Convert.ToInt32(MovementsItemsVehicle.ItemId);
                            inventory.MovmentItemId = Convert.ToInt32(MovementsItemsVehicle.ID);
                            inventory.Qty = inventory.Qty + 1;
                            inventory.InventoryTypeId = InvTypeId;
                            if (inventory.Qty > MovementsItemsVehicle.SuppliedQuantity)
                            {

                            }
                            else
                            {
                                vehicles.inventoryCount = 3;
                                _context.SaveChanges();
                            }
                        }
                        else
                        {
                            Inventory inventory = new Inventory();
                            inventory.MovmentId = id;
                            inventory.ItemsId = Convert.ToInt32(MovementsItemsVehicle.ItemId);
                            inventory.MovmentItemId = Convert.ToInt32(MovementsItemsVehicle.ID);
                            inventory.Qty = 1;
                            inventory.InventoryTypeId = InvTypeId;
                            inventory.CreatedBy = User.Identity.GetUserName();
                            inventory.CreationDate = DateTime.Now;
                            _context.Inventorys.Add(inventory);
                            vehicles.inventoryCount = 3;
                            _context.SaveChanges();
                        }
                    }
                }
            }
            var data = _stockService.GetInventoryView(id, InvTypeId);
            return View(data);
        }
        public JsonResult CheckUploadFile(int id)
        {
            var Movments = _context.Movment.Where(a => a.ID == id).FirstOrDefault();

            var success = 1;
            if (Movments.MovementStatusId == 16 && Movments.UploadAttach is null || Movments.UploadAttach == "")
            {
                success = 2;
            }
            return Json(new { success });
        }

        public JsonResult AcceptToAllocation(int id)
        {
            var Movments = _context.Movment.Where(a => a.ID == id).FirstOrDefault();

            MovementLogs MovementLog = new MovementLogs();
            //if (Movments.MovementSupplyTypeId == 2)
            //{
            MovementLog.StatusID = (int)MovementsEnums.MovementsStatus.WaitingAppointmentConfirmation;
            Movments.MovementStatusId = (int)MovementsEnums.MovementsStatus.WaitingAppointmentConfirmation;
            //}
            //else
            //{
            //    MovementLog.StatusID = 11;
            //    Movments.MovementStatusId = (int)MovementsEnums.MovementsStatus.AwaitingDistribution;
            //}
            //Add MovementLogs
            MovementLog.MovmentID = Movments.ID;
            MovementLog.CreateDate = DateTime.Now;
            MovementLog.NationalID = User.Identity.GetUserName();
            _context.Add(MovementLog);


            _context.SaveChanges();

            var data = _context.Movment.FirstOrDefault(a => a.ID == id);
            return Json(data);
        }

        public JsonResult AcceptToConfermDate(int id)
        {
            var Movments = _context.Movment.Where(a => a.ID == id).FirstOrDefault();
            var MovementsItem = _context.MovementsItem.Where(a => a.MovementId == id).ToList();


            var MovementAllocationItemCount = _context.MovementAllocationItem.Where(a => a.MovementId == id).ToList();

            if (MovementAllocationItemCount != null)
            {
                Movments.IsDistributed = true;

                foreach (var item in MovementsItem)
                {
                    var MovementAllocationItems = _context.MovementAllocationItem.Where(a => a.MovementId == item.MovementId && a.ItemId == item.ItemId).FirstOrDefault();

                    if (MovementAllocationItems != null)
                    {
                        var MovementsItems = _context.MovementsItem.Where(a => a.ID == MovementAllocationItems.MovementItemsId).FirstOrDefault();
                        MovementsItems.IsDistributed = true;

                        _context.SaveChanges();
                    }
                }
            }
            else
            {
                Movments.IsDistributed = false;
            }
            Movments.MovementStatusId = (int)MovementsEnums.MovementsStatus.WaitingAppointmentConfirmation;

            //Add MovementLogs
            MovementLogs MovementLog = new MovementLogs();
            MovementLog.MovmentID = Movments.ID;
            MovementLog.StatusID = (int)MovementsEnums.MovementsStatus.WaitingAppointmentConfirmation;
            MovementLog.CreateDate = DateTime.Now;
            MovementLog.NationalID = User.Identity.GetUserName();
            _context.Add(MovementLog);

            _context.SaveChanges();

            var data = _context.Movment.FirstOrDefault(a => a.ID == id);
            return Json(data);
        }


        public JsonResult RejectOrder(int id, string ResonReject, int StatusID)
        {

            var Movments = _context.Movment.Where(a => a.ID == id).FirstOrDefault();

            Movments.MovementStatusId = StatusID;
            Movments.ReasonReject = ResonReject;
            _context.SaveChanges();

            //Add MovementLogs
            MovementLogs MovementLog = new MovementLogs();
            MovementLog.MovmentID = Movments.ID;
            MovementLog.StatusID = StatusID;
            MovementLog.CreateDate = DateTime.Now;
            MovementLog.NationalID = User.Identity.GetUserName();
            _context.Add(MovementLog);

            var MovementsItem = _context.MovementsItem.Include(a => a.Movement).Where(a => a.MovementId == id).ToList();

            var ApproveMovementComitPath = _context.ApproveMovementComitPaths.Where(a => a.MovementId == id && a.IsActive == true).ToList();

            foreach (var item5 in ApproveMovementComitPath)
            {
                item5.IsActive = false;
                _context.SaveChanges();
            }

            foreach (var item in MovementsItem)
            {
                var Custdy = _context.Custdys.Where(a => a.MovementsItemsID == item.ID).ToList();
                foreach (var item2 in Custdy)
                {
                    item2.Active = false;
                    item2.EndDate = DateTime.Now;
                    item2.ModifiedDate = DateTime.Now;
                    item2.ModifiedBy = User.Identity.GetUserName();
                    _context.SaveChanges();
                }

                var SerialNumberToMovementItems = _context.SerialNumberToMovementItem.Where(a => a.MovementsItemsID == item.ID && a.FlagDone == true).ToList();
                foreach (var item3 in SerialNumberToMovementItems)
                {
                    item3.FlagDone = false;
                    item3.ModifiedDate = DateTime.Now;
                    item3.ModifiedBy = User.Identity.GetUserName();
                    _context.SaveChanges();
                }

                var Inventory = _context.Inventorys.Where(a => a.MovmentItemId == item.ID).ToList();

                foreach (var item4 in Inventory)
                {
                    _context.Inventorys.Remove(item4);
                    _context.SaveChanges();
                }
            }

            var data = _context.Movment.FirstOrDefault(a => a.ID == id);
            return Json(data);
        }


        public string GetManeger(long STP_ST_ID)
        {
            string NationalIdMNG = _context.HR_Employees.Where(a => a.stpstid == STP_ST_ID && a.ismanager == true).Select(a => a.nationalid).FirstOrDefault();

            if (NationalIdMNG is null || NationalIdMNG == User.Identity.GetUserName())
            {
                for (int i = 0; i < 10; i++)
                {
                    int? PRNT_ST_ID = _context.STP_STVW.Where(a => a.STP_ST_ID == STP_ST_ID).Select(a => a.PRNT_ST_ID).FirstOrDefault();
                    string NationalIdMNGPrnt = _context.HR_Employees.Where(a => a.stpstid == PRNT_ST_ID && a.ismanager == true).Select(a => a.nationalid).FirstOrDefault();

                    if (NationalIdMNGPrnt is not null)
                    {
                        NationalIdMNG = NationalIdMNGPrnt;
                        i = 10;
                    }
                    else
                    {
                        STP_ST_ID = Convert.ToInt64(PRNT_ST_ID);
                    }
                }
            }
            return NationalIdMNG;
        }

        public JsonResult GetMngEmployeeInfo()
        {
            string UserName = User.Identity.GetUserName();
            var Data = _context.HR_Employees.Where(a => a.nationalid == EF.Functions.Collate(UserName, "SQL_Latin1_General_CP1_CI_AS")).FirstOrDefault();

            Data.CountOfRequest = _context.RequestMasters.Where(a => a.NationalID == UserName && a.RequestBeneficiaryID != 3 && a.StatusID != 4 && a.StatusID != 5 && a.StatusID != 6 && a.StatusID != 8).Count();
            string NationalIdMNG = GetManeger(Data.stpstid);

            if (NationalIdMNG is not null)
            {
                var HR_EmployeesMng = _context.HR_Employees.Where(a => a.nationalid == NationalIdMNG).FirstOrDefault();
                if (HR_EmployeesMng is not null)
                {
                    Data.ManagerName = HR_EmployeesMng.hrgrdname + " / " + HR_EmployeesMng.name;
                    Data.ManagerID = HR_EmployeesMng.nationalid;
                    Data.ManagerFlage = 1;
                }
                else
                {
                    Data.ManagerFlage = 0;
                }
            }
            else
            {
                Data.ManagerFlage = 0;
            }
            return Json(Data);
        }

        public string GetManegerByNationalID(long STP_ST_ID, string UserName)
        {
            string NationalIdMNG = _context.HR_Employees.Where(a => a.stpstid == STP_ST_ID && a.ismanager == true).Select(a => a.nationalid).FirstOrDefault();

            if (NationalIdMNG is null || NationalIdMNG == UserName)
            {
                for (int i = 0; i < 10; i++)
                {
                    int? PRNT_ST_ID = _context.STP_STVW.Where(a => a.STP_ST_ID == STP_ST_ID).Select(a => a.PRNT_ST_ID).FirstOrDefault();
                    string NationalIdMNGPrnt = _context.HR_Employees.Where(a => a.stpstid == PRNT_ST_ID && a.ismanager == true).Select(a => a.nationalid).FirstOrDefault();

                    if (NationalIdMNGPrnt is not null)
                    {
                        NationalIdMNG = NationalIdMNGPrnt;
                        i = 10;
                    }
                    else
                    {
                        STP_ST_ID = Convert.ToInt64(PRNT_ST_ID);
                    }
                }
            }
            return NationalIdMNG;
        }

        public JsonResult GetMngEmployeeInfoByMovementID(int id)
        {
            string UserName = _context.Movment.Where(a => a.ID == id).Select(a => a.InstallationRecipientNationalID).FirstOrDefault();
            var Data = _context.HR_Employees.Where(a => a.nationalid == EF.Functions.Collate(UserName, "SQL_Latin1_General_CP1_CI_AS")).FirstOrDefault();

            string NationalIdMNG = GetManegerByNationalID(Data.stpstid, UserName);

            if (NationalIdMNG is not null)
            {
                var HR_EmployeesMng = _context.HR_Employees.Where(a => a.nationalid == NationalIdMNG).FirstOrDefault();
                if (HR_EmployeesMng is not null)
                {
                    Data.ManagerName = HR_EmployeesMng.hrgrdname + " / " + HR_EmployeesMng.name;
                    Data.ManagerID = HR_EmployeesMng.nationalid;
                    Data.ManagerFlage = 1;
                }
                else
                {
                    Data.ManagerFlage = 0;
                }
            }
            else
            {
                Data.ManagerFlage = 0;
            }
            return Json(Data);
        }

        public static int GenerateRandomInt(int min, int max)
        {
            int _min = min;//1000;
            int _max = max;// 9999;
            Random _rdm = new Random();
            return _rdm.Next(_min, _max);
        }


        public async Task<bool> SendMessage(string MassegeBody, string PhoneNumbers)
        {
            //const string baseUrl = "http://app2:219/api/SmsMessage";
            //using (var client = new HttpClient())
            //{
            //    SMSParameters sMSParameters = new SMSParameters();
            //    sMSParameters.MessageBody = MassegeBody;
            //    sMSParameters.PhoneNumbers = new string[0];
            //    sMSParameters.PhoneNumber = appSettings.Value.MessageIsTest == "1" ? appSettings.Value.MobileTest : PhoneNumbers;
            //    string body = JsonSerializer.Serialize(sMSParameters);
            //    client.DefaultRequestHeaders.Accept
            //            .Add(new MediaTypeWithQualityHeaderValue("application/json"));  //ACCEPT header
            //    HttpContent Content = new StringContent(body,
            //                                        Encoding.UTF8,
            //                                        "application/json");//CONTENT-TYPE header
            //    using (var response = await client.PostAsync(baseUrl, Content))
            //    {
            //        return true;
            //    }
            //}
            //return false;

            RICHSMS Sendsms = new RICHSMS();
            string[] Numbers = { PhoneNumbers };
            await Sendsms.SendSMSToList("FSF-it", Numbers, MassegeBody);
            return true;
        }

        public JsonResult AcceptOrderFromTechnicale(int id, string ManagerNationalid, int StatusID)
        {
            var Movments = _context.Movment.Where(a => a.ID == id).FirstOrDefault();

            Movments.MovementStatusId = StatusID;
            Movments.ModifiedDate = DateTime.Now;
            Movments.ModifiedBy = User.Identity.GetUserName();

            if (StatusID == 20)
            {
                Movments.InstallationManegarTechnicaleNationalID = ManagerNationalid;
            }

            if (StatusID == 24)
            {
                Movments.InstallationRecipientMnglID = ManagerNationalid;
                var Data = _context.HR_Employees.Where(a => a.nationalid == ManagerNationalid).FirstOrDefault();

                if (Data.mobail is not null && Data.mobail.Length == 10)
                {
                    SendMessage(" تم إدراج طلب توريد تركيب مباشر جديد تحت مسمى : " + Movments.TendersName + " . أرجو إكمال إجراء إستلام التوريد عن طريق نظام المستودعات", Data.mobail);

                }
            }

            if (StatusID == 22)
            {
                //string activateCode = GenerateRandomInt(1000, 9999).ToString();
                //Movments.ActivateCode = activateCode;
                //var Data = _context.HR_Employees.Where(a => a.nationalid == Movments.InstallationRecipientNationalID).FirstOrDefault();

                //if (Data.mobail is not null && Data.mobail.Length == 10)
                //{
                //    SendMessage(" كود التحقق لإستلام توريد تركيب مباشر" + activateCode, Data.mobail);

                //}
                if (Movments.MovementSupplyTypeId == 2)
                    Movments.MovementStatusId = (int)MovementsEnums.MovementsStatus.SupplyDone;

            }
            //Add MovementLogs
            MovementLogs MovementLog = new MovementLogs();
            MovementLog.MovmentID = Movments.ID;
            MovementLog.StatusID = StatusID;
            MovementLog.CreateDate = DateTime.Now;
            MovementLog.NationalID = User.Identity.GetUserName();
            _context.Add(MovementLog);

            _context.SaveChanges();
            var data = _context.Movment.FirstOrDefault(a => a.ID == id);
            return Json(data);
        }


        public JsonResult AcceptWithActivateCode(int id, string activateCode)
        {
            var Movments = _context.Movment.Where(a => a.ID == id).FirstOrDefault();
            var HR_EmployeesData = _context.HR_Employees.Where(a => a.nationalid == Movments.InstallationRecipientNationalID).FirstOrDefault();
            var MovementsItem = _context.MovementsItem.Where(a => a.MovementId == id).ToList();
            if (activateCode == Movments.ActivateCode)
            {
                Movments.DateForm7 = DateTime.Today;
                var RequestMasterCountForm7 = _context.VehicleRequestMaster.Where(a => a.CreationDate.Year == DateTime.Today.Year && a.NoForm7 != null).Count() + _context.RequestMasters.Where(a => a.FinanceYear == DateTime.Today.Year && a.NoForm7 != null).Count() + _context.Movment.Where(a => a.MovementSupplyTypeId == 2 && a.FinanceYear == DateTime.Today.Year && a.NoForm7 != null).Count();
                RequestMasterCountForm7 = RequestMasterCountForm7 + 1;
                Movments.NoForm7 = RequestMasterCountForm7.ToString();
                Movments.MovementStatusId = 23;
                MovementLogs MovementLog = new MovementLogs();
                MovementLog.MovmentID = Movments.ID;
                MovementLog.StatusID = 23;
                MovementLog.CreateDate = DateTime.Now;
                MovementLog.NationalID = User.Identity.GetUserName();
                _context.Add(MovementLog);


                FormsNo formsNo = new FormsNo();
                var formsNo3 = 0;
                formsNo3 = _context.FormsNo.Where(a => a.FinanceYear == Movments.FinanceYear.ToString() && a.Type == 1 && a.FormNo == 3).Count();

                formsNo3 = formsNo3 + 1;
                formsNo.SerialNo = formsNo3;

                formsNo.TransactionID = Movments.ID;
                formsNo.FormNo = 3;
                formsNo.Type = 1;
                formsNo.FinanceYear = Movments.FinanceYear.ToString();
                formsNo.CreationDate = DateTime.Now;
                formsNo.CreatedBy = User.Identity.GetUserName();
                _context.Add(formsNo);

                foreach (var itemMovementsItem in MovementsItem)
                {
                    for (int i = 0; i < (itemMovementsItem.SuppliedQuantity * itemMovementsItem.QuantityforMovementUnit); i++)
                    {
                        Custdy Custdys = new Custdy();
                        var CustdyOld = _context.Custdys.Where(a => a.MovementsItemsID == itemMovementsItem.ID && a.CustdyById == 1 && a.ItemID == itemMovementsItem.ItemId && a.AttributeIds == itemMovementsItem.AttributeIds && a.InternalCode == itemMovementsItem.InternalCode && a.Active == true && a.TransactionID == Movments.ID).FirstOrDefault();

                        CustdyOld.Active = false;
                        CustdyOld.EndDate = DateTime.Now;
                        CustdyOld.ModifiedDate = DateTime.Now;
                        CustdyOld.ModifiedBy = User.Identity.GetUserName();


                        Custdys.InternalCode = CustdyOld.InternalCode;
                        Custdys.TaxValue = CustdyOld.TaxValue;
                        Custdys.Price = CustdyOld.Price;
                        Custdys.MovementSupplyTypeID = Movments.MovementSupplyTypeId;
                        Custdys.MovementsItemsID = CustdyOld.MovementsItemsID;
                        Custdys.RequestBeneficiaryID = 2;
                        Custdys.DepartmentID = HR_EmployeesData.stpstid;
                        Custdys.SerialNumber = CustdyOld.SerialNumber;
                        Custdys.BarCodeInternal = CustdyOld.BarCodeInternal;
                        Custdys.FiscalYear = itemMovementsItem.Movement.ConfermationDateG.Year.ToString();
                        Custdys.ItemID = Convert.ToInt32(itemMovementsItem.ItemId);
                        Custdys.WarehouseID = 0;
                        Custdys.NationalID = Movments.InstallationRecipientNationalID;
                        Custdys.ItemID = Convert.ToInt32(itemMovementsItem.ItemId);
                        Custdys.SupplyDepartmentId = Movments.SupplyDepartmentId;
                        Custdys.Quantity = 1;
                        Custdys.ItemStatusID = 1;
                        Custdys.BarCode = itemMovementsItem.BarCode;
                        Custdys.Description = itemMovementsItem.Description;
                        Custdys.AttributeIds = itemMovementsItem.AttributeIds;
                        Custdys.AttributeNames = itemMovementsItem.AttributeNames;
                        Custdys.CustdyById = 1;
                        Custdys.TransactionID = Movments.ID;
                        Custdys.Active = true;
                        Custdys.StartDate = DateTime.Now;
                        Custdys.CreationDate = DateTime.Now;
                        Custdys.CreatedBy = User.Identity.GetUserName();
                        _context.Add(Custdys);
                        _context.SaveChanges();
                    }
                }
                _context.SaveChanges();
            }
            else
            {

            }

            var data = _context.Movment.FirstOrDefault(a => a.ID == id);
            return Json(data);
        }

        public JsonResult AcceptOrder(int id, int Type, int WarehouseId, string activateCode, string installationRecipientMnglID = null)
        {
            var Movments = _context.Movment.Where(a => a.ID == id).FirstOrDefault();
            var MovementsItem = _context.MovementsItem.Include(a => a.Movement).Where(a => a.MovementId == id).ToList();
            var Inventorys = _context.Inventorys.Where(a => a.MovmentId == id && a.InventoryTypeId == Type).ToList();
            if (Type == 6)
            {
                Inventorys = _context.Inventorys.Where(a => a.MovmentId == id && a.InventoryTypeId == 1).ToList();
            }
            if (Type == 4)
            {
                Inventorys = _context.Inventorys.Where(a => a.MovmentId == id && a.InventoryTypeId == 3).ToList();
            }
            if (Type == 5)
            {
                if (Movments.MovementSupplyTypeId == 2)
                    if (!string.IsNullOrEmpty(installationRecipientMnglID))
                        Movments.InstallationRecipientMnglID = installationRecipientMnglID;
                    else
                        return Json(false);
                Inventorys = _context.Inventorys.Where(a => a.MovmentId == id && a.InventoryTypeId == 1).ToList();
            }
            var FlageDone = 1;

            if (Inventorys.Count == MovementsItem.Count)
            {
                foreach (var item in Inventorys)
                {
                    var MovementsItem2 = _context.MovementsItem.Where(a => a.MovementId == Movments.ID && a.ID == item.MovmentItemId).FirstOrDefault();
                    if (item.Qty != MovementsItem2.SuppliedQuantity)
                    {
                        FlageDone = 0;
                    }
                }
                if (FlageDone == 1)
                {
                    var Movment = _context.Movment.Where(a => a.ID == Movments.ID).FirstOrDefault();
                    if (Type == 1 && WarehouseId == 0)
                    {


                        Movment.MovementStatusId = (int)MovementsEnums.MovementsStatus.MngWarehouseInsallation1;

                        //var MovmentsCountForm1 = _context.Movment.Where(a => a.FinanceYear == Movments.ConfermationDateG.Year && a.NoForm1 != null).Count();
                        //MovmentsCountForm1 = MovmentsCountForm1 + 1;
                        //Movment.NoForm1 = MovmentsCountForm1.ToString();
                        //Movment.DateForm1 = DateTime.Today;

                        //Add MovementLogs
                        MovementLogs MovementLog = new MovementLogs();
                        MovementLog.MovmentID = Movments.ID;
                        MovementLog.StatusID = 25;
                        MovementLog.CreateDate = DateTime.Now;
                        MovementLog.NationalID = User.Identity.GetUserName();
                        _context.Add(MovementLog);
                        _context.SaveChanges();
                    }
                    else if (Type == 5 && WarehouseId == 0)
                    {
                        if (Movments.MovementStatusId == 3)
                        {
                            if (Convert.ToInt64(Movment.DelegateActivateCode) != Convert.ToInt64(activateCode))
                            {
                                return Json(new { success = 2 });
                            }
                            else
                            { //Add Custdy
                                foreach (var item in MovementsItem)
                                {
                                    List<StartInsertMovement> StartInsertMovements = new List<StartInsertMovement>();
                                    int CountItems = 0;
                                    try
                                    {
                                        using (IDbConnection con = new SqlConnection(Global.ConnectionString))
                                        {
                                            DynamicParameters parameters = new DynamicParameters();
                                            parameters.Add("@UserName", User.Identity.GetUserName());
                                            parameters.Add("@ID", item.ID);
                                            if (con.State == ConnectionState.Closed) con.Open();
                                            var oRequests = con.Query<StartInsertMovement>("SetCustdysFromMovements", parameters, commandType: CommandType.StoredProcedure, commandTimeout: 3000).ToList();
                                            if (oRequests != null && oRequests.Count() > 0)
                                            {
                                                StartInsertMovements = oRequests.ToList();
                                            }
                                        }
                                    }
                                    catch (Exception e)
                                    {
                                        var data2 = _context.Movment.FirstOrDefault(a => a.ID == id);
                                        return Json(data2);
                                    }
                                    foreach (var Items10 in StartInsertMovements)
                                    {
                                        if (Items10.CountItems != 0)
                                        {
                                            var data2 = _context.Movment.FirstOrDefault(a => a.ID == id);
                                            return Json(data2);
                                        }
                                    }

                                }
                                // تعديل اذا كان التوريد مباشر يتجهه الي مدير الجهة المستلمة 
                                if (Movment.MovementSupplyTypeId == 2)
                                    Movment.MovementStatusId = (int)MovementsEnums.MovementsStatus.InstallationRecipientMng;
                                else
                                    Movment.MovementStatusId = (int)MovementsEnums.MovementsStatus.MngWarehouseInsallation1;

                                var MovmentsCountForm1 = _context.Movment.Where(a => a.FinanceYear == Movments.ConfermationDateG.Year && a.NoForm1 != null).Count();
                                MovmentsCountForm1 = MovmentsCountForm1 + 1;
                                Movment.NoForm1 = MovmentsCountForm1.ToString();
                                Movment.DateForm1 = DateTime.Today;

                                //Add MovementLogs
                                MovementLogs MovementLog = new MovementLogs();
                                MovementLog.MovmentID = Movments.ID;
                                MovementLog.StatusID = 25;
                                MovementLog.CreateDate = DateTime.Now;
                                MovementLog.NationalID = User.Identity.GetUserName();
                                _context.Add(MovementLog);
                                _context.SaveChanges();
                                return Json(new
                                {
                                    success = 1,
                                    movementStatusId = 25
                                });
                            }

                        }
                        else if (Movments.MovementStatusId == 25)
                        {
                            //Add Custdy
                            foreach (var item in MovementsItem)
                            {
                                List<StartInsertMovement> StartInsertMovements = new List<StartInsertMovement>();
                                int CountItems = 0;
                                try
                                {
                                    using (IDbConnection con = new SqlConnection(Global.ConnectionString))
                                    {
                                        DynamicParameters parameters = new DynamicParameters();
                                        parameters.Add("@UserName", User.Identity.GetUserName());
                                        parameters.Add("@ID", item.ID);
                                        if (con.State == ConnectionState.Closed) con.Open();
                                        var oRequests = con.Query<StartInsertMovement>("SetCustdysFromMovements", parameters, commandType: CommandType.StoredProcedure, commandTimeout: 3000).ToList();
                                        if (oRequests != null && oRequests.Count() > 0)
                                        {
                                            StartInsertMovements = oRequests.ToList();
                                        }
                                    }
                                }
                                catch (Exception e)
                                {
                                    var data2 = _context.Movment.FirstOrDefault(a => a.ID == id);
                                    return Json(data2);
                                }
                                foreach (var Items10 in StartInsertMovements)
                                {
                                    if (Items10.CountItems != 0)
                                    {
                                        var data2 = _context.Movment.FirstOrDefault(a => a.ID == id);
                                        return Json(data2);
                                    }
                                }

                            }

                            Movment.MovementStatusId = (int)MovementsEnums.MovementsStatus.ExaminationInspection;

                            var MovmentsCountForm1 = _context.Movment.Where(a => a.FinanceYear == Movments.ConfermationDateG.Year && a.NoForm1 != null).Count();
                            MovmentsCountForm1 = MovmentsCountForm1 + 1;
                            Movment.NoForm1 = MovmentsCountForm1.ToString();
                            Movment.DateForm1 = DateTime.Today;

                            //Add MovementLogs
                            MovementLogs MovementLog = new MovementLogs();
                            MovementLog.MovmentID = Movments.ID;
                            MovementLog.StatusID = 4;
                            MovementLog.CreateDate = DateTime.Now;
                            MovementLog.NationalID = User.Identity.GetUserName();
                            _context.Add(MovementLog);
                            _context.SaveChanges();
                            var PresidentNationalID = _context.Committee.Where(a => a.IsActive == true && a.CommitteeResponsibilitieId == 1).Select(a => a.HR_EMP_NO).FirstOrDefault();
                            var DataPresident = _context.HR_Employees.Where(a => a.nationalid == PresidentNationalID).FirstOrDefault();
                            if (DataPresident.mobail is not null && DataPresident.mobail.Length == 10)
                            {
                                SendMessage(" تم إدراج طلب توريد جديد تحت مسمى : " + Movments.TendersName, DataPresident.mobail);

                            }
                            return Json(new
                            {
                                success = 1,
                                movementStatusId = 4
                            });
                        }

                    }

                    else if (Type == 1 && WarehouseId != 0)
                    {
                        Movment.WarehouseId2 = WarehouseId;
                        Movment.MovementStatusId = (int)MovementsEnums.MovementsStatus.Storekeeper;

                        //Add MovementLogs
                        MovementLogs MovementLog = new MovementLogs();
                        MovementLog.MovmentID = Movments.ID;
                        MovementLog.StatusID = (int)MovementsEnums.MovementsStatus.Storekeeper;
                        MovementLog.CreateDate = DateTime.Now;
                        MovementLog.NationalID = User.Identity.GetUserName();
                        _context.Add(MovementLog);
                    }

                    else if (Type == 6)
                    {
                        Movment.WarehouseId2 = WarehouseId;
                        Movment.MovementStatusId = (int)MovementsEnums.MovementsStatus.TemporaryReceiptAfterExamination;

                        //Add MovementLogs
                        MovementLogs MovementLog = new MovementLogs();
                        MovementLog.MovmentID = Movments.ID;
                        MovementLog.StatusID = (int)MovementsEnums.MovementsStatus.TemporaryReceiptAfterExamination;
                        MovementLog.CreateDate = DateTime.Now;
                        MovementLog.NationalID = User.Identity.GetUserName();
                        _context.Add(MovementLog);
                    }

                    else if (Type == 4)
                    {
                        Movment.MovementStatusId = (int)MovementsEnums.MovementsStatus.WarehouseManager;

                        //Add MovementLogs
                        MovementLogs MovementLog = new MovementLogs();
                        MovementLog.MovmentID = Movments.ID;
                        MovementLog.StatusID = (int)MovementsEnums.MovementsStatus.WarehouseManager;
                        MovementLog.CreateDate = DateTime.Now;
                        MovementLog.NationalID = User.Identity.GetUserName();
                        _context.Add(MovementLog);
                    }
                    else if (Type == 3 && WarehouseId == 0 && MovementsItem is not null)
                    {
                        foreach (var itemMovementsItem in MovementsItem)
                        {
                            var SumMovementsItem = itemMovementsItem.SuppliedQuantity;

                            var Movementsbatches1 = _context.Movment.Where(a => a.ConfermationNo == Movments.ConfermationNo && a.MovementStatusId != 15 && a.WarehouseId == Movments.WarehouseId && a.Isbatches == true).FirstOrDefault();

                            var MovementLogByStatusID = _context.MovementLog.Where(a => a.MovmentID == Movments.ID && a.StatusID == (int)MovementsEnums.MovementsStatus.WarehouseManager).FirstOrDefault();

                            if (Movementsbatches1 != null)
                            {
                                var MovementsItembatches1 = _context.MovementsItem.Include(a => a.Movement).Where(a => a.MovementId == Movementsbatches1.ID && a.ItemId == itemMovementsItem.ItemId && a.BarCode == itemMovementsItem.BarCode).FirstOrDefault();

                                MovementsItembatches1.QuantitybatchesTotal = MovementsItembatches1.QuantitybatchesTotal + itemMovementsItem.SuppliedQuantity;
                            }


                            List<StartInsertMovement> StartInsertMovements = new List<StartInsertMovement>();
                            int CountItems = 0;
                            try
                            {
                                using (IDbConnection con = new SqlConnection(Global.ConnectionString))
                                {
                                    DynamicParameters parameters = new DynamicParameters();
                                    parameters.Add("@UserName", User.Identity.GetUserName());
                                    parameters.Add("@ID", itemMovementsItem.ID);
                                    if (con.State == ConnectionState.Closed) con.Open();
                                    var oRequests = con.Query<StartInsertMovement>("SetCustdysFromMovementsOnWareHouse", parameters, commandType: CommandType.StoredProcedure).ToList();
                                    if (oRequests != null && oRequests.Count() > 0)
                                    {
                                        StartInsertMovements = oRequests.ToList();
                                    }
                                }
                            }
                            catch (Exception e)
                            {
                                var data2 = _context.Movment.FirstOrDefault(a => a.ID == id);
                                return Json(data2);
                            }
                            foreach (var Items10 in StartInsertMovements)
                            {
                                if (Items10.CountItems != 0)
                                {
                                    var data2 = _context.Movment.FirstOrDefault(a => a.ID == id);
                                    return Json(data2);
                                }
                            }

                            //int countCustdy = _context.Custdys.Where(a => a.CustdyById == 1 && a.WarehouseID == itemMovementsItem.Movement.WarehouseId2 && a.TransactionID == itemMovementsItem.MovementId && a.ItemID == itemMovementsItem.ItemId && a.InternalCode == itemMovementsItem.InternalCode && a.AttributeIds == itemMovementsItem.AttributeIds && a.Active == true).Count();

                            //for (int i = 0; i < ((itemMovementsItem.SuppliedQuantity - countCustdy) * (itemMovementsItem.QuantityforMovementUnit)); i++)
                            //{
                            //    Custdy Custdys = new Custdy();
                            //    var CustdyOld = _context.Custdys.Where(a => a.CustdyById == 1 && a.WarehouseID == itemMovementsItem.Movement.WarehouseId && a.ItemID == Convert.ToInt32(itemMovementsItem.ItemId) && a.InternalCode == itemMovementsItem.InternalCode && a.Active == true && a.TransactionID == Movments.ID).FirstOrDefault();

                            //    CustdyOld.Active = false;
                            //    CustdyOld.EndDate = DateTime.Now;
                            //    CustdyOld.ModifiedDate = DateTime.Now;
                            //    CustdyOld.ModifiedBy = User.Identity.GetUserName();

                            //    if (CustdyOld.IsVehicles == true)
                            //    {
                            //        Custdys.IsVehicles = true;
                            //        Custdys.VehiclesTableID = CustdyOld.VehiclesTableID;
                            //    }

                            //    Custdys.InternalCode = CustdyOld.InternalCode;
                            //    Custdys.TaxValue = CustdyOld.TaxValue;
                            //    Custdys.Price = CustdyOld.Price;
                            //    Custdys.MovementSupplyTypeID = Movments.MovementSupplyTypeId;
                            //    Custdys.MovementsItemsID = CustdyOld.MovementsItemsID;
                            //    Custdys.SerialNumber = CustdyOld.SerialNumber;
                            //    Custdys.BarCodeInternal = CustdyOld.BarCodeInternal;
                            //    Custdys.FiscalYear = itemMovementsItem.Movement.ConfermationDateG.Year.ToString();
                            //    Custdys.ItemID = Convert.ToInt32(itemMovementsItem.ItemId);
                            //    Custdys.WarehouseID = Movments.WarehouseId2;
                            //    Custdys.NationalID = MovementLogByStatusID.NationalID;
                            //    Custdys.ItemID = Convert.ToInt32(itemMovementsItem.ItemId);
                            //    Custdys.SupplyDepartmentId = Movments.SupplyDepartmentId;
                            //    Custdys.Quantity = 1;
                            //    Custdys.ItemStatusID = 1;
                            //    Custdys.BarCode = itemMovementsItem.BarCode;
                            //    Custdys.Description = itemMovementsItem.Description;
                            //    Custdys.AttributeIds = itemMovementsItem.AttributeIds;
                            //    Custdys.AttributeNames = itemMovementsItem.AttributeNames;
                            //    Custdys.CustdyById = 1;
                            //    Custdys.TransactionID = Movments.ID;
                            //    Custdys.Active = true;
                            //    Custdys.StartDate = DateTime.Now;
                            //    Custdys.CreationDate = DateTime.Now;
                            //    Custdys.CreatedBy = User.Identity.GetUserName();
                            //    _context.Add(Custdys);
                            //    _context.SaveChanges();
                            //} 


                            ItemQuantities ItemQuantitieDone = new ItemQuantities();
                            ItemQuantitieDone.TypeID = 1;
                            ItemQuantitieDone.ItemId = Convert.ToInt32(itemMovementsItem.ItemId);
                            ItemQuantitieDone.InternalCode = itemMovementsItem.InternalCode;
                            ItemQuantitieDone.AttributeIds = itemMovementsItem.AttributeIds;
                            ItemQuantitieDone.AttributeNames = itemMovementsItem.AttributeNames;
                            ItemQuantitieDone.WarehouseID = Movments.WarehouseId2;
                            ItemQuantitieDone.NationalID = MovementLogByStatusID.NationalID;
                            ItemQuantitieDone.DepartmentID = 0;
                            ItemQuantitieDone.ItemStatusID = 1;
                            ItemQuantitieDone.TransactionID = Movments.ID;
                            ItemQuantitieDone.InsideQuantity = itemMovementsItem.SuppliedQuantity * itemMovementsItem.QuantityforMovementUnit;
                            ItemQuantitieDone.InsideQuantityMovementsUnit = itemMovementsItem.SuppliedQuantity;
                            ItemQuantitieDone.MensurationMovementID = itemMovementsItem.MensurationMovementID;
                            ItemQuantitieDone.MensurationRequestsID = itemMovementsItem.MensurationRequestsID;
                            ItemQuantitieDone.BarCode = itemMovementsItem.BarCode;
                            ItemQuantitieDone.OutsideQuantity = 0;
                            ItemQuantitieDone.IsReserved = false;
                            ItemQuantitieDone.CreatedBy = User.Identity.GetUserName();
                            ItemQuantitieDone.CreationDate = DateTime.Now;
                            _context.ItemsQuantities.Add(ItemQuantitieDone);
                            //_context.SaveChanges();

                            var TotalQuantitieOld = _context.TotalQuantitie.Where(a => a.ItemID == Convert.ToInt32(itemMovementsItem.ItemId) && a.InternalCode == itemMovementsItem.InternalCode && a.WarehouseId == Movments.WarehouseId2).FirstOrDefault();

                            if (TotalQuantitieOld != null)
                            {
                                TotalQuantitiesLogs TotalQuantitiesLog = new TotalQuantitiesLogs();
                                TotalQuantitiesLog.TotalQuantitiesId = TotalQuantitieOld.ID;
                                TotalQuantitiesLog.OldQuantitie = TotalQuantitieOld.Quantitie;
                                TotalQuantitiesLog.TotalQuantitiesId = TotalQuantitieOld.ID;

                                TotalQuantitieOld.Quantitie = TotalQuantitieOld.Quantitie + (SumMovementsItem * itemMovementsItem.QuantityforMovementUnit);

                                TotalQuantitiesLog.NewQuantitie = TotalQuantitieOld.Quantitie;
                                TotalQuantitiesLog.LastDateUpdate = DateTime.Now;

                                _context.Add(TotalQuantitiesLog);
                            }
                            else
                            {
                                TotalQuantities TotalQuantitie = new TotalQuantities();
                                TotalQuantitie.ItemID = Convert.ToInt32(itemMovementsItem.ItemId);
                                TotalQuantitie.InternalCode = itemMovementsItem.InternalCode;
                                TotalQuantitie.AttributeIds = itemMovementsItem.AttributeIds;
                                TotalQuantitie.AttributeNames = itemMovementsItem.AttributeNames;
                                TotalQuantitie.WarehouseId = Movments.WarehouseId2;
                                TotalQuantitie.BarCode = itemMovementsItem.BarCode;
                                TotalQuantitie.Quantitie = SumMovementsItem * itemMovementsItem.QuantityforMovementUnit;
                                TotalQuantitie.ItemStatusID = 1;
                                TotalQuantitie.LastUpdate = DateTime.Now;
                                TotalQuantitie.LastUserUpdate = User.Identity.GetUserName();
                                _context.Add(TotalQuantitie);
                                _context.SaveChanges();

                                TotalQuantitiesLogs TotalQuantitiesLog = new TotalQuantitiesLogs();
                                TotalQuantitiesLog.TotalQuantitiesId = TotalQuantitie.ID;
                                TotalQuantitiesLog.OldQuantitie = 0;
                                TotalQuantitiesLog.NewQuantitie = SumMovementsItem;
                                TotalQuantitiesLog.LastDateUpdate = DateTime.Now;

                                _context.Add(TotalQuantitiesLog);
                            }
                        }


                        var Movementsbatches = _context.Movment.Where(a => a.ConfermationNo == Movments.ConfermationNo && a.WarehouseId == Movments.WarehouseId && a.Isbatches == true).FirstOrDefault();

                        if (Movementsbatches != null)
                        {
                            var MovementsItembatches = _context.MovementsItem.Include(a => a.Movement).Where(a => a.MovementId == Movementsbatches.ID).ToList();

                            Movementsbatches.Isbatches = false;
                            foreach (var itemBatches in MovementsItembatches)
                            {
                                if (itemBatches.Quantity > itemBatches.QuantitybatchesTotal)
                                {
                                    Movementsbatches.Isbatches = true;
                                }
                            }
                        }


                        Movment.MovementStatusId = (int)MovementsEnums.MovementsStatus.SupplyDone;

                        var MovmentsCountForm2 = _context.Movment.Where(a => a.FinanceYear == Movments.ConfermationDateG.Year && a.NoForm2 != null).Count();
                        MovmentsCountForm2 = MovmentsCountForm2 + 1;
                        Movment.NoForm2 = MovmentsCountForm2.ToString();
                        Movment.DateForm2 = DateTime.Today;

                        MovementLogs MovementLog = new MovementLogs();
                        MovementLog.MovmentID = Movments.ID;
                        MovementLog.StatusID = 8;
                        MovementLog.CreateDate = DateTime.Now;
                        MovementLog.NationalID = User.Identity.GetUserName();
                        _context.Add(MovementLog);
                    }
                    _context.SaveChanges();
                }
            }

            var data = _context.Movment.FirstOrDefault(a => a.ID == id);
            return Json(data);
        }

        //[ClaimRequirement(ClaimTypes.Role, "Movement.Storekeeper")]
        public IActionResult ReceiptFinally()
        {
            return View();
        }

        public IActionResult OrderToTechnicale()
        {
            return View();
        }

        public IActionResult OrderToRecipient()
        {
            return View();
        }

        public IActionResult OrderToMngTechnicale()
        {
            return View();
        }

        public IActionResult OrderToMngWareHouse()
        {
            return View();
        }

        public IActionResult OrderToMngRecipient()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ReceiptFinally(Movments movments)
        {
            return View(movments);
        }

        // [ClaimRequirement(ClaimTypes.Role, "Movement.WarehouseManager")]
        public IActionResult ReceiptConfirm()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ReceiptConfirm(Movments movments)
        {
            return View(movments);
        }

        // [ClaimRequirement(ClaimTypes.Role, "Movement.WarehouseManager")]
        public IActionResult ReceiptConfirmTemporary()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ReceiptConfirmTemporary(Movments movments)
        {
            return View(movments);
        }

        public IActionResult ReceiptPermissionsUser()
        {
            return View();
        }
        //[ClaimRequirement(ClaimTypes.Role, "Movement.InitialReceipt")]
        public IActionResult Receipt()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Receipt(Movments movments)
        {
            return View(movments);
        }


        public IActionResult ReceiptDone()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ReceiptDone(Movments movments)
        {
            return View(movments);
        }

        public IActionResult ReceiptDoneReceipt6()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ReceiptDoneReceipt6(Movments movments)
        {
            return View(movments);
        }

        //[ClaimRequirement(ClaimTypes.Role, "Movement.InitialReceipt")]
        public IActionResult ReceiptTemporary()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ReceiptTemporary(Movments movments)
        {
            return View(movments);
        }

        // [ClaimRequirement(ClaimTypes.Role, "Movement.CheckCommittee")]
        public IActionResult Receipt6()
        {
            return View();
        }

        // [ClaimRequirement(ClaimTypes.Role, "Movement.AddNew")]
        public IActionResult AllocationItems()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AllocationItems(Movments movments)
        {
            return View(movments);
        }

        //[ClaimRequirement(ClaimTypes.Role, "Movement.AddNew")]
        public IActionResult SerialNumberItems()
        {
            ViewData["AttributesID"] = new SelectList(_context.ItemsAttributesValue.GroupBy(x => x.AttributeID), "AttributeID", "AttributeName");
            ViewData["AttributesValueID"] = new SelectList(_context.AttributesValue, "AttributesValueID", "AttributeValueName");
            return View();
        }
        [HttpPost]
        public IActionResult SerialNumberItems(Movments movments)
        {
            return View(movments);
        }

        public IActionResult DeliveryToWarehouseListA(int Pages, int Takes, int searchText, string searchval)
        {
            //var Data = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).FirstOrDefault();

            long[] WarehouseReturnIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && (a.WarehouseOfficialTypeID == 5 || a.WarehouseOfficialTypeID == 10)).Select(a => a.WarehouseID).ToArray();


            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.MovementAllocationItemsDelevriys.Include(t => t.Movment).Include(t => t.MovementsItem.Item).Include(t => t.Warehouse).Include(t => t.Driver).Include(t => t.Driver.Car).Include(t => t.Region).Include(t => t.StatusDelevriys).Where(x => x.Movment.ConfermationNo == searchval.Trim() && x.StatuseID == 3 && WarehouseReturnIDs.Contains(x.WarehouseID)).Count();
                var data = _context.MovementAllocationItemsDelevriys.Include(t => t.Movment).Include(t => t.MovementsItem.Item).Include(t => t.Warehouse).Include(t => t.Driver).Include(t => t.Driver.Car).Include(t => t.Region).Include(t => t.StatusDelevriys).Where(x => x.Movment.ConfermationNo == searchval.Trim() && x.StatuseID == 3 && WarehouseReturnIDs.Contains(x.WarehouseID)).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToList();
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.MovementAllocationItemsDelevriys.Include(t => t.Movment).Include(t => t.MovementsItem.Item).Include(t => t.Warehouse).Include(t => t.Driver).Include(t => t.Driver.Car).Include(t => t.Region).Include(t => t.StatusDelevriys).Where(x => x.StatuseID == 3 && WarehouseReturnIDs.Contains(x.WarehouseID)).Count();
                var data = _context.MovementAllocationItemsDelevriys.Include(t => t.Movment).Include(t => t.MovementsItem.Item).Include(t => t.Warehouse).Include(t => t.Driver).Include(t => t.Driver.Car).Include(t => t.Region).Include(t => t.StatusDelevriys).Where(x => x.StatuseID == 3 && WarehouseReturnIDs.Contains(x.WarehouseID)).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToList();
                return View(data);
            }
        }

        public IActionResult DeliveryListA(int Pages, int Takes, int searchText, string searchval)
        {
            //var Data = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).FirstOrDefault();


            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.MovementAllocationItemsDelevriys.Include(t => t.Movment).Include(t => t.MovementsItem.Item).Include(t => t.Warehouse).Include(t => t.Driver).Include(t => t.Driver.Car).Include(t => t.Region).Include(t => t.StatusDelevriys).Where(x => x.Movment.ConfermationNo == searchval.Trim() && x.StatuseID == 2).Count();
                var data = _context.MovementAllocationItemsDelevriys.Include(t => t.Movment).Include(t => t.MovementsItem.Item).Include(t => t.Warehouse).Include(t => t.Driver).Include(t => t.Driver.Car).Include(t => t.Region).Include(t => t.StatusDelevriys).Where(x => x.Movment.ConfermationNo == searchval.Trim() && x.StatuseID == 2).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToList();
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.MovementAllocationItemsDelevriys.Include(t => t.Movment).Include(t => t.MovementsItem.Item).Include(t => t.Warehouse).Include(t => t.Driver).Include(t => t.Driver.Car).Include(t => t.Region).Include(t => t.StatusDelevriys).Where(x => x.StatuseID == 2).Count();
                var data = _context.MovementAllocationItemsDelevriys.Include(t => t.Movment).Include(t => t.MovementsItem.Item).Include(t => t.Warehouse).Include(t => t.Driver).Include(t => t.Driver.Car).Include(t => t.Region).Include(t => t.StatusDelevriys).Where(x => x.StatuseID == 2).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToList();
                return View(data);
            }
        }

        public JsonResult GetEmployeeInfo2(int id)
        {
            var data = _context.MovementAllocationItemsDelevriys.Include(l => l.Driver).Where(x => x.ID == id).FirstOrDefault();
            string UserName = data.Driver.NationalID;
            var Data = _context.HR_Employees.Where(a => a.nationalid == UserName);

            return Json(Data);
        }

        public async Task<IActionResult> DeliveryToWarehouseItemsConferm(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            long[] WarehouseReturnIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && (a.WarehouseOfficialTypeID == 5 || a.WarehouseOfficialTypeID == 10)).Select(a => a.WarehouseID).ToArray();


            var MovementAllocationItemsDelevriys = _context.MovementAllocationItemsDelevriys.Where(x => x.ID == id && WarehouseReturnIDs.Contains(x.WarehouseID)).FirstOrDefault();
            if (MovementAllocationItemsDelevriys == null)
            {
                return NotFound();
            }

            ViewData["ItemId"] = new SelectList(_context.Item.Where(a => a.IsActive == true), "ItemID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup.Where(a => a.IsActive == true), "Id", "ItemsGroupName");
            return View(MovementAllocationItemsDelevriys);
        }

        public async Task<IActionResult> DeliveryItemsConferm(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var MovementAllocationItemsDelevriys = await _context.MovementAllocationItemsDelevriys.FindAsync(id);
            if (MovementAllocationItemsDelevriys == null)
            {
                return NotFound();
            }

            ViewData["ItemId"] = new SelectList(_context.Item.Where(a => a.IsActive == true), "ItemID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup.Where(a => a.IsActive == true), "Id", "ItemsGroupName");
            return View(MovementAllocationItemsDelevriys);
        }

        public async Task<IActionResult> commitApprovaldetails(int id)
        {
            try
            {
                var comApproved = (await _context.ApproveMovementComitPaths.Where(e => e.MovementId == id && e.IsPresident == false && e.IsActive == true).Join(
                          _context.HR_Employees,  // inner sequence 
                          e => e.NationalIdApproved,    // outerKeySelector
                          hr => EF.Functions.Collate(hr.nationalid, "SQL_Latin1_General_CP1_CI_AS"),  // innerKeySelector
                          (e, hr) => new  // result selector
                          {
                              nationalid = e.NationalIdApproved,
                              Name = hr.name,
                              DateAr = e.CreationDateAr,
                              ResonReject = e.ResonReject,
                              ReservationReject = e.ReservationReject,
                              ResonNotSign=e.ResonNotSign
                          }).ToListAsync()).Take(7);

                var comApproved2 = (await _context.ApproveMovementComitPaths.Where(e => e.MovementId == id && e.IsPresident == true && e.IsActive == true).Join(
                          _context.HR_Employees,  // inner sequence 
                          e => e.NationalIdApproved,    // outerKeySelector
                          hr => EF.Functions.Collate(hr.nationalid, "SQL_Latin1_General_CP1_CI_AS"),  // innerKeySelector
                          (e, hr) => new  // result selector
                          {
                              nationalid = e.NationalIdApproved,
                              Name = hr.name,
                              DateAr = e.CreationDateAr,
                              ResonReject = e.ResonReject,
                              ReservationReject = e.ReservationReject
                          }).ToListAsync()).Take(1);

                return Json(new { list = comApproved, head = comApproved2 });
            }
            catch (Exception e)
            {
                return Json(null);
            }
        }

        public async Task<IActionResult> commitApprovalPresident(int id)
        {
            try
            {
                var comApproved = (await _context.ApproveMovementComitPaths.Where(e => e.MovementId == id && e.IsActive == true).Where(e => e.IsApproves).Join(
                          _context.HR_Employees,  // inner sequence 
                          e => e.NationalIdApproved,    // outerKeySelector
                          hr => EF.Functions.Collate(hr.nationalid, "SQL_Latin1_General_CP1_CI_AS"),  // innerKeySelector
                          (e, hr) => new  // result selector
                          {
                              nationalid = e.NationalIdApproved,
                              Name = hr.name
                          }).ToListAsync()).Take(7);
                var commithead = await _context.Committee.FirstOrDefaultAsync(e => e.CommitteeResponsibilitieId == 1);


                return Json(new { list = comApproved, head = commithead.EmpName });
            }
            catch (Exception e)
            {
                return Json(null);
            }


        }
        public async Task<IActionResult> commitApproval(int id, string resonReservation, int IsReservation)
        {
            try
            {
                bool Isreservation = false;
                if (IsReservation == 1)
                {
                    Isreservation = true;
                }
                string nid = User.Identity.GetUserName();
                //string nid = "1076749611"; //User.Identity.GetUserName();
                if (await _context.Committee.AnyAsync(e => e.HR_EMP_NO == nid && e.CommitteeResponsibilitieId == 2 && e.IsActive == true && e.CommitteeEmpStateID == 1))
                {
                    if (!await _context.ApproveMovementComitPaths.AnyAsync(e => e.NationalIdApproved == nid && e.MovementId == id && e.IsActive == true))
                    {
                        ApproveMovementComitPath entity = new ApproveMovementComitPath()
                        {
                            NationalIdApproved = nid,
                            IsApproves = true,
                            IsActive = true,
                            IsPresident = false,
                            ReservationReject = resonReservation,
                            IsReservation = Isreservation,
                            DecisionDateG = DateTime.UtcNow,
                            DecisionDateH = DateTime.UtcNow.ToString(),
                            CreationDate = DateTime.UtcNow,
                            MovementId = id,
                            ModifiedDate = DateTime.UtcNow
                        };
                        await _context.ApproveMovementComitPaths.AddAsync(entity);
                        var result = await _context.SaveChangesAsync();
                        if ((await _context.ApproveMovementComitPaths.Where(e => e.MovementId == id && e.IsActive == true).ToListAsync()).Count() > 2)
                        {
                            Movments movement = await _context.Movment.FirstOrDefaultAsync(e => e.ID == id);
                            movement.MovementStatusId = (int)MovementsEnums.MovementsStatus.WaitingCommitteeManegerAccept;

                            MovementLogs MovementLog = new MovementLogs();
                            MovementLog.MovmentID = movement.ID;
                            MovementLog.StatusID = (int)MovementsEnums.MovementsStatus.WaitingCommitteeManegerAccept;
                            MovementLog.CreateDate = DateTime.Now;
                            MovementLog.NationalID = User.Identity.GetUserName();
                            _context.Add(MovementLog);

                            await _context.SaveChangesAsync();
                            return Json(new { success = 4 });
                        }
                        // List<object> list = new List<object>();
                        //var hr_users = _context.HR_Employees.OrderBy(p => EF.Functions.Collate(p.name, "Persian_100_CI_AI")); ;

                        return Json(new { success = 1 });

                    }
                    else
                    {
                        return Json(new { success = 0 });
                    }
                }
                else if (await _context.Committee.AnyAsync(e => e.HR_EMP_NO == nid && e.CommitteeResponsibilitieId == 1 && e.IsActive == true))
                {
                    Movments movement = await _context.Movment.FirstOrDefaultAsync(e => e.ID == id);
                    var ApproveCount=(await _context.ApproveMovementComitPaths.Where(e => e.MovementId == id && e.IsActive == true).ToListAsync()).Count() ;
                    var CommittActive= _context.Committee.Include(a=>a.CommitteeEmpState).Where(e => e.CommitteeResponsibilitieId == 2 && e.IsActive == true ).ToList();
                    if (CommittActive.Count(e=> e.CommitteeResponsibilitieId == 2 && e.CommitteeEmpStateID== (int)CommiteEmpStatus.active) >ApproveCount) 
                    {
                        return Json(new { success = 7 });
                    }
                    else 
                    {
                        if (CommittActive.Count(e => e.CommitteeResponsibilitieId == 2 && e.CommitteeEmpStateID == (int)CommiteEmpStatus.active) < 3)
                        {
                            return Json(new { success = 8 });
                        }
                        
                        foreach (var commit in CommittActive) 
                        {
                        if(!_context.ApproveMovementComitPaths
                                .Where(e => e.MovementId == id&& e.NationalIdApproved == commit.HR_EMP_NO).Any()
                                && commit.CommitteeEmpStateID != (int)CommiteEmpStatus.active 
                                && commit.CommitteeResponsibilitieId==2 
                                && commit.IsActive
                                ) 
                            {
                                ApproveMovementComitPath entity = new ApproveMovementComitPath()
                                {
                                    NationalIdApproved = commit.HR_EMP_NO,
                                    IsApproves = false,
                                    IsNotSign=true,
                                    IsActive = true,
                                    IsPresident = false,
                                    ResonNotSign = commit.CommitteeEmpState.Name,
                                    IsReservation = Isreservation,
                                    DecisionDateG = DateTime.UtcNow,
                                    DecisionDateH = DateTime.UtcNow.ToString(),
                                    CreationDate = DateTime.UtcNow,
                                    MovementId = id,
                                    ModifiedDate = DateTime.UtcNow
                                };
                                await _context.ApproveMovementComitPaths.AddAsync(entity);
                                var result = await _context.SaveChangesAsync();
                            }
                        }
                    
                    }
                    if (movement.MovementStatusId == (int)MovementsEnums.MovementsStatus.WaitingCommitteeManegerAccept && (await _context.ApproveMovementComitPaths.Where(e => e.MovementId == id && e.IsActive == true).ToListAsync()).Count() == 7)
                    {
                        if (!await _context.ApproveMovementComitPaths.AnyAsync(e => e.NationalIdApproved == nid && e.MovementId == id && e.IsActive == true))
                        {
                            ApproveMovementComitPath entity = new ApproveMovementComitPath()
                            {
                                NationalIdApproved = nid,
                                IsApproves = true,
                                IsActive = true,
                                IsPresident = true,
                                ReservationReject = resonReservation,
                                IsReservation = Isreservation,
                                DecisionDateG = DateTime.UtcNow,
                                DecisionDateH = DateTime.UtcNow.ToString(),
                                CreationDate = DateTime.UtcNow,
                                MovementId = id,
                                ModifiedDate = DateTime.UtcNow
                            };
                            await _context.ApproveMovementComitPaths.AddAsync(entity);
                            var result = await _context.SaveChangesAsync();

                            var MovmentsCountForm6 = _context.Movment.Where(a => a.FinanceYear == movement.ConfermationDateG.Year && a.NoForm6 != null).Count();
                            MovmentsCountForm6 = MovmentsCountForm6 + 1;
                            movement.NoForm6 = MovmentsCountForm6.ToString();
                            movement.DateForm6 = DateTime.Today;
                            int ToStatusID = 0;
                            if (movement.MovementSupplyTypeId == 2)
                            {
                                ToStatusID = (int)MovementsEnums.MovementsStatus.WaitingTechnicale;
                            }
                            else
                            {
                                //ToStatusID = (int)MovementsEnums.MovementsStatus.TemporaryReceiptAfterExamination;
                                ToStatusID = (int)MovementsEnums.MovementsStatus.PermissionsUser;
                            }

                            movement.MovementStatusId = ToStatusID;

                            MovementLogs MovementLog = new MovementLogs();
                            MovementLog.MovmentID = movement.ID;
                            MovementLog.StatusID = ToStatusID;
                            MovementLog.CreateDate = DateTime.Now;
                            MovementLog.NationalID = User.Identity.GetUserName();
                            _context.Add(MovementLog);

                            await _context.SaveChangesAsync();

                            return Json(new { success = 5 });
                        }
                        else
                        {
                            return Json(new { success = 0 });
                        }
                    }
                    else
                    {
                        return Json(new { success = 3 });
                    }
                }
                else
                {
                    return Json(new { success = 2 });
                }
            }
            catch (Exception e)
            {
                return Json(new { success = 0 });
            }
        }
        public async Task<IActionResult> commitDeny(int id, string resonReject)
        {
            try
            {
                string nid = User.Identity.GetUserName();

                if (await _context.Committee.AnyAsync(e => e.HR_EMP_NO == nid && e.CommitteeResponsibilitieId == 2 && e.IsActive == true && e.CommitteeEmpStateID==1))
                {
                    if (!await _context.ApproveMovementComitPaths.AnyAsync(e => e.NationalIdApproved == nid && e.MovementId == id && e.IsActive == true))
                    {
                        ApproveMovementComitPath entity = new ApproveMovementComitPath()
                        {
                            NationalIdApproved = nid,
                            IsApproves = false,
                            IsActive = true,
                            IsReservation = false,
                            IsPresident = false,
                            ResonReject = resonReject,
                            DecisionDateG = DateTime.UtcNow,
                            DecisionDateH = DateTime.UtcNow.ToString(),
                            CreationDate = DateTime.UtcNow,
                            MovementId = id,
                            ModifiedDate = DateTime.UtcNow
                        };
                        await _context.ApproveMovementComitPaths.AddAsync(entity);
                        var result = await _context.SaveChangesAsync();

                        if ((await _context.ApproveMovementComitPaths.Where(e => e.MovementId == id && e.IsActive == true && e.IsApproves == false).ToListAsync()).Count() > 6)
                        {
                            Movments movement = await _context.Movment.FirstOrDefaultAsync(e => e.ID == id);
                            movement.MovementStatusId = (int)MovementsEnums.MovementsStatus.WaitingCommitteeManegerAccept;

                            MovementLogs MovementLog = new MovementLogs();
                            MovementLog.MovmentID = movement.ID;
                            MovementLog.ResonReject = resonReject;
                            MovementLog.StatusID = (int)MovementsEnums.MovementsStatus.WaitingCommitteeManegerAccept;
                            MovementLog.CreateDate = DateTime.Now;
                            MovementLog.NationalID = User.Identity.GetUserName();
                            _context.Add(MovementLog);

                            await _context.SaveChangesAsync();
                            return Json(new { success = 4 });
                        }

                        return Json(new { success = 1 });
                    }
                    else
                    {
                        return Json(new { success = 0 });
                    }
                }
                else if (await _context.Committee.AnyAsync(e => e.HR_EMP_NO == nid && e.CommitteeResponsibilitieId == 1 && e.IsActive == true))
                {
                    Movments movement = await _context.Movment.FirstOrDefaultAsync(e => e.ID == id);
                    if (movement.MovementStatusId == (int)MovementsEnums.MovementsStatus.WaitingCommitteeManegerAccept && (await _context.ApproveMovementComitPaths.Where(e => e.MovementId == id && e.IsActive == true && e.IsApproves == false).ToListAsync()).Count() == 7)
                    {
                        if (!await _context.ApproveMovementComitPaths.AnyAsync(e => e.NationalIdApproved == nid && e.MovementId == id && e.IsActive == true))
                        {
                            ApproveMovementComitPath entity = new ApproveMovementComitPath()
                            {
                                NationalIdApproved = nid,
                                IsApproves = false,
                                IsActive = true,
                                IsPresident = true,
                                IsReservation = false,
                                ResonReject = resonReject,
                                DecisionDateG = DateTime.UtcNow,
                                DecisionDateH = DateTime.UtcNow.ToString(),
                                CreationDate = DateTime.UtcNow,
                                MovementId = id,
                                ModifiedDate = DateTime.UtcNow
                            };
                            await _context.ApproveMovementComitPaths.AddAsync(entity);
                            var result = await _context.SaveChangesAsync();

                            var MovementsItem = _context.MovementsItem.Include(a => a.Movement).Where(a => a.MovementId == id).ToList();

                            var ApproveMovementComitPath = _context.ApproveMovementComitPaths.Where(a => a.MovementId == id && a.IsActive == true).ToList();

                            foreach (var item5 in ApproveMovementComitPath)
                            {
                                item5.IsActive = false;
                                _context.SaveChanges();
                            }

                            foreach (var item in MovementsItem)
                            {
                                var Custdy = _context.Custdys.Where(a => a.MovementsItemsID == item.ID).ToList();
                                foreach (var item2 in Custdy)
                                {
                                    item2.Active = false;
                                    item2.EndDate = DateTime.Now;
                                    item2.ModifiedDate = DateTime.Now;
                                    item2.ModifiedBy = User.Identity.GetUserName();
                                    _context.SaveChanges();
                                }

                                var SerialNumberToMovementItems = _context.SerialNumberToMovementItem.Where(a => a.MovementsItemsID == item.ID && a.FlagDone == true).ToList();
                                foreach (var item3 in SerialNumberToMovementItems)
                                {
                                    item3.FlagDone = false;
                                    item3.ModifiedDate = DateTime.Now;
                                    item3.ModifiedBy = User.Identity.GetUserName();
                                    _context.SaveChanges();
                                }

                                var Inventory = _context.Inventorys.Where(a => a.MovmentItemId == item.ID).ToList();

                                foreach (var item4 in Inventory)
                                {
                                    _context.Inventorys.Remove(item4);
                                    _context.SaveChanges();
                                }
                            }

                            //movement.MovementStatusId = (int)MovementsEnums.MovementsStatus.RejectedExaminationCommittee;
                            movement.MovementStatusId = (int)MovementsEnums.MovementsStatus.PermissionsUser;

                            movement.ReasonReject = resonReject;

                            MovementLogs MovementLog = new MovementLogs();
                            MovementLog.MovmentID = movement.ID;
                            MovementLog.ResonReject = resonReject;
                            //MovementLog.StatusID = (int)MovementsEnums.MovementsStatus.RejectedExaminationCommittee;
                            MovementLog.StatusID = (int)MovementsEnums.MovementsStatus.PermissionsUser;
                            MovementLog.CreateDate = DateTime.Now;
                            MovementLog.NationalID = User.Identity.GetUserName();
                            _context.Add(MovementLog);

                            await _context.SaveChangesAsync();

                            return Json(new { success = 5 });
                        }
                        else
                        {
                            return Json(new { success = 0 });
                        }
                    }
                    else
                    {
                        return Json(new { success = 3 });
                    }
                }
                else
                {
                    return Json(new { success = 2 });
                }

            }
            catch
            {
                return Json(new { success = 0 });
            }

        }

        public async Task<IActionResult> FormNumber6(int id)
        {
            try
            {
                var data = await _context.Movment.Include(m => m.Warehouse).FirstOrDefaultAsync(a => a.ID == id);
                if (data.MovementStatusId == (int)MovementsEnums.MovementsStatus.ExaminationInspection || data.MovementStatusId == (int)MovementsEnums.MovementsStatus.WaitingCommitteeManegerAccept || data.MovementStatusId == (int)MovementsEnums.MovementsStatus.MngWarehouseInsallation1)
                {
                    ViewBag.Movments = await _context.MovementsItem.Include(a => a.Item).Include(a => a.Item.Mensuration).Where(a => a.MovementId == data.ID).ToListAsync();
                    @ViewBag.MovementID = data.ID;
                    var data2 = _context.WarehouseOfficial.Where(a => a.WarehouseID == data.WarehouseId && a.WarehouseOfficialTypeID == 6).FirstOrDefault();
                    var responsibleNAtionalID = _context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == (int)MovementsEnums.MovementsStatus.MngWarehouseInsallation1).Select(a => a.NationalID).FirstOrDefault();

                    var data3 = _context.HR_Employees.Where(a => a.nationalid == responsibleNAtionalID).FirstOrDefault();

                    foreach (var item in ViewBag.Movments)
                    {
                        item.TaxPrice = item.Price * item.TaxValue / 100;
                        item.TaxPriceAr = StringExtensions.ConvertNumerals(item.TaxPrice.ToString(), CultureInfo.GetCultureInfo("ar-SA"));
                        item.TotalPrice = (item.Price + item.TaxPrice) * Convert.ToDecimal(item.SuppliedQuantity);

                        item.TotalPriceAr = StringExtensions.ConvertNumerals(item.TotalPrice.ToString(), CultureInfo.GetCultureInfo("ar-SA"));
                    }

                    @ViewBag.EmployeeName = data3.name;

                    return View(data);
                }
                else
                {
                    return NotFound();

                }
            }
            catch (Exception e)
            {

            }
            return View(null);
        }

        public async Task<IActionResult> FormNumber6Show(string ConfermationNo, int id)
        {
            try
            {

                var data = await _context.Movment.Include(m => m.Warehouse).FirstOrDefaultAsync(a => a.ID == id);

                data.NoForm6 = StringExtensions.ConvertNumerals(data.NoForm6, CultureInfo.GetCultureInfo("ar-SA"));
                data.ConfermationNo = StringExtensions.ConvertNumerals(data.ConfermationNo, CultureInfo.GetCultureInfo("ar-SA"));
                data.ConfermationDate = StringExtensions.ConvertNumerals(data.ConfermationDateG.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                data.DeliveryDate = StringExtensions.ConvertNumerals(data.DeliveryDateG.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));

                if (id != 0)
                {
                    data = await _context.Movment.Include(m => m.Warehouse).FirstOrDefaultAsync(a => a.ID == id);
                }

                if (data.MovementStatusId == (int)MovementsEnums.MovementsStatus.PermissionsUser || data.MovementStatusId == (int)MovementsEnums.MovementsStatus.TemporaryReceiptAfterExamination || data.MovementStatusId == (int)MovementsEnums.MovementsStatus.RequisitionCncelled || data.MovementStatusId == (int)MovementsEnums.MovementsStatus.RejectedExaminationCommittee || data.MovementStatusId == (int)MovementsEnums.MovementsStatus.SupplyDone || data.MovementStatusId == (int)MovementsEnums.MovementsStatus.Storekeeper || data.MovementStatusId == (int)MovementsEnums.MovementsStatus.WarehouseManager || data.MovementStatusId == (int)MovementsEnums.MovementsStatus.InstllationDone)
                {
                    ViewBag.Movments = await _context.MovementsItem.Include(a => a.Item).Include(a => a.Item.Mensuration).Where(a => a.MovementId == data.ID).ToListAsync();
                    @ViewBag.MovementID = data.ID;

                    foreach (var item in ViewBag.Movments)
                    {
                        item.TaxPrice = item.Price * item.TaxValue / 100;
                        item.TaxPriceAr = StringExtensions.ConvertNumerals(item.TaxPrice.ToString(), CultureInfo.GetCultureInfo("ar-SA"));
                        item.TotalPrice = (item.Price + item.TaxPrice) * Convert.ToDecimal(item.SuppliedQuantity);

                        item.TotalPriceAr = StringExtensions.ConvertNumerals(item.TotalPrice.ToString(), CultureInfo.GetCultureInfo("ar-SA"));
                    }

                    var data2 = _context.WarehouseOfficial.Where(a => a.WarehouseID == data.WarehouseId && a.WarehouseOfficialTypeID == 6).FirstOrDefault();
                    var responsibleNAtionalID = _context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == (int)MovementsEnums.MovementsStatus.MngWarehouseInsallation1).Select(a => a.NationalID).FirstOrDefault();

                    if (responsibleNAtionalID is not null)
                    {
                        var data3 = _context.HR_Employees.Where(a => a.nationalid == responsibleNAtionalID).FirstOrDefault();

                        @ViewBag.EmployeeName = data3.name;
                    }


                    return View(data);
                }
                else
                {
                    return NotFound();
                }

            }
            catch (Exception e)
            {

            }
            return View(null);
        }



        public async Task<IActionResult> FormNumber7Mov(int Id)
        {
            try
            {
                var data = _context.Movment.Where(a => a.ID == Id).FirstOrDefault();
                ViewBag.warehouse = _context.Warehouse.Where(a => a.WarehouseID == data.WarehouseId).FirstOrDefault();
                //ViewBag.MJR_ST = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == _context.Warehouse.Where(a => a.WarehouseID == data.WarehouseID).Select(a => a.HR_MJR_ST_ID).FirstOrDefault());


                data.WarehouseName2 = _context.Warehouse.Where(a => a.WarehouseID == data.WarehouseId2).Select(a => a.WarehouseName).FirstOrDefault();

                ViewBag.RequestDetails = _context.MovementsItem.Include(a => a.Item).Include(a => a.Item.Mensuration).Include(a => a.Item.ItemsType).Where(a => a.MovementId == Id).ToList();


                var data4 = _context.MovementLog.Where(a => a.MovmentID == Id && a.StatusID == 24).FirstOrDefault();
                var MngTechnicale = _context.MovementLog.Where(a => a.MovmentID == Id && a.StatusID == 22).FirstOrDefault();
                //var data2 = _context.WarehouseOfficial.Where(a => a.WarehouseID == data.WarehouseID && a.WarehouseOfficialTypeID == 4).FirstOrDefault();
                var data3 = _context.MovementLog.Where(a => a.MovmentID == Id && a.StatusID == 23).FirstOrDefault();
                //var data4 = _context.RequestMasterLogs.Where(a => a.RequestID == Id && a.StatusIDOld == 9 && a.StatusID == 8).FirstOrDefault();
                //string HR_Emp_id = "0";
                string HR_Emp_id2 = "0";
                string HR_Emp_id3 = "0";


                if (data3 is not null)
                {
                    HR_Emp_id2 = data3.NationalID;
                    ViewBag.HR_Employees2 = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id2).Select(a => a.name).ToList();
                    data.ReceiptDirectMovementDate = StringExtensions.ConvertNumerals(data3.CreateDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                }

                if (data4 is not null)
                {
                    HR_Emp_id3 = data4.NationalID;
                    ViewBag.HR_Employees5 = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id3).Select(a => a.name).ToList();
                    data.InstallationMngDate = StringExtensions.ConvertNumerals(data4.CreateDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                }

                if (MngTechnicale is not null)
                {
                    ViewBag.HR_Employees4 = _context.HR_Employees.Where(a => a.nationalid == MngTechnicale.NationalID).Select(a => a.name).ToList();
                    data.MngTechnicaleDate = StringExtensions.ConvertNumerals(MngTechnicale.CreateDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                }



                ViewBag.HR_Employees3 = _context.HR_Employees.Where(a => a.nationalid == data.InstallationRecipientNationalID).Select(a => a.name).ToList();
                return View(data);
            }
            catch (Exception e)
            {

            }
            return View();
        }

        public async Task<IActionResult> FormNumber3(int id)
        {

            var data = _context.Movment.Include(a => a.Warehouse).FirstOrDefault(a => a.ID == id);
            ViewBag.SerialNoForm3 = _context.FormsNo.Where(v => v.TransactionID == id && v.FormNo == 3 && v.Type == 1 && v.FinanceYear == data.FinanceYear.ToString()).FirstOrDefault();


            ViewBag.MovementsItems = _context.MovementsItem.Include(v => v.Item).Include(v => v.Item.Mensuration2).Where(v => v.MovementId == id).ToList();

            var ReturnRequestDetailsPrice = _context.MovementsItem.Where(v => v.MovementId == id).ToList();



            Decimal TotalPriceForAll = 0;
            foreach (var item in ReturnRequestDetailsPrice)
            {
                item.TotalPrice = item.Price * Convert.ToDecimal(item.SuppliedQuantity);
                TotalPriceForAll = TotalPriceForAll + item.TotalPrice;
            }

            //data.TotalPriceForAll = StringExtensions.ConvertNumerals(TotalPriceForAll.ToString(), CultureInfo.GetCultureInfo("ar-SA"));
            data.TotalPriceForAll = TotalPriceForAll.ToString();
            MovementLogs InstallationMng = new MovementLogs { };
            var InstallationTechnicale = new MovementLogs { };
            if (data.MovementSupplyTypeId == 2)
            {
                //العضو الفني
                InstallationTechnicale = _context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == 25).FirstOrDefault();
                data.InstallationTechnicaleDate = StringExtensions.ConvertNumerals(InstallationTechnicale.CreateDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                //الرئيس المسؤول
                InstallationMng = _context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == 22).FirstOrDefault();
                data.InstallationMngDate = StringExtensions.ConvertNumerals(InstallationMng.CreateDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                //إستلام التركيب المباشر
                var ReceiptDirect = _context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == 3).FirstOrDefault();
                data.ReceiptDirectMovementDate = StringExtensions.ConvertNumerals(ReceiptDirect.CreateDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));

            }
            else
            {
                //العضو الفني
                InstallationTechnicale = _context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == 19).FirstOrDefault();
                data.InstallationTechnicaleDate = StringExtensions.ConvertNumerals(InstallationTechnicale.CreateDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                //الرئيس المسؤول
                InstallationMng = _context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == 22).FirstOrDefault();
                data.InstallationMngDate = StringExtensions.ConvertNumerals(InstallationMng.CreateDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                //إستلام التركيب المباشر
                var ReceiptDirect = _context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == 23).FirstOrDefault();
                data.ReceiptDirectMovementDate = StringExtensions.ConvertNumerals(ReceiptDirect.CreateDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));

            }

            string HR_Emp_id2 = "0";

            if (InstallationMng is not null)
            {
                HR_Emp_id2 = InstallationMng.NationalID;
                ViewBag.HR_Employees2 = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id2).Select(a => a.name).ToList();

                ViewBag.HR_Employees4 = _context.HR_Employees.Where(a => a.nationalid == data.InstallationTechnicaleNationalID).Select(a => a.name).ToList();

                ViewBag.HR_Employees3 = _context.HR_Employees.Where(a => a.nationalid == data.InstallationRecipientNationalID).Select(a => a.name).ToList();
            }
            return View(data);
        }

        public async Task<IActionResult> FormNumber2(string ConfermationNo, int StatusID, int id)
        {
            try
            {
                var data = _context.Movment.Include(a => a.Warehouse).FirstOrDefault(a => a.ID == id && a.MovementStatusId != (int)MovementsEnums.MovementsStatus.WaitingFeaturesSerialNumber && a.MovementStatusId != (int)MovementsEnums.MovementsStatus.WaitingAppointmentConfirmation && a.MovementStatusId != (int)MovementsEnums.MovementsStatus.AwaitingDistribution);
                data.ConfermationNo = StringExtensions.ConvertNumerals(data.ConfermationNo, CultureInfo.GetCultureInfo("ar-SA"));
                data.TenderNo = StringExtensions.ConvertNumerals(data.TenderNo, CultureInfo.GetCultureInfo("ar-SA"));
                data.ConfermationDateH = StringExtensions.ConvertNumerals(data.ConfermationDateH, CultureInfo.GetCultureInfo("ar-SA"));
                data.ConfermationDate = StringExtensions.ConvertNumerals(data.ConfermationDateG.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                data.DeliveryDateH = StringExtensions.ConvertNumerals(data.DeliveryDateH, CultureInfo.GetCultureInfo("ar-SA"));
                data.DeliveryDate = StringExtensions.ConvertNumerals(data.DeliveryDateG.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                data.NoForm1 = StringExtensions.ConvertNumerals(data.NoForm1, CultureInfo.GetCultureInfo("ar-SA"));

                ViewBag.MovementsItem = _context.MovementsItem.Include(a => a.Item).Include(a => a.Item.Mensuration).Where(a => a.MovementId == data.ID).ToList();
                foreach (var item in ViewBag.MovementsItem)
                {
                    item.BarCode = StringExtensions.ConvertNumerals(item.BarCode, CultureInfo.GetCultureInfo("ar-SA"));
                    item.CompanyBarCode = StringExtensions.ConvertNumerals(item.CompanyBarCode, CultureInfo.GetCultureInfo("ar-SA"));

                    item.TaxPrice = item.Price * item.TaxValue / 100;
                    item.TaxPriceAr = StringExtensions.ConvertNumerals(item.TaxPrice.ToString(), CultureInfo.GetCultureInfo("ar-SA"));
                }

                var data3 = _context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == 25).FirstOrDefault();
                var data2 = _context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == 4).FirstOrDefault();

                ViewBag.DateRecive = StringExtensions.ConvertNumerals(data3.CreateDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));

                //if (data.MovementStatusId == 8) -- lutf 2025/03/08
                //{
                data.ReceiptWarehouseKeeperDate = StringExtensions.ConvertNumerals(_context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == (int)MovementsEnums.MovementsStatus.MngWarehouseInsallation1).Select(i => i.CreateDate.ToString("yyyy/MM/dd")).FirstOrDefault(), CultureInfo.GetCultureInfo("ar-SA"));

                data.ReceiptWarehouseManagerDate = StringExtensions.ConvertNumerals(_context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == (int)MovementsEnums.MovementsStatus.TemporaryReceiptAfterExamination).Select(i => i.CreateDate.ToString("yyyy/MM/dd")).FirstOrDefault(), CultureInfo.GetCultureInfo("ar-SA"));
                // }

                if (data2 is not null)
                {
                    ViewBag.HR_Employees = _context.HR_Employees.Where(a => a.nationalid == data2.NationalID).Select(a => a.name).ToList();
                }
                if (data3 is not null)
                {
                    ViewBag.HR_Employees2 = _context.HR_Employees.Where(a => a.nationalid == data3.NationalID).Select(a => a.name).ToList();
                    data.ReceiptWarehouseMamourSahaDate = StringExtensions.ConvertNumerals(_context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == (int)MovementsEnums.MovementsStatus.ExaminationInspection).Select(i => i.CreateDate.ToString("yyyy/MM/dd")).FirstOrDefault(), CultureInfo.GetCultureInfo("ar-SA"));

                }
                //if (data is not null)
                //{
                //    ViewBag.HR_Employees3 = _context.HR_Employees.Where(a => a.nationalid == data.DelegateName).ToList();
                //}
                return View(data);
            }
            catch (Exception e)
            {

            }
            return View();
        }

        public async Task<IActionResult> FormNumber22(int id)
        {
            try
            {
                var data = _context.Movment.Include(a => a.Warehouse).FirstOrDefault(a => a.ID == id);
                data.ConfermationNo = StringExtensions.ConvertNumerals(data.ConfermationNo, CultureInfo.GetCultureInfo("ar-SA"));
                data.TenderNo = StringExtensions.ConvertNumerals(data.TenderNo, CultureInfo.GetCultureInfo("ar-SA"));
                data.ConfermationDate = StringExtensions.ConvertNumerals(data.ConfermationDateG.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                data.DeliveryDateH = StringExtensions.ConvertNumerals(data.DeliveryDateH, CultureInfo.GetCultureInfo("ar-SA"));
                data.DeliveryDate = StringExtensions.ConvertNumerals(data.DeliveryDateG.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                //data.DateForm6 = StringExtensions.ConvertNumerals(data.DateForm6, CultureInfo.GetCultureInfo("ar-SA"));
                data.NoForm6 = StringExtensions.ConvertNumerals(data.NoForm6, CultureInfo.GetCultureInfo("ar-SA"));
                data.NoForm1 = StringExtensions.ConvertNumerals(data.NoForm1, CultureInfo.GetCultureInfo("ar-SA"));
                data.NoForm2 = StringExtensions.ConvertNumerals(data.NoForm2, CultureInfo.GetCultureInfo("ar-SA"));


                data.WarehouseName2 = StringExtensions.ConvertNumerals(_context.Warehouse.Where(a => a.WarehouseID == data.WarehouseId2).Select(i => i.WarehouseName).FirstOrDefault(), CultureInfo.GetCultureInfo("ar-SA"));

                if (data.MovementStatusId == 17)
                {
                    data.ReceiptWarehouseKeeperDate = StringExtensions.ConvertNumerals(_context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == (int)MovementsEnums.MovementsStatus.WarehouseManager).Select(i => i.CreateDate.ToString("yyyy/MM/dd")).FirstOrDefault(), CultureInfo.GetCultureInfo("ar-SA"));
                }
                else if (data.MovementStatusId == 25)
                {
                    data.ReceiptWarehouseKeeperDate = StringExtensions.ConvertNumerals(_context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == (int)MovementsEnums.MovementsStatus.MngWarehouseInsallation1).Select(i => i.CreateDate.ToString("yyyy/MM/dd")).FirstOrDefault(), CultureInfo.GetCultureInfo("ar-SA"));
                }
                else if (data.MovementStatusId == 8)
                {
                    data.ReceiptWarehouseKeeperDate = StringExtensions.ConvertNumerals(_context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == (int)MovementsEnums.MovementsStatus.WarehouseManager).Select(i => i.CreateDate.ToString("yyyy/MM/dd")).FirstOrDefault(), CultureInfo.GetCultureInfo("ar-SA"));

                    data.ReceiptWarehouseManagerDate = StringExtensions.ConvertNumerals(_context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == (int)MovementsEnums.MovementsStatus.SupplyDone).Select(i => i.CreateDate.ToString("yyyy/MM/dd")).FirstOrDefault(), CultureInfo.GetCultureInfo("ar-SA"));
                }

                ViewBag.Movments = _context.MovementsItem.Include(a => a.Item).Include(a => a.Item.Mensuration).Where(a => a.MovementId == data.ID).ToList();

                decimal TotalPriceForAll = 0;
                foreach (var item in ViewBag.Movments)
                {
                    item.TaxPrice = item.Price * item.TaxValue / 100;
                    item.TaxPriceAr = StringExtensions.ConvertNumerals(item.TaxPrice.ToString(), CultureInfo.GetCultureInfo("ar-SA"));
                    item.TotalPrice = (item.Price + item.TaxPrice) * Convert.ToDecimal(item.SuppliedQuantity);

                    item.TotalPriceAr = StringExtensions.ConvertNumerals(item.TotalPrice.ToString(), CultureInfo.GetCultureInfo("ar-SA"));

                    TotalPriceForAll = TotalPriceForAll + item.TotalPrice;
                }

                data.TotalPriceForAll = StringExtensions.ConvertNumerals(TotalPriceForAll.ToString(), CultureInfo.GetCultureInfo("ar-SA"));


                var data2 = _context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == 8).FirstOrDefault();
                var data3 = _context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == 17).FirstOrDefault();
                var data4 = _context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == 25).FirstOrDefault();


                if (data2 is not null)
                {
                    ViewBag.HR_Employees = _context.HR_Employees.Where(a => a.nationalid == data2.NationalID).Select(a => a.name).ToList();
                }
                if (data3 is not null)
                {
                    ViewBag.HR_Employees2 = _context.HR_Employees.Where(a => a.nationalid == data3.NationalID).Select(a => a.name).ToList();
                }

                if (data4 is not null)
                {
                    ViewBag.HR_Employees3 = _context.HR_Employees.Where(a => a.nationalid == data4.NationalID).Select(a => a.name).ToList();
                    data.ReceiptWarehouseMamourSahaDate = StringExtensions.ConvertNumerals(_context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == (int)MovementsEnums.MovementsStatus.ExaminationInspection).Select(i => i.CreateDate.ToString("yyyy/MM/dd")).FirstOrDefault(), CultureInfo.GetCultureInfo("ar-SA"));
                }

                //if (data.CommunicationsOfficerID is not null)
                //{
                //    ViewBag.HR_Employees3 = _context.HR_Employees.Where(a => a.nationalid == data4.NationalID).ToList();
                //}


                foreach (var item in ViewBag.Movments)
                {
                    item.BarCode = StringExtensions.ConvertNumerals(item.BarCode, CultureInfo.GetCultureInfo("ar-SA"));
                    item.CompanyBarCode = StringExtensions.ConvertNumerals(item.CompanyBarCode, CultureInfo.GetCultureInfo("ar-SA"));
                }
                return View(data);
            }
            catch (Exception e)
            {
                var s = e;
            }
            return View();
        }

        public IActionResult MoveRequestAllocationItems()
        {
            int Page = 1;

            ViewData["ItemId"] = new SelectList(_context.Item.Where(a => a.IsActive == true), "ItemID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup.Where(a => a.IsActive == true), "Id", "ItemsGroupName");
            ViewData["RegionID"] = new SelectList(_context.Region, "Id", "Name");
            ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseNatureID == 2), "WarehouseID", "WarehouseName");
            ViewData["DriversId"] = new SelectList(_context.Driver, "ID", "FullName");
            ViewBag.ID = new SelectList(_context.Supplier, "ID", "Name");
            ViewBag.Page = Page;
            return View();
        }

        public JsonResult GetWarehouse(int Id)
        {
            if (Id == 0)
                return Json(false);

            var ranks = _context.Warehouse.Where(y => y.Stp_ST_ID == Id).Select(c => new
            {
                ID = c.WarehouseID,
                Text = c.WarehouseName
            });


            return Json(ranks);
        }

        public IActionResult MyMovements()
        {
            int Page = 1;


            ViewBag.WarehouseId = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName");
            ViewData["SupplyDepartmentId"] = new SelectList(_context.SupplyDepartments, "ID", "Name");
            ViewBag.Page = Page;
            return View();
        }

        public IActionResult MovementSupply()
        {
            int Page = 1;


            ViewBag.WarehouseId = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName");
            ViewData["SupplyDepartmentId"] = new SelectList(_context.SupplyDepartments, "ID", "Name");
            ViewBag.ID = new SelectList(_context.Supplier, "ID", "Name");
            ViewBag.Page = Page;
            return View();
        }

        public async Task<IActionResult> CreateNewbatches(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movments = await _context.Movment.FindAsync(id);
            if (movments == null)
            {
                return NotFound();
            }
            movments.ConfermationDate = movments.ConfermationDateG.ToString("yyyy/MM/dd");
            movments.DeliveryDate = movments.DeliveryDateG.ToString("yyyy/MM/dd");
            ViewData["MovementStatusId"] = new SelectList(_context.MovementStatus, "ID", "Name", movments.MovementStatusId);
            ViewData["MovementTypeId"] = new SelectList(_context.MovementType, "ID", "Name", movments.MovementTypeId);
            ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseNatureID == 3), "WarehouseID", "WarehouseName", movments.WarehouseId);
            ViewData["SupplyDepartmentId"] = new SelectList(_context.SupplyDepartments, "ID", "Name");
            ViewData["ItemDescriptionId"] = new SelectList(_context.ItemDescriptions, "ID", "Description");
            ViewData["ItemId"] = new SelectList(_context.Item.Where(a => a.IsActive == true), "ItemID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup.Where(a => a.IsActive == true), "Id", "ItemsGroupName");

            return View(movments);
        }

        public async Task<IActionResult> CreateNewbatchesItems(int id)
        {
            var data = await _context.MovementsItem.Include(t => t.Movement).Where(x => x.MovementId == id && x.Quantity != x.QuantitybatchesTotal).Include(t => t.Item).ToListAsync();
            return View(data);
        }

        public JsonResult GetMovementsItemByID(int id)
        {
            var data = _context.MovementsItem.Include(t => t.Movement).Include(a => a.Item).Include(a => a.Item.Mensuration).Where(x => x.ID == id).Include(t => t.Item).FirstOrDefault();

            var s = _context.MovementsItem.Include(a => a.Movement).Where(a => a.Movement.ID == data.Movement.ID && a.BarCode == data.BarCode && a.Item == data.Item).Sum(i => i.SuppliedQuantity);

            data.QuantityAllApproved = s;

            return Json(data);
        }


        public async Task<IActionResult> AddNewbatches(int id, string deliveryDateH, string deliveryDate, string communicationsOfficerID, string delegateName, string delegateMobail, string delegateIDNumber, string delegateEmail, string delegateNo)
        {
            Movments Movement = new Movments();
            var movment = _context.Movment.Where(a => a.ID == id).FirstOrDefault();


            Movement.DeliveryDateG = Convert.ToDateTime(AppHelper.GetGregorianDateString(deliveryDateH));
            Movement.DeliveryDateH = deliveryDateH;
            Movement.ConfermationDateG = Convert.ToDateTime(AppHelper.GetGregorianDateString(movment.ConfermationDateH));
            Movement.ConfermationDateH = movment.ConfermationDateH;
            Movement.CreationDate = DateTime.Now;
            Movement.CreatedBy = User.Identity.GetUserName();
            Movement.MovementStatusId = (int)MovementsEnums.MovementsStatus.WaitingFeatureSerialNumber;
            Movement.MovementTypeId = 1;
            Movement.FinanceYear = Movement.ConfermationDateG.Year;

            Movement.MovementTypeId = 1;
            Movement.MovementStatusId = (int)MovementsEnums.MovementsStatus.WaitingFeatureSerialNumber;
            Movement.ConfermationNo = movment.ConfermationNo;
            Movement.TenderNo = movment.TenderNo;
            Movement.TendersName = movment.TendersName;
            Movement.IsVehicles = movment.IsVehicles;
            Movement.MovementSupplyTypeId = movment.MovementSupplyTypeId;
            Movement.SupplyDepartmentId = movment.SupplyDepartmentId;
            Movement.DelegateName = delegateName;
            Movement.DelegateMobail = delegateMobail;
            Movement.DelegateIDNumber = delegateIDNumber;
            Movement.DelegateEmail = delegateEmail;
            Movement.DelegateNo = delegateNo;
            Movement.CommunicationsOfficerID = communicationsOfficerID;
            Movement.WarehouseId = movment.WarehouseId;
            Movement.Duration = movment.Duration;
            Movement.SupplierName = movment.SupplierName;
            Movement.IsDistributed = false;
            Movement.Isbatches = false;

            _context.Add(Movement);
            await _context.SaveChangesAsync();


            MovementLogs MovementLog = new MovementLogs();
            MovementLog.MovmentID = Movement.ID;
            MovementLog.StatusID = 16;
            MovementLog.CreateDate = DateTime.Now;
            MovementLog.NationalID = User.Identity.GetUserName();
            _context.Add(MovementLog);
            await _context.SaveChangesAsync();



            var MovementsItemsBYID = _context.MovementsItem.Where(a => a.MovementId == id && a.Quantity != a.QuantitybatchesTotal).ToList();

            foreach (var item in MovementsItemsBYID)
            {

                MovementsItems MovementsItem = new MovementsItems();
                MovementsItem.HaveReleaseAndExpiryDate = item.HaveReleaseAndExpiryDate;
                MovementsItem.ReleaseDateG = item.ReleaseDateG;
                MovementsItem.ExpiryDateG = item.ExpiryDateG;
                MovementsItem.HaveWarrantDate = item.HaveWarrantDate;
                MovementsItem.WarrantyDateG = item.WarrantyDateG;
                MovementsItem.IsSerialNumber = item.IsSerialNumber;
                MovementsItem.Description = item.Description;
                if (item.IsVehicles == false)
                {
                    MovementsItem.AttributeIds = item.AttributeIds;
                    MovementsItem.AttributeNames = item.AttributeNames;
                }
                MovementsItem.IsVehicles = item.IsVehicles;
                MovementsItem.BarCode = item.BarCode;
                MovementsItem.ItemId = item.ItemId;
                MovementsItem.WarrantyName = item.WarrantyName;
                MovementsItem.QuantityforMovementUnit = item.QuantityforMovementUnit;
                MovementsItem.Quantity = item.Quantity;
                MovementsItem.SuppliedQuantity = item.Quantitybatches;
                MovementsItem.Price = item.Price;
                MovementsItem.Note = item.Note;
                MovementsItem.MensurationMovementID = item.MensurationMovementID;
                MovementsItem.MensurationRequestsID = item.MensurationRequestsID;
                MovementsItem.MovementId = Movement.ID;
                MovementsItem.CreationDate = DateTime.Now;
                MovementsItem.CreatedBy = User.Identity.GetUserName();
                MovementsItem.SuppliedQuantity = item.Quantitybatches;
                MovementsItem.Isbatches = true;

                item.Quantitybatches = 0;
                try
                {
                    _context.Add(MovementsItem);
                    await _context.SaveChangesAsync();
                }
                catch (Exception e)
                {
                    var s = e;
                }


                var movementItemsAttribute = _context.MovementItemsAttribute.Where(a => a.MovementsItemId == item.ID).ToList();

                foreach (var item2 in movementItemsAttribute)
                {
                    MovementItemsAttributes MovementItemsAttribute = new MovementItemsAttributes();
                    MovementItemsAttribute.MovementsItemId = MovementsItem.ID;
                    MovementItemsAttribute.AttributesValueId = item2.AttributesValueId;
                    MovementItemsAttribute.CreationDate = DateTime.Now;
                    MovementItemsAttribute.CreatedBy = User.Identity.GetUserName();
                    _context.Add(MovementItemsAttribute);
                    await _context.SaveChangesAsync();

                }
            }

            var success = 1;
            return Json(new { success });
        }

        public JsonResult ActionAddQuantity(int id, long quant)
        {
            var success = 1;
            var MovementsItems = _context.MovementsItem.Where(a => a.ID == id).FirstOrDefault();


            var MovementsItems2 = _context.MovementsItem.Where(a => a.MovementId == MovementsItems.MovementId && a.ItemId == MovementsItems.ItemId && a.BarCode == MovementsItems.BarCode).ToList();


            var Movements = _context.Movment.Where(a => a.ID == MovementsItems.MovementId).FirstOrDefault();
            var MovementsCount = _context.Movment.Where(a => a.ConfermationNo == Movements.ConfermationNo && a.WarehouseId == Movements.WarehouseId && a.MovementStatusId != (int)MovementsEnums.MovementsStatus.SupplyDone && a.MovementStatusId != (int)MovementsEnums.MovementsStatus.RequisitionCncelled).Count();


            if (MovementsCount > 0)
            {
                success = 3;
            }
            else
            {
                long TotalQuant = quant;
                foreach (var item in MovementsItems2)
                {
                    TotalQuant = item.QuantitybatchesTotal + TotalQuant;
                }

                if (MovementsItems.Quantity < TotalQuant)
                {
                    success = 2;
                    return Json(new { success });
                }
                MovementsItems.Quantitybatches = quant;
                _context.SaveChanges();
            }
            return Json(new { success });
        }

        public JsonResult CheckAddQuantity(int id)
        {
            var MovementsItems = _context.MovementsItem.Where(a => a.MovementId == id).ToList();


            var Movements = _context.Movment.Where(a => a.ID == id).FirstOrDefault();
            var MovementsCount = _context.Movment.Where(a => a.ConfermationNo == Movements.ConfermationNo && a.WarehouseId == Movements.WarehouseId && a.MovementStatusId != (int)MovementsEnums.MovementsStatus.SupplyDone && a.MovementStatusId != (int)MovementsEnums.MovementsStatus.RequisitionCncelled).Count();

            var success = 1;

            if (MovementsCount > 0)
            {
                success = 3;
            }
            else
            {
                foreach (var item in MovementsItems)
                {
                    if (item.QuantitybatchesTotal != item.Quantity && item.Quantitybatches < 1)
                    {
                        success = 2;
                    }
                }
            }
            return Json(new { success });
        }

        public async Task<IActionResult> StocksMovmentsSupplyList(int Pages, int Takes, int searchText, string searchval)
        {

            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.Movment.Where(x => x.Isbatches == true && x.MovementStatusId == (int)MovementsEnums.MovementsStatus.SupplyDone).Include(t => t.Warehouse).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(x => x.ConfermationNo.Contains(searchval.Trim())).Count();
                var data = await _context.Movment.Where(x => x.Isbatches == true && x.MovementStatusId == (int)MovementsEnums.MovementsStatus.SupplyDone).Include(t => t.Warehouse).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(x => x.ConfermationNo.Contains(searchval.Trim())).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();

                return View(data);
            }
            else
            {


                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);
                total = _context.Movment.Where(x => x.Isbatches == true && x.MovementStatusId == (int)MovementsEnums.MovementsStatus.SupplyDone).Include(t => t.Warehouse).Include(t => t.MovementType).Include(t => t.MovementStatus).Count();
                var data = await _context.Movment.Where(x => x.Isbatches == true && x.MovementStatusId == (int)MovementsEnums.MovementsStatus.SupplyDone).Include(t => t.Warehouse).Include(t => t.MovementType).Include(t => t.MovementStatus).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();

                return View(data);
            }
        }


        public IActionResult MovementsRejected()
        {
            int Page = 1;

            ViewData["ItemId"] = new SelectList(_context.Item.Where(a => a.IsActive == true), "ItemID", "Name");
            ViewData["ItemDescriptionId"] = new SelectList(_context.ItemDescriptions, "ID", "Description");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup.Where(a => a.IsActive == true), "Id", "ItemsGroupName");
            ViewData["MovementStatusId"] = new SelectList(_context.MovementStatus, "ID", "Name");
            ViewData["MovementTypeId"] = new SelectList(_context.MovementType, "ID", "Name");
            ViewData["SupplierId"] = new SelectList(_context.Supplier, "ID", "Name");
            ViewData["MovementStatusId1"] = new SelectList(_context.MovementStatus, "ID", "Name");
            ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseNatureID == 3), "WarehouseID", "WarehouseName");
            //ViewBag.WarehouseId = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName");
            //ViewBag.ID = new SelectList(_context.Supplier, "ID", "Name");
            ViewBag.Page = Page;
            return View();
        }

        public async Task<IActionResult> btnadditems(int id)
        {
            var data = await _context.MovementsItem.Include(t => t.Movement).Where(x => x.MovementId == id).Include(t => t.Item).ToListAsync();
            return View(data);
        }

        public JsonResult GetEmployeeInfo(string ID)
        {
            var Data = _context.HR_Employees.Where(a => a.nationalid == ID);

            return Json(Data);
        }

        public JsonResult CheckConfermationNo(string ConfermationNo, long warehouseId)
        {
            var Data = _context.Movment.Where(a => a.ConfermationNo == ConfermationNo && a.WarehouseId == warehouseId && a.MovementStatusId != 15);

            return Json(Data);
        }

        public JsonResult CheckConfermationNoOnEdit(string ConfermationNo, long warehouseId)
        {
            var Data = _context.Movment.Where(a => a.ConfermationNo == ConfermationNo && a.WarehouseId == warehouseId).Count();
            if (Data > 1)
            {
                return Json(new { success = 2 });
            }
            else
            {
                return Json(new { success = 1 });
            }

        }

        public async Task<IActionResult> SHAMELSendForm1(int id)
        {
            var Movement = _context.Movment.Where(a => a.ID == id).FirstOrDefault();

            Movement.DeliveryDateH = StringExtensions.ConvertNumerals(Movement.DeliveryDateH, CultureInfo.GetCultureInfo("ar-SA"));
            Movement.DeliveryDate = StringExtensions.ConvertNumerals(Movement.DeliveryDateG.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));

            string ApprovalReceiverName = "";
            var Receiver = _context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == 4).FirstOrDefault();
            if (Receiver is not null)
            {
                ApprovalReceiverName = _context.HR_Employees.Where(a => a.nationalid == Receiver.NationalID).Select(a => a.name).FirstOrDefault();
            }

            string ManegerName = "";
            var Maneger = _context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == 8).FirstOrDefault();
            if (Receiver is not null)
            {
                ManegerName = _context.HR_Employees.Where(a => a.nationalid == Maneger.NationalID).Select(a => a.name).FirstOrDefault();
            }

            //var MovementsItems = _context.MovementsItem.Include(a => a.Mensuration).Include(a => a.Item).Where(a => a.MovementId == id).ToList();
            var MovementsItems = _context.MovementsItem.Include(a => a.Item).Where(a => a.MovementId == id).ToList();
            int HR_MJR_ST_ID = _context.Warehouse.Where(a => a.WarehouseID == Movement.WarehouseId).Select(a => a.HR_MJR_ST_ID).FirstOrDefault();
            var HR_MJR_ST_Name = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == HR_MJR_ST_ID).Select(a => a.Sec_unt_Nm).FirstOrDefault();

            SHAMELFetchData SHAMELFetchData = new(new() { UserName = "e.3411.1", Password = "a123456*" });


            var SHAMELWarehouses = SHAMELFetchData.GetForm1();


            var Stat = false;
            foreach (var Items in MovementsItems)
            {
                Stat = SHAMELFetchData.SendForm1(new()
                {
                    Document = "اشعار استلام مؤقت لأصناف تحت الفحص",
                    DocumentDate = "1/1/2004",
                    DocumentNumber = "نموذج رقم 1",
                    Entity = HR_MJR_ST_Name,
                    ItemId = Convert.ToInt32(Items.ItemId),
                    ItemName = Items.Item.Name,
                    MainDocumentNumber = Movement.NoForm1,
                    Note = Items.Note,
                    Price = Items.Price,
                    Quantity = Convert.ToInt32(Items.SuppliedQuantity),
                    ReceivedDate = "1/1/2004",
                    Recordkey = Items.ID,
                    Source = Movement.SupplierName,
                    //UnitId = Items.Mensuration.SHAMELUnitID
                    UnitId = 1,
                    WarehouseId = Convert.ToInt32(Movement.WarehouseId),
                    ApprovalDeliveryManName = Movement.DelegateName,
                    ApprovalDeliveryManSignature = Movement.DeliveryDate,
                    ApprovalDeliveryManDateAction = "1/1/2004"/* Receiver.CreateDate.ToString("yyyy/mm/dd")*/,
                    ApprovalReceiverName = ApprovalReceiverName,
                    ApprovalReceiverSignature = Receiver.CreateDate.ToString("yyyy/mm/dd"),
                    ApprovalReceiverDateAction = "1/1/2004",
                    ApprovalManagerName = ManegerName,
                    ApprovalManagerSignature = Maneger.CreateDate.ToString("yyyy/mm/dd"),
                    ApprovalManagerDateAction = "1/1/2004",
                }); ;
            }

            if (Stat == true)
            {
                return Json(new { success = 1 });
            }
            else
            {
                return Json(new { success = 2 });
            }
        }


        public async Task<IActionResult> SHAMELSendForm2(int id)
        {
            var Movement = _context.Movment.Where(a => a.ID == id).FirstOrDefault();

            Movement.DeliveryDateH = StringExtensions.ConvertNumerals(Movement.DeliveryDateH, CultureInfo.GetCultureInfo("ar-SA"));
            Movement.DeliveryDate = StringExtensions.ConvertNumerals(Movement.DeliveryDateG.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));

            Movement.ConfermationDate = StringExtensions.ConvertNumerals(Movement.ConfermationDateG.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
            string ApprovalReceiverName = "";
            var Receiver = _context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == 4).FirstOrDefault();
            if (Receiver is not null)
            {
                ApprovalReceiverName = _context.HR_Employees.Where(a => a.nationalid == Receiver.NationalID).Select(a => a.name).FirstOrDefault();
            }

            string ManegerName = "";
            var Maneger = _context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == 8).FirstOrDefault();
            if (Maneger is not null)
            {
                ManegerName = _context.HR_Employees.Where(a => a.nationalid == Maneger.NationalID).Select(a => a.name).FirstOrDefault();
            }

            //var MovementsItems = _context.MovementsItem.Include(a => a.Mensuration).Include(a => a.Item).Where(a => a.MovementId == id).ToList();
            var MovementsItems = _context.MovementsItem.Include(a => a.Item).Where(a => a.MovementId == id).ToList();
            int HR_MJR_ST_ID = _context.Warehouse.Where(a => a.WarehouseID == Movement.WarehouseId).Select(a => a.HR_MJR_ST_ID).FirstOrDefault();
            var HR_MJR_ST_Name = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == HR_MJR_ST_ID).Select(a => a.Sec_unt_Nm).FirstOrDefault();

            decimal TotalPriceForAll = 0;
            decimal TotalQuantity = 0;

            foreach (var item in MovementsItems)
            {
                item.TotalPrice = item.Price * Convert.ToDecimal(item.SuppliedQuantity);

                TotalQuantity = TotalQuantity + item.SuppliedQuantity;
                TotalPriceForAll = TotalPriceForAll + item.TotalPrice;
            }

            SHAMELFetchData SHAMELFetchData = new(new() { UserName = "e.3411.1", Password = "a123456*" });

            var Stat = false;
            foreach (var Items in MovementsItems)
            {
                Stat = SHAMELFetchData.SendForm2(new()
                {
                    MainDocumentNumber = Movement.NoForm2,
                    PurchaseOrderDate = /*"1/1/2004",*/ Movement.ConfermationDateG.ToString("M/d/yyyy"),
                    PurchaseOrderId = Movement.ConfermationNo,
                    ReceiveNoticeId = Movement.NoForm1,
                    ReceivingDate = /*"1/1/2004",*/Movement.DateForm1.ToString("M/d/yyyy"),
                    ReviewDate =  /*"/*1/1/2004",*/ Movement.DateForm6.ToString("M/d/yyyy"),
                    ReviewId = Movement.NoForm6,
                    ShipDate = "1/1/2004",
                    ShipId = "0",
                    TotalAmount = TotalPriceForAll,
                    Year = Movement.FinanceYear.ToString(),

                    Entity = HR_MJR_ST_Name,
                    EntityCode = HR_MJR_ST_Name,
                    ItemId = Convert.ToInt32(Items.ItemId),
                    ItemName = Items.Item.Name,
                    Note = Items.Note,
                    UnitPrice = Items.Price,
                    Quantity = Convert.ToInt32(Items.SuppliedQuantity),
                    ReceiveNoticeDate = "1/1/2004",
                    Recordkey = Items.ID,
                    Supplier = Movement.SupplierName,
                    //UnitId = Items.Mensuration.SHAMELUnitID,
                    UnitId = 1,
                    WarehouseId = Convert.ToInt32(Movement.WarehouseId),
                    ApprovalDeliveryManName = Movement.DelegateName,
                    ApprovalDeliveryManSignature = Movement.DeliveryDate,
                    ApprovalDeliveryManDateAction = Receiver.CreateDate.ToString("M/d/yyyy"),
                    ApprovalReceiverName = ApprovalReceiverName,
                    ApprovalReceiverSignature = Receiver.CreateDate.ToString("M/d/yyyy"),
                    ApprovalReceiverDateAction = "1/1/2004",
                    ApprovalManagerName = ManegerName,
                    ApprovalManagerSignature = Maneger.CreateDate.ToString("yyyy/mm/dd"),
                    ApprovalManagerDateAction = Maneger.CreateDate.ToString("M/d/yyyy"),
                });
            }

            if (Stat == true)
            {
                return Json(new { success = 1 });
            }
            else
            {
                return Json(new { success = 2 });
            }
        }


        public async Task<IActionResult> SHAMELSendForm6(int id)
        {
            var Movement = _context.Movment.Include(a => a.Warehouse).Where(a => a.ID == id).FirstOrDefault();

            Movement.DeliveryDateH = StringExtensions.ConvertNumerals(Movement.DeliveryDateH, CultureInfo.GetCultureInfo("ar-SA"));
            Movement.DeliveryDate = StringExtensions.ConvertNumerals(Movement.DeliveryDateG.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));

            Movement.ConfermationDate = StringExtensions.ConvertNumerals(Movement.ConfermationDateG.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
            string ApprovalReceiverName = "";
            var Receiver = _context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == 4).FirstOrDefault();
            if (Receiver is not null)
            {
                ApprovalReceiverName = _context.HR_Employees.Where(a => a.nationalid == Receiver.NationalID).Select(a => a.name).FirstOrDefault();
            }

            string ManegerName = "";
            var Maneger = _context.MovementLog.Where(a => a.MovmentID == id && a.StatusID == 8).FirstOrDefault();
            if (Maneger is not null)
            {
                ManegerName = _context.HR_Employees.Where(a => a.nationalid == Maneger.NationalID).Select(a => a.name).FirstOrDefault();
            }

            //var MovementsItems = _context.MovementsItem.Include(a => a.Mensuration).Include(a => a.Item).Where(a => a.MovementId == id).ToList();
            var MovementsItems = _context.MovementsItem.Include(a => a.Item).Where(a => a.MovementId == id).ToList();
            int HR_MJR_ST_ID = _context.Warehouse.Where(a => a.WarehouseID == Movement.WarehouseId).Select(a => a.HR_MJR_ST_ID).FirstOrDefault();
            var HR_MJR_ST_Name = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == HR_MJR_ST_ID).Select(a => a.Sec_unt_Nm).FirstOrDefault();

            decimal TotalPriceForAll = 0;
            decimal TotalQuantity = 0;
            foreach (var item in MovementsItems)
            {
                item.TotalPrice = item.Price * Convert.ToDecimal(item.SuppliedQuantity);

                TotalQuantity = TotalQuantity + item.SuppliedQuantity;
                TotalPriceForAll = TotalPriceForAll + item.TotalPrice;
            }


            var ApprovalChief = _context.ApproveMovementComitPaths.Where(e => e.MovementId == id && e.IsPresident == true && e.IsActive == true && e.IsApproves == true).FirstOrDefault();

            var ApprovalchiefName = _context.HR_Employees.Where(a => a.nationalid == ApprovalChief.NationalIdApproved).Select(a => a.name).FirstOrDefault();
            var approveMovementComitPaths = _context.ApproveMovementComitPaths.Where(e => e.MovementId == id && e.IsPresident == false && e.IsActive == true && e.IsApproves == true).ToList();

            var ApprovalcommitteeName1 = "";
            var ApprovalcommitteeSignature1 = "";
            var ApprovalcommitteeName2 = "";
            var ApprovalcommitteeSignature2 = "";
            var ApprovalcommitteeName3 = "";
            var ApprovalcommitteeSignature3 = "";
            var CountPath = 0;
            foreach (var item in approveMovementComitPaths)
            {
                CountPath = CountPath + 1;
                if (CountPath == 1)
                {
                    ApprovalcommitteeName1 = _context.HR_Employees.Where(a => a.nationalid == item.NationalIdApproved).Select(a => a.name).FirstOrDefault();
                    ApprovalcommitteeSignature1 = item.CreationDate.ToString("M/d/yyyy");
                }
                else if (CountPath == 2)
                {
                    ApprovalcommitteeName2 = _context.HR_Employees.Where(a => a.nationalid == item.NationalIdApproved).Select(a => a.name).FirstOrDefault();
                    ApprovalcommitteeSignature2 = item.CreationDate.ToString("M/d/yyyy");
                }
                else if (CountPath == 3)
                {
                    ApprovalcommitteeName3 = _context.HR_Employees.Where(a => a.nationalid == item.NationalIdApproved).Select(a => a.name).FirstOrDefault();
                    ApprovalcommitteeSignature3 = item.CreationDate.ToString("M/d/yyyy");
                    break;
                }
            }

            SHAMELFetchData SHAMELFetchData = new(new() { UserName = "e.3411.1", Password = "a123456*" });

            var Stat = false;
            foreach (var Items in MovementsItems)
            {
                Stat = SHAMELFetchData.SendForm6(new()
                {
                    DepartmentName = Movement.Warehouse.WarehouseName,
                    DocumentDate = Movement.DateForm6.ToString("M/d/yyyy"),
                    Entity = HR_MJR_ST_Name,
                    ItemName = Items.Item.Name,
                    ItemTypeManufacturedDate = Items.ReleaseDateG.ToString("yyyy/mm/dd"),
                    MainDocumentNumber = Movement.NoForm6,
                    Note = Items.Note,
                    PremisesNumber = "",
                    Qty = Convert.ToInt16(Items.SuppliedQuantity),
                    Recordkey = Items.ID,
                    Sector = "",
                    SerialNumber = Items.BarCode,
                    TotalAmount = TotalPriceForAll,
                    //UnitId = Items.Mensuration.SHAMELUnitID,
                    UnitId = 1,
                    UnitPrice = Items.Price,
                    ApprovalDocumentType = Movement.ConfermationNo,
                    ApprovalNumber = Movement.ConfermationNo,
                    ApprovalSource = Movement.SupplierName,
                    ApprovalReceiveDate = Movement.DeliveryDateG.ToString("M/d/yyyy"),
                    ApprovalDestination = Movement.Warehouse.WarehouseName,
                    ApprovalStatus = "جديد",
                    ApprovalCommitteeName1 = ApprovalcommitteeName1,
                    ApprovalCommitteeSignature1 = ApprovalcommitteeSignature1,
                    ApprovalCommitteeName2 = ApprovalcommitteeName2,
                    ApprovalCommitteeSignature2 = ApprovalcommitteeSignature2,
                    ApprovalCommitteeName3 = ApprovalcommitteeName3,
                    ApprovalCommitteeSignature3 = ApprovalcommitteeSignature3,
                    ApprovalWardenName = ApprovalReceiverName,
                    ApprovalWardenSignature = Receiver.CreateDate.ToString("M/d/yyyy"),
                    ApprovalChiefName = ApprovalchiefName,
                    ApprovalChiefSignature = ApprovalChief.CreationDate.ToString("M/d/yyyy"),
                });
            }

            if (Stat == true)
            {
                return Json(new { success = 1 });
            }
            else
            {
                return Json(new { success = 2 });
            }
        }

        public JsonResult SendMovement(int movmentID)
        {
            var Movments = _context.Movment.Where(a => a.ID == movmentID).FirstOrDefault();
            var MovementsItems = _context.MovementsItem.Where(a => a.MovementId == movmentID).Count();
            var MovementsItems2 = _context.MovementsItem.Where(a => a.MovementId == movmentID && a.IsSerialNumber == true).Count();

            if (MovementsItems > 0)
            {

                Movments.ReasonReject = "";
                MovementLogs MovementLog = new MovementLogs();
                MovementLog.MovmentID = Movments.ID;
                if (MovementsItems2 > 0)
                {
                    MovementLog.StatusID = (int)MovementsEnums.MovementsStatus.WaitingFeatureSerialNumber;
                    Movments.MovementStatusId = (int)MovementsEnums.MovementsStatus.WaitingFeatureSerialNumber;
                }
                else
                {
                    MovementLog.StatusID = (int)MovementsEnums.MovementsStatus.AwaitingDistribution;
                    Movments.MovementStatusId = (int)MovementsEnums.MovementsStatus.AwaitingDistribution;
                }

                MovementLog.CreateDate = DateTime.Now;
                MovementLog.NationalID = User.Identity.GetUserName();
                _context.Add(MovementLog);
                _context.SaveChangesAsync();


                if (MovementsItems2 > 0)
                {
                    return Json(new { success = 3 });
                }
                else
                {
                    return Json(new { success = 1 });
                }
            }
            else
            {
                return Json(new { success = 2 });
            }
        }

        public JsonResult CancelMovement(int movmentID)
        {
            var Movments = _context.Movment.Where(a => a.ID == movmentID).FirstOrDefault();

            Movments.MovementStatusId = (int)MovementsEnums.MovementsStatus.RequisitionCncelled;
            MovementLogs MovementLog = new MovementLogs();
            MovementLog.MovmentID = Movments.ID;
            MovementLog.StatusID = (int)MovementsEnums.MovementsStatus.RequisitionCncelled;
            MovementLog.CreateDate = DateTime.Now;
            MovementLog.NationalID = User.Identity.GetUserName();
            _context.Add(MovementLog);
            _context.SaveChangesAsync();
            return Json(new { success = 1 });
        }

        public JsonResult DeleteItemMovement(int movmentItemsID)
        {

            var movementsItems = _context.MovementsItem.Where(x => x.ID == movmentItemsID).FirstOrDefault();
            _context.MovementsItem.Remove(movementsItems);
            var inventory = _context.Inventorys.Where(x => x.MovmentItemId == movmentItemsID).FirstOrDefault();
            _context.Inventorys.Remove(inventory);
            var Custdy = _context.Custdys.Where(x => x.TransactionID == movementsItems.MovementId && x.BarCode == movementsItems.BarCode && x.ItemID == movementsItems.ItemId && x.AttributeIds == movementsItems.AttributeIds).ToList();

            foreach (var item in Custdy)
            {
                _context.Custdys.Remove(item);
            }

            var MovementAllocationItems = _context.MovementAllocationItem.Where(x => x.MovementItemsId == movmentItemsID).ToList();

            foreach (var item2 in MovementAllocationItems)
            {
                _context.MovementAllocationItem.Remove(item2);
            }

            _context.SaveChangesAsync();

            return Json(new { success = 1 });
        }

        public JsonResult InsertItems(int ID, string barcode, long ItemId, long Desc, long Qty, long SuppQuantity, long Price, string Note)
        {
            MovementsItems movementsItems = new MovementsItems();

            movementsItems.MovementId = ID;
            movementsItems.BarCode = barcode;
            movementsItems.CompanyBarCode = "0";
            movementsItems.ItemId = ItemId;
            movementsItems.Quantity = Qty;
            movementsItems.SuppliedQuantity = SuppQuantity;
            movementsItems.Price = Price;
            movementsItems.Note = Note;

            _context.Add(movementsItems);
            _context.SaveChangesAsync();

            //return RedirectToAction(nameof(Edit));
            var Data = _context.MovementsItem.Where(a => a.MovementId == ID);
            return Json(Data);
        }
        public async Task<IActionResult> ItemDetailsList(int id)
        {
            var data = await _context.MovementsItem.Include(t => t.Movement).Where(x => x.MovementId == id).Include(t => t.Item).ToListAsync();
            return View(data);
        }

        public async Task<IActionResult> MovementsRejectedItemList(int id)
        {
            var data = await _context.MovementsItem.Include(t => t.Movement).Where(x => x.MovementId == id).Include(t => t.Item).ToListAsync();
            return View(data);
        }

        public IActionResult MovementsRejectListNew(string confermationNo)
        {
            var data = _context.Movment.Where(a => a.MovementStatusId == (int)MovementsEnums.MovementsStatus.RejectedProvisionalReceipt || a.MovementStatusId == (int)MovementsEnums.MovementsStatus.RejectedProvisionalReceiptAfterExamination || a.MovementStatusId == (int)MovementsEnums.MovementsStatus.RejectedReceiptWarehouse || a.MovementStatusId == (int)MovementsEnums.MovementsStatus.RequisitionCncelled);
            if (confermationNo == "" || confermationNo == "0")
            {
                data = _context.Movment.Where(a => a.ConfermationNo.Contains(confermationNo) && (a.MovementStatusId == (int)MovementsEnums.MovementsStatus.RejectedProvisionalReceipt || a.MovementStatusId == (int)MovementsEnums.MovementsStatus.RejectedProvisionalReceiptAfterExamination || a.MovementStatusId == (int)MovementsEnums.MovementsStatus.RejectedReceiptWarehouse || a.MovementStatusId == (int)MovementsEnums.MovementsStatus.RequisitionCncelled));
            }
            return View(data);
        }

        public async Task<IActionResult> ItemDetails(int? id, int Isconfirm = 0)
        {
            if (id == null)
            {
                return NotFound();
            }
            var movments = await _context.Movment
                .Include(m => m.MovementStatus)
                .Include(m => m.MovementType)
                .Include(m => m.Warehouse)
                .FirstOrDefaultAsync(m => m.ID == id);
            movments.DeliveryDate = movments.DeliveryDateG.ToString("yyyy/MM/dd");
            movments.ConfermationDate = movments.ConfermationDateG.ToString("yyyy/MM/dd");
            if (movments == null)
            {

                return NotFound();
            }
            var Data = await _context.HR_Employees.Where(a => a.nationalid == movments.CommunicationsOfficerID).ToListAsync();

            ViewBag.MovmentID = movments.ID;
            return Json(new { movment = movments, ComsOfficer = Data });
        }

        public async Task<IActionResult> MovementsDetailsList(int Pages, int Takes, int searchText, string searchval)
        {

            Paging pg = new Paging(_httpContextAccessor);
            int offset = 1;
            int skip = 0;
            int total = 0;
            string paging;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(x => x.ConfermationNo.Contains(searchval.Trim()) && x.CommunicationsOfficerID == User.Identity.GetUserName()).Count();
                var data = await _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(x => x.ConfermationNo.Contains(searchval.Trim()) && x.CommunicationsOfficerID == User.Identity.GetUserName()).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                paging = pg.Pagination(total, Pages, Takes, offset, "", "Movments", "/Index", "");
                ViewBag.Paging = paging;

                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);
                total = _context.Movment.Where(x => x.CommunicationsOfficerID == User.Identity.GetUserName()).Include(t => t.Warehouse).Include(t => t.MovementType).Include(t => t.MovementStatus).Count();
                var data = await _context.Movment.Where(x => x.CommunicationsOfficerID == User.Identity.GetUserName()).Include(t => t.Warehouse).Include(t => t.MovementType).Include(t => t.MovementStatus).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                paging = pg.Pagination(total, Pages, Takes, offset, "", "Movments", "/Index", "");
                ViewBag.Paging = paging;

                return View(data);
            }
        }

        public async Task<IActionResult> MovementsRejectAndCancleList(int Pages, int Takes, int searchText, string searchval)
        {

            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.Movment.Where(x => x.MovementStatusId == (int)MovementsEnums.MovementsStatus.RejectedProvisionalReceipt || x.MovementStatusId == (int)MovementsEnums.MovementsStatus.RejectedProvisionalReceiptAfterExamination || x.MovementStatusId == (int)MovementsEnums.MovementsStatus.RejectedReceiptWarehouse || x.MovementStatusId == (int)MovementsEnums.MovementsStatus.RequisitionCncelled || x.MovementStatusId == (int)MovementsEnums.MovementsStatus.RejectedExaminationCommittee).Include(t => t.Warehouse).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(x => x.ConfermationNo.Contains(searchval.Trim())).Count();
                var data = await _context.Movment.Where(x => x.MovementStatusId == (int)MovementsEnums.MovementsStatus.RejectedProvisionalReceipt || x.MovementStatusId == (int)MovementsEnums.MovementsStatus.RejectedProvisionalReceiptAfterExamination || x.MovementStatusId == (int)MovementsEnums.MovementsStatus.RejectedReceiptWarehouse || x.MovementStatusId == (int)MovementsEnums.MovementsStatus.RequisitionCncelled || x.MovementStatusId == (int)MovementsEnums.MovementsStatus.RejectedExaminationCommittee).Include(t => t.Warehouse).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(x => x.ConfermationNo.Contains(searchval.Trim())).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();

                return View(data);
            }
            else
            {


                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);
                total = _context.Movment.Where(x => x.MovementStatusId == (int)MovementsEnums.MovementsStatus.RejectedProvisionalReceipt || x.MovementStatusId == (int)MovementsEnums.MovementsStatus.RejectedProvisionalReceiptAfterExamination || x.MovementStatusId == (int)MovementsEnums.MovementsStatus.RejectedReceiptWarehouse || x.MovementStatusId == (int)MovementsEnums.MovementsStatus.RequisitionCncelled || x.MovementStatusId == (int)MovementsEnums.MovementsStatus.RejectedExaminationCommittee).Include(t => t.Warehouse).Include(t => t.MovementType).Include(t => t.MovementStatus).Count();
                var data = await _context.Movment.Where(x => x.MovementStatusId == (int)MovementsEnums.MovementsStatus.RejectedProvisionalReceipt || x.MovementStatusId == (int)MovementsEnums.MovementsStatus.RejectedProvisionalReceiptAfterExamination || x.MovementStatusId == (int)MovementsEnums.MovementsStatus.RejectedReceiptWarehouse || x.MovementStatusId == (int)MovementsEnums.MovementsStatus.RequisitionCncelled || x.MovementStatusId == (int)MovementsEnums.MovementsStatus.RejectedExaminationCommittee).Include(t => t.Warehouse).Include(t => t.MovementType).Include(t => t.MovementStatus).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();

                return View(data);
            }
        }

        public IActionResult MoveItemsListA(int Pages, int Takes, int searchText, string searchval)
        {

            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.MovementAllocationItem.Where(x => x.StatusID == 2).Include(t => t.Movment).Include(t => t.Item).Include(t => t.MovementsItem).Include(t => t.Region).Include(t => t.MovementAllocationItemsStatuss).Where(x => x.Movment.ConfermationNo.Contains(searchval.Trim())).Count();
                var data = _context.MovementAllocationItem.Where(x => x.StatusID == 2).Include(t => t.Movment).Include(t => t.Item).Include(t => t.MovementsItem).Include(t => t.Region).Include(t => t.MovementAllocationItemsStatuss).Where(x => x.Movment.ConfermationNo.Contains(searchval.Trim())).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToList();

                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.MovementAllocationItem.Where(x => x.StatusID == 2).Include(t => t.Movment).Include(t => t.Item).Include(t => t.MovementsItem).Include(t => t.Region).Include(t => t.MovementAllocationItemsStatuss).Count();
                var data = _context.MovementAllocationItem.Where(x => x.StatusID == 2).Include(t => t.Movment).Include(t => t.Item).Include(t => t.MovementsItem).Include(t => t.Region).Include(t => t.MovementAllocationItemsStatuss).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToList();
                return View(data);
            }
        }

        public JsonResult GetAttributes(int Id)
        {
            if (Id == 0)
                return Json(false);

            var MovementsItems = _context.MovementsItem.Include(a => a.Item.ItemsGroup).Where(a => a.ID == Id).FirstOrDefault();
            //var AttributesValues = _context.AttributesValue.Where(a => a.GroupId == MovementsItems.Item.ItemsGroup.Id).ToList();



            var ranks = _context.Attribute.Where(a => a.AttributeID == MovementsItems.ItemId).Select(c => new
            {
                ID = c.AttributeID,
                Text = c.AttributeName
            });
            return Json(ranks);
        }

        public JsonResult GetAttributesValues(int Id)
        {
            if (Id == 0)
                return Json(false);

            var MovementsItems = _context.MovementsItem.Include(a => a.Item.ItemsGroup).Where(a => a.ID == Id).FirstOrDefault();
            var ranks = _context.AttributesValue.Where(a => a.AttributesValueID == MovementsItems.Item.ItemsGroup.Id).Select(c => new
            {
                ID = c.AttributesValueID,
                Text = c.AttributeValueName
            });

            return Json(ranks);
        }


        public JsonResult GetAttributesValueList(int Id, int movementsItemsID)
        {
            var MovementsItems = _context.MovementsItem.Include(a => a.Item).Where(a => a.ID == movementsItemsID).FirstOrDefault();
            if (Id == 0)
                return Json(false);

            var ranks = _context.ItemsAttributesValue.Include(y => y.AttributesValue).Where(y => y.AttributeID == Id && y.ItemID == MovementsItems.ItemId).Select(c => new
            {
                ID = c.AttributesValue.AttributesValueID,
                Text = c.AttributesValue.AttributeValueName
            });


            return Json(ranks);
        }

        public JsonResult GetAttributesList(int Id)
        {
            if (Id == 0)
                return Json(false);

            var MovementItem = _context.MovementsItem.Include(a => a.Item).Where(a => a.ID == Id).FirstOrDefault();
            var ranks = _context.ItemsAttributesValue.Include(a => a.Attribute).Where(y => y.ItemID == MovementItem.Item.ItemID).Select(c => new
            {
                ID = c.Attribute.AttributeID,
                Text = c.Attribute.AttributeName
            }).Distinct();

            //var ranks = _context.Attribute.Where(y => y.AttributeID = _context.ItemsAttributesValue.Where(a => a.ItemID == MovementItem.Item.ItemID).Select(a => a.AttributeID).FirstOrDefault()).Select(c => new
            //{
            //    ID = c.Attribute.AttributeID,
            //    Text = c.Attribute.AttributeName
            //});


            return Json(ranks);
        }

        public JsonResult GetItems(int Id)
        {
            if (Id == 0)
                return Json(false);

            var ranks = _context.Item.Where(y => y.GroupId == Id).Select(c => new
            {
                ID = c.ItemID,
                Text = c.Name
            });


            return Json(ranks);
        }


        public JsonResult GetSupplyType(bool isVehicles)
        {
            var ranks = _context.MovementSupplyType.Select(c => new
            {
                ID = c.ID,
                Text = c.Name
            });

            if (isVehicles == true)
            {
                ranks = _context.MovementSupplyType.Where(x => x.ID != 2).Select(c => new
                {
                    ID = c.ID,
                    Text = c.Name
                });
            }

            return Json(ranks);
        }

        public JsonResult GetGroups(bool isVehicles, int Id)
        {

            if (Id == 0)
            {
                // إذا لم توجد ادارة المسؤولة بهذا الـ ID
                return Json(new { success = false, message = "الادارة المسؤولة غير موجودة", data = new List<object>() });
            }
            var ranks = _context.ItemsGroup.Where(y => y.Mechanisms == isVehicles && y.SupplyDepartmentID == Id).Select(c => new
            {
                ID = c.Id,
                Text = c.ItemsGroupName
            });

            return Json(ranks);
        }

        public JsonResult GetItems2(int Id, int supplyDepartmentId, bool isVehicles)
        {
            if (Id == 0)
                return Json(false);

            var ranks = _context.Item.Where(y => y.GroupId == Id).Select(c => new
            {
                ID = c.ItemID,
                Text = c.Name
            });


            if (supplyDepartmentId > 0)
            {
                long[] ItemsIDs = _context.ItemsOfDepartment.Where(a => a.SupplyDepartmentsID == supplyDepartmentId && a.IsActive == true).Select(a => a.ItemID).ToArray();

                ranks = _context.Item.Where(y => y.GroupId == Id && ItemsIDs.Contains(y.ItemID)).Select(c => new
                {
                    ID = c.ItemID,
                    Text = c.Name
                });

            }

            if (isVehicles == true)
            {
                ranks = _context.Item.Include(y => y.ItemsGroup).Where(y => y.GroupId == Id && y.ItemsGroup.Mechanisms == true).Select(c => new
                {
                    ID = c.ItemID,
                    Text = c.Name
                });

            }

            return Json(ranks);
        }

        public JsonResult GetItems3(int Id)
        {
            if (Id == 0)
                return Json(false);

            var ranks = _context.Item.Include(y => y.Mensuration).Where(y => y.GroupId == Id).Where(y => y.IsActive == true).Select(c => new
            {
                ID = c.ItemID,
                Text = c.Name + " - وحدة الكمية (" + c.Mensuration.MensurationName + ")"
            });


            return Json(ranks);
        }

        //public JsonResult GetItemsWithBeneficiaryID(int Id, int supplyDepartmentId, int requestBeneficiaryID, long warehouseId)
        //{
        //    if (Id == 0)
        //        return Json(false);

        //    int CustodyOnId;
        //    if (requestBeneficiaryID == 1)
        //    {
        //        CustodyOnId = 2;
        //    }
        //    else
        //    {
        //        CustodyOnId = 1;
        //    }


        //    var ranks = _context.Item
        //        .Where(i =>
        //            i.GroupId == Id &&
        //            i.CustdysByid == CustodyOnId &&
        //            i.IsActive &&

        //            (
        //                (
        //                    _context.ItemsQuantities
        //                        .Where(q =>
        //                            q.ItemId == i.ItemID &&
        //                            q.WarehouseID == warehouseId &&
        //                            q.IsReserved == false
        //                        )
        //                        .Sum(q => (long?)(q.InsideQuantity - q.OutsideQuantity)) ?? 0
        //                )
        //                -
        //                (
        //                    _context.RequestDetail
        //                        .Where(r =>
        //                            r.ItemID == i.ItemID &&
        //                            r.RequestMasters.WarehouseID == warehouseId &&
        //                            !new[] { 6, 9, 12 }.Contains(r.RequestMasters.StatusID) &&
        //                            (r.StatusID == 2 || r.StatusID == 3)
        //                        )
        //                        .Sum(r => (long?)r.QuantityApproved) ?? 0
        //                )
        //            ) > 0
        //        )
        //        .Select(i => new
        //        {
        //            ID = i.ItemID,
        //            Text = i.Name
        //        });


        //    if (supplyDepartmentId > 0)
        //    {
        //        long[] ItemsIDs = _context.ItemsOfDepartment.Where(a => a.SupplyDepartmentsID == supplyDepartmentId && a.IsActive == true).Select(a => a.ItemID).ToArray();

        //        ranks = _context.Item
        //            .Include(x => x.ItemQuantities)
        //            .Where(y => y.GroupId == Id && y.CustdysByid == CustodyOnId && ItemsIDs.Contains(y.ItemID) &&

        //            (
        //                (
        //                    _context.ItemsQuantities
        //                        .Where(q =>
        //                            q.ItemId == y.ItemID &&
        //                            q.WarehouseID == warehouseId &&
        //                            q.IsReserved == false
        //                        )
        //                        .Sum(q => (long?)(q.InsideQuantity - q.OutsideQuantity)) ?? 0
        //                )
        //                -
        //                (
        //                    _context.RequestDetail
        //                        .Where(r =>
        //                            r.ItemID == y.ItemID &&
        //                            r.RequestMasters.WarehouseID == warehouseId &&
        //                            !new[] { 6, 9, 12 }.Contains(r.RequestMasters.StatusID) &&
        //                            (r.StatusID == 2 || r.StatusID == 3)
        //                        )
        //                        .Sum(r => (long?)r.QuantityApproved) ?? 0
        //                )
        //            ) > 0)
        //            .Select(c => new
        //            {
        //                ID = c.ItemID,
        //                Text = c.Name
        //            });

        //    }

        //    if (requestBeneficiaryID == 3)
        //    {
        //        if (supplyDepartmentId == 0)
        //        {
        //            ranks = _context.Item.Where(y => y.GroupId == Id &&

        //            (
        //                (
        //                    _context.ItemsQuantities
        //                        .Where(q =>
        //                            q.ItemId == y.ItemID &&
        //                            q.WarehouseID == warehouseId &&
        //                            q.IsReserved == false
        //                        )
        //                        .Sum(q => (long?)(q.InsideQuantity - q.OutsideQuantity)) ?? 0
        //                )
        //                -
        //                (
        //                    _context.RequestDetail
        //                        .Where(r =>
        //                            r.ItemID == y.ItemID &&
        //                            r.RequestMasters.WarehouseID == warehouseId &&
        //                            !new[] { 6, 9, 12 }.Contains(r.RequestMasters.StatusID) &&
        //                            (r.StatusID == 2 || r.StatusID == 3)
        //                        )
        //                        .Sum(r => (long?)r.QuantityApproved) ?? 0
        //                )
        //            ) > 0)
        //            .Select(c => new
        //            {
        //                ID = c.ItemID,
        //                Text = c.Name
        //            });
        //        }
        //        else
        //        {
        //            long[] ItemsIDs2 = _context.ItemsOfDepartment.Where(a => a.SupplyDepartmentsID == supplyDepartmentId && a.IsActive == true).Select(a => a.ItemID).ToArray();

        //            ranks = _context.Item.Where(y => y.GroupId == Id && ItemsIDs2.Contains(y.ItemID) &&

        //            (
        //                (
        //                    _context.ItemsQuantities
        //                        .Where(q =>
        //                            q.ItemId == y.ItemID &&
        //                            q.WarehouseID == warehouseId &&
        //                            q.IsReserved == false
        //                        )
        //                        .Sum(q => (long?)(q.InsideQuantity - q.OutsideQuantity)) ?? 0
        //                )
        //                -
        //                (
        //                    _context.RequestDetail
        //                        .Where(r =>
        //                            r.ItemID == y.ItemID &&
        //                            r.RequestMasters.WarehouseID == warehouseId &&
        //                            !new[] { 6, 9, 12 }.Contains(r.RequestMasters.StatusID) &&
        //                            (r.StatusID == 2 || r.StatusID == 3)
        //                        )
        //                        .Sum(r => (long?)r.QuantityApproved) ?? 0
        //                )
        //            ) > 0)
        //            .Select(c => new
        //            {
        //                ID = c.ItemID,
        //                Text = c.Name
        //            });
        //        }
        //    }

        //    return Json(ranks);
        //}

        public JsonResult GetItemsWithBeneficiaryID(int Id, int supplyDepartmentId, int requestBeneficiaryID)
        {
            if (Id == 0)
                return Json(false);

            int CustodyOnId;
            if (requestBeneficiaryID == 1)
            {
                CustodyOnId = 2;
            }
            else
            {
                CustodyOnId = 1;
            }

            var ranks = _context.Item.Where(y => y.GroupId == Id && y.CustdysByid == CustodyOnId && y.IsActive == true).Select(c => new
            {
                ID = c.ItemID,
                Text = c.Name
            });


            if (supplyDepartmentId > 0)
            {
                long[] ItemsIDs = _context.ItemsOfDepartment.Where(a => a.SupplyDepartmentsID == supplyDepartmentId && a.IsActive == true).Select(a => a.ItemID).ToArray();

                ranks = _context.Item.Where(y => y.GroupId == Id && y.CustdysByid == CustodyOnId && ItemsIDs.Contains(y.ItemID)).Select(c => new
                {
                    ID = c.ItemID,
                    Text = c.Name
                });

            }

            if (requestBeneficiaryID == 3)
            {
                if (supplyDepartmentId == 0)
                {
                    ranks = _context.Item.Where(y => y.GroupId == Id).Select(c => new
                    {
                        ID = c.ItemID,
                        Text = c.Name
                    });
                }
                else
                {
                    long[] ItemsIDs2 = _context.ItemsOfDepartment.Where(a => a.SupplyDepartmentsID == supplyDepartmentId && a.IsActive == true).Select(a => a.ItemID).ToArray();

                    ranks = _context.Item.Where(y => y.GroupId == Id && ItemsIDs2.Contains(y.ItemID)).Select(c => new
                    {
                        ID = c.ItemID,
                        Text = c.Name
                    });
                }
            }

            return Json(ranks);
        }
        public JsonResult GetItemsByDepartment(int Id)
        {
            if (Id == 0)
                return Json(false);

            var ranks = _context.Item.Where(y => y.GroupId == Id).Select(c => new
            {
                ID = c.ItemID,
                Text = c.Name
            });


            return Json(ranks);
        }


        public JsonResult GetItemsDescription(int Id)
        {
            if (Id == 0)
                return Json(false);

            var ranks = _context.ItemDescriptions.Where(y => y.ItemID == Id).Select(c => new
            {
                ID = c.ID,
                Text = c.Description
            });


            return Json(ranks);
        }

        public JsonResult GetItemsInfo(string ID)
        {
            var Data = _context.Item.Include(t => t.Mensuration).Include(t => t.Mensuration2).Where(a => a.ItemID == Convert.ToInt32(ID));
            return Json(Data);
        }

        public async Task<IActionResult> StocksMovmentsList(int Pages, int Takes, int searchText, string searchval)
        {
            Paging pg = new Paging(_httpContextAccessor);
            int offset = 1;
            int skip = 0;
            string paging;
            int total = 0;
            if (searchText > 0)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);
                switch (searchText)
                {
                    case 1:
                        total = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(x => x.MovementStatus.Name.Contains(searchval)).Count();
                        var data = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(x => x.MovementStatus.Name.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "Movments", "/Index", "");
                        ViewBag.Paging = paging;
                        return View(data);
                    case 2:
                        total = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(x => x.Description.Contains(searchval)).Count();
                        var data2 = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(x => x.Description.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "Movments", "/Index", "");
                        ViewBag.Paging = paging;
                        return View(data2);
                    case 3:
                        total = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(x => x.Warehouse.WarehouseName.Contains(searchval)).Count();
                        var data3 = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(x => x.Warehouse.WarehouseName.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "Movments", "/Index", "");
                        ViewBag.Paging = paging;
                        return View(data3);
                    case 4:
                        total = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(x => x.TendersName.Contains(searchval)).Count();
                        var data5 = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(x => x.TendersName.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "Movments", "/Index", "");
                        ViewBag.Paging = paging;
                        return View(data5);
                }
            }
            else
            {


                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);
                total = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementType).Include(t => t.MovementStatus).Count();
                var data = _context.Movment.Include(t => t.Warehouse).Include(t => t.MovementType).Include(t => t.MovementStatus).Skip(skip).Take(Takes);
                paging = pg.Pagination(total, Pages, Takes, offset, "", "Movments", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            return View();

        }

        // GET: Stock/Movments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            ViewData["SupplierId"] = new SelectList(_context.Supplier, "ID", "Name");
            ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseNatureID == 3), "WarehouseID", "WarehouseName");
            var movments = await _context.Movment
                .Include(m => m.MovementStatus)
                .Include(m => m.MovementType)
                .Include(m => m.Warehouse)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movments == null)
            {
                return NotFound();
            }
            return View(movments);
        }


        public JsonResult GetWarehouseByMJR_ST_ID(int Id)
        {
            if (Id == 0)
                return Json(false);


            var ranks = _context.Warehouse.Where(y => y.HR_MJR_ST_ID == Id && y.WarehouseNatureID == 3).Select(c => new
            {
                ID = c.WarehouseID,
                Text = c.WarehouseName
            });


            return Json(ranks);
        }

        // GET: Stock/Movments/Create
        //  [ClaimRequirement(ClaimTypes.Role, "Movement.AddNew")]
        public IActionResult Create()
        {
            ViewData["HoursTableID"] = new SelectList(_context.HoursTable, "ID", "Name");
            ViewData["ItemId"] = new SelectList(_context.Item.Where(a => a.ItemsGroup.Mechanisms == false && a.IsActive == true), "ItemID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup.Where(a => a.Mechanisms == false && a.IsActive == true), "Id", "ItemsGroupName");
            ViewData["MovementStatusId"] = new SelectList(_context.MovementStatus, "ID", "Name");
            ViewData["MovementTypeId"] = new SelectList(_context.MovementType, "ID", "Name");
            ViewData["SupplierId"] = new SelectList(_context.Supplier, "ID", "Name");
            ViewData["TaxValue"] = new SelectList(_context.TaxValues, "Id", "TaxValue", "2");
            ViewData["SupplyDepartmentId"] = new SelectList(_context.SupplyDepartments, "ID", "Name");
            ViewData["MovementSupplyTypeId"] = new SelectList(_context.MovementSupplyType, "ID", "Name");
            ViewData["RegionID"] = new SelectList(_context.STP_STVW.Where(a => (a.PRNT_ST_ID == 12928 && a.VSBL == true && a.HR_MJR_ST_ID != -1)), "STP_ST_ID", "NM_A");
            //ViewData["HR_MJR_STSID"] = new SelectList(_context.HR_MJR_STS.Where(y => y.IsVisible == true && y.HR_MJR_ST_ID != 22), "HR_MJR_ST_ID", "Sec_unt_Nm");
            // that is requried to select why comment it ?
            ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseNatureID == 3), "WarehouseID", "WarehouseName");
            return View();//WHERE        (PRNT_ST_ID = 12928) AND (VSBL = 1) AND (HR_MJR_ST_ID <> - 1) 
        }

        //public JsonResult CheckBarcode(string Barcode)
        //{
        //    var success = 1;
        //    var nvc = HttpContext.Request.Form.ToDictionary(x => x.Key, x => x.Value.ToString());


        //    foreach (var item in nvc)
        //    {
        //        int count = item.Key.Length;
        //        if (count > 8)
        //        {
        //            string Key = item.Key.Substring(0, 8);
        //            if (Key == "tblValue")
        //            { 
        //                MovementsItems MovementsItem = new MovementsItems(); 
        //                var lines = item.Value.Split(','); 
        //                string BarCodeInTable = lines[0];  
        //                if(Barcode == BarCodeInTable)
        //                {
        //                    success = 2;
        //                }  
        //            }
        //        }
        //    } 
        //    return Json(new { success });
        //}

        // POST: Stock/Movments/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movments movments)
        {
            //movments.Warehouse.WarehouseName = "1";
            //if (ModelState.IsValid)
            //{

            int TaxValue = _context.TaxValues.Where(a => a.Avtive == true).Select(a => a.TaxValue).FirstOrDefault();
            movments.DeliveryDateG = Convert.ToDateTime(AppHelper.GetGregorianDateString(movments.DeliveryDateH));
            movments.ConfermationDateG = Convert.ToDateTime(AppHelper.GetGregorianDateString(movments.ConfermationDateH));
            movments.CreationDate = DateTime.Now;
            movments.CreatedBy = User.Identity.GetUserName();
            movments.MovementStatusId = (int)MovementsEnums.MovementsStatus.WaitingFeatureSerialNumber;
            movments.MovementTypeId = 1;
            movments.TaxValue = TaxValue;
            movments.FinanceYear = movments.ConfermationDateG.Year;
            if (movments.MovementSupplyTypeId == 2)
            {
                movments.WarehouseId = null;
            }
            _context.Add(movments);
            await _context.SaveChangesAsync();


            MovementLogs MovementLog = new MovementLogs();
            MovementLog.MovmentID = movments.ID;
            MovementLog.StatusID = (int)MovementsEnums.MovementsStatus.WaitingFeatureSerialNumber;
            MovementLog.CreateDate = DateTime.Now;
            MovementLog.NationalID = User.Identity.GetUserName();
            _context.Add(MovementLog);
            await _context.SaveChangesAsync();

            //}

            ViewData["MovementStatusId"] = new SelectList(_context.MovementStatus, "ID", "Name", movments.MovementStatusId);
            ViewData["MovementTypeId"] = new SelectList(_context.MovementType, "ID", "Name", movments.MovementTypeId);
            //ViewData["SupplierId"] = new SelectList(_context.Supplier, "ID", "Name", movments.SupplierId);
            ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseNatureID == 3), "WarehouseID", "WarehouseName", movments.WarehouseId);
            ViewData["HoursTableID"] = new SelectList(_context.HoursTable, "ID", "Name", movments.FromHourID);
            ViewData["HoursTableID2"] = new SelectList(_context.HoursTable, "ID", "Name", movments.ToHourID);

            bool Isbatches = false;
            var nvc = HttpContext.Request.Form.ToDictionary(x => x.Key, x => x.Value.ToString());


            foreach (var item in nvc)
            {
                int count = item.Key.Length;
                if (count > 8)
                {
                    string Key = item.Key.Substring(0, 8);
                    if (Key == "tblValue")
                    {

                        MovementsItems MovementsItem = new MovementsItems();

                        var lines = item.Value.Split(',');

                        string BarCode = lines[0];
                        long ItemId = Convert.ToInt64(lines[1]);
                        //long Desc = Convert.ToInt64(lines[3]);
                        int Unit = Convert.ToInt16(lines[4]);
                        int Unit2 = Convert.ToInt16(lines[4]);
                        string Description = lines[5];
                        //int Unit2 = Convert.ToInt16(lines[6]);
                        //long Quantity2 = Convert.ToInt64(lines[7]);
                        long Quantity2 = 1;
                        long Quantity = Convert.ToInt64(lines[6]);
                        long SuppliedQuantity = Convert.ToInt64(lines[7]);
                        Decimal Price = Convert.ToDecimal(lines[8]);
                        int TaxValueitem = Convert.ToInt16(lines[9]);
                        string IsSerialNumber = lines[10];
                        string HaveReleaseAndExpiryDate = lines[11];
                        string HaveReleaseAndExpiryDate2 = lines[12];
                        string HaveWarrantDate = lines[13];
                        DateTime ReleaseDate;
                        DateTime ExpiryDate;
                        DateTime WarrantyDate;
                        string WarrantyName = "";
                        string ImageItems = "";
                        string Note = "";


                        if (HaveReleaseAndExpiryDate == "true")
                        {
                            ReleaseDate = DateTime.Parse(lines[14]);
                            MovementsItem.HaveReleaseAndExpiryDate = true;
                            MovementsItem.ReleaseDateG = ReleaseDate;
                        }

                        if (HaveReleaseAndExpiryDate2 == "true")
                        {
                            ExpiryDate = DateTime.Parse(lines[15]);
                            MovementsItem.ExpiryDateG = ExpiryDate;
                        }


                        if (HaveWarrantDate == "true")
                        {
                            MovementsItem.HaveWarrantDate = true;
                            if (HaveReleaseAndExpiryDate == "true" && HaveReleaseAndExpiryDate2 == "true")
                            {
                                WarrantyDate = DateTime.Parse(lines[16]);
                                WarrantyName = lines[17];
                                ImageItems = lines[18];
                                MovementsItem.WarrantyDateG = WarrantyDate;
                                if (lines.Length == 20)
                                {
                                    Note = lines[19];
                                }
                            }
                            else if ((HaveReleaseAndExpiryDate == "false" && HaveReleaseAndExpiryDate2 == "true") || (HaveReleaseAndExpiryDate == "true" && HaveReleaseAndExpiryDate2 == "false"))
                            {
                                WarrantyDate = DateTime.Parse(lines[15]);
                                WarrantyName = lines[16];
                                ImageItems = lines[17];
                                MovementsItem.WarrantyDateG = WarrantyDate;
                                if (lines.Length == 19)
                                {
                                    Note = lines[18];
                                }
                            }
                            else
                            {
                                WarrantyDate = DateTime.Parse(lines[14]);
                                WarrantyName = lines[15];
                                ImageItems = lines[16];
                                MovementsItem.WarrantyDateG = WarrantyDate;
                                if (lines.Length == 18)
                                {
                                    Note = lines[17];
                                }
                            }
                        }
                        else
                        {
                            if (HaveReleaseAndExpiryDate == "true" && HaveReleaseAndExpiryDate2 == "true")
                            {
                                if (lines.Length == 17)
                                {
                                    Note = lines[16];
                                }
                            }
                            else if ((HaveReleaseAndExpiryDate == "false" && HaveReleaseAndExpiryDate2 == "true") || (HaveReleaseAndExpiryDate == "true" && HaveReleaseAndExpiryDate2 == "false"))
                            {
                                if (lines.Length == 16)
                                {
                                    Note = lines[15];
                                }
                            }
                            else
                            {
                                if (lines.Length == 15)
                                {
                                    Note = lines[14];
                                }
                            }
                        }

                        movments.DeliveryDateG = Convert.ToDateTime(AppHelper.GetGregorianDateString(movments.DeliveryDateH));
                        movments.ConfermationDateG = Convert.ToDateTime(AppHelper.GetGregorianDateString(movments.ConfermationDateH));

                        if (IsSerialNumber == "true")
                        {
                            MovementsItem.IsSerialNumber = true;
                        }
                        else
                        {
                            MovementsItem.IsSerialNumber = false;
                        }

                        MovementsItem.Description = Description;
                        MovementsItem.BarCode = BarCode;

                        MovementsItem.ItemId = ItemId;

                        MovementsItem.MensurationMovementID = Unit;
                        MovementsItem.MensurationRequestsID = Unit2;
                        MovementsItem.QuantityforMovementUnit = Quantity2;

                        MovementsItem.IsVehicles = movments.IsVehicles;
                        MovementsItem.TaxValue = TaxValueitem;
                        MovementsItem.WarrantyName = WarrantyName;
                        MovementsItem.Quantity = Quantity;
                        MovementsItem.SuppliedQuantity = SuppliedQuantity;
                        MovementsItem.Price = Price;
                        MovementsItem.Note = Note;
                        MovementsItem.MovementId = movments.ID;
                        MovementsItem.CreationDate = DateTime.Now;
                        MovementsItem.CreatedBy = User.Identity.GetUserName();

                        if (SuppliedQuantity != Quantity)
                        {
                            Isbatches = true;
                        }
                        _context.MovementsItem.Add(MovementsItem);
                        _context.SaveChanges();

                    }
                }
            }

            movments.Isbatches = Isbatches;
            _context.SaveChanges();

            TempData["Message"] = "تم حفظ البيانات بنجاح";
            return RedirectToAction(nameof(SerialNumberItems));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditMovement(Movments movments)
        {
            var MovementsOld = _context.Movment.Where(a => a.ID == movments.ID).FirstOrDefault();

            MovementsOld.SupplierName = movments.SupplierName;
            MovementsOld.WarehouseId = movments.WarehouseId;
            MovementsOld.ConfermationNo = movments.ConfermationNo;
            MovementsOld.ConfermationDateH = movments.ConfermationDateH;
            MovementsOld.DeliveryDateG = Convert.ToDateTime(AppHelper.GetGregorianDateString(movments.DeliveryDateH));
            MovementsOld.ConfermationDateG = Convert.ToDateTime(AppHelper.GetGregorianDateString(movments.ConfermationDateH));
            MovementsOld.ModifiedDate = DateTime.Now;
            MovementsOld.ModifiedBy = User.Identity.GetUserName();
            MovementsOld.MovementTypeId = MovementsOld.MovementTypeId;
            MovementsOld.MovementStatusId = MovementsOld.MovementStatusId;

            MovementsOld.Duration = movments.Duration;
            MovementsOld.DeliveryDateH = movments.DeliveryDateH;
            MovementsOld.TenderNo = movments.TenderNo;
            MovementsOld.TendersName = movments.TendersName;
            MovementsOld.CommunicationsOfficerID = movments.CommunicationsOfficerID;
            MovementsOld.DelegateName = movments.DelegateName;
            MovementsOld.DelegateMobail = movments.DelegateMobail;
            MovementsOld.DelegateIDNumber = movments.DelegateIDNumber;
            MovementsOld.DelegateEmail = movments.DelegateEmail;
            MovementsOld.DelegateNo = movments.DelegateNo;

            await _context.SaveChangesAsync();

            MovementLogs MovementLog = new MovementLogs();
            MovementLog.MovmentID = movments.ID;
            MovementLog.StatusID = MovementsOld.MovementStatusId;
            MovementLog.CreateDate = DateTime.Now;
            MovementLog.NationalID = User.Identity.GetUserName();
            _context.Add(MovementLog);
            await _context.SaveChangesAsync();

            var nvc = HttpContext.Request.Form.ToDictionary(x => x.Key, x => x.Value.ToString());
            foreach (var item in nvc)
            {
                int count = item.Key.Length;
                if (count > 8)
                {
                    string Key = item.Key.Substring(0, 8);
                    if (Key == "tblValue")
                    {

                        MovementsItems MovementsItem = new MovementsItems();

                        var lines = item.Value.Split(',');

                        string BarCode = lines[0];
                        long ItemId = Convert.ToInt64(lines[1]);
                        long Desc = Convert.ToInt64(lines[3]);
                        long Quantity = Convert.ToInt64(lines[6]);
                        long SuppliedQuantity = Convert.ToInt64(lines[7]);
                        long Price = Convert.ToInt64(lines[8]);
                        string HaveReleaseAndExpiryDate = lines[9];
                        string HaveWarrantDate = lines[10];
                        DateTime ReleaseDate;
                        DateTime ExpiryDate;
                        DateTime WarrantyDate;
                        string WarrantyName = "";
                        string Note = "";
                        if (HaveReleaseAndExpiryDate == "true")
                        {
                            ReleaseDate = DateTime.Parse(lines[11]);
                            ExpiryDate = DateTime.Parse(lines[12]);
                            MovementsItem.HaveReleaseAndExpiryDate = true;
                            MovementsItem.ReleaseDateG = ReleaseDate;
                            MovementsItem.ExpiryDateG = ExpiryDate;
                        }

                        if (HaveWarrantDate == "true")
                        {
                            MovementsItem.HaveWarrantDate = true;
                            if (HaveReleaseAndExpiryDate == "true")
                            {
                                WarrantyDate = DateTime.Parse(lines[13]);
                                WarrantyName = lines[14];
                                MovementsItem.WarrantyDateG = WarrantyDate;
                                if (lines.Length == 16)
                                {
                                    Note = lines[15];
                                }
                            }
                            else
                            {
                                WarrantyDate = DateTime.Parse(lines[11]);
                                WarrantyName = lines[12];
                                MovementsItem.WarrantyDateG = WarrantyDate;
                                if (lines.Length == 14)
                                {
                                    Note = lines[13];
                                }
                            }
                        }
                        else
                        {
                            if (HaveReleaseAndExpiryDate == "true")
                            {
                                if (lines.Length == 14)
                                {
                                    Note = lines[13];
                                }
                            }
                            else
                            {
                                if (lines.Length == 12)
                                {
                                    Note = lines[11];
                                }
                            }

                        }

                        movments.DeliveryDateG = Convert.ToDateTime(AppHelper.GetGregorianDateString(movments.DeliveryDateH));
                        movments.ConfermationDateG = Convert.ToDateTime(AppHelper.GetGregorianDateString(movments.ConfermationDateH));

                        MovementsItem.BarCode = BarCode;
                        MovementsItem.ItemId = ItemId;
                        MovementsItem.WarrantyName = WarrantyName;
                        //MovementsItem.ItemDescriptionID = Desc;
                        MovementsItem.Quantity = Quantity;
                        MovementsItem.SuppliedQuantity = SuppliedQuantity;
                        MovementsItem.Price = Price;
                        MovementsItem.Note = Note;
                        MovementsItem.MovementId = movments.ID;
                        MovementsItem.CreationDate = DateTime.Now;
                        MovementsItem.CreatedBy = User.Identity.GetUserName();

                        _context.MovementsItem.Add(MovementsItem);
                        _context.SaveChanges();
                    }
                }
            }
            TempData["Message"] = "تم تعديل البيانات بنجاح";
            return RedirectToAction(nameof(MovementsRejected));
        }

        // GET: Stock/Movments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movments = await _context.Movment.FindAsync(id);
            if (movments == null)
            {
                return NotFound();
            }
            movments.ConfermationDate = movments.ConfermationDateG.ToString("yyyy/MM/dd");
            movments.DeliveryDate = movments.DeliveryDateG.ToString("yyyy/MM/dd");
            ViewData["MovementStatusId"] = new SelectList(_context.MovementStatus, "ID", "Name", movments.MovementStatusId);
            ViewData["MovementTypeId"] = new SelectList(_context.MovementType, "ID", "Name", movments.MovementTypeId);
            ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseNatureID == 3), "WarehouseID", "WarehouseName", movments.WarehouseId);

            ViewData["ItemDescriptionId"] = new SelectList(_context.ItemDescriptions, "ID", "Description");
            ViewData["ItemId"] = new SelectList(_context.Item.Where(a => a.IsActive == true), "ItemID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup.Where(a => a.IsActive == true), "Id", "ItemsGroupName");

            return View(movments);
        }

        public async Task<IActionResult> EditItems(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movementsItems = await _context.MovementsItem.FindAsync(id);
            if (movementsItems == null)
            {
                return NotFound();
            }
            ViewData["ItemId"] = new SelectList(_context.Item.Where(a => a.IsActive == true), "ItemID", "Name", movementsItems.ItemId);
            ViewData["MovementId"] = new SelectList(_context.Movment, "ID", "SupplierName", movementsItems.MovementId);
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup.Where(a => a.IsActive == true), "Id", "ItemsGroupName");
            return View(movementsItems);
        }

        // POST: Stock/MovementsItems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditItems(int id, [Bind("ID,BarCode,CompanyBarCode,MovementId,Description,ItemId,Quantity,Price,CreationDate,CreatedBy,ModifiedDate,ModifiedBy,Note")] MovementsItems movementsItems)
        {
            if (id != movementsItems.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(movementsItems);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovementsItemsExists(movementsItems.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(MyMovements));
            }
            ViewData["ItemId"] = new SelectList(_context.Item.Where(a => a.IsActive == true), "ItemID", "Name", movementsItems.ItemId);
            ViewData["MovementId"] = new SelectList(_context.Movment, "ID", "Description", movementsItems.MovementId);
            return RedirectToAction(nameof(MyMovements));
        }
        private bool MovementsItemsExists(int id)
        {
            return _context.MovementsItem.Any(e => e.ID == id);
        }

        public async Task<IActionResult> Edit2(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movments = await _context.Movment.FindAsync(id);
            if (movments == null)
            {
                return NotFound();
            }
            ViewData["MovementStatusId"] = new SelectList(_context.MovementStatus, "ID", "Name", movments.MovementStatusId);
            ViewData["MovementTypeId"] = new SelectList(_context.MovementType, "ID", "Name", movments.MovementTypeId);
            ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseNatureID == 3), "WarehouseID", "WarehouseName", movments.WarehouseId);
            return View(movments);
        }

        // POST: Stock/Movments/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Movments movments)
        {
            //if (id != movments.ID)
            //{
            //    return NotFound();
            //}

            movments.DeliveryDateG = Convert.ToDateTime(AppHelper.GetGregorianDateString(movments.DeliveryDateH));
            movments.ConfermationDateG = Convert.ToDateTime(AppHelper.GetGregorianDateString(movments.ConfermationDateH));
            movments.ModifiedDate = DateTime.Now;
            //movments.CreatedBy = User.Identity.GetUserName();
            movments.MovementTypeId = 1;

            _context.Update(movments);
            await _context.SaveChangesAsync();

            //return RedirectToAction(nameof(Index));

            var nvc = HttpContext.Request.Form.ToDictionary(x => x.Key, x => x.Value.ToString());
            foreach (var item in nvc)
            {
                int count = item.Key.Length;
                if (count > 8)
                {
                    string Key = item.Key.Substring(0, 8);
                    if (Key == "tblValue")
                    {

                        MovementsItems MovementsItem = new MovementsItems();

                        var lines = item.Value.Split(',');

                        string BarCode = lines[0];
                        long ItemId = Convert.ToInt64(lines[1]);
                        long Desc = Convert.ToInt64(lines[3]);
                        long Quantity = Convert.ToInt64(lines[6]);
                        long SuppliedQuantity = Convert.ToInt64(lines[7]);
                        long Price = Convert.ToInt64(lines[8]);
                        string Note = "";
                        if (lines.Length == 10)
                        {
                            Note = lines[9];
                        }
                        MovementsItem.BarCode = BarCode;
                        MovementsItem.ItemId = ItemId;
                        //MovementsItem.ItemDescriptionID = Desc;
                        MovementsItem.Quantity = Quantity;
                        MovementsItem.SuppliedQuantity = SuppliedQuantity;
                        MovementsItem.Price = Price;
                        MovementsItem.Note = Note;
                        MovementsItem.MovementId = movments.ID;
                        MovementsItem.CompanyBarCode = "0";

                        _context.MovementsItem.Add(MovementsItem);
                        _context.SaveChanges();

                    }
                }
            }

            ViewData["MovementStatusId"] = new SelectList(_context.MovementStatus, "ID", "Name", movments.MovementStatusId);
            ViewData["MovementTypeId"] = new SelectList(_context.MovementType, "ID", "Name", movments.MovementTypeId);
            //ViewData["SupplierId"] = new SelectList(_context.Supplier, "ID", "Name", movments.SupplierId);

            ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseNatureID == 3), "WarehouseID", "WarehouseName", movments.WarehouseId);
            return View(movments);
        }


        public async Task<IActionResult> DeleteItemsEdit(int id)
        {
            var movementsItems = await _context.MovementsItem.FindAsync(id);
            _context.MovementsItem.Remove(movementsItems);
            await _context.SaveChangesAsync();
            //return RedirectToAction(nameof(MyMovements));
            return RedirectToAction("MovementsRejected", new { id = movementsItems.MovementId });
        }

        public async Task<IActionResult> DeleteItemsConfirmed(int id)
        {
            var movementsItems = await _context.MovementsItem.FindAsync(id);
            _context.MovementsItem.Remove(movementsItems);
            await _context.SaveChangesAsync();
            //return RedirectToAction(nameof(MyMovements));
            return RedirectToAction("Edit", new { id = movementsItems.MovementId });
        }

        // GET: Stock/Movments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movments = await _context.Movment
                .Include(m => m.MovementStatus)
                .Include(m => m.MovementType)
                .Include(m => m.Warehouse)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movments == null)
            {
                return NotFound();
            }

            return View(movments);
        }

        // POST: Stock/Movments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movments = await _context.Movment.FindAsync(id);
            _context.Movment.Remove(movments);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MovmentsExists(int id)
        {
            return _context.Movment.Any(e => e.ID == id);
        }
    }
}
