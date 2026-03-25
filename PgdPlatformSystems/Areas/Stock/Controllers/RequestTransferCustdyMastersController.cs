using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeInfo.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PgdPlatformSystems.Models;
using Stocks.Services.Data;
using Stocks.Services.Data.Entities;
using Stocks.Services.IServices; 
using Main.Services.Models;
using System.Net.Http;
using System.Text.Json;
using System.Net.Http.Headers;
using System.Text;
using System.Globalization;
using PgdPlatformSystems.Services;

namespace PgdPlatformSystems.Areas.Stock.Controllers
{
    [Area("Stock")]
    public class RequestTransferCustdyMastersController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StocksDbContext _context;
        private readonly IStockService _stockService;
        private readonly IOptions<AppSettings> appSettings;

        public RequestTransferCustdyMastersController(StocksDbContext context, IHttpContextAccessor httpContextAccessor, IOptions<AppSettings> app, IStockService stockService)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
            appSettings = app;
            _stockService = stockService;
        }

        public IActionResult MyRequestItemsTransfer()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }


        public async Task<IActionResult> MyRequestItemsTransferList(int Pages, int Takes, int searchText, string searchval)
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

                total = _context.RequestTransferCustdyMaster.Include(t => t.RequestTransferCustdyMasterStatus).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.FromNationalID == User.Identity.GetUserName()).Count();
                var data = await _context.RequestTransferCustdyMaster.Include(t => t.RequestTransferCustdyMasterStatus).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.FromNationalID == User.Identity.GetUserName()).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();

                foreach (var item in data)
                {
                    item.FullNameFrom = _context.HR_Employees.Where(a => a.nationalid == item.FromNationalID).Select(i => i.name).FirstOrDefault();
                    item.FullNameTo = _context.HR_Employees.Where(a => a.nationalid == item.ToNationalID).Select(i => i.name).FirstOrDefault();
                }

                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestTransferCustdyMaster.Include(t => t.RequestTransferCustdyMasterStatus).Where(x => x.FromNationalID == User.Identity.GetUserName()).Count();
                var data = await _context.RequestTransferCustdyMaster.Include(t => t.RequestTransferCustdyMasterStatus).Where(x => x.FromNationalID == User.Identity.GetUserName()).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();

                foreach (var item in data)
                {
                    item.FullNameFrom = _context.HR_Employees.Where(a => a.nationalid == item.FromNationalID).Select(i => i.name).FirstOrDefault();
                    item.FullNameTo = _context.HR_Employees.Where(a => a.nationalid == item.ToNationalID).Select(i => i.name).FirstOrDefault();
                }

                return View(data);
            }
        }


        public async Task<IActionResult> FormTransfer(int Id)
        {
            try
            {
                var data = _context.RequestTransferCustdyMaster.Where(a => a.Id == Id).FirstOrDefault();  
                ViewBag.RequestTransferCustdyDetail = _context.RequestTransferCustdyDetails.Include(a => a.Custdy.ItemStatus).Include(a => a.Custdy.Item).Include(a => a.Custdy.Item.Mensuration).Include(a => a.Custdy.Item.ItemsType).Where(a => a.MasterID == Id &&  a.StatusID == 3).ToList();

                data.FullNameFrom = _context.HR_Employees.Where(a => a.nationalid == data.FromNationalID).Select(a => a.name).FirstOrDefault();
                data.FullNameTo = _context.HR_Employees.Where(a => a.nationalid == data.ToNationalID).Select(a => a.name).FirstOrDefault();

                if (data is not null)
                { 
                    ViewBag.HR_Employees = _context.HR_Employees.Where(a => a.nationalid == data.FromNationalID).ToList();
                    data.SinFrom = StringExtensions.ConvertNumerals(data.CreationDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                     
                    ViewBag.HR_Employees2 = _context.HR_Employees.Where(a => a.nationalid == data.ToNationalID).ToList();
                    var data2 = _context.RequestTransferCustdyMasterLogs.Where(a => a.RequestTransferCustdyMasterID == Id && a.StatusID == 5).FirstOrDefault();
                    data.SinTo = StringExtensions.ConvertNumerals(data2.CreateDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                    //data.SinToH = Convert.ToDateTime(AppHelper.GetHijriDate(data2.CreateDate.ToString("yyyy/MM/dd")));
                    data.SinToH = StringExtensions.ConvertNumerals(AppHelper.GetHijriDateTime(data2.CreateDate.ToString("dd/MM/yyyy"), "dd/MM/yyyy", true), CultureInfo.GetCultureInfo("ar-SA"));

                    ViewBag.HR_Employees3 = _context.HR_Employees.Where(a => a.nationalid == data.ToManagerNationalID).ToList();
                    var data3 = _context.RequestTransferCustdyMasterLogs.Where(a => a.RequestTransferCustdyMasterID == Id && a.StatusID == 3).FirstOrDefault();
                    data.SinMng = StringExtensions.ConvertNumerals(data3.CreateDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                } 

                return View(data);
            }
            catch (Exception e)
            {

            }
            return View();
        }

        public IActionResult ManegarRequestItemsTransfer()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }


        public async Task<IActionResult> ManegarRequestItemsTransferList(int Pages, int Takes, int searchText, string searchval)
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

                total = _context.RequestTransferCustdyMaster.Include(t => t.RequestTransferCustdyMasterStatus).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.FromManagerNationalID == User.Identity.GetUserName() && x.StatusID == 1).Count();
                var data = await _context.RequestTransferCustdyMaster.Include(t => t.RequestTransferCustdyMasterStatus).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.FromManagerNationalID == User.Identity.GetUserName() && x.StatusID == 1).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();

                foreach (var item in data)
                {
                    item.FullNameFrom = _context.HR_Employees.Where(a => a.nationalid == item.FromNationalID).Select(i => i.name).FirstOrDefault();
                    item.FullNameTo = _context.HR_Employees.Where(a => a.nationalid == item.ToNationalID).Select(i => i.name).FirstOrDefault();
                }

                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestTransferCustdyMaster.Include(t => t.RequestTransferCustdyMasterStatus).Where(x => x.FromManagerNationalID == User.Identity.GetUserName() && x.StatusID == 1).Count();
                var data = await _context.RequestTransferCustdyMaster.Include(t => t.RequestTransferCustdyMasterStatus).Where(x => x.FromManagerNationalID == User.Identity.GetUserName() && x.StatusID == 1).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();

                foreach (var item in data)
                {
                    item.FullNameFrom = _context.HR_Employees.Where(a => a.nationalid == item.FromNationalID).Select(i => i.name).FirstOrDefault();
                    item.FullNameTo = _context.HR_Employees.Where(a => a.nationalid == item.ToNationalID).Select(i => i.name).FirstOrDefault();
                }

                return View(data);
            }
        }

        public IActionResult ToManegarRequestItemsTransfer()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }


        public async Task<IActionResult> ToManegarRequestItemsTransferList(int Pages, int Takes, int searchText, string searchval)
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

                total = _context.RequestTransferCustdyMaster.Include(t => t.RequestTransferCustdyMasterStatus).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.ToManagerNationalID == User.Identity.GetUserName() && x.StatusID == 7).Count();
                var data = await _context.RequestTransferCustdyMaster.Include(t => t.RequestTransferCustdyMasterStatus).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.ToManagerNationalID == User.Identity.GetUserName() && x.StatusID == 7).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();

                foreach (var item in data)
                {
                    item.FullNameFrom = _context.HR_Employees.Where(a => a.nationalid == item.FromNationalID).Select(i => i.name).FirstOrDefault();
                    item.FullNameTo = _context.HR_Employees.Where(a => a.nationalid == item.ToNationalID).Select(i => i.name).FirstOrDefault();
                }

                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestTransferCustdyMaster.Include(t => t.RequestTransferCustdyMasterStatus).Where(x => x.ToManagerNationalID == User.Identity.GetUserName() && x.StatusID == 7).Count();
                var data = await _context.RequestTransferCustdyMaster.Include(t => t.RequestTransferCustdyMasterStatus).Where(x => x.ToManagerNationalID == User.Identity.GetUserName() && x.StatusID == 7).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();

                foreach (var item in data)
                {
                    item.FullNameFrom = _context.HR_Employees.Where(a => a.nationalid == item.FromNationalID).Select(i => i.name).FirstOrDefault();
                    item.FullNameTo = _context.HR_Employees.Where(a => a.nationalid == item.ToNationalID).Select(i => i.name).FirstOrDefault();
                }

                return View(data);
            }
        }

        public IActionResult RecipientRequestItemsTransfer()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }


        public async Task<IActionResult> RecipientRequestItemsTransferList(int Pages, int Takes, int searchText, string searchval)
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

                total = _context.RequestTransferCustdyMaster.Include(t => t.RequestTransferCustdyMasterStatus).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.ToNationalID == User.Identity.GetUserName() && x.StatusID == 3).Count();
                var data = await _context.RequestTransferCustdyMaster.Include(t => t.RequestTransferCustdyMasterStatus).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.ToNationalID == User.Identity.GetUserName() && x.StatusID == 3).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();

                foreach (var item in data)
                {
                    item.FullNameFrom = _context.HR_Employees.Where(a => a.nationalid == item.FromNationalID).Select(i => i.name).FirstOrDefault();
                    item.FullNameTo = _context.HR_Employees.Where(a => a.nationalid == item.ToNationalID).Select(i => i.name).FirstOrDefault();
                }

                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestTransferCustdyMaster.Include(t => t.RequestTransferCustdyMasterStatus).Where(x => x.ToNationalID == User.Identity.GetUserName() && x.StatusID == 3).Count();
                var data = await _context.RequestTransferCustdyMaster.Include(t => t.RequestTransferCustdyMasterStatus).Where(x => x.ToNationalID == User.Identity.GetUserName() && x.StatusID == 3).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();

                foreach (var item in data)
                {
                    item.FullNameFrom = _context.HR_Employees.Where(a => a.nationalid == item.FromNationalID).Select(i => i.name).FirstOrDefault();
                    item.FullNameTo = _context.HR_Employees.Where(a => a.nationalid == item.ToNationalID).Select(i => i.name).FirstOrDefault();
                }

                return View(data);
            }
        }


        public async Task<IActionResult> RecipientRequestItemsTransferAction(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var RequestTransferCustdyMaster = await _context.RequestTransferCustdyMaster.FindAsync(id);
            if (RequestTransferCustdyMaster == null)
            {
                return NotFound();
            }

            RequestTransferCustdyMaster.FullNameFrom = _context.HR_Employees.Where(a => a.nationalid == RequestTransferCustdyMaster.FromNationalID).Select(i => i.name).FirstOrDefault();
            RequestTransferCustdyMaster.FullNameTo = _context.HR_Employees.Where(a => a.nationalid == RequestTransferCustdyMaster.ToNationalID).Select(i => i.name).FirstOrDefault();

            return View(RequestTransferCustdyMaster);
        }

        public IActionResult RecipientRequestItemsTransferActionList(int id)
        {
            var data = _context.RequestTransferCustdyDetails.Where(x => x.MasterID == id).Include(t => t.ReasonsTransfer).Include(t => t.RequestTransferCustdyDetailsStatus).Include(t => t.Custdy).Include(t => t.Custdy.Item).ToList();
            return View(data);
        }

        public async Task<IActionResult> Confirm(int? id, int Type, string Reason)
        { 
            int Oldstatus = 0;
            if (id == null)
            {
                return NotFound();
            }
            var requestTransferCustdyMaster = await _context.RequestTransferCustdyMaster
               .FirstOrDefaultAsync(m => m.Id == id);
            Oldstatus = requestTransferCustdyMaster.StatusID;
            requestTransferCustdyMaster.StatusID = Type;
            requestTransferCustdyMaster.ModifiedBy = User.Identity.GetUserName();
            requestTransferCustdyMaster.ModifiedDate = DateTime.Now;
            if (Type == 2 || Type == 8)
            {
                requestTransferCustdyMaster.ReasonRefuse = Reason;
                var Details = _context.RequestTransferCustdyDetails.Where(a => a.MasterID == id).ToList();

                foreach (var item in Details)
                {
                    var CustdysByID = _context.Custdys.Where(a => a.ID == item.CustdyID).FirstOrDefault();
                    CustdysByID.FlagTransfer = 0;
                    CustdysByID.ReasonsTransferID = 0;
                    CustdysByID.ModifiedBy = User.Identity.GetUserName();
                    CustdysByID.ModifiedDate = DateTime.Now;
                    await _context.SaveChangesAsync();
                }
            } 
            if (Type == 3)
            {
                string activateCode = GenerateRandomInt(1000, 9999).ToString();

                var Mobail = _context.HR_Employees.Where(a => a.nationalid == requestTransferCustdyMaster.ToNationalID).Select(a => a.mobail).FirstOrDefault();
                var NameEmp = _context.HR_Employees.Where(a => a.nationalid == requestTransferCustdyMaster.FromNationalID).Select(a => a.name).FirstOrDefault();
                if (Mobail is not null && Mobail.Length == 10)
                { 
                    //SendMessage(" عزيزي مقدم الطلب تم تجهيز طلب صرف في مستودع " + WarehouseName + " كود تسليم الطلب " + activateCode, RequestMaster.Mobail);
                    SendMessage(" لديك طلب مناقلة من قبل   " + NameEmp + " يرجى الدخول لنظام المستودعات لإكمال الإجراء بإستخدام كود التحقق :  " + activateCode, Mobail);

                }
                requestTransferCustdyMaster.ACtiveCode = activateCode;
            }
            
            RequestTransferCustdyMasterLogs RequestTransferCustdyMasterLog = new RequestTransferCustdyMasterLogs();
            RequestTransferCustdyMasterLog.OldStatusID = Oldstatus;
            RequestTransferCustdyMasterLog.RequestTransferCustdyMasterID = (int)id;
            RequestTransferCustdyMasterLog.Notes = Reason;
            RequestTransferCustdyMasterLog.StatusID = Type;
            RequestTransferCustdyMasterLog.CreateDate = DateTime.Now;
            RequestTransferCustdyMasterLog.NationalID = User.Identity.GetUserName();
            _context.Add(RequestTransferCustdyMasterLog);

            await _context.SaveChangesAsync();

            return Json(new { success = 1 });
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

        public async Task<IActionResult> ActionForDetails(int? id, int Type, string Reason)
        {
            RequestTransferCustdyDetailsLogs RequestTransferCustdyDetailsLog = new RequestTransferCustdyDetailsLogs();
            int Oldstatus = 0;
            if (id == null)
            {
                return NotFound();
            }

          
            
            var RequestTransferCustdyDetails = await _context.RequestTransferCustdyDetails.Include(m => m.RequestTransferCustdyMaster)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (Type == 3)
            {
                var ActiveCodeMaster = _context.RequestTransferCustdyMaster.Where(a => a.Id == RequestTransferCustdyDetails.RequestTransferCustdyMaster.Id).Select(a => a.ACtiveCode).FirstOrDefault();

                if(ActiveCodeMaster != Reason)
                {
                    return Json(new { success = 3 }); 
                }
            }

            Oldstatus = RequestTransferCustdyDetails.StatusID;
            RequestTransferCustdyDetails.StatusID = Type;
            RequestTransferCustdyDetails.ModifiedBy = User.Identity.GetUserName();
            RequestTransferCustdyDetails.ModifiedDate = DateTime.Now;
            if (Type == 2)
            {
                RequestTransferCustdyDetails.ReasonRefuse = Reason;


                var CustdysByID = _context.Custdys.Where(a => a.ID == RequestTransferCustdyDetails.CustdyID).FirstOrDefault();
                CustdysByID.FlagTransfer = 0;
                CustdysByID.ReasonsTransferID = 0;
                CustdysByID.ModifiedBy = User.Identity.GetUserName();
                CustdysByID.ModifiedDate = DateTime.Now;
                await _context.SaveChangesAsync();

            }
            else
            { 
                    var CustdyOld = _context.Custdys.Where(a => a.ID == RequestTransferCustdyDetails.CustdyID && a.Active == true).FirstOrDefault();

                    CustdyOld.Active = false;
                    CustdyOld.EndDate = DateTime.Now;
                    CustdyOld.ModifiedDate = DateTime.Now;
                    CustdyOld.ModifiedBy = User.Identity.GetUserName();

                    Custdy Custdys = new Custdy();
                    Custdys.TaxValue = CustdyOld.TaxValue;
                    Custdys.Price = CustdyOld.Price;
                    Custdys.MovementSupplyTypeID = CustdyOld.MovementSupplyTypeID;
                    Custdys.BarCodeInternal = CustdyOld.BarCodeInternal;
                    Custdys.SerialNumber = CustdyOld.SerialNumber;
                    Custdys.FiscalYear = DateTime.Now.Year.ToString();
                    Custdys.NationalID = RequestTransferCustdyDetails.RequestTransferCustdyMaster.ToNationalID;
                    Custdys.WarehouseID = 0;
                    Custdys.DepartmentID = _context.HR_Employees.Where(a => a.nationalid == RequestTransferCustdyDetails.RequestTransferCustdyMaster.ToNationalID).Select(a => a.stpstid).FirstOrDefault();
                    Custdys.ItemID = Convert.ToInt32(CustdyOld.ItemID);
                    Custdys.ItemStatusID = CustdyOld.ItemStatusID;
                    Custdys.SupplyDepartmentId = CustdyOld.SupplyDepartmentId;
                    Custdys.Description = CustdyOld.Description;
                    Custdys.AttributeIds = CustdyOld.AttributeIds;
                    Custdys.AttributeNames = CustdyOld.AttributeNames;
                    Custdys.RequestBeneficiaryID = CustdyOld.RequestBeneficiaryID;
                    Custdys.Quantity = 1;
                    Custdys.BarCode = CustdyOld.BarCode;
                    Custdys.Description = CustdyOld.Description;
                    Custdys.CustdyById = 3;
                    Custdys.TransactionID = RequestTransferCustdyDetails.RequestTransferCustdyMaster.Id; 
                    Custdys.Active = true;
                    Custdys.StartDate = DateTime.Now;
                    Custdys.CreationDate = DateTime.Now;
                    Custdys.CreatedBy = User.Identity.GetUserName();
                    _context.Add(Custdys);
                    _context.SaveChanges(); 
            }
            RequestTransferCustdyDetailsLog.OldStatusID = Oldstatus;
            RequestTransferCustdyDetailsLog.RequestTransferCustdyDetailsID = (int)id;
            RequestTransferCustdyDetailsLog.Notes = Reason;
            RequestTransferCustdyDetailsLog.StatusID = Type;
            RequestTransferCustdyDetailsLog.CreateDate = DateTime.Now;
            RequestTransferCustdyDetailsLog.NationalID = User.Identity.GetUserName();
            _context.Add(RequestTransferCustdyDetailsLog);

            await _context.SaveChangesAsync();

            var DetailsCountNotAction = _context.RequestTransferCustdyDetails.Where(a => a.MasterID == RequestTransferCustdyDetails.RequestTransferCustdyMaster.Id && a.StatusID == 1).Count();
           
            if(DetailsCountNotAction == 0)
            {
                var Master = _context.RequestTransferCustdyMaster.Where(a => a.Id == RequestTransferCustdyDetails.RequestTransferCustdyMaster.Id).FirstOrDefault();
                var Accepted = _context.RequestTransferCustdyDetails.Where(a => a.MasterID == RequestTransferCustdyDetails.RequestTransferCustdyMaster.Id && a.StatusID == 3).Count();
                var Rejected = _context.RequestTransferCustdyDetails.Where(a => a.MasterID == RequestTransferCustdyDetails.RequestTransferCustdyMaster.Id && a.StatusID == 2).Count();

                if(Accepted == 0)
                {
                    Master.StatusID = 4;
                    Master.ModifiedBy = User.Identity.GetUserName();
                    Master.ModifiedDate = DateTime.Now;
                    RequestTransferCustdyMasterLogs RequestTransferCustdyMasterLog = new RequestTransferCustdyMasterLogs();
                    RequestTransferCustdyMasterLog.OldStatusID = 3;
                    RequestTransferCustdyMasterLog.RequestTransferCustdyMasterID = RequestTransferCustdyDetails.RequestTransferCustdyMaster.Id;
                    RequestTransferCustdyMasterLog.StatusID = 4;
                    RequestTransferCustdyMasterLog.CreateDate = DateTime.Now;
                    RequestTransferCustdyMasterLog.NationalID = User.Identity.GetUserName();
                    _context.Add(RequestTransferCustdyMasterLog);
                    _context.SaveChangesAsync();
                }
                else if(Rejected == 0)
                {
                    Master.StatusID = 5;
                    Master.ModifiedBy = User.Identity.GetUserName();
                    Master.ModifiedDate = DateTime.Now;
                    RequestTransferCustdyMasterLogs RequestTransferCustdyMasterLog = new RequestTransferCustdyMasterLogs();
                    RequestTransferCustdyMasterLog.OldStatusID = 3;
                    RequestTransferCustdyMasterLog.RequestTransferCustdyMasterID = RequestTransferCustdyDetails.RequestTransferCustdyMaster.Id;
                    RequestTransferCustdyMasterLog.StatusID = 5;
                    RequestTransferCustdyMasterLog.CreateDate = DateTime.Now;
                    RequestTransferCustdyMasterLog.NationalID = User.Identity.GetUserName();
                    _context.Add(RequestTransferCustdyMasterLog);
                    _context.SaveChangesAsync();
                }
                else
                {
                    Master.StatusID = 6;
                    Master.ModifiedBy = User.Identity.GetUserName();
                    Master.ModifiedDate = DateTime.Now;
                    RequestTransferCustdyMasterLogs RequestTransferCustdyMasterLog = new RequestTransferCustdyMasterLogs();
                    RequestTransferCustdyMasterLog.OldStatusID = 3;
                    RequestTransferCustdyMasterLog.RequestTransferCustdyMasterID = RequestTransferCustdyDetails.RequestTransferCustdyMaster.Id;
                    RequestTransferCustdyMasterLog.StatusID = 6;
                    RequestTransferCustdyMasterLog.CreateDate = DateTime.Now;
                    RequestTransferCustdyMasterLog.NationalID = User.Identity.GetUserName();
                    _context.Add(RequestTransferCustdyMasterLog);
                    _context.SaveChangesAsync();
                }
                return Json(new { success = 2 });
            }
            return Json(new { success = 1 });
        }

        public async Task<IActionResult> RequestDetails(int id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var requestTransferCustdyMaster = await _context.RequestTransferCustdyMaster
                .Include(m => m.RequestTransferCustdyMasterStatus)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (requestTransferCustdyMaster == null)
            {
                return NotFound();
            }

            var Data = await _context.HR_Employees.Where(a => a.nationalid == requestTransferCustdyMaster.FromNationalID).ToListAsync();
            var Data2 = await _context.HR_Employees.Where(a => a.nationalid == requestTransferCustdyMaster.ToNationalID).ToListAsync();

            return Json(new { ComsOfficer = Data, ComsOfficer2 = Data2 });
        }

        public async Task<IActionResult> MyRequestItemsTransferDetails(int id)
        {
            var data = await _context.RequestTransferCustdyDetails.Where(x => x.MasterID == id).Include(t => t.ReasonsTransfer).Include(t => t.RequestTransferCustdyDetailsStatus).Include(t => t.Custdy).Include(t => t.Custdy.Item).ToListAsync();
            return View(data);
        }

        // GET: Stock/RequestTransferCustdyMasters
        public async Task<IActionResult> Index()
        {
            var stocksDbContext = _context.RequestTransferCustdyMaster.Include(r => r.RequestTransferCustdyMasterStatus);
            return View(await stocksDbContext.ToListAsync());
        }

        public IActionResult SelectedTransferFromCustdyList(int Pages)
        {
            Paging pg = new Paging(_httpContextAccessor);
            int offset = 1;
            int skip = 0;
            int total = 0;
            string paging;


            if (Pages == 1)
                skip = 0;
            else
                skip = ((Pages - 1) * 10);

            total = _context.Custdys.Include(a => a.Item).Where(x => x.NationalID == User.Identity.GetUserName() && (x.RequestBeneficiaryID == 1 || x.RequestBeneficiaryID == 2) && x.WarehouseID == 0 && x.FlagTransfer == 0 && x.IsReserved == false && x.FlagReturn == 0 && x.Active == true).Count();
            var data = _context.Custdys.Include(a => a.Item).Where(x => x.NationalID == User.Identity.GetUserName() && (x.RequestBeneficiaryID == 1 || x.RequestBeneficiaryID == 2) && x.WarehouseID == 0 && x.FlagTransfer == 0 && x.IsReserved == false && x.FlagReturn == 0 && x.Active == true).OrderByDescending(x => x.ID).Skip(skip).Take(10).ToList();
            paging = pg.Pagination(total, Pages, 10, offset, "", "RequestTransferCustdyMasters", "/Index", "");
            ViewBag.Paging = paging;

            return View(data);
        }


        public IActionResult SelectedTransferList()
        {
            var data = _context.Custdys.Include(a => a.Item).Where(x => x.NationalID == User.Identity.GetUserName() && x.WarehouseID == 0 && x.FlagTransfer == 1 && x.Active == true && x.IsReserved == false && x.FlagReturn == 0).ToList();
            foreach (var item in data)
            {
                var data2 = _context.ReasonsTransfer.Where(a => a.ID == item.ReasonsTransferID).FirstOrDefault();
                item.ReasonsTransferName = data2.Name;
            }
            return View(data);
        }

        public JsonResult selectionItem(int Custdyid, int reasonsTransferID)
        {
            var CustdysSelection2 = _context.Custdys.Where(x => x.ID == Custdyid).FirstOrDefault();
            CustdysSelection2.FlagTransfer = 1;
            CustdysSelection2.ReasonsTransferID = reasonsTransferID;
            _context.SaveChangesAsync();
            return Json(new { success = 1 });
        }

        public JsonResult UnselectionItem(int Custdyid)
        {
            var CustdysSelection2 = _context.Custdys.Where(x => x.ID == Custdyid).FirstOrDefault();
            CustdysSelection2.FlagTransfer = 0;
            CustdysSelection2.ReasonsTransferID = 0;
            _context.SaveChangesAsync();
            return Json(new { success = 1 });
        }

        // GET: Stock/RequestTransferCustdyMasters/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var requestTransferCustdyMaster = await _context.RequestTransferCustdyMaster
                .Include(r => r.RequestTransferCustdyMasterStatus)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (requestTransferCustdyMaster == null)
            {
                return NotFound();
            }

            return View(requestTransferCustdyMaster);
        }

        // GET: Stock/RequestTransferCustdyMasters/Create
        public IActionResult Create()
        {
            ViewData["ReasonsTransferID"] = new SelectList(_context.ReasonsTransfer, "ID", "Name");
            return View();
        }

        // POST: Stock/RequestTransferCustdyMasters/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RequestTransferCustdyMaster requestTransferCustdyMaster)
        {
            requestTransferCustdyMaster.CreationDate = DateTime.Now;
            requestTransferCustdyMaster.CreatedBy = User.Identity.GetUserName();
            requestTransferCustdyMaster.StatusID = 1;
            _context.Add(requestTransferCustdyMaster);
            await _context.SaveChangesAsync();

            RequestTransferCustdyMasterLogs requestTransferCustdyMasterLogs = new RequestTransferCustdyMasterLogs();
            requestTransferCustdyMasterLogs.RequestTransferCustdyMasterID = requestTransferCustdyMaster.Id;
            requestTransferCustdyMasterLogs.NationalID = User.Identity.GetUserName();
            requestTransferCustdyMasterLogs.OldStatusID = 0;
            requestTransferCustdyMasterLogs.StatusID = 1;
            requestTransferCustdyMasterLogs.CreateDate = DateTime.Now;
            _context.Add(requestTransferCustdyMasterLogs);
            await _context.SaveChangesAsync();

            var Custdy = _context.Custdys.Where(a => a.Active == true && a.WarehouseID == 0 && a.FlagTransfer == 1 && a.NationalID == User.Identity.GetUserName()).ToList();

            foreach (var item in Custdy)
            {
                RequestTransferCustdyDetails requestTransferCustdyDetails = new RequestTransferCustdyDetails();
                requestTransferCustdyDetails.MasterID = requestTransferCustdyMaster.Id;
                requestTransferCustdyDetails.CustdyID = item.ID;
                requestTransferCustdyDetails.StatusID = 1;
                requestTransferCustdyDetails.ReasonsTransferID = item.ReasonsTransferID;
                requestTransferCustdyDetails.CustdyID = item.ID;
                requestTransferCustdyDetails.CreationDate = DateTime.Now;
                requestTransferCustdyDetails.CreatedBy = User.Identity.GetUserName();
                item.FlagTransfer = 2;
                item.ModifiedBy = User.Identity.GetUserName();
                item.ModifiedDate = DateTime.Now;
                _context.Add(requestTransferCustdyDetails);
                await _context.SaveChangesAsync();

                RequestTransferCustdyDetailsLogs requestTransferCustdyDetailsLogs = new RequestTransferCustdyDetailsLogs();
                requestTransferCustdyDetailsLogs.RequestTransferCustdyDetailsID = requestTransferCustdyDetails.Id;
                requestTransferCustdyDetailsLogs.NationalID = User.Identity.GetUserName();
                requestTransferCustdyDetailsLogs.OldStatusID = 0;
                requestTransferCustdyDetailsLogs.StatusID = 1;
                requestTransferCustdyDetailsLogs.CreateDate = DateTime.Now;
                _context.Add(requestTransferCustdyDetailsLogs);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(MyRequestItemsTransfer));
        }

        // GET: Stock/RequestTransferCustdyMasters/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var requestTransferCustdyMaster = await _context.RequestTransferCustdyMaster.FindAsync(id);
            if (requestTransferCustdyMaster == null)
            {
                return NotFound();
            }
            ViewData["StatusID"] = new SelectList(_context.RequestTransferCustdyMasterStatus, "Id", "StatusName", requestTransferCustdyMaster.StatusID);
            return View(requestTransferCustdyMaster);
        }

        // POST: Stock/RequestTransferCustdyMasters/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,StatusID,FromNationalID,ToNationalID,ManagerNationalID,ManagerName,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] RequestTransferCustdyMaster requestTransferCustdyMaster)
        {
            if (id != requestTransferCustdyMaster.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(requestTransferCustdyMaster);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RequestTransferCustdyMasterExists(requestTransferCustdyMaster.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["StatusID"] = new SelectList(_context.RequestTransferCustdyMasterStatus, "Id", "StatusName", requestTransferCustdyMaster.StatusID);
            return View(requestTransferCustdyMaster);
        }

        // GET: Stock/RequestTransferCustdyMasters/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var requestTransferCustdyMaster = await _context.RequestTransferCustdyMaster
                .Include(r => r.RequestTransferCustdyMasterStatus)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (requestTransferCustdyMaster == null)
            {
                return NotFound();
            }

            return View(requestTransferCustdyMaster);
        }

        // POST: Stock/RequestTransferCustdyMasters/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var requestTransferCustdyMaster = await _context.RequestTransferCustdyMaster.FindAsync(id);
            _context.RequestTransferCustdyMaster.Remove(requestTransferCustdyMaster);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RequestTransferCustdyMasterExists(int id)
        {
            return _context.RequestTransferCustdyMaster.Any(e => e.Id == id);
        }
    }
}
