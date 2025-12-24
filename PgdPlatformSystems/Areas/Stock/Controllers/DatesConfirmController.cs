using EmployeeInfo.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PgdPlatformSystems.Data;
using PgdPlatformSystems.Models;
using Stocks.Services.Data;
using Stocks.Services.Data.Entities;
using Stocks.Services.IServices;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Main.Services.Models;
using Microsoft.Extensions.Options;
using System.Text.Json;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using PgdPlatformSystems.Services;

namespace PgdPlatformSystems.Areas.Stock.Controllers
{
    [Area("Stock")]
    [Authorize]
    public class DatesConfirmController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StocksDbContext _context;
        private readonly IOptions<AppSettings> appSettings;
        private readonly IStockService _stockService;

        public DatesConfirmController(StocksDbContext context, IHttpContextAccessor httpContextAccessor, IOptions<AppSettings> app, IStockService stockService)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
            appSettings = app;
            _stockService = stockService;
        }

        // [ClaimRequirement(ClaimTypes.Role, "Movement.InitialReceipt")]
        // GET: Stock/MovementsItems
        public IActionResult Index()
        {
            int Page = 1;

            ViewData["HoursTableID"] = new SelectList(_context.HoursTable, "ID", "Name");
            ViewBag.WarehouseId = new SelectList(_context.Warehouse.Where(x => x.WarehouseNatureID == 3), "WarehouseID", "WarehouseName");
            // ViewBag.ID = new SelectList(_context.Supplier, "ID", "Name");
            ViewBag.Page = Page;
            return View();
        }


        public async Task<IActionResult> ToConfirmItemsList(int Pages, int Takes, int searchText, string searchval)
        {
            long[] WarehouseID = null;
            var data1 = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() || User.Identity.GetUserName() == "1111111111").Select(a => a.WarehouseID).ToList();
            WarehouseID = data1.ToArray();
            bool ReceivingYardOfficer = User.IsInRole("ReceivingYardOfficer");
            bool ReceiveRoleAssignDateByIdentity = User.IsInRole("ReceiveRoleAssignDateByIdentity");
            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);


                //var query =
                //   (from movment in _context.Movment
                //    join warehouseOfficial in _context.WarehouseOfficial on movment.WarehouseId equals warehouseOfficial.WarehouseID
                //    where warehouseOfficial.HR_EMP_ID == User.Identity.GetUserName()
                //    select new { Movment = movment }).ToList();

                total = _context.Movment.Where(x => x.ConfermationNo.Contains(searchval.Trim()) 
                && x.MovementStatusId == (int)MovementsEnums.MovementsStatus.WaitingAppointmentConfirmation 
                && (ReceivingYardOfficer ?
                    ReceiveRoleAssignDateByIdentity ? (x.MovementSupplyTypeId == 2 && x.WarehouseId == null && x.InstallationRecipientNationalID == User.Identity.GetUserName())|| x.MovementSupplyTypeId != 2 && x.WarehouseId != null && (WarehouseID == null || WarehouseID.Contains(x.WarehouseId.GetValueOrDefault())) : x.MovementSupplyTypeId != 2
                 : ReceiveRoleAssignDateByIdentity ? ( x.MovementSupplyTypeId == 2 && x.WarehouseId == null && x.InstallationRecipientNationalID == User.Identity.GetUserName()) :1!=1)
               ).Count();
                var data = await _context.Movment.Where(x => x.ConfermationNo.Contains(searchval.Trim()) && x.MovementStatusId == (int)MovementsEnums.MovementsStatus.WaitingAppointmentConfirmation
                 && (ReceivingYardOfficer ?
                    ReceiveRoleAssignDateByIdentity ? (x.MovementSupplyTypeId == 2 && x.WarehouseId == null && x.InstallationRecipientNationalID == User.Identity.GetUserName()) || x.MovementSupplyTypeId != 2 && (WarehouseID != null || WarehouseID.Contains(x.WarehouseId.GetValueOrDefault())) : x.MovementSupplyTypeId != 2
                 : ReceiveRoleAssignDateByIdentity ? (x.MovementSupplyTypeId == 2 && x.WarehouseId == null && x.InstallationRecipientNationalID == User.Identity.GetUserName()) : 1 != 1)
                ).Include(t => t.Warehouse).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                //total = _context.Movment.Where(x => x.MovementStatusId == (int)MovementsEnums.MovementsStatus.WaitingAppointmentConfirmation
                //  && (ReceivingYardOfficer ?
                //     ReceiveRoleAssignDateByIdentity ? (x.MovementSupplyTypeId == 2 && x.WarehouseId == null && x.InstallationRecipientNationalID == User.Identity.GetUserName()) || x.MovementSupplyTypeId != 2 && x.WarehouseId != null && (WarehouseID == null || WarehouseID.Contains(x.WarehouseId.GetValueOrDefault())) : x.MovementSupplyTypeId != 2
                //  : ReceiveRoleAssignDateByIdentity ? (x.MovementSupplyTypeId == 2 && x.WarehouseId == null && x.InstallationRecipientNationalID == User.Identity.GetUserName()) : 1 != 1)).Count();
                var query = _context.Movment
     .Where(x => x.MovementStatusId ==
         (int)MovementsEnums.MovementsStatus.WaitingAppointmentConfirmation);

                if (ReceivingYardOfficer)
                {
                    if (ReceiveRoleAssignDateByIdentity)
                    {
                        query = query.Where(x =>
                            (x.MovementSupplyTypeId == 2
                             && x.WarehouseId == null
                             && x.InstallationRecipientNationalID == User.Identity.GetUserName())
                            ||
                            (x.MovementSupplyTypeId != 2
                             && x.WarehouseId != null
                             && (WarehouseID == null || WarehouseID.Contains(x.WarehouseId.Value)))
                        );
                    }
                    else
                    {
                        query = query.Where(x => x.MovementSupplyTypeId != 2);
                    }
                }
                else
                {
                    if (ReceiveRoleAssignDateByIdentity)
                    {
                        query = query.Where(x =>
                            x.MovementSupplyTypeId == 2
                            && x.WarehouseId == null
                            && x.InstallationRecipientNationalID == User.Identity.GetUserName()
                        );
                    }
                    else
                    {
                        query = query.Where(x => false);
                    }
                }

                int count = query.Count();

                var data = await _context.Movment.Where(x => x.MovementStatusId == (int)MovementsEnums.MovementsStatus.WaitingAppointmentConfirmation
                 && (ReceivingYardOfficer ?
                    ReceiveRoleAssignDateByIdentity ? (x.MovementSupplyTypeId == 2 && x.WarehouseId == null && x.InstallationRecipientNationalID == User.Identity.GetUserName()) || x.MovementSupplyTypeId != 2 && x.WarehouseId != null && (WarehouseID == null || WarehouseID.Contains(x.WarehouseId.GetValueOrDefault())) : x.MovementSupplyTypeId != 2
                 : ReceiveRoleAssignDateByIdentity ? (x.MovementSupplyTypeId == 2 && x.WarehouseId == null && x.InstallationRecipientNationalID == User.Identity.GetUserName()) : 1 != 1)
                ).Include(t => t.Warehouse).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();

                return View(data);
            }

        }

        public async Task<IActionResult> ItemDetailsList(int id)
        {
            var data = await _context.MovementsItem.Include(t => t.Movement).Where(x => x.MovementId == id).Include(t => t.Item).ToListAsync();
            return View(data);
        }


        // GET: Stock/MovementsItems/Details/5
        public async Task<IActionResult> Confirm(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var movments = await _context.Movment.Include(a => a.Warehouse)

               .FirstOrDefaultAsync(m => m.ID == id);
            movments.MovementStatusId = (int)MovementsEnums.MovementsStatus.AwaitingTemporaryReceipt;
            string DelegateActivateCode = GenerateRandomIntDelegate(1000, 9999).ToString();

            movments.DelegateActivateCode = DelegateActivateCode;
            await _context.SaveChangesAsync();
            SendMessage("تم تأكيد موعد التوريد برقم " + movments.ConfermationNo + " وتاريخ " + movments.DeliveryDateG.ToString("dd/MM/yyyy") + " الساعة " + movments.FromHourID + " كود التحقق للتسليم" + DelegateActivateCode, movments.DelegateMobail);
            var MovDet = _context.MovementsItem.Where(a => a.MovementId == id).ToList();
            foreach (var Item in MovDet)
            {
                Item.InternalCode = Item.ItemId.ToString() + Item.AttributeIds.Replace("-", "");
            }

            MovementLogs MovementLog = new MovementLogs();
            MovementLog.MovmentID = (int)id;
            MovementLog.StatusID = 3;
            MovementLog.CreateDate = DateTime.Now;
            MovementLog.NationalID = User.Identity.GetUserName();
            _context.Add(MovementLog);

            //if(movments.DelegateMobail is not null && movments.DelegateMobail.Length == 10)
            //{ 
            //    SendMessage("تم تحديد موعد توريد منافسة (" + movments.TendersName + ")" + " رقم " + movments.TenderNo.ToString() + " بتاريخ (" + movments.DeliveryDateG.ToString("yyyy/MM/dd") + " في ساحة إستلام " + movments.Warehouse.WarehouseName, movments.DelegateMobail);
            //}

            string MobilCommunications = _context.HR_Employees.Where(a => a.nationalid == movments.CommunicationsOfficerID).Select(a => a.mobail).FirstOrDefault();

            //if (MobilCommunications is not null && MobilCommunications.Length == 10)
            //{
            //    SendMessage("تم تحديد موعد توريد منافسة (" + movments.TendersName + ")" + " رقم " + movments.TenderNo.ToString() + " بتاريخ (" + movments.DeliveryDateG.ToString("yyyy/MM/dd") + " في ساحة إستلام " + movments.Warehouse.WarehouseName, MobilCommunications);
            //}
            await _context.SaveChangesAsync();
            return Json(new { success = 1 });
        }
        public static int GenerateRandomIntDelegate(int min, int max)
        {
            int _min = min;//1000;
            int _max = max;// 9999;
            Random _rdm = new Random();
            return _rdm.Next(_min, _max);
        }

        public async Task<IActionResult> ConfirDate(int? id, string Gdate, string hijridate, int FromHourID, int ToHourID)
        {
            if (id == null)
            {
                return NotFound();
            }
            var movments = await _context.Movment.FirstOrDefaultAsync(m => m.ID == id);

            movments.MovementStatusId = (int)MovementsEnums.MovementsStatus.AwaitingTemporaryReceipt;
            movments.DeliveryDateH = hijridate;
            movments.DeliveryDateG = Convert.ToDateTime(Gdate);
            movments.FromHourID = FromHourID;
            movments.ToHourID = ToHourID;
            string DelegateActivateCode = GenerateRandomIntDelegate(1000, 9999).ToString();

            movments.DelegateActivateCode = DelegateActivateCode;
            var MovDet = _context.MovementsItem.Where(a => a.MovementId == id).ToList();
            foreach (var Item in MovDet)
            {
                Item.InternalCode = Item.ItemId.ToString() + Item.AttributeIds.Replace("-", "");
            }

            //var HR_EMP = _context.HR_Employees.Where(x => x.nationalid == User.Identity.GetUserName()).FirstOrDefault();

            //if (HR_EMP.mobail is not null)
            //{
            SendMessage("تم تأكيد موعد التوريد برقم " + movments.ConfermationNo + " وتاريخ " + movments.DeliveryDateG.ToString("dd/MM/yyyy") + " الساعة " + movments.FromHourID + " كود التحقق للتسليم" + DelegateActivateCode, movments.DelegateMobail);
            //}

            try
            {
                await _context.SaveChangesAsync();

                MovementLogs MovementLog = new MovementLogs();
                MovementLog.MovmentID = (int)id;
                MovementLog.StatusID = 3;
                MovementLog.CreateDate = DateTime.Now;
                MovementLog.NationalID = User.Identity.GetUserName();
                _context.Add(MovementLog);
                await _context.SaveChangesAsync();
            }
            catch (Exception e)
            {

            }

            return Json(new { success = 1 });
        }
        public JsonResult SendSMSByID(int ID)
        {
            var movments = _context.Movment.Where(a => a.ID == ID).FirstOrDefault();


            if (movments.DelegateMobail is not null && movments.DelegateMobail.Length == 10)
            {
                string DelegateActivateCodeIn;

                if (movments.DelegateActivateCode is not null)
                {
                    DelegateActivateCodeIn = movments.DelegateActivateCode;
                }
                else
                {
                    DelegateActivateCodeIn = GenerateRandomIntDelegate(1000, 9999).ToString();
                    movments.DelegateActivateCode = DelegateActivateCodeIn;
                }

                SendMessage("تم تأكيد موعد التوريد برقم " + movments.ConfermationNo + " وتاريخ " + movments.DeliveryDateG + " الساعة " + movments.FromHourID + ". كود التحقق للتسليم" + DelegateActivateCodeIn, movments.DelegateMobail);
            }
            else
            {
                return Json(new { success = 3 });
            }

            return Json(new { success = 1 });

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
            movments.DeliveryDate = movments.DeliveryDateG.ToString();
            if (movments == null)
            {

                return NotFound();
            }
            var Data = await _context.HR_Employees.Where(a => a.nationalid == movments.CommunicationsOfficerID).ToListAsync();

            ViewBag.MovmentID = movments.ID;
            // ViewBag.Page = Page;
            // ViewBag.Isconfirm = Isconfirm;
            // ViewData["MovementStatusId"] = new SelectList(_context.MovementStatus, "ID", "Name", movments.MovementStatusId);
            // ViewData["MovementTypeId"] = new SelectList(_context.MovementType, "ID", "Name", movments.MovementTypeId);
            // ViewData["SupplierId"] = new SelectList(_context.Supplier, "ID", "Name", movments.SupplierId);
            //ViewData["WarehouseId"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName", movments.WarehouseId);
            return Json(new { movment = movments, ComsOfficer = Data });
        }

    }
}
