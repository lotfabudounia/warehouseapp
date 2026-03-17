
using Dapper;
using Main.Services.Common;
using Main.Services.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OfficeOpenXml;
using PgdPlatformSystems.Areas.Stock.Dto;
using PgdPlatformSystems.Areas.Stock.Models;
using PgdPlatformSystems.Models;
using PgdPlatformSystems.Services;
using QRCoder;
using Stocks.Services.Commn;
using Stocks.Services.Data;
using Stocks.Services.Data.Entities;
using Stocks.Services.IServices;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PgdPlatformSystems.Areas.Stock.Controllers
{
    [Area("Stock")]
    [Authorize]
    public class RequestMastersController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IStockService _stockService;
        private readonly StocksDbContext _context;
        private readonly IOptions<AppSettings> appSettings;

        public IActionResult CustdyEmp()
        {
            int Page = 1;
            ViewBag.Page = Page;

            return View();
        }
        public IActionResult OldCustdy()
        {
            int Page = 1;
            ViewBag.Page = Page;

            return View();
        }

        public async Task<IActionResult> PrintQRCodeItem(string Id)
        {

            var CustdyByBarCodeInternal = _context.Custdys.Include(t => t.Item).Where(x => x.BarCode == Id).FirstOrDefault();

            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode("الصنف : " + CustdyByBarCodeInternal.Item.Name + " رقم الصنف : " + CustdyByBarCodeInternal.BarCode, QRCodeGenerator.ECCLevel.Q);

            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(20);

            using (MemoryStream ms = new MemoryStream())
            {
                using (Bitmap bitMap = qrCode.GetGraphic(20))
                {
                    bitMap.Save(ms, ImageFormat.Png);
                    ViewBag.QRCode = "data:image/png;base64," + Convert.ToBase64String(ms.ToArray());
                }
            }

            return View();
        }

        public async Task<IActionResult> PrintQRCode(int Id)
        {

            var CustdyByBarCodeInternal = _context.Custdys.Include(t => t.Item).Where(x => x.ID == Id).FirstOrDefault();

            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode("الصنف : " + CustdyByBarCodeInternal.Item.Name + " ( " + CustdyByBarCodeInternal.AttributeNames + " ) " + " رقم الصنف : " + CustdyByBarCodeInternal.BarCodeInternal.Replace("/", "".ToString()), QRCodeGenerator.ECCLevel.Q);

            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(20);

            using (MemoryStream ms = new MemoryStream())
            {
                using (Bitmap bitMap = qrCode.GetGraphic(20))
                {
                    bitMap.Save(ms, ImageFormat.Png);
                    ViewBag.QRCode = "data:image/png;base64," + Convert.ToBase64String(ms.ToArray());
                }
            }

            return View();
        }

        public async Task<IActionResult> PrintQRCodeFromopeningBalance(int Id)
        {

            var CustdyByBarCodeInternal = _context.Custdys.Include(t => t.Item).Where(x => x.TransactionID == Id && x.CustdyById == 7).FirstOrDefault();

            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode("الصنف : " + CustdyByBarCodeInternal.Item.Name + " ( " + CustdyByBarCodeInternal.AttributeNames + " ) " + " رقم الصنف : " + CustdyByBarCodeInternal.BarCodeInternal.Replace("/", "".ToString()), QRCodeGenerator.ECCLevel.Q);

            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(20);

            using (MemoryStream ms = new MemoryStream())
            {
                using (Bitmap bitMap = qrCode.GetGraphic(20))
                {
                    bitMap.Save(ms, ImageFormat.Png);
                    ViewBag.QRCode = "data:image/png;base64," + Convert.ToBase64String(ms.ToArray());
                }
            }

            return View();
        }

        public async Task<IActionResult> RequestCustdyList(long id)
        {
            int[] RequestDetailIDs = _context.RequestDetail.Where(a => a.RequestID == id && (a.StatusID == 2 || a.StatusID == 3)).Select(a => a.Id).ToArray();

            var data = await _context.Custdys.Include(t => t.Item).Where(x => RequestDetailIDs.Contains(x.ResForExchRequestDetailID)).ToListAsync();


            //foreach (var item in data)
            //{
            //    QRCodeGenerator qrGenerator = new QRCodeGenerator();
            //    QRCodeData qrCodeData = qrGenerator.CreateQrCode("الصنف : " + item.Item.Name + " ( " + item.AttributeNames + " ) " + " رقم الصنف : " + item.BarCodeInternal.Replace("/", "".ToString()), QRCodeGenerator.ECCLevel.Q);

            //    QRCode qrCode = new QRCode(qrCodeData);
            //    Bitmap qrCodeImage = qrCode.GetGraphic(20);

            //    using (MemoryStream ms = new MemoryStream())
            //    {
            //        using (Bitmap bitMap = qrCode.GetGraphic(20))
            //        {
            //            bitMap.Save(ms, ImageFormat.Png);
            //            item.ImageQRCode = "data:image/png;base64," + Convert.ToBase64String(ms.ToArray());
            //        }
            //    }
            //}
            return View(data);
        }

        public IActionResult CustdyList(int Pages, int Takes, int searchText, string searchval)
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

                total = _context.Custdys.Include(t => t.Item).Include(t => t.Item.ItemsType).Where(a => a.NationalID == searchval.Trim() && a.WarehouseID == 0 && a.Active == true && a.Item.ItemsType.Id == 8 && a.RequestBeneficiaryID != 3).Count();
                var data = _context.Custdys.Include(t => t.Item).Include(t => t.Item.ItemsType).Where(a => a.NationalID == searchval.Trim() && a.WarehouseID == 0 && a.Active == true && a.Item.ItemsType.Id == 8 && a.RequestBeneficiaryID != 3).OrderByDescending(x => x.StartDate).Skip(skip).Take(Takes).ToList();



                //foreach (var item in data)
                //{
                //    QRCodeGenerator qrGenerator = new QRCodeGenerator();
                //    QRCodeData qrCodeData = qrGenerator.CreateQrCode("الصنف : " + item.Item.Name + " ( " + item.AttributeNames + " ) " + " رقم الصنف : " + item.BarCodeInternal.Replace("/", "".ToString()), QRCodeGenerator.ECCLevel.Q);

                //    QRCode qrCode = new QRCode(qrCodeData);
                //    Bitmap qrCodeImage = qrCode.GetGraphic(20);

                //    using (MemoryStream ms = new MemoryStream())
                //    {
                //        using (Bitmap bitMap = qrCode.GetGraphic(20))
                //        {
                //            bitMap.Save(ms, ImageFormat.Png);
                //            item.ImageQRCode = "data:image/png;base64," + Convert.ToBase64String(ms.ToArray());
                //        }
                //    }
                //}


                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.Custdys.Where(a => a.Active == true && a.Item.ItemsType.Id == 8 && a.RequestBeneficiaryID != 3).Include(t => t.Item).Include(t => t.Item.ItemsType).Count();
                var data = _context.Custdys.Where(a => a.Active == true && a.Item.ItemsType.Id == 8 && a.RequestBeneficiaryID != 3).Include(t => t.Item).Include(t => t.Item.ItemsType).OrderByDescending(x => x.StartDate).Skip(skip).Take(Takes).ToList();

                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                QRCodeData qrCodeData = qrGenerator.CreateQrCode("The text which should be encoded.", QRCodeGenerator.ECCLevel.Q);
                QRCode qrCode = new QRCode(qrCodeData);
                Bitmap qrCodeImage = qrCode.GetGraphic(20);


                return View(data);
            }
        }


        public IActionResult OldCustdyList(int Pages, int Takes, int searchText, string searchval)
        {
            Paging pg = new Paging(_httpContextAccessor);
            int offset = 1;
            int skip = 0;
            int total = 0;
            string paging;


            if (Pages == 1)
                skip = 0;
            else
                skip = ((Pages - 1) * Takes);

            total = _context.OldCustdys.Where(a => a.NationalID == searchval).Count();
            var data = _context.OldCustdys.Where(a => a.NationalID == searchval).OrderByDescending(x => x.SC_CSTDY_ID).Skip(skip).Take(Takes).ToList();
            paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
            ViewBag.Paging = paging;

            return View(data);
        }

        public RequestMastersController(StocksDbContext context, IHttpContextAccessor httpContextAccessor, IStockService stockService, IOptions<AppSettings> app)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
            _stockService = stockService;
            appSettings = app;
        }

        // GET: Stock/RequestMasters
        public async Task<IActionResult> Index()
        {
            var stocksDbContext = _context.RequestMasters.Include(r => r.RequestStatuss).Include(r => r.RequestBeneficiarys);
            return View(await stocksDbContext.ToListAsync());
        }

        public IActionResult MyRequests()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }
        public IActionResult RequestsALL()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }
        public IActionResult RquestRejected()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        public IActionResult AllRequests()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }
        public IActionResult AllForms()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        [Authorize(Roles = "DepartmentManager")]
        public IActionResult DepartmentManager()
        {
            //var Data = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName() && a.stpstidlvl1 == a.stpstid && a.ismanager == true).FirstOrDefault();

            //if(Data is null)
            //{ 
            //    return LocalRedirect("~/Home/Main");
            //}
            //else
            //{
            int Page = 1;
            ViewBag.Page = Page;
            return View();
            //} 
        }

        [Authorize(Roles = "TraningManagerApprovement")]
        public IActionResult TraningManagerApprovement()
        {
            //var Data = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName() && a.stpstidlvl1 == a.stpstid && a.ismanager == true).FirstOrDefault();

            //if(Data is null)
            //{ 
            //    return LocalRedirect("~/Home/Main");
            //}
            //else
            //{
            int Page = 1;
            ViewBag.Page = Page;
            return View();
            //} 
        }


        public IActionResult ItemTracking()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        public IActionResult StatisticsQuantitiesItems()
        {
            long[] WarehouseIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.Active == true).Select(a => a.WarehouseID).ToArray();


            if (User.Identity.GetUserName() == "1111111111")
            {
                ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(a => a.IsActive == true && a.WarehouseNatureID == 2), "WarehouseID", "WarehouseName");
            }
            else
            {
                ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(a => WarehouseIDs.Contains(a.WarehouseID) && a.IsActive == true && a.WarehouseNatureID == 2), "WarehouseID", "WarehouseName");
            }

            //ViewData["GroupId"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName");
            //ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Name");

            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        // [ClaimRequirement(ClaimTypes.Role, "Request.Approvals")]
        [Authorize(Roles = "SupplyandDispensing")]
        public IActionResult InventoryController()
        {
            int Page = 1;
            ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName");
            ViewBag.Page = Page;
            return View();
        }

        //  [ClaimRequirement(ClaimTypes.Role, "Request.StorekeeperOrders")]
        public IActionResult UnderPreparing()
        {
            int Page = 1;
            ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName");
            ViewBag.Page = Page;
            return View();
        }

        // [ClaimRequirement(ClaimTypes.Role, "Request.OwnerAuthority")]
        public IActionResult OwnerAuthority()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        // [ClaimRequirement(ClaimTypes.Role, "Request.WarehouseManger")]
        [Authorize(Roles = "WarehouseManager")]
        public IActionResult WarehouseManger()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        // [ClaimRequirement(ClaimTypes.Role, "Request.WarehouseLogisticsManager")]
        [Authorize(Roles = "SupplyandWarehouseManager")]
        public IActionResult WarehouseLogisticsManager()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        // [ClaimRequirement(ClaimTypes.Role, "Request.StorekeeperOrders")]
        public IActionResult DeliveryItems()
        {
            int Page = 1;
            ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName");
            ViewBag.Page = Page;
            return View();
        }

        public IActionResult Form7()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        public IActionResult Form4()
        {
            int hrmjrstid = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.hrmjrstid).FirstOrDefault();
            if (User.Identity.GetUserName() == "1111111111" || hrmjrstid == 25)
            {
                ViewData["WarehouseID"] = new SelectList(_context.Warehouse.Where(x => x.IsActive == true && x.Mechanisms == false && x.WarehouseNatureID == 2), "WarehouseID", "WarehouseName");
            }
            else
            {
                ViewData["WarehouseID"] = new SelectList(_context.Warehouse.Where(x => x.IsActive == true && x.Mechanisms == false && x.WarehouseNatureID == 2 && x.HR_MJR_ST_ID == hrmjrstid), "WarehouseID", "WarehouseName");
            }

            ViewData["GroupId"] = new SelectList(_context.ItemsGroup.Where(x => x.IsActive == true && x.Mechanisms == false && x.SpareParts == false), "Id", "ItemsGroupName");

            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        public IActionResult FormAll()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        public JsonResult GetEmployeeInfo3(string ID)
        {
            var Data = _context.HR_Employees.Where(a => a.nationalid == ID);

            return Json(Data);
        }

        public JsonResult GetItemInfo(string ID)
        {
            var Data = _context.Custdys.Where(a => a.BarCode == ID || a.BarCodeInternal == ID || a.SerialNumber == ID).FirstOrDefault();
            var Data2 = _context.Item.Include(a => a.ItemsGroup).Where(a => a.ItemID == Data.ItemID).FirstOrDefault();


            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode("الصنف : " + Data.Item.Name + " رقم الصنف : " + Data.BarCode, QRCodeGenerator.ECCLevel.Q);

            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(20);

            using (MemoryStream ms = new MemoryStream())
            {
                using (Bitmap bitMap = qrCode.GetGraphic(20))
                {
                    bitMap.Save(ms, ImageFormat.Png);
                    Data2.ImageQRCodeItem = "data:image/png;base64," + Convert.ToBase64String(ms.ToArray());
                }
            }

            return Json(Data2);
        }

        public IActionResult ItemTrackingList(int Pages, int Takes, int searchText, string searchval)
        {

            Paging pg = new Paging(_httpContextAccessor);
            int offset = 1;
            int skip = 0;
            int total = 0;
            string paging;
            if (Pages == 1)
                skip = 0;
            else
                skip = ((Pages - 1) * Takes);

            total = _context.Custdys.Include(t => t.Item).Include(t => t.ItemStatus).Include(t => t.CustdyBy).Include(t => t.Item.ItemsType).Where(a => a.BarCode == searchval.Trim() || a.BarCodeInternal.Replace("/", "".ToString()).Contains(searchval.Replace("/", "".ToString()).Trim()) || a.SerialNumber.Contains(searchval.Trim())).Count();
            var data = _context.Custdys.Include(t => t.Item).Include(t => t.ItemStatus).Include(t => t.CustdyBy).Include(t => t.Item.ItemsType).Where(a => a.BarCode == searchval.Trim() || a.BarCodeInternal.Replace("/", "".ToString()).Contains(searchval.Replace("/", "".ToString()).Trim()) || a.SerialNumber.Contains(searchval.Trim())).OrderByDescending(x => x.StartDate).Skip(skip).Take(Takes).ToList();

            foreach (var item in data)
            {
                item.FullName = _context.HR_Employees.Where(a => a.nationalid == item.NationalID).Select(i => i.name).FirstOrDefault();
                item.WarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.WarehouseID).Select(i => i.WarehouseName).FirstOrDefault();

                //QRCodeGenerator qrGenerator = new QRCodeGenerator();
                //QRCodeData qrCodeData = qrGenerator.CreateQrCode("الصنف : " + item.Item.Name + " ( " + item.AttributeNames + " ) " + " رقم الصنف : " + item.BarCodeInternal.Replace("/", "".ToString()), QRCodeGenerator.ECCLevel.Q);

                //QRCode qrCode = new QRCode(qrCodeData);
                //Bitmap qrCodeImage = qrCode.GetGraphic(20);

                //using (MemoryStream ms = new MemoryStream())
                //{
                //    using (Bitmap bitMap = qrCode.GetGraphic(20))
                //    {
                //        bitMap.Save(ms, ImageFormat.Png);
                //        item.ImageQRCode = "data:image/png;base64," + Convert.ToBase64String(ms.ToArray());
                //    }
                //}
            }

            paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
            ViewBag.Paging = paging;
            return View(data);

        }

        public async Task<IActionResult> FormNumber8(string id)
        {
            var custdys = await _context.Custdys
                .Include(a => a.Item)
                .Include(a => a.Item.Mensuration)
                .Include(a => a.ItemStatus)
                .Where(a => a.NationalID == id
                         && a.Active
                         && a.RequestBeneficiaryID != 3
                         && a.Item.TypeId == 8)
                .ToListAsync();

            if (!custdys.Any())
                return NotFound();

            var data2 = custdys.First();

            var HR_EMP = await _context.HR_Employees
                .FirstOrDefaultAsync(a => a.nationalid == id);

            if (HR_EMP != null)
            {
                data2.FullName = HR_EMP.name;
                data2.DrpartmentName = HR_EMP.stpstname;
            }

            ViewBag.custdys = custdys;

            return View(data2);
        }

        //public async Task<IActionResult> FormNumber8(string id)
        //{
        //    try
        //    {
        //        var data2 = _context.Custdys.Include(a => a.Item).Include(a => a.Item.Mensuration).Include(a => a.ItemStatus).Where(a => a.NationalID == id && a.Active == true && a.RequestBeneficiaryID != 3 && a.Item.TypeId == 8).FirstOrDefault();
        //        var HR_EMP = _context.HR_Employees.Where(a => a.nationalid == id).FirstOrDefault();

        //        data2.FullName = HR_EMP.name;
        //        data2.DrpartmentName = HR_EMP.stpstname;

        //        ViewBag.custdys = _context.Custdys.Include(a => a.Item).Include(a => a.Item.Mensuration).Include(a => a.ItemStatus).Where(a => a.NationalID == id && a.Active == true && a.RequestBeneficiaryID != 3 && a.Item.TypeId == 8).ToList();

        //        return View(data2);
        //    }
        //    catch
        //    {

        //    }
        //    return View();
        //}

        public async Task<IActionResult> FormNumber4(int Itemid, int Warehouseid, string AttributeIds)
        {
            if (AttributeIds != "")
            {
                Regex nymber = new Regex(@"^\d+");
                var sp = AttributeIds.Split('-').OrderBy(x => Convert.ToInt32(nymber.Match(x).Value)).ThenBy(x => nymber.Replace(x, ""));

                AttributeIds = "";
                foreach (var t in sp)
                {
                    var AttName = _context.AttributesValue.Include(x => x.Attribute).Where(x => x.AttributesValueID == Convert.ToInt32(t)).Select(x => x.AttributeValueName + '/' + x.Attribute.AttributeName).FirstOrDefault();
                    if (AttributeIds == "")
                    {
                        AttributeIds = t;
                    }
                    else
                    {
                        AttributeIds = AttributeIds + "-" + t;
                    }
                }
            }

            var data2 = _context.ItemsQuantities.Include(a => a.Warehouse).Include(a => a.Item).Include(a => a.Item.Mensuration).Include(a => a.ItemStatus).Where(a => a.ItemId == Itemid && a.WarehouseID == Warehouseid && a.AttributeIds == AttributeIds).OrderBy(a => a.ID).FirstOrDefault();

            try
            {

                if (data2 is not null)
                {
                    data2.LocationName = _context.City.Where(a => a.ID == data2.Warehouse.CityID).Select(a => a.NameAr).FirstOrDefault() + " - " + data2.Warehouse.WarehouseName; ;
                }
                ViewBag.ItemsQuantitie = _context.ItemsQuantities.Include(a => a.Warehouse).Include(a => a.MovementType).Include(a => a.Item).Include(a => a.Item.Mensuration).Include(a => a.ItemStatus).Where(a => a.ItemId == Itemid && a.WarehouseID == Warehouseid && a.AttributeIds == AttributeIds).OrderBy(a => a.ID).ToList();

                long Balance = 0;
                foreach (var item in ViewBag.ItemsQuantitie)
                {
                    item.DepartmentName = "----";
                    item.RegionName = "----";
                    string ToWarehouseName = "";
                    if (item.TypeID == 2)
                    {
                        int ReqID = item.TransactionID;
                        item.NoForm = _context.RequestMasters.Where(a => a.Id == ReqID).Select(a => a.NoForm7).FirstOrDefault();
                        var ToWarehouseData = _context.RequestMasters.Where(a => a.Id == ReqID).FirstOrDefault();
                        long ToWarehouseID = ToWarehouseData.ToWarehouseID;
                        ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == ToWarehouseID).Select(a => a.WarehouseName).FirstOrDefault();
                        if (ToWarehouseData.DepartmentID > 0)
                        {
                            var DeptData = _context.STP_STVW.Where(s => s.STP_ST_ID == ToWarehouseData.DepartmentID).FirstOrDefault();
                            item.DepartmentName = DeptData.NM_A;
                            if (DeptData.HR_MJR_ST_ID > 0)
                            {
                                item.RegionName = _context.HR_MJR_STS.Where(s => s.HR_MJR_ST_ID == DeptData.HR_MJR_ST_ID && s.IsVisible).Select(s => s.Sec_unt_Nm).FirstOrDefault();
                            }
                        }
                    }
                    else if (item.TypeID == 4)
                    {
                        ToWarehouseName = "";
                    }
                    else if (item.TypeID == 1)
                    {
                        int ReqID = item.TransactionID;
                        item.NoForm = _context.Movment.Where(a => a.ID == ReqID).Select(a => a.NoForm2).FirstOrDefault();
                        string SupplierName = _context.Movment.Where(a => a.ID == ReqID).Select(a => a.SupplierName).FirstOrDefault();

                        ToWarehouseName = SupplierName;
                    }

                    item.ForWhom = ToWarehouseName;
                    item.Balance = Balance + item.InsideQuantity - item.OutsideQuantity;
                    Balance = item.Balance;
                }

                return View(data2);
            }
            catch (Exception e)
            {

            }
            return View(data2);
        }


        public async Task<IActionResult> FormNumber5(int Itemid, int Warehouseid, string AttributeIds)
        {
            if (AttributeIds != "")
            {
                Regex nymber = new Regex(@"^\d+");
                var sp = AttributeIds.Split('-').OrderBy(x => Convert.ToInt32(nymber.Match(x).Value)).ThenBy(x => nymber.Replace(x, ""));

                AttributeIds = "";
                foreach (var t in sp)
                {
                    var AttName = _context.AttributesValue.Include(x => x.Attribute).Where(x => x.AttributesValueID == Convert.ToInt32(t)).Select(x => x.AttributeValueName + '/' + x.Attribute.AttributeName).FirstOrDefault();
                    if (AttributeIds == "")
                    {
                        AttributeIds = t;
                    }
                    else
                    {
                        AttributeIds = AttributeIds + "-" + t;
                    }
                }
            }

            var data2 = _context.ItemsQuantities.Include(a => a.Warehouse).Include(a => a.Item).Include(a => a.Item.Mensuration).Include(a => a.ItemStatus).Where(a => a.ItemId == Itemid && a.WarehouseID == Warehouseid && a.AttributeIds == AttributeIds).OrderBy(a => a.ID).FirstOrDefault();

            try
            {

                if (data2 is not null)
                {
                    data2.LocationName = _context.City.Where(a => a.ID == data2.Warehouse.CityID).Select(a => a.NameAr).FirstOrDefault() + " - " + data2.Warehouse.WarehouseName;
                }
                ViewBag.ItemsQuantitie = _context.ItemsQuantities.Include(a => a.Warehouse).Include(a => a.MovementType).Include(a => a.Item).Include(a => a.Item.Mensuration).Include(a => a.ItemStatus).Where(a => a.ItemId == Itemid && a.WarehouseID == Warehouseid && a.AttributeIds == AttributeIds).OrderBy(a => a.ID).ToList();

                long Balance = 0;
                foreach (var item in ViewBag.ItemsQuantitie)
                {
                    item.DepartmentName = "----";
                    item.RegionName = "----";
                    string ToWarehouseName = "";
                    if (item.TypeID == 2)
                    {
                        int ReqID = item.TransactionID;
                        item.NoForm = _context.RequestMasters.Where(a => a.Id == ReqID).Select(a => a.NoForm7).FirstOrDefault();
                        var ToWarehouseData = _context.RequestMasters.Where(a => a.Id == ReqID).FirstOrDefault();
                        long ToWarehouseID = ToWarehouseData.ToWarehouseID;
                        ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == ToWarehouseID).Select(a => a.WarehouseName).FirstOrDefault();
                        if (ToWarehouseData.DepartmentID > 0)
                        {
                            var DeptData = _context.STP_STVW.Where(s => s.STP_ST_ID == ToWarehouseData.DepartmentID).FirstOrDefault();
                            item.DepartmentName = DeptData.NM_A;
                            if (DeptData.HR_MJR_ST_ID > 0)
                            {
                                item.RegionName = _context.HR_MJR_STS.Where(s => s.HR_MJR_ST_ID == DeptData.HR_MJR_ST_ID && s.IsVisible).Select(s => s.Sec_unt_Nm).FirstOrDefault();
                            }
                        }
                    }
                    else if (item.TypeID == 4)
                    {
                        ToWarehouseName = "";
                    }
                    else if (item.TypeID == 1)
                    {
                        int ReqID = item.TransactionID;
                        item.NoForm = _context.Movment.Where(a => a.ID == ReqID).Select(a => a.NoForm2).FirstOrDefault();
                        string SupplierName = _context.Movment.Where(a => a.ID == ReqID).Select(a => a.SupplierName).FirstOrDefault();

                        var Details = _context.MovementsItem.Where(a => a.MovementId == ReqID && a.ItemId == Itemid && a.AttributeIds == AttributeIds).FirstOrDefault();
                        ToWarehouseName = SupplierName;

                        if (Details is not null)
                        {
                            item.PriceItem = Details.Price;
                        }
                    }

                    item.ForWhom = ToWarehouseName;
                    item.Balance = Balance + item.InsideQuantity - item.OutsideQuantity;
                    Balance = item.Balance;
                }

                return View(data2);
            }
            catch (Exception e)
            {

            }
            return View(data2);
        }

        public async Task<IActionResult> ItemsChildList(int Id)
        {
            try
            {
                var dataDetail = _context.RequestDetail.Where(a => a.Id == Id).FirstOrDefault();
                var data = _context.Item.Where(a => a.PrntID == dataDetail.ItemID && a.IsActive == true).ToList();

                return View(data);
            }
            catch (Exception e)
            {

            }
            return View();
        }

        public async Task<IActionResult> ShowRequestsAccepted(int Id)
        {
            try
            {
                var dataDetail = _context.RequestDetail.Where(a => a.Id == Id).FirstOrDefault();
                var dataMasters = _context.RequestMasters.Where(a => a.Id == dataDetail.RequestID).FirstOrDefault();
                int[] RequestMastersIDs = _context.RequestMasters.Where(a => a.NationalID == dataMasters.NationalID && a.RequestBeneficiaryID == dataMasters.RequestBeneficiaryID && (a.StatusID == 6 || a.StatusID == 3 || a.StatusID == 8 || a.StatusID == 9)).Select(a => a.Id).ToArray();

                var data = _context.RequestDetail.Include(a => a.Item).Where(a => RequestMastersIDs.Contains(a.RequestID) && a.ItemID == dataDetail.ItemID && (a.StatusID == 2 || a.StatusID == 3)).OrderByDescending(x => x.ModifiedDate).ToList().Take(5);

                return View(data);
            }
            catch (Exception e)
            {

            }
            return View();
        }

        public async Task<IActionResult> FormNumber7New(int Id)
        {
            try
            {
                var data = _context.RequestMasters.Where(a => a.Id == Id).FirstOrDefault();
                ViewBag.warehouse = _context.Warehouse.Where(a => a.WarehouseID == data.WarehouseID).FirstOrDefault();
                //ViewBag.MJR_ST = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == _context.Warehouse.Where(a => a.WarehouseID == data.WarehouseID).Select(a => a.HR_MJR_ST_ID).FirstOrDefault());

                if (data.RequestBeneficiaryID == 1)
                {
                    data.NameOfOwner = _context.HR_Employees.Where(a => a.nationalid == data.NationalID).Select(a => a.name).FirstOrDefault();
                }
                else if (data.RequestBeneficiaryID == 2)
                {
                    data.NameOfOwner = _context.STP_STVW.Where(a => a.STP_ST_ID == data.DepartmentID).Select(a => a.DESC_A).FirstOrDefault();
                }
                else if (data.RequestBeneficiaryID == 3)
                {
                    data.NameOfOwner = _context.Warehouse.Where(a => a.WarehouseID == data.ToWarehouseID).Select(a => a.WarehouseName).FirstOrDefault();
                }

                ViewBag.RequestDetails = _context.RequestDetail.Include(a => a.Item).Include(a => a.Item.Mensuration).Include(a => a.Item.ItemsType).Where(a => a.RequestID == Id && (a.StatusID == 2 || a.StatusID == 3)).ToList();

                var Recive = _context.RequestMasterLogs.Where(a => a.RequestID == Id && a.StatusIDOld == 0).FirstOrDefault();
                if (Recive is null)
                {
                    Recive = _context.RequestMasterLogs.Where(a => a.RequestID == Id && a.StatusIDOld == 8).FirstOrDefault();
                }

                var ManagerNationalID = _context.RequestMasterLogs.Where(a => a.RequestID == Id && a.StatusIDOld == 1).FirstOrDefault();
                //var data2 = _context.WarehouseOfficial.Where(a => a.WarehouseID == data.WarehouseID && a.WarehouseOfficialTypeID == 4).FirstOrDefault();
                var data2 = _context.RequestMasterLogs.Where(a => a.RequestID == Id && a.StatusIDOld == 11).FirstOrDefault();
                var data3 = _context.RequestMasterLogs.Where(a => a.RequestID == Id && a.StatusIDOld == 3).FirstOrDefault();
                var data4 = _context.RequestMasterLogs.Where(a => a.RequestID == Id && a.StatusIDOld == 9).FirstOrDefault();
                string HR_Emp_id = "0";
                string HR_Emp_id2 = "0";
                string HR_Emp_id3 = "0";
                string HR_Emp_id4 = ManagerNationalID.NationalID;

                if (data2 is not null)
                {
                    HR_Emp_id = data2.NationalID;
                    ViewBag.HR_Employees1 = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id).Select(a => a.name).ToList();
                    data.SinMngWarehouse = StringExtensions.ConvertNumerals(data2.CreationDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                }

                if (data3 is not null)
                {
                    HR_Emp_id2 = data3.NationalID;
                    ViewBag.HR_Employees2 = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id2).Select(a => a.name).ToList();
                    data.SinAmeenWarehouse = StringExtensions.ConvertNumerals(data3.CreationDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                }

                if (data4 is not null)
                {
                    HR_Emp_id3 = data4.NationalID;
                    ViewBag.HR_Employees5 = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id3).Select(a => a.name).ToList();
                    //    data.SinMngWarehouse = StringExtensions.ConvertNumerals(data4.CreationDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                }

                if (HR_Emp_id4 is not null)
                {
                    ViewBag.HR_Employees4 = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id4).Select(a => a.name).ToList();
                    data.SinMng = StringExtensions.ConvertNumerals(ManagerNationalID.CreationDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                }

                if (Recive is not null)
                {
                    data.SinRecive = StringExtensions.ConvertNumerals(Recive.CreationDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                }
                var NationalIDRecive = "";
                if (data.NationalIDRecipient is null)
                {
                    NationalIDRecive = data.NationalID;
                }
                else
                    NationalIDRecive = data.NationalIDRecipient;

                ViewBag.HR_Employees3 = _context.HR_Employees.Where(a => a.nationalid == NationalIDRecive).Select(a => a.name).ToList();
                return View(data);
            }
            catch (Exception e)
            {

            }
            return View();
        }
        public async Task<IActionResult> PrintRequestCustdy(int Id)
        {
            try
            {
                var data = _context.RequestMasters.Where(a => a.Id == Id).FirstOrDefault();
                ViewBag.warehouse = _context.Warehouse.Where(a => a.WarehouseID == data.WarehouseID).FirstOrDefault();
                //ViewBag.MJR_ST = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == _context.Warehouse.Where(a => a.WarehouseID == data.WarehouseID).Select(a => a.HR_MJR_ST_ID).FirstOrDefault());

                if (data.RequestBeneficiaryID == 1)
                {
                    data.NameOfOwner = _context.HR_Employees.Where(a => a.nationalid == data.NationalID).Select(a => a.name).FirstOrDefault();
                }
                else if (data.RequestBeneficiaryID == 2)
                {
                    data.NameOfOwner = _context.STP_STVW.Where(a => a.STP_ST_ID == data.DepartmentID).Select(a => a.DESC_A).FirstOrDefault();
                }
                else if (data.RequestBeneficiaryID == 3)
                {
                    data.NameOfOwner = _context.Warehouse.Where(a => a.WarehouseID == data.ToWarehouseID).Select(a => a.WarehouseName).FirstOrDefault();
                }

                // ViewBag.RequestDetails = _context.RequestDetail.Include(a => a.Item).Include(a => a.Item.Mensuration).Include(a => a.Item.ItemsType).Where(a => a.RequestID == Id && (a.StatusID == 2 || a.StatusID == 3)).ToList();

                int[] RequestDetailIDs = _context.RequestDetail.Where(a => a.RequestID == Id && (a.StatusID == 2 || a.StatusID == 3)).Select(a => a.Id).ToArray();

                ViewBag.RequestCustdysDetails = _context.Custdys.Include(t => t.Item).Where(x => RequestDetailIDs.Contains(x.ResForExchRequestDetailID)).ToList();


                var Recive = _context.RequestMasterLogs.Where(a => a.RequestID == Id && a.StatusIDOld == 0).FirstOrDefault();
                if (Recive is null)
                {
                    Recive = _context.RequestMasterLogs.Where(a => a.RequestID == Id && a.StatusIDOld == 8).FirstOrDefault();
                }

                var ManagerNationalID = _context.RequestMasterLogs.Where(a => a.RequestID == Id && a.StatusIDOld == 1).FirstOrDefault();
                //var data2 = _context.WarehouseOfficial.Where(a => a.WarehouseID == data.WarehouseID && a.WarehouseOfficialTypeID == 4).FirstOrDefault();
                var data2 = _context.RequestMasterLogs.Where(a => a.RequestID == Id && a.StatusIDOld == 11).FirstOrDefault();
                var data3 = _context.RequestMasterLogs.Where(a => a.RequestID == Id && a.StatusIDOld == 3).FirstOrDefault();
                var data4 = _context.RequestMasterLogs.Where(a => a.RequestID == Id && a.StatusIDOld == 9).FirstOrDefault();
                string HR_Emp_id = "0";
                string HR_Emp_id2 = "0";
                string HR_Emp_id3 = "0";
                string HR_Emp_id4 = ManagerNationalID.NationalID;

                if (data2 is not null)
                {
                    HR_Emp_id = data2.NationalID;
                    ViewBag.HR_Employees1 = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id).Select(a => a.name).ToList();
                    data.SinMngWarehouse = StringExtensions.ConvertNumerals(data2.CreationDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                }

                if (data3 is not null)
                {
                    HR_Emp_id2 = data3.NationalID;
                    ViewBag.HR_Employees2 = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id2).Select(a => a.name).ToList();
                    data.SinAmeenWarehouse = StringExtensions.ConvertNumerals(data3.CreationDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                }

                if (data4 is not null)
                {
                    HR_Emp_id3 = data4.NationalID;
                    ViewBag.HR_Employees5 = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id3).Select(a => a.name).ToList();
                    //    data.SinMngWarehouse = StringExtensions.ConvertNumerals(data4.CreationDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                }

                if (HR_Emp_id4 is not null)
                {
                    ViewBag.HR_Employees4 = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id4).Select(a => a.name).ToList();
                    data.SinMng = StringExtensions.ConvertNumerals(ManagerNationalID.CreationDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                }

                if (Recive is not null)
                {
                    data.SinRecive = StringExtensions.ConvertNumerals(Recive.CreationDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                }
                var NationalIDRecive = "";
                if (data.NationalIDRecipient is null)
                {
                    NationalIDRecive = data.NationalID;
                }
                else
                    NationalIDRecive = data.NationalIDRecipient;

                ViewBag.HR_Employees3 = _context.HR_Employees.Where(a => a.nationalid == NationalIDRecive).Select(a => a.name).ToList();
                return View(data);
            }
            catch (Exception e)
            {

            }
            return View();
        }
        public async Task<IActionResult> Conferm(int? id)
        {

            if (id == null)
            {
                return NotFound();
            }

            var RequestMaster = await _context.RequestMasters.FindAsync(id);
            var HR_Employee = _context.HR_Employees.Where(a => a.nationalid == RequestMaster.NationalID).FirstOrDefault();

            if (RequestMaster == null)
            {
                return NotFound();
            }

            ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName");
            ViewData["ReasonRefuse"] = new SelectList(_context.ReasonsRefuse.Where(a => a.ID != 4), "ID", "Name");


            var RequestDetailCount = _context.RequestDetail.Where(a => a.RequestID == id && (a.StatusID == 2 || a.StatusID == 3)).Count();
            if (RequestDetailCount == 0)
            {
                long[] WarehouseIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.WarehouseOfficialTypeID == 14).Select(a => a.WarehouseID).ToArray();
                long[] WarehouseIDs2 = _context.WarehouseExchangeOfficer.Where(a => a.NationalID == User.Identity.GetUserName() && a.Active == true).Select(a => a.WarehousesId).ToArray();

                ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseNatureID == 2 && (WarehouseIDs2.Contains(x.WarehouseID)) && x.IsActive == true && x.Mechanisms == false), "WarehouseID", "WarehouseName");
            }
            else
            {
                ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseNatureID == 2 && x.WarehouseID == RequestMaster.WarehouseID && (x.HR_MJR_ST_ID == HR_Employee.hrmjrstid || x.HR_MJR_ST_ID == 25) && x.IsActive == true && x.Mechanisms == false), "WarehouseID", "WarehouseName");
            }

            ViewData["StatusId"] = new SelectList(_context.RequestStatusDetails.Where(x => x.Id != 1), "Id", "StatusName");
            return View(RequestMaster);
        }


        public async Task<IActionResult> OwnerAuthorityAction(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var RequestMaster = await _context.RequestMasters.FindAsync(id);
            if (RequestMaster == null)
            {
                return NotFound();
            }

            ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName");
            if (RequestMaster.WarehouseID == 0)
            {
                ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.IsActive == true && x.Mechanisms == false), "WarehouseID", "WarehouseName");
            }
            else
            {
                ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseID == RequestMaster.WarehouseID && x.IsActive == true && x.Mechanisms == false), "WarehouseID", "WarehouseName");
            }

            ViewData["StatusId"] = new SelectList(_context.RequestStatusDetails.Where(x => x.Id != 1), "Id", "StatusName");
            return View(RequestMaster);
        }
        public async Task<IActionResult> WarehouseMangerAction(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var RequestMaster = await _context.RequestMasters.FindAsync(id);
            if (RequestMaster == null)
            {
                return NotFound();
            }

            ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName");
            if (RequestMaster.WarehouseID == 0)
            {
                ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.IsActive == true && x.Mechanisms == false), "WarehouseID", "WarehouseName");
            }
            else
            {
                ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseID == RequestMaster.WarehouseID && x.IsActive == true && x.Mechanisms == false), "WarehouseID", "WarehouseName");
            }

            ViewData["StatusId"] = new SelectList(_context.RequestStatusDetails.Where(x => x.Id != 1), "Id", "StatusName");
            return View(RequestMaster);
        }
        public async Task<IActionResult> WarehouseLogisticsManagerAction(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var RequestMaster = await _context.RequestMasters.FindAsync(id);
            if (RequestMaster == null)
            {
                return NotFound();
            }

            ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName");
            if (RequestMaster.WarehouseID == 0)
            {
                ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.IsActive == true && x.Mechanisms == false), "WarehouseID", "WarehouseName");
            }
            else
            {
                ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseID == RequestMaster.WarehouseID && x.IsActive == true && x.Mechanisms == false), "WarehouseID", "WarehouseName");
            }

            ViewData["StatusId"] = new SelectList(_context.RequestStatusDetails.Where(x => x.Id != 1), "Id", "StatusName");
            return View(RequestMaster);
        }
        public async Task<IActionResult> ConfermDeliveryItems(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var RequestMaster = await _context.RequestMasters.FindAsync(id);
            if (RequestMaster == null)
            {
                return NotFound();
            }

            ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName");
            if (RequestMaster.WarehouseID == 0)
            {
                ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.IsActive == true && x.Mechanisms == false), "WarehouseID", "WarehouseName");
            }
            else
            {
                ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseID == RequestMaster.WarehouseID && x.IsActive == true && x.Mechanisms == false), "WarehouseID", "WarehouseName");
            }

            ViewData["StatusId"] = new SelectList(_context.RequestStatusDetails.Where(x => x.Id != 1), "Id", "StatusName");
            return View(RequestMaster);
        }

        public async Task<IActionResult> ConfermUnderPreparing(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var RequestMaster = await _context.RequestMasters.FindAsync(id);
            if (RequestMaster == null)
            {
                return NotFound();
            }

            ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName");
            if (RequestMaster.WarehouseID == 0)
            {
                ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.IsActive == true && x.Mechanisms == false), "WarehouseID", "WarehouseName");
            }
            else
            {
                ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseID == RequestMaster.WarehouseID && x.IsActive == true && x.Mechanisms == false), "WarehouseID", "WarehouseName");
            }

            ViewData["StatusId"] = new SelectList(_context.RequestStatusDetails.Where(x => x.Id != 1), "Id", "StatusName");
            return View(RequestMaster);
        }

        public JsonResult OpenDetailsItem(int id, int warehouseid, int AttrebuteValuesIDs)
        {
            if (AttrebuteValuesIDs == null || AttrebuteValuesIDs == 0)
            {
                long[] WarehouseIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.Active == true).Select(a => a.WarehouseID).ToArray();

                var Data = _context.RequestDetail.Include(t => t.RequestMasters).Include(t => t.Mensuration).Include(t => t.Item).Where(a => a.Id == id).FirstOrDefault();
                var total = _context.ItemsQuantities.Where(t => t.ItemId == Data.ItemID && WarehouseIDs.Contains(t.WarehouseID)).Sum(i => i.InsideQuantity - i.OutsideQuantity) - _context.RequestDetail.Include(t => t.RequestMasters).Where(t => t.RequestMasters.StatusID != 6 && t.RequestMasters.StatusID != 9 && t.RequestMasters.StatusID != 12 && t.ItemID == Data.ItemID && WarehouseIDs.Contains(t.RequestMasters.WarehouseID) && (t.StatusID == 2 || t.StatusID == 3)).Sum(i => i.QuantityApproved);
                var total2 = _context.ItemsQuantities.Where(t => t.ItemId == Data.ItemID && t.WarehouseID == warehouseid && t.IsReserved == false).Sum(i => i.InsideQuantity - i.OutsideQuantity);
                var total3 = _context.RequestDetail.Where(t => t.ItemID == Data.ItemID && t.RequestMasters.WarehouseID == warehouseid && t.RequestMasters.StatusID != 6 && t.RequestMasters.StatusID != 9 && t.RequestMasters.StatusID != 12 && (t.StatusID == 2 || t.StatusID == 3)).Sum(i => i.QuantityApproved);
                total2 = total2 - total3;
                Data.ItemsQuantitiesInAllWarehouse = Convert.ToInt64(total);
                Data.ItemsQuantitiesInWarehouse = Convert.ToInt64(total2);
                var total4 = _context.ItemsQuantities.Where(t => t.ItemId == Data.ItemID && t.WarehouseID == Data.RequestMasters.ToWarehouseID && t.IsReserved == false).Sum(i => i.InsideQuantity - i.OutsideQuantity);
                Data.QuantitieInReqWarehouse = Convert.ToInt64(total4);

                ViewData["AttrebuteValuesID"] = new SelectList(_context.ItemsQuantities.GroupBy(x => x.AttributeIds), "AttributeIds", "AttributeNames");

                return Json(Data);
            }
            else
            {
                long[] WarehouseIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.Active == true).Select(a => a.WarehouseID).ToArray();

                var Data = _context.RequestDetail.Include(t => t.RequestMasters).Include(t => t.Mensuration).Include(t => t.Item).Where(a => a.Id == id).FirstOrDefault();
                var TotalQuantitieData = _context.TotalQuantitie.Include(t => t.Item).Where(a => a.ID == AttrebuteValuesIDs).FirstOrDefault();
                var total = _context.ItemsQuantities.Where(t => WarehouseIDs.Contains(t.WarehouseID) && t.InternalCode == TotalQuantitieData.InternalCode).Sum(i => i.InsideQuantity - i.OutsideQuantity) - _context.RequestDetail.Include(t => t.RequestMasters).Where(t => t.RequestMasters.StatusID != 6 && t.RequestMasters.StatusID != 9 && t.RequestMasters.StatusID != 12 && t.InternalCode == TotalQuantitieData.InternalCode && WarehouseIDs.Contains(t.RequestMasters.WarehouseID) && (t.StatusID == 2 || t.StatusID == 3)).Sum(i => i.QuantityApproved);

                //var total2 = _context.ItemsQuantities.Where(t => t.InternalCode == TotalQuantitieData.InternalCode && t.WarehouseID == warehouseid && t.IsReserved == false).Sum(i => i.InsideQuantity - i.OutsideQuantity);

                var total2 = TotalQuantitieData.Quantitie;
                var total3 = _context.RequestDetail.Where(t => t.InternalCode == TotalQuantitieData.InternalCode && t.RequestMasters.WarehouseID == warehouseid && t.RequestMasters.StatusID != 6 && t.RequestMasters.StatusID != 9 && t.RequestMasters.StatusID != 12 && (t.StatusID == 2 || t.StatusID == 3)).Sum(i => i.QuantityApproved);
                total2 = total2 - total3;
                try
                {
                    Data.ItemsQuantitiesInAllWarehouse = Convert.ToInt64(total);
                    Data.ItemsQuantitiesInWarehouse = Convert.ToInt64(total2);
                    var total4 = _context.ItemsQuantities.Where(t => t.InternalCode == TotalQuantitieData.InternalCode && t.WarehouseID == Data.RequestMasters.ToWarehouseID && t.IsReserved == false).Sum(i => i.InsideQuantity - i.OutsideQuantity);
                    Data.QuantitieInReqWarehouse = Convert.ToInt64(total4);

                    ViewData["AttrebuteValuesID"] = new SelectList(_context.ItemsQuantities.GroupBy(x => x.AttributeIds), "AttributeIds", "AttributeNames");

                }
                catch (Exception e)
                {
                    Exception x = e;
                }

                return Json(Data);
            }
        }
        public JsonResult GetAttributesValueList(int Idt, int idw)
        {
            if (Idt == 0 || idw == 0)
                return Json(false);

            var ranks = _context.TotalQuantitie.Include(a => a.ItemsStatuss).Where(a => a.ItemID == Idt && a.WarehouseId == idw).Select(c => new
            {
                ID = c.ID,
                Text = c.AttributeNames
            });
            return Json(ranks);
        }



        public IActionResult StatisticsQuantitiesItemsList(int WarehouseId, int ItemId)
        {
            long[] WarehouseIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.Active == true).Select(a => a.WarehouseID).ToArray();


            var Data = _context.TotalQuantitie.Include(t => t.Item).Include(t => t.Item.Mensuration).Include(t => t.Warehouse).ToList();
            if (User.Identity.GetUserName() == "1111111111")
            {
                Data = _context.TotalQuantitie.Include(t => t.Item).Include(t => t.Item.Mensuration).Include(t => t.Warehouse).ToList();
            }
            else
            {
                Data = _context.TotalQuantitie.Include(t => t.Item).Include(t => t.Item.Mensuration).Include(t => t.Warehouse).Where(t => WarehouseIDs.Contains(t.WarehouseId)).ToList();
            }



            if (WarehouseId != 0 && ItemId != 0)
            {
                Data = _context.TotalQuantitie.Include(t => t.Item).Include(t => t.Item.Mensuration).Include(t => t.Warehouse).Where(a => a.WarehouseId == WarehouseId && a.ItemID == ItemId).ToList();
            }
            else if (WarehouseId != 0 && ItemId == 0)
            {
                Data = _context.TotalQuantitie.Include(t => t.Item).Include(t => t.Item.Mensuration).Include(t => t.Warehouse).Where(a => a.WarehouseId == WarehouseId).ToList();
            }
            else if (WarehouseId == 0 && ItemId != 0)
            {
                Data = _context.TotalQuantitie.Include(t => t.Item).Include(t => t.Item.Mensuration).Include(t => t.Warehouse).Where(a => a.ItemID == ItemId).ToList();
            }
            return View(Data);
        }


        public JsonResult ActionDone(int id, string activateCode)
        {
            RequestMasterLog RequestMasterLogs = new RequestMasterLog();
            var RequestMaster = _context.RequestMasters.Where(a => a.Id == id && a.StatusID == 8).FirstOrDefault();
            if (Convert.ToInt64(RequestMaster.ActivateCode) != Convert.ToInt64(activateCode))
            {
                return Json(new { success = 2 });
            }
            else
            {
                var RequestDetails = _context.RequestDetail.Include(a => a.RequestMasters).Where(a => a.RequestID == id && (a.StatusID == 2 || a.StatusID == 3)).ToList();

                RequestMasterLogs.StatusIDOld = RequestMaster.StatusID;
                RequestMaster.StatusID = 6;
                RequestMaster.FinanceYear = DateTime.Today.Year;
                RequestMaster.DateForm7 = DateTime.Today;
                var RequestMasterCountForm7 = _context.VehicleRequestMaster.Where(a => a.CreationDate.Year == DateTime.Today.Year && a.NoForm7 != null).Count() + _context.RequestMasters.Where(a => a.FinanceYear == DateTime.Today.Year && a.NoForm7 != null).Count() + _context.Movment.Where(a => a.MovementSupplyTypeId == 2 && a.FinanceYear == DateTime.Today.Year && a.NoForm7 != null).Count();
                RequestMasterCountForm7 = RequestMasterCountForm7 + 1;
                RequestMaster.NoForm7 = RequestMasterCountForm7.ToString();
                RequestMasterLogs.RequestID = RequestMaster.Id;
                RequestMasterLogs.StatusID = RequestMaster.StatusID;
                RequestMasterLogs.CreationDate = DateTime.Now;
                RequestMasterLogs.NationalID = User.Identity.GetUserName();
                _context.Add(RequestMasterLogs);
                foreach (var item in RequestDetails)
                {
                    ItemQuantities ItemQuantitie = new ItemQuantities();
                    ItemQuantitie.TypeID = 2;
                    ItemQuantitie.ItemId = Convert.ToInt32(item.ItemID);
                    ItemQuantitie.InternalCode = item.InternalCode;
                    ItemQuantitie.AttributeIds = item.AttributeApprIds;
                    ItemQuantitie.AttributeNames = item.AttributeApprNames;
                    ItemQuantitie.WarehouseID = RequestMaster.WarehouseID;
                    ItemQuantitie.NationalID = RequestMaster.NationalID;
                    ItemQuantitie.DepartmentID = RequestMaster.DepartmentID;
                    ItemQuantitie.BarCode = item.BarCode;
                    ItemQuantitie.ItemStatusID = 1;
                    ItemQuantitie.TransactionID = RequestMaster.Id;
                    ItemQuantitie.InsideQuantity = 0;
                    ItemQuantitie.OutsideQuantity = item.QuantityApproved;
                    ItemQuantitie.CreatedBy = User.Identity.GetUserName();
                    ItemQuantitie.CreationDate = DateTime.Now;
                    _context.ItemsQuantities.Add(ItemQuantitie);
                    //_context.SaveChanges();

                    if (RequestMaster.RequestBeneficiaryID == 3)
                    {
                        ItemQuantities itemQuantities = new ItemQuantities();
                        itemQuantities.TypeID = 2;
                        itemQuantities.ItemId = Convert.ToInt32(item.ItemID);
                        itemQuantities.InternalCode = item.InternalCode;
                        itemQuantities.AttributeIds = item.AttributeApprIds;
                        itemQuantities.AttributeNames = item.AttributeApprNames;
                        itemQuantities.WarehouseID = RequestMaster.ToWarehouseID;
                        itemQuantities.NationalID = RequestMaster.NationalID;
                        itemQuantities.DepartmentID = RequestMaster.DepartmentID;
                        itemQuantities.BarCode = item.BarCode;
                        itemQuantities.ItemStatusID = 1;
                        itemQuantities.TransactionID = RequestMaster.Id;
                        itemQuantities.InsideQuantity = item.QuantityApproved;
                        itemQuantities.OutsideQuantity = 0;
                        itemQuantities.CreatedBy = User.Identity.GetUserName();
                        itemQuantities.CreationDate = DateTime.Now;
                        _context.ItemsQuantities.Add(itemQuantities);
                        //_context.SaveChanges();


                        var TotalQuantitieOld2 = _context.TotalQuantitie.Where(a => a.InternalCode == item.InternalCode && a.WarehouseId == RequestMaster.ToWarehouseID).FirstOrDefault();

                        if (TotalQuantitieOld2 != null)
                        {
                            TotalQuantitiesLogs TotalQuantitiesLog2 = new TotalQuantitiesLogs();
                            TotalQuantitiesLog2.TotalQuantitiesId = TotalQuantitieOld2.ID;
                            TotalQuantitiesLog2.OldQuantitie = TotalQuantitieOld2.Quantitie;
                            TotalQuantitieOld2.Quantitie = TotalQuantitieOld2.Quantitie + item.QuantityApproved;
                            TotalQuantitieOld2.LastUpdate = DateTime.Now;
                            TotalQuantitieOld2.LastUserUpdate = User.Identity.GetUserName();
                            TotalQuantitiesLog2.NewQuantitie = TotalQuantitieOld2.Quantitie;
                            TotalQuantitiesLog2.LastDateUpdate = DateTime.Now;
                            _context.Add(TotalQuantitiesLog2);
                            //_context.SaveChanges();
                        }
                        else
                        {
                            TotalQuantities TotalQuantitie = new TotalQuantities();
                            TotalQuantitie.ItemID = Convert.ToInt32(item.ItemID);

                            TotalQuantitie.AttributeIds = item.AttributeApprIds;
                            TotalQuantitie.InternalCode = item.InternalCode;
                            TotalQuantitie.AttributeNames = item.AttributeApprNames;

                            TotalQuantitie.WarehouseId = RequestMaster.ToWarehouseID;
                            TotalQuantitie.BarCode = item.BarCode;
                            TotalQuantitie.Quantitie = item.QuantityApproved;
                            TotalQuantitie.ItemStatusID = 1;
                            TotalQuantitie.LastUpdate = DateTime.Now;
                            TotalQuantitie.LastUserUpdate = User.Identity.GetUserName();
                            _context.Add(TotalQuantitie);
                            //_context.SaveChanges();

                            TotalQuantitiesLogs TotalQuantitiesLog = new TotalQuantitiesLogs();
                            TotalQuantitiesLog.TotalQuantitiesId = TotalQuantitie.ID;
                            TotalQuantitiesLog.OldQuantitie = 0;
                            TotalQuantitiesLog.NewQuantitie = item.QuantityApproved;
                            TotalQuantitiesLog.LastDateUpdate = DateTime.Now;

                            _context.Add(TotalQuantitiesLog);

                        }
                    }


                    var CustdysALL = _context.Custdys.Where(a => a.ResForExchRequestDetailID == item.Id && a.Active == true).ToList();
                    foreach (var item2 in CustdysALL)
                    {

                        var CustdyOld = _context.Custdys.Where(a => a.ID == item2.ID).FirstOrDefault();

                        CustdyOld.Active = false;
                        CustdyOld.EndDate = DateTime.Now;
                        CustdyOld.ModifiedDate = DateTime.Now;
                        CustdyOld.ModifiedBy = User.Identity.GetUserName();


                        Custdy Custdys = new Custdy();
                        Custdys.InternalCode = CustdyOld.InternalCode;
                        Custdys.TaxValue = CustdyOld.TaxValue;
                        Custdys.Price = CustdyOld.Price;
                        Custdys.MovementSupplyTypeID = CustdyOld.MovementSupplyTypeID;
                        Custdys.BarCodeInternal = CustdyOld.BarCodeInternal;
                        Custdys.SerialNumber = CustdyOld.SerialNumber;
                        Custdys.FiscalYear = DateTime.Now.Year.ToString();
                        Custdys.NationalID = RequestMaster.NationalID;
                        Custdys.WarehouseID = RequestMaster.ToWarehouseID;
                        Custdys.DepartmentID = RequestMaster.DepartmentID;
                        Custdys.ItemID = Convert.ToInt32(item.ItemID);
                        Custdys.ItemStatusID = CustdyOld.ItemStatusID;
                        Custdys.SupplyDepartmentId = CustdyOld.SupplyDepartmentId;
                        Custdys.Description = CustdyOld.Description;
                        Custdys.AttributeIds = item.AttributeApprIds;
                        Custdys.AttributeNames = item.AttributeApprNames;
                        Custdys.RequestBeneficiaryID = item.RequestMasters.RequestBeneficiaryID;
                        Custdys.Quantity = 1;
                        Custdys.BarCode = item.BarCode;
                        Custdys.Description = item.Description;
                        Custdys.CustdyById = 2;
                        Custdys.TransactionID = RequestMaster.Id;
                        Custdys.ItemsQuantitiesID = ItemQuantitie.ID;
                        Custdys.Active = true;
                        Custdys.StartDate = DateTime.Now;
                        Custdys.CreationDate = DateTime.Now;
                        Custdys.CreatedBy = User.Identity.GetUserName();
                        _context.Add(Custdys);
                        //_context.SaveChanges();
                    }


                    var TotalQuantitieOld = _context.TotalQuantitie.Where(a => a.InternalCode == item.InternalCode && a.WarehouseId == RequestMaster.WarehouseID).FirstOrDefault();

                    if (TotalQuantitieOld != null)
                    {
                        TotalQuantitiesLogs TotalQuantitiesLog = new TotalQuantitiesLogs();
                        TotalQuantitiesLog.TotalQuantitiesId = TotalQuantitieOld.ID;
                        TotalQuantitiesLog.OldQuantitie = TotalQuantitieOld.Quantitie;
                        TotalQuantitieOld.Quantitie = TotalQuantitieOld.Quantitie - item.QuantityApproved;
                        TotalQuantitieOld.LastUpdate = DateTime.Now;
                        TotalQuantitieOld.LastUserUpdate = User.Identity.GetUserName();
                        TotalQuantitiesLog.NewQuantitie = TotalQuantitieOld.Quantitie;
                        TotalQuantitiesLog.LastDateUpdate = DateTime.Now;
                        _context.Add(TotalQuantitiesLog);
                        //_context.SaveChanges();
                    }


                }
                _context.SaveChanges();

                return Json(new { success = 1 });
            }
        }


        public static int GenerateRandomInt(int min, int max)
        {
            int _min = min;//1000;
            int _max = max;// 9999;
            Random _rdm = new Random();
            return _rdm.Next(_min, _max);
        }


        public JsonResult ActionToDelivery(int id)
        {
            RequestMasterLog RequestMasterLogs = new RequestMasterLog();

            var RequestMaster = _context.RequestMasters.Where(a => a.Id == id).FirstOrDefault();
            var RequestDetail = _context.RequestDetail.Where(a => a.RequestID == id && (a.StatusID == 2 || a.StatusID == 3)).ToList();

            Boolean FlagDone = true;
            foreach (var item in RequestDetail)
            {
                if (item.QuantityInventory != item.QuantityApproved)
                {
                    FlagDone = false;
                }
            }

            if (FlagDone == true)
            {
                RequestMasterLogs.StatusIDOld = RequestMaster.StatusID;
                RequestMaster.StatusID = 8;
                RequestMasterLogs.RequestID = RequestMaster.Id;
                RequestMasterLogs.StatusID = RequestMaster.StatusID;
                RequestMasterLogs.CreationDate = DateTime.Now;
                RequestMasterLogs.CreationDate = DateTime.Now;
                RequestMasterLogs.NationalID = User.Identity.GetUserName();
                _context.Add(RequestMasterLogs);

                _context.SaveChanges();
                if (RequestMaster.Mobail is not null && RequestMaster.Mobail.Length == 10)
                {
                    string WarehouseName = _context.Warehouse.Where(a => a.WarehouseID == RequestMaster.WarehouseID).Select(a => a.WarehouseName).FirstOrDefault();

                    //SendMessage(" عزيزي مقدم الطلب تم تجهيز طلب صرف في مستودع " + WarehouseName + " كود تسليم الطلب " + activateCode, RequestMaster.Mobail);
                    SendMessage(" عزيزي مقدم الطلب تم تجهيز طلب صرف برقم  " + id.ToString() + " في " + WarehouseName + " الرجاء تحديد مستلم للطلب ", RequestMaster.Mobail);

                }
                return Json(new { success = 1 });
            }
            else
            {
                return Json(new { success = 2 });
            }
        }


        public JsonResult ActionCancleReq(int ReqID)
        {
            var RequestMasters = _context.RequestMasters.Where(a => a.Id == ReqID).FirstOrDefault();
            var RequestDetails = _context.RequestDetail.Where(a => a.RequestID == ReqID && (a.StatusID == 3 || a.StatusID == 2)).ToList();
            var success = 0;


            if (RequestMasters.StatusID == 8 || RequestMasters.StatusID == 9)
            {
                var CustdysCancle = _context.Custdys.Where(a => a.ResForExchRequestMasterID == ReqID).ToList();
                foreach (var item in CustdysCancle)
                {
                    item.ReservedForExchange = false;
                    item.ResForExchRequestMasterID = 0;
                    item.ResForExchRequestDetailID = 0;
                    //_context.SaveChanges();
                }
            }

            foreach (var item2 in RequestDetails)
            {
                item2.StatusID = 4;
                item2.QuantityInventory = 0;
                item2.QuantityApproved = 0;
                item2.AttributeApprIds = "";
                item2.AttributeApprNames = "";
                _context.SaveChanges();
            }

            RequestMasterLog RequestMasterLogs = new RequestMasterLog();
            RequestMasterLogs.StatusIDOld = RequestMasters.StatusID;
            RequestMasterLogs.RequestID = RequestMasters.Id;
            RequestMasterLogs.StatusID = 10;
            RequestMasterLogs.CreationDate = DateTime.Now;
            RequestMasterLogs.NationalID = User.Identity.GetUserName();
            _context.Add(RequestMasterLogs);

            RequestMasters.StatusID = 10;
            RequestMasters.ModifiedDate = DateTime.Now;
            RequestMasters.ModifiedBy = User.Identity.GetUserName();

            _context.SaveChanges();
            success = 1;

            return Json(new { success = success });
        }


        public JsonResult SendSMSByID(int ID)
        {
            var RequestMaster = _context.RequestMasters.Where(a => a.Id == ID).FirstOrDefault();
            var IsSendSMS = _context.RequestMasterLogs.Where(a => a.RequestID == ID & a.StatusID == 8 && a.StatusIDOld == 8).Count();

            if (IsSendSMS > 0)
            {
                return Json(new { success = 2 });
            }
            else
            {
                if (RequestMaster.Mobail is not null && RequestMaster.Mobail.Length == 10)
                {
                    string WarehouseName = _context.Warehouse.Where(a => a.WarehouseID == RequestMaster.WarehouseID).Select(a => a.WarehouseName).FirstOrDefault();
                    //SendMessage(" عزيزي مقدم الطلب تم تجهيز طلب صرف برقم  " + RequestMaster.Id.ToString() + " في " + WarehouseName + " كود تسليم الطلب : " + RequestMaster.ActivateCode, RequestMaster.Mobail);
                    SendMessage(" عزيزي مقدم الطلب تم تجهيز طلب صرف برقم  " + RequestMaster.Id.ToString() + " في " + WarehouseName + " الرجاء تحديد مستلم للطلب ", RequestMaster.Mobail);
                }
                else
                {
                    return Json(new { success = 3 });
                }
                RequestMasterLog requestMasterLog = new RequestMasterLog();
                requestMasterLog.RequestID = ID;
                requestMasterLog.StatusIDOld = 8;
                requestMasterLog.StatusID = RequestMaster.StatusID;
                requestMasterLog.CreationDate = DateTime.Now;
                requestMasterLog.NationalID = User.Identity.GetUserName();
                _context.Add(requestMasterLog);
                _context.SaveChanges();
                return Json(new { success = 1 });
            }
        }

        public JsonResult SendSMS(string Mobail, int ReqID)
        {



            //SendMessage(" تم تحديد كمية المركبات التي تم طلبها من قبلكم وبإمكانك الآن التوجه لمستودع المركبات في قيادة القوات لإستلامها عن طريق أمين المستودع بعد تسليمه كود التحقق :   6373 ", "0508164379");
            ////SendMessage(" تم تحديد كمية المركبات التي تم طلبها من قبلكم وبإمكانك الآن التوجه لمستودع  مستودع المركبات في قيادة القوات لإستلامها عن طريق أمين المستودع بعد تسليمه كود التحقق :  " + " 6373 ", "0505808252");
            ////SendMessage(" تم تحديد كمية المركبات التي تم طلبها من قبلكم وبإمكانك الآن التوجه لمستودع  مستودع المركبات في قيادة القوات لإستلامها عن طريق أمين المستودع بعد تسليمه كود التحقق :  " + " 6373 ", "0554169466");

            ////SendMessage(" عزيزي الموظف تم تجهيز مركبة لاندكروز نامل الدخول على بوابة المديريه للموافقة على السيارة المحددة ", "0508164379");
            ////SendMessage(" عزيزي الموظف تم تجهيز مركبة لاندكروز نامل الدخول على بوابة المديريه للموافقة على السيارة المحددة ", "0505808252");
            ////SendMessage(" عزيزي الموظف تم تجهيز مركبة لاندكروز نامل الدخول على بوابة المديريه للموافقة على السيارة المحددة ", "0554169466");


            var RequestMaster = _context.RequestMasters.Where(a => a.Id == ReqID).ToList();
            var success = 2;
            foreach (var item in RequestMaster)
            {
                if (item.Mobail is not null && item.Mobail.Length == 10)
                {
                    string WarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.WarehouseID).Select(a => a.WarehouseName).FirstOrDefault();
                    SendMessage(" عزيزي مقدم الطلب تم تجهيز طلب صرف برقم  " + item.Id.ToString() + " في  " + WarehouseName + " كود تسليم الطلب : " + item.ActivateCode, Mobail);

                    RequestMasterLog RequestMasterLogs = new RequestMasterLog();

                    item.Mobail = Mobail;
                    RequestMasterLogs.StatusIDOld = 0;
                    RequestMasterLogs.RequestID = item.Id;
                    RequestMasterLogs.StatusID = item.StatusID;
                    RequestMasterLogs.CreationDate = DateTime.Now;
                    RequestMasterLogs.NationalID = User.Identity.GetUserName();
                    _context.Add(RequestMasterLogs);
                    _context.SaveChanges();
                    success = 1;
                }
            }

            return Json(new { success = 1 });
        }
        public JsonResult ActionFromWarehoseMangerToDelivery(int id)
        {
            RequestMasterLog RequestMasterLogs = new RequestMasterLog();

            var RequestMaster = _context.RequestMasters.Where(a => a.Id == id).FirstOrDefault();

            RequestMasterLogs.StatusIDOld = RequestMaster.StatusID;
            //string activateCode = GenerateRandomInt(1000, 9999).ToString();
            RequestMaster.StatusID = 3;
            //RequestMaster.ActivateCode = activateCode;
            RequestMasterLogs.RequestID = RequestMaster.Id;
            RequestMasterLogs.StatusID = RequestMaster.StatusID;
            RequestMasterLogs.CreationDate = DateTime.Now;
            RequestMasterLogs.NationalID = User.Identity.GetUserName();
            _context.Add(RequestMasterLogs);
            _context.SaveChanges();



            return Json(new { success = 1 });
        }
        public JsonResult ActionFromWarehouseLogisticsManagerToOwnerAuthority(int id)
        {
            RequestMasterLog RequestMasterLogs = new RequestMasterLog();

            var RequestMaster = _context.RequestMasters.Where(a => a.Id == id).FirstOrDefault();

            RequestMasterLogs.StatusIDOld = RequestMaster.StatusID;
            //string activateCode = GenerateRandomInt(1000, 9999).ToString();
            RequestMaster.StatusID = 9;
            //RequestMaster.ActivateCode = activateCode;
            RequestMasterLogs.RequestID = RequestMaster.Id;
            RequestMasterLogs.StatusID = RequestMaster.StatusID;
            RequestMasterLogs.CreationDate = DateTime.Now;
            RequestMasterLogs.NationalID = User.Identity.GetUserName();
            _context.Add(RequestMasterLogs);
            _context.SaveChanges();



            return Json(new { success = 1 });
        }
        public JsonResult ActionFromOwnerToWarehoseManger(int id)
        {
            RequestMasterLog RequestMasterLogs = new RequestMasterLog();

            var RequestMaster = _context.RequestMasters.Where(a => a.Id == id).FirstOrDefault();

            RequestMasterLogs.StatusIDOld = RequestMaster.StatusID;
            //string activateCode = GenerateRandomInt(1000, 9999).ToString();
            RequestMaster.StatusID = 11;
            //RequestMaster.ActivateCode = activateCode;
            RequestMasterLogs.RequestID = RequestMaster.Id;
            RequestMasterLogs.StatusID = RequestMaster.StatusID;
            RequestMasterLogs.CreationDate = DateTime.Now;
            RequestMasterLogs.NationalID = User.Identity.GetUserName();
            _context.Add(RequestMasterLogs);
            _context.SaveChanges();



            return Json(new { success = 1 });
        }
        public JsonResult ActionFromOwnerToDelivery(int id)
        {
            RequestMasterLog RequestMasterLogs = new RequestMasterLog();

            var RequestMaster = _context.RequestMasters.Where(a => a.Id == id).FirstOrDefault();

            RequestMasterLogs.StatusIDOld = RequestMaster.StatusID;
            string activateCode = GenerateRandomInt(1000, 9999).ToString();
            RequestMaster.StatusID = 8;
            RequestMaster.ActivateCode = activateCode;
            RequestMasterLogs.RequestID = RequestMaster.Id;
            RequestMasterLogs.StatusID = RequestMaster.StatusID;
            RequestMasterLogs.CreationDate = DateTime.Now;
            RequestMasterLogs.NationalID = User.Identity.GetUserName();
            _context.Add(RequestMasterLogs);
            _context.SaveChanges();

            if (RequestMaster.Mobail is not null && RequestMaster.Mobail.Length == 10)
            {
                string WarehouseName = _context.Warehouse.Where(a => a.WarehouseID == RequestMaster.WarehouseID).Select(a => a.WarehouseName).FirstOrDefault();

                //SendMessage(" عزيزي مقدم الطلب تم تجهيز طلب صرف في مستودع " + WarehouseName + " كود تسليم الطلب " + activateCode, RequestMaster.Mobail);
                SendMessage(" عزيزي مقدم الطلب تم تجهيز طلب صرف برقم  " + id.ToString() + " في " + WarehouseName + " كود تسليم الطلب : " + activateCode, RequestMaster.Mobail);

            }

            return Json(new { success = 1 });
        }
        public JsonResult AddChild(int ChildItemID, int RequestID, int RequestPrntId, long Quan)
        {
            RequestDetail AddRequestDetail = new RequestDetail();

            var success = 1;

            var ItemById = _context.Item.Where(a => a.ItemID == ChildItemID).FirstOrDefault();
            var RequestMasters = _context.RequestMasters.Where(a => a.Id == RequestID).FirstOrDefault();
            var RequestDetails = _context.RequestDetail.Where(a => a.Id == RequestPrntId).FirstOrDefault();


            AddRequestDetail.Quantity = Quan;
            AddRequestDetail.StatusID = 1;
            AddRequestDetail.ItemID = ChildItemID;
            AddRequestDetail.GroupID = ItemById.GroupId;
            AddRequestDetail.RequestID = RequestMasters.Id;
            AddRequestDetail.UnitID = ItemById.MensurationRequestsID;
            AddRequestDetail.ReasonRefuseID = 1;
            AddRequestDetail.CreatedBy = User.Identity.GetUserName();
            AddRequestDetail.CreationDate = DateTime.Now;
            _context.RequestDetail.Add(AddRequestDetail);
            try
            {
                _context.SaveChanges();
            }
            catch (Exception e)
            {

            }

            return Json(new { success });
        }


        public JsonResult ActionDetail(int idDetail, int warehouseid, int statusId, long qtyapprove, int reasonrefuse, int attrebuteValuesID, string attrebuteValuesName, string Description, string Notes)
        {
            RequestMasterLog RequestMasterLogs = new RequestMasterLog();
            RequestDetailsLog RequestDetailsLogs = new RequestDetailsLog();

            var success = 1;
            string message = "";
            var RequestDetails = _context.RequestDetail.Where(a => a.Id == idDetail).FirstOrDefault();
            var RequestMaster = _context.RequestMasters.Where(a => a.Id == RequestDetails.RequestID).FirstOrDefault();


            var TotalQuantitieAttIDs = _context.TotalQuantitie.Where(a => a.ID == attrebuteValuesID).FirstOrDefault();
            var RequestDetailsCount = 0;
            if (TotalQuantitieAttIDs is not null)
            {
                RequestDetailsCount = _context.RequestDetail.Where(a => a.Id != idDetail && a.RequestID == RequestDetails.RequestID && a.ItemID == RequestDetails.ItemID && a.AttributeApprIds == TotalQuantitieAttIDs.AttributeIds && (a.StatusID == 3 || a.StatusID == 2)).Count();
            }

            if (RequestDetailsCount > 0)
            {
                success = 4;
                return Json(new { success });
            }
            RequestDetailsLogs.StatusIDOld = (int)RequestDetails.StatusID;
            RequestDetails.Description = Description;
            RequestDetails.StatusID = statusId;
            RequestDetails.QuantityApproved = qtyapprove;
            RequestDetails.ModifiedBy = User.Identity.GetUserName();
            RequestDetails.ModifiedDate = DateTime.Now;
            RequestDetails.Notes2 = Notes;

            if ((int)statusId == 2 || (int)statusId == 3)
            {
                RequestDetails.BarCode = TotalQuantitieAttIDs.BarCode;
                RequestDetails.InternalCode = TotalQuantitieAttIDs.InternalCode;
                RequestDetails.AttributeApprIds = TotalQuantitieAttIDs.AttributeIds;
                RequestDetails.AttributeApprNames = attrebuteValuesName;
            }

            if (RequestMaster.WarehouseID != warehouseid && statusId != 4)
            {
                RequestMaster.WarehouseID = warehouseid;
            }

            ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseID == RequestMaster.WarehouseID), "WarehouseID", "WarehouseName");
            if (statusId == 4)
            {
                RequestDetails.ReasonRefuseID = reasonrefuse;
            }
            _context.SaveChanges();

            RequestDetailsLogs.RequestMasterID = RequestDetails.RequestID;
            RequestDetailsLogs.RequestDetailsID = RequestDetails.Id;
            RequestDetailsLogs.StatusID = statusId;
            RequestDetailsLogs.CreationDate = DateTime.Now;
            RequestDetailsLogs.NationalID = User.Identity.GetUserName();
            _context.Add(RequestDetailsLogs);
            _context.SaveChanges();

            var RequestDetails2 = _context.RequestDetail.Where(a => a.RequestID == RequestDetails.RequestID && a.StatusID == 1).Count();
            var RequestDetails3 = _context.RequestDetail.Where(a => a.RequestID == RequestDetails.RequestID && (a.StatusID == 2 || a.StatusID == 3)).Count();
            var RequestDetails5 = _context.RequestDetail.Where(a => a.RequestID == RequestDetails.RequestID && a.StatusID == 4).Count();
            message = "تم حفظ الإجراء على الصنف";
            _context.SaveChanges();
            return Json(new { success = success,  message = message });
           
        }



        [HttpPost]
        public JsonResult ApproveRequest(int id)
        {
            try
            {
                RequestMasterLog RequestMasterLogs = new RequestMasterLog();
                var success = 0;
                int statusId = 0;
                string message = "";

                var RequestMaster = _context.RequestMasters.Where(a => a.Id == id).FirstOrDefault();

                if (RequestMaster == null)
                {
                    return Json(new { success = false, message = "الطلب غير موجود" });
                }

                var RequestDetails = _context.RequestDetail.Where(a => a.RequestID == id).ToList();

                //foreach (var detail in RequestDetails)
                //{
                //    detail.StatusID = statusId;
                //    detail.ModifiedBy = User.Identity.Name;
                //    detail.ModifiedDate = DateTime.Now;
                //}

                var RequestDetails2 = _context.RequestDetail.Where(a => a.RequestID == id && a.StatusID == 1).Count();
                var RequestDetails3 = _context.RequestDetail.Where(a => a.RequestID == id && (a.StatusID == 2 || a.StatusID == 3)).Count();
                var RequestDetails5 = _context.RequestDetail.Where(a => a.RequestID == id && a.StatusID == 4).Count();
                if (RequestDetails2 > 0 )
                {
                    success = 3;
                    message = "يجب اتخاذ اجراء على جميع الاصناف قبل  الموافقة عليه";
                }
                else
                {               
                if (RequestDetails2 == 0 && RequestDetails3 != 0)
                {
                    RequestMasterLogs.StatusIDOld = RequestMaster.StatusID;
                    success = 2;
                    if (RequestMaster.StatusID == 2)
                    {
                        RequestMaster.StatusID = 12;
                        message = "تم ارسال الطلبات الموافق عليها الى مدير المستودعات والتموين";
                    }
                    else if (RequestMaster.StatusID == 12)
                    {
                        RequestMaster.StatusID = 9;
                        success = 5;
                        message = "تم ارسال الطلبات الموافق عليها الى صاحب الصلاحية";
                    }
                    else if (RequestMaster.StatusID == 9)
                    {
                        RequestMaster.StatusID = 11;
                        success = 6;
                        message = "تم ارسال الطلبات الموافق عليها الى مدير المستودع";
                    }

                    RequestMasterLogs.RequestID = id;
                    RequestMasterLogs.StatusID = RequestMaster.StatusID;
                    RequestMasterLogs.CreationDate = DateTime.Now;
                    RequestMasterLogs.NationalID = User.Identity.GetUserName();
                    _context.Add(RequestMasterLogs);
                }
                else if (RequestDetails2 == 0 && RequestDetails3 == 0)
                {
                    RequestMasterLogs.StatusIDOld = RequestMaster.StatusID;


                    if (RequestMaster.StatusID == 2)
                    {
                        RequestMaster.StatusID = 5;
                        success = 3;
                        message = "تم رفض جميع الطلبات";
                    }
                    else if (RequestMaster.StatusID == 12)
                    {
                        RequestMaster.StatusID = 13;
                        success = 13;
                        message = "تم رفض جميع الطلبات";
                    }
                    else if (RequestMaster.StatusID == 9)
                    {
                        RequestMaster.StatusID = 14;
                        success = 14;
                        message = "تم رفض جميع الطلبات";
                    }

                    RequestMasterLogs.RequestID = id;
                    RequestMasterLogs.StatusID = RequestMaster.StatusID;
                    RequestMasterLogs.CreationDate = DateTime.Now;
                    RequestMasterLogs.NationalID = User.Identity.GetUserName();
                    _context.Add(RequestMasterLogs);
                }
                _context.SaveChanges();
                }
                return Json(new { success = success, statusId = statusId, message = message });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "حدث خطأ: " + ex.Message });
            }
        }

        public async Task<IActionResult> InventoryControllerList(int Pages, int Takes, int searchText, string searchval, string NationalID, int ItemId, int GroupId)
        {
            //long[] MngWarehouseIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.WarehouseOfficialTypeID == 14).Select(a => a.WarehouseID).ToArray();
            int[] SupplyDepartmentIds = _context.WarehouseExchangeOfficer.Where(a => a.NationalID == User.Identity.GetUserName() && a.Active == true).Select(a => a.SupplyDepartmentId).ToArray();

            long[] WarehouseIDs = _context.WarehouseExchangeOfficer.Where(a => a.NationalID == User.Identity.GetUserName() && a.Active == true).Select(a => a.WarehousesId).ToArray();



            Paging pg = new Paging(_httpContextAccessor);
            int offset = 1;
            int skip = 0;
            string paging;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.StatusID == 2 && ((WarehouseIDs.Contains(x.WarehouseID) && SupplyDepartmentIds.Contains(x.SupplyDepartmentsID)) || User.Identity.GetUserName() == "1111111111")).Count();
                var data = (await _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.StatusID == 2 && ((WarehouseIDs.Contains(x.WarehouseID) && SupplyDepartmentIds.Contains(x.SupplyDepartmentsID)) || User.Identity.GetUserName() == "1111111111")).OrderByDescending(x => x.Id)
                .Join(
                     _context.HR_Employees,  // inner sequence 
                     e => e.NationalID,    // outerKeySelector
                     hr => EF.Functions.Collate(hr.nationalid, "SQL_Latin1_General_CP1_CI_AS"),  // innerKeySelector
                     (e, hr) => new RequestMaster() // result selector
                     {
                         Id = e.Id,
                         NationalID = e.NationalID,
                         StatusName = e.RequestStatuss.StatusName,
                         RequestBeneficiaryID = e.RequestBeneficiaryID,
                         RequestBeneficiaryName = e.RequestBeneficiarys.BeneficiaryName,
                         FullName = hr.name,
                         UploadAttach = e.UploadAttach,
                         CreationDate = e.CreationDate,
                         DepartmentID = hr.hrmjrstid,
                         WarehouseID = e.WarehouseID,
                         DepartmentName2 = e.DepartmentName2,
                         DepartmentName1 = e.DepartmentName1,
                         DepartmentName = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == hr.hrmjrstid).Select(a => a.Sec_unt_Nm).FirstOrDefault(),
                         ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == e.ToWarehouseID).Select(a => a.WarehouseName).FirstOrDefault()
                     }).ToListAsync()).Skip(skip).Take(Takes);

                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            if (searchText == 2)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                int[] RequestIDs = _context.RequestDetail.Where(a => a.RequestMasters.StatusID == 2 && ((WarehouseIDs.Contains(a.RequestMasters.WarehouseID) && SupplyDepartmentIds.Contains(a.RequestMasters.SupplyDepartmentsID))) && a.ItemID == ItemId).Select(a => a.RequestID).ToArray();
                int[] GroupRequestIDs = _context.RequestDetail.Where(a => a.RequestMasters.StatusID == 2 && ((WarehouseIDs.Contains(a.RequestMasters.WarehouseID) && SupplyDepartmentIds.Contains(a.RequestMasters.SupplyDepartmentsID))) && a.Item.GroupId == GroupId).Select(a => a.RequestID).ToArray();


                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 2 && ((WarehouseIDs.Contains(x.WarehouseID) && SupplyDepartmentIds.Contains(x.SupplyDepartmentsID)) || User.Identity.GetUserName() == "1111111111") && (x.NationalID == NationalID || NationalID == null) && (RequestIDs.Contains(x.Id) || RequestIDs.Count() == 0) && (GroupRequestIDs.Contains(x.Id) || GroupRequestIDs.Count() == 0)).Count();
                var data = (await _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 2 && ((WarehouseIDs.Contains(x.WarehouseID) && SupplyDepartmentIds.Contains(x.SupplyDepartmentsID)) || User.Identity.GetUserName() == "1111111111") && (x.NationalID == NationalID || NationalID == null) && (RequestIDs.Contains(x.Id) || RequestIDs.Count() == 0) && (GroupRequestIDs.Contains(x.Id) || GroupRequestIDs.Count() == 0)).OrderByDescending(x => x.Id)
                .Join(
                     _context.HR_Employees,  // inner sequence 
                     e => e.NationalID,    // outerKeySelector
                     hr => EF.Functions.Collate(hr.nationalid, "SQL_Latin1_General_CP1_CI_AS"),  // innerKeySelector
                     (e, hr) => new RequestMaster() // result selector
                     {
                         Id = e.Id,
                         NationalID = e.NationalID,
                         StatusName = e.RequestStatuss.StatusName,
                         RequestBeneficiaryID = e.RequestBeneficiaryID,
                         RequestBeneficiaryName = e.RequestBeneficiarys.BeneficiaryName,
                         FullName = hr.name,
                         UploadAttach = e.UploadAttach,
                         CreationDate = e.CreationDate,
                         DepartmentID = hr.hrmjrstid,
                         DepartmentName2 = e.DepartmentName2,
                         DepartmentName1 = e.DepartmentName1,
                         WarehouseID = e.WarehouseID,
                         DepartmentName = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == hr.hrmjrstid).Select(a => a.Sec_unt_Nm).FirstOrDefault(),
                         ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == e.ToWarehouseID).Select(a => a.WarehouseName).FirstOrDefault(),
                         SendSMS = User.Identity.GetUserName()
                     }).ToListAsync()).Skip(skip).Take(Takes);

                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 2 && ((WarehouseIDs.Contains(x.WarehouseID) && SupplyDepartmentIds.Contains(x.SupplyDepartmentsID)) || User.Identity.GetUserName() == "1111111111")).Count();
                var data = (await _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 2 && ((WarehouseIDs.Contains(x.WarehouseID) && SupplyDepartmentIds.Contains(x.SupplyDepartmentsID)) || User.Identity.GetUserName() == "1111111111")).OrderByDescending(x => x.Id)
                .Join(
                     _context.HR_Employees,  // inner sequence 
                     e => e.NationalID,    // outerKeySelector
                     hr => EF.Functions.Collate(hr.nationalid, "SQL_Latin1_General_CP1_CI_AS"),  // innerKeySelector
                     (e, hr) => new RequestMaster() // result selector
                     {
                         Id = e.Id,
                         NationalID = e.NationalID,
                         StatusName = e.RequestStatuss.StatusName,
                         RequestBeneficiaryID = e.RequestBeneficiaryID,
                         RequestBeneficiaryName = e.RequestBeneficiarys.BeneficiaryName,
                         FullName = hr.name,
                         UploadAttach = e.UploadAttach,
                         CreationDate = e.CreationDate,
                         DepartmentID = hr.hrmjrstid,
                         DepartmentName2 = e.DepartmentName2,
                         DepartmentName1 = e.DepartmentName1,
                         WarehouseID = e.WarehouseID,
                         DepartmentName = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == hr.hrmjrstid).Select(a => a.Sec_unt_Nm).FirstOrDefault(),
                         ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == e.ToWarehouseID).Select(a => a.WarehouseName).FirstOrDefault()
                     }).ToListAsync()).Skip(skip).Take(Takes);

                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
        }

        public async Task<IActionResult> UnderPrepaaringList1(int Pages, int Takes, int searchText, string searchval, string NationalID, int ItemId, int GroupId)
        {
            long[] WarehouseID = null;
            var data1 = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() || User.Identity.GetUserName() == "1111111111" && (a.WarehouseOfficialTypeID == 5 || a.WarehouseOfficialTypeID == 10)).Select(a => a.WarehouseID).ToList();
            WarehouseID = data1.ToArray();

            Paging pg = new Paging(_httpContextAccessor);
            int offset = 1;
            int skip = 0;
            string paging;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.ItemsGroup).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.StatusID == 3 && (WarehouseID == null || WarehouseID.Contains(x.WarehouseID))).Count();

                var data = (await _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.ItemsGroup).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.StatusID == 3 && (WarehouseID == null || WarehouseID.Contains(x.WarehouseID))).OrderByDescending(x => x.Id)
                .Join(
                     _context.HR_Employees,  // inner sequence 
                     e => e.NationalID,    // outerKeySelector
                     hr => EF.Functions.Collate(hr.nationalid, "SQL_Latin1_General_CP1_CI_AS"),  // innerKeySelector
                     (e, hr) => new RequestMaster() // result selector
                     {
                         Id = e.Id,
                         NationalID = e.NationalID,
                         StatusName = e.RequestStatuss.StatusName,
                         ItemsGroupName = e.ItemsGroup.ItemsGroupName,
                         RequestBeneficiaryID = e.RequestBeneficiaryID,
                         RequestBeneficiaryName = e.RequestBeneficiarys.BeneficiaryName,
                         FullName = hr.name,
                         UploadAttach = e.UploadAttach,
                         DepartmentName = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == hr.hrmjrstid).Select(a => a.Sec_unt_Nm).FirstOrDefault(),
                         ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == e.ToWarehouseID).Select(a => a.WarehouseName).FirstOrDefault()
                     }).ToListAsync()).Skip(skip).Take(Takes);

                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;

                return View(data);
            }
            if (searchText == 2)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                int[] RequestIDs = _context.RequestDetail.Where(a => a.RequestMasters.StatusID == 3 && a.ItemID == ItemId).Select(a => a.RequestID).ToArray();
                int[] GroupRequestIDs = _context.RequestDetail.Where(a => a.RequestMasters.StatusID == 3 && a.Item.GroupId == GroupId).Select(a => a.RequestID).ToArray();


                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.ItemsGroup).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 3 && (WarehouseID == null || WarehouseID.Contains(x.WarehouseID)) && (x.NationalID == NationalID || NationalID == null) && (RequestIDs.Contains(x.Id) || RequestIDs.Count() == 0) && (GroupRequestIDs.Contains(x.Id) || GroupRequestIDs.Count() == 0)).Count();
                var data = (await _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.ItemsGroup).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 3 && (WarehouseID == null || WarehouseID.Contains(x.WarehouseID)) && (x.NationalID == NationalID || NationalID == null) && (RequestIDs.Contains(x.Id) || RequestIDs.Count() == 0) && (GroupRequestIDs.Contains(x.Id) || GroupRequestIDs.Count() == 0)).OrderByDescending(x => x.Id)
                .Join(
                     _context.HR_Employees,  // inner sequence 
                     e => e.NationalID,    // outerKeySelector
                     hr => EF.Functions.Collate(hr.nationalid, "SQL_Latin1_General_CP1_CI_AS"),  // innerKeySelector
                     (e, hr) => new RequestMaster() // result selector
                     {
                         Id = e.Id,
                         NationalID = e.NationalID,
                         StatusName = e.RequestStatuss.StatusName,
                         ItemsGroupName = e.ItemsGroup.ItemsGroupName,
                         RequestBeneficiaryID = e.RequestBeneficiaryID,
                         RequestBeneficiaryName = e.RequestBeneficiarys.BeneficiaryName,
                         FullName = hr.name,
                         UploadAttach = e.UploadAttach,
                         DepartmentName = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == hr.hrmjrstid).Select(a => a.Sec_unt_Nm).FirstOrDefault(),
                         ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == e.ToWarehouseID).Select(a => a.WarehouseName).FirstOrDefault(),
                         SendSMS = User.Identity.GetUserName()
                     }).ToListAsync()).Skip(skip).Take(Takes);

                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.ItemsGroup).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 3 && (WarehouseID == null || WarehouseID.Contains(x.WarehouseID))).Count();
                var data = (await _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.ItemsGroup).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 3 && (WarehouseID == null || WarehouseID.Contains(x.WarehouseID))).OrderByDescending(x => x.Id)
                    .Join(
                         _context.HR_Employees,  // inner sequence 
                         e => e.NationalID,    // outerKeySelector
                         hr => EF.Functions.Collate(hr.nationalid, "SQL_Latin1_General_CP1_CI_AS"),  // innerKeySelector
                         (e, hr) => new RequestMaster() // result selector
                         {
                             Id = e.Id,
                             NationalID = e.NationalID,
                             StatusName = e.RequestStatuss.StatusName,
                             ItemsGroupName = e.ItemsGroup.ItemsGroupName,
                             RequestBeneficiaryID = e.RequestBeneficiaryID,
                             RequestBeneficiaryName = e.RequestBeneficiarys.BeneficiaryName,
                             FullName = hr.name,
                             UploadAttach = e.UploadAttach,
                             DepartmentName = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == hr.hrmjrstid).Select(a => a.Sec_unt_Nm).FirstOrDefault(),
                             ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == e.ToWarehouseID).Select(a => a.WarehouseName).FirstOrDefault()
                         }).ToListAsync()).Skip(skip).Take(Takes);

                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
        }


        public async Task<IActionResult> OwnerAuthorityList(int Pages, int Takes, int searchText, string searchval)
        {
            long[] WarehouseID = null;
            var data1 = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.WarehouseOfficialTypeID == 17 || (User.Identity.GetUserName() == "1111111111")).Select(a => a.WarehouseID).ToList();
            WarehouseID = data1.ToArray();

            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.StatusID == 9 && (WarehouseID == null || WarehouseID.Contains(x.WarehouseID))).Count();

                var data = (await _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.StatusID == 9 && (WarehouseID == null || WarehouseID.Contains(x.WarehouseID))).OrderByDescending(x => x.Id)
                .Join(
                     _context.HR_Employees,  // inner sequence 
                     e => e.NationalID,    // outerKeySelector
                     hr => EF.Functions.Collate(hr.nationalid, "SQL_Latin1_General_CP1_CI_AS"),  // innerKeySelector
                     (e, hr) => new RequestMaster() // result selector
                     {
                         Id = e.Id,
                         NationalID = e.NationalID,
                         StatusName = e.RequestStatuss.StatusName,
                         RequestBeneficiaryID = e.RequestBeneficiaryID,
                         RequestBeneficiaryName = e.RequestBeneficiarys.BeneficiaryName,
                         FullName = hr.name,
                         UploadAttach = e.UploadAttach,
                         DepartmentName = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == hr.hrmjrstid).Select(a => a.Sec_unt_Nm).FirstOrDefault(),
                         ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == e.ToWarehouseID).Select(a => a.WarehouseName).FirstOrDefault(),
                         SendSMS = User.Identity.GetUserName()
                     }).ToListAsync()).Skip(skip).Take(Takes);
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 9 && (WarehouseID == null || WarehouseID.Contains(x.WarehouseID))).Count();
                var data = (await _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 9 && (WarehouseID == null || WarehouseID.Contains(x.WarehouseID))).OrderByDescending(x => x.Id)
                .Join(
                     _context.HR_Employees,  // inner sequence 
                     e => e.NationalID,    // outerKeySelector
                     hr => EF.Functions.Collate(hr.nationalid, "SQL_Latin1_General_CP1_CI_AS"),  // innerKeySelector
                     (e, hr) => new RequestMaster() // result selector
                     {
                         Id = e.Id,
                         NationalID = e.NationalID,
                         StatusName = e.RequestStatuss.StatusName,
                         RequestBeneficiaryID = e.RequestBeneficiaryID,
                         RequestBeneficiaryName = e.RequestBeneficiarys.BeneficiaryName,
                         FullName = hr.name,
                         UploadAttach = e.UploadAttach,
                         DepartmentName = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == hr.hrmjrstid).Select(a => a.Sec_unt_Nm).FirstOrDefault(),
                         ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == e.ToWarehouseID).Select(a => a.WarehouseName).FirstOrDefault(),
                         SendSMS = User.Identity.GetUserName()
                     }).ToListAsync()).Skip(skip).Take(Takes);
                return View(data);
            }
        }
        public async Task<IActionResult> WarehouseMangerList(int Pages, int Takes, int searchText, string searchval)
        {
            long[] WarehouseID = null;
            var data1 = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.WarehouseOfficialTypeID == 4 || (User.Identity.GetUserName() == "1111111111")).Select(a => a.WarehouseID).ToList();
            WarehouseID = data1.ToArray();

            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.StatusID == 11 && (WarehouseID == null || WarehouseID.Contains(x.WarehouseID))).Count();

                var data = (await _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.StatusID == 11 && (WarehouseID == null || WarehouseID.Contains(x.WarehouseID))).OrderByDescending(x => x.Id)
                .Join(
                     _context.HR_Employees,  // inner sequence 
                     e => e.NationalID,    // outerKeySelector
                     hr => EF.Functions.Collate(hr.nationalid, "SQL_Latin1_General_CP1_CI_AS"),  // innerKeySelector
                     (e, hr) => new RequestMaster() // result selector
                     {
                         Id = e.Id,
                         NationalID = e.NationalID,
                         StatusName = e.RequestStatuss.StatusName,
                         RequestBeneficiaryID = e.RequestBeneficiaryID,
                         RequestBeneficiaryName = e.RequestBeneficiarys.BeneficiaryName,
                         FullName = hr.name,
                         UploadAttach = e.UploadAttach,
                         DepartmentName = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == hr.hrmjrstid).Select(a => a.Sec_unt_Nm).FirstOrDefault(),
                         ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == e.ToWarehouseID).Select(a => a.WarehouseName).FirstOrDefault(),
                         SendSMS = User.Identity.GetUserName()
                     }).ToListAsync()).Skip(skip).Take(Takes);
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 11 && (WarehouseID == null || WarehouseID.Contains(x.WarehouseID))).Count();
                var data = (await _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 11 && (WarehouseID == null || WarehouseID.Contains(x.WarehouseID))).OrderByDescending(x => x.Id)
                .Join(
                     _context.HR_Employees,  // inner sequence 
                     e => e.NationalID,    // outerKeySelector
                     hr => EF.Functions.Collate(hr.nationalid, "SQL_Latin1_General_CP1_CI_AS"),  // innerKeySelector
                     (e, hr) => new RequestMaster() // result selector
                     {
                         Id = e.Id,
                         NationalID = e.NationalID,
                         StatusName = e.RequestStatuss.StatusName,
                         RequestBeneficiaryID = e.RequestBeneficiaryID,
                         RequestBeneficiaryName = e.RequestBeneficiarys.BeneficiaryName,
                         FullName = hr.name,
                         UploadAttach = e.UploadAttach,
                         DepartmentName = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == hr.hrmjrstid).Select(a => a.Sec_unt_Nm).FirstOrDefault(),
                         ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == e.ToWarehouseID).Select(a => a.WarehouseName).FirstOrDefault(),
                         SendSMS = User.Identity.GetUserName()
                     }).ToListAsync()).Skip(skip).Take(Takes);
                return View(data);
            }
        }
        public async Task<IActionResult> WarehouseLogisticsManagerList(int Pages, int Takes, int searchText, string searchval)
        {
            long[] WarehouseID = null;
            var data1 = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.WarehouseOfficialTypeID == 4 || (User.Identity.GetUserName() == "1111111111")).Select(a => a.WarehouseID).ToList();
            WarehouseID = data1.ToArray();

            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.StatusID == 12 && (WarehouseID == null || WarehouseID.Contains(x.WarehouseID))).Count();

                var data = (await _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.StatusID == 12 && (WarehouseID == null || WarehouseID.Contains(x.WarehouseID))).OrderByDescending(x => x.Id)
                .Join(
                     _context.HR_Employees,  // inner sequence 
                     e => e.NationalID,    // outerKeySelector
                     hr => EF.Functions.Collate(hr.nationalid, "SQL_Latin1_General_CP1_CI_AS"),  // innerKeySelector
                     (e, hr) => new RequestMaster() // result selector
                     {
                         Id = e.Id,
                         NationalID = e.NationalID,
                         StatusName = e.RequestStatuss.StatusName,
                         RequestBeneficiaryID = e.RequestBeneficiaryID,
                         RequestBeneficiaryName = e.RequestBeneficiarys.BeneficiaryName,
                         FullName = hr.name,
                         UploadAttach = e.UploadAttach,
                         DepartmentName = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == hr.hrmjrstid).Select(a => a.Sec_unt_Nm).FirstOrDefault(),
                         ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == e.ToWarehouseID).Select(a => a.WarehouseName).FirstOrDefault(),
                         SendSMS = User.Identity.GetUserName()
                     }).ToListAsync()).Skip(skip).Take(Takes);
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 12 && (WarehouseID == null || WarehouseID.Contains(x.WarehouseID))).Count();
                var data = (await _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 12 && (WarehouseID == null || WarehouseID.Contains(x.WarehouseID))).OrderByDescending(x => x.Id)
                .Join(
                     _context.HR_Employees,  // inner sequence 
                     e => e.NationalID,    // outerKeySelector
                     hr => EF.Functions.Collate(hr.nationalid, "SQL_Latin1_General_CP1_CI_AS"),  // innerKeySelector
                     (e, hr) => new RequestMaster() // result selector
                     {
                         Id = e.Id,
                         NationalID = e.NationalID,
                         StatusName = e.RequestStatuss.StatusName,
                         RequestBeneficiaryID = e.RequestBeneficiaryID,
                         RequestBeneficiaryName = e.RequestBeneficiarys.BeneficiaryName,
                         FullName = hr.name,
                         UploadAttach = e.UploadAttach,
                         DepartmentName = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == hr.hrmjrstid).Select(a => a.Sec_unt_Nm).FirstOrDefault(),
                         ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == e.ToWarehouseID).Select(a => a.WarehouseName).FirstOrDefault(),
                         SendSMS = User.Identity.GetUserName()
                     }).ToListAsync()).Skip(skip).Take(Takes);
                return View(data);
            }
        }

        public IActionResult UnderPrepaaringList(int Pages, int Takes, int searchText, string searchval)
        {
            var Data = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).FirstOrDefault();

            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.StatusID == 3).Count();
                var data = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.StatusID == 3).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToList();
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 3).Count();
                var data = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 3).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToList();
                return View(data);
            }
        }

        public async Task<IActionResult> DeliveryList(int Pages, int Takes, int searchText, string searchval, string NationalID, int ItemId, int GroupId)
        {
            long[] WarehouseID = null;
            var data1 = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() || User.Identity.GetUserName() == "1111111111" && (a.WarehouseOfficialTypeID == 5 || a.WarehouseOfficialTypeID == 10)).Select(a => a.WarehouseID).ToList();
            WarehouseID = data1.ToArray();

            Paging pg = new Paging(_httpContextAccessor);
            int offset = 1;
            int skip = 0;
            string paging;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.StatusID == 8 && (WarehouseID == null || WarehouseID.Contains(x.WarehouseID))).Count();
                var data = (await _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.StatusID == 8 && (WarehouseID == null || WarehouseID.Contains(x.WarehouseID))).OrderByDescending(x => x.Id)
                .Join(
                     _context.HR_Employees,  // inner sequence 
                     e => e.NationalID,    // outerKeySelector
                     hr => EF.Functions.Collate(hr.nationalid, "SQL_Latin1_General_CP1_CI_AS"),  // innerKeySelector
                     (e, hr) => new RequestMaster() // result selector
                     {
                         Id = e.Id,
                         NationalID = e.NationalID,
                         StatusName = e.RequestStatuss.StatusName,
                         RequestBeneficiaryID = e.RequestBeneficiaryID,
                         RequestBeneficiaryName = e.RequestBeneficiarys.BeneficiaryName,
                         FullName = hr.name,
                         UploadAttach = e.UploadAttach,
                         NameRecipient = e.NameRecipient,
                         DepartmentName = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == hr.hrmjrstid).Select(a => a.Sec_unt_Nm).FirstOrDefault(),
                         ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == e.ToWarehouseID).Select(a => a.WarehouseName).FirstOrDefault(),
                         SendSMS = User.Identity.GetUserName()
                     }).ToListAsync()).Skip(skip).Take(Takes);

                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            if (searchText == 2)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                int[] RequestIDs = _context.RequestDetail.Where(a => a.RequestMasters.StatusID == 8 && a.ItemID == ItemId).Select(a => a.RequestID).ToArray();
                int[] GroupRequestIDs = _context.RequestDetail.Where(a => a.RequestMasters.StatusID == 8 && a.Item.GroupId == GroupId).Select(a => a.RequestID).ToArray();


                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 8 && (WarehouseID == null || WarehouseID.Contains(x.WarehouseID)) && (x.NationalID == NationalID || NationalID == null) && (RequestIDs.Contains(x.Id) || RequestIDs.Count() == 0) && (GroupRequestIDs.Contains(x.Id) || GroupRequestIDs.Count() == 0)).Count();
                var data = (await _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 8 && (WarehouseID == null || WarehouseID.Contains(x.WarehouseID)) && (x.NationalID == NationalID || NationalID == null) && (RequestIDs.Contains(x.Id) || RequestIDs.Count() == 0) && (GroupRequestIDs.Contains(x.Id) || GroupRequestIDs.Count() == 0)).OrderByDescending(x => x.Id)
                .Join(
                     _context.HR_Employees,  // inner sequence 
                     e => e.NationalID,    // outerKeySelector
                     hr => EF.Functions.Collate(hr.nationalid, "SQL_Latin1_General_CP1_CI_AS"),  // innerKeySelector
                     (e, hr) => new RequestMaster() // result selector
                     {
                         Id = e.Id,
                         NationalID = e.NationalID,
                         StatusName = e.RequestStatuss.StatusName,
                         RequestBeneficiaryID = e.RequestBeneficiaryID,
                         RequestBeneficiaryName = e.RequestBeneficiarys.BeneficiaryName,
                         FullName = hr.name,
                         UploadAttach = e.UploadAttach,
                         NameRecipient = e.NameRecipient,
                         DepartmentName = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == hr.hrmjrstid).Select(a => a.Sec_unt_Nm).FirstOrDefault(),
                         ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == e.ToWarehouseID).Select(a => a.WarehouseName).FirstOrDefault(),
                         SendSMS = User.Identity.GetUserName()
                     }).ToListAsync()).Skip(skip).Take(Takes);

                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 8 && (WarehouseID == null || WarehouseID.Contains(x.WarehouseID))).Count();
                var data = (await _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 8 && (WarehouseID == null || WarehouseID.Contains(x.WarehouseID))).OrderByDescending(x => x.Id)
                .Join(
                     _context.HR_Employees,  // inner sequence 
                     e => e.NationalID,    // outerKeySelector
                     hr => EF.Functions.Collate(hr.nationalid, "SQL_Latin1_General_CP1_CI_AS"),  // innerKeySelector
                     (e, hr) => new RequestMaster() // result selector
                     {
                         Id = e.Id,
                         NationalID = e.NationalID,
                         StatusName = e.RequestStatuss.StatusName,
                         RequestBeneficiaryID = e.RequestBeneficiaryID,
                         RequestBeneficiaryName = e.RequestBeneficiarys.BeneficiaryName,
                         FullName = hr.name,
                         UploadAttach = e.UploadAttach,
                         NameRecipient = e.NameRecipient,
                         DepartmentName = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == hr.hrmjrstid).Select(a => a.Sec_unt_Nm).FirstOrDefault(),
                         ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == e.ToWarehouseID).Select(a => a.WarehouseName).FirstOrDefault(),
                         SendSMS = User.Identity.GetUserName()
                     }).ToListAsync()).Skip(skip).Take(Takes);

                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
        }


        public IActionResult Form7ListForAllRequests(int Pages, int Takes, int searchText, string searchval)
        {

            long[] WarehouseIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.WarehouseOfficialTypeID == 19).Select(a => a.WarehouseID).ToArray();

            int MJR_ST = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.hrmjrstid).FirstOrDefault();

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

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && (x.StatusID == 6) && (WarehouseIDs.Contains(x.WarehouseID) || MJR_ST == 1)).Count();
                var data = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && (x.StatusID == 6) && (WarehouseIDs.Contains(x.WarehouseID) || MJR_ST == 1)).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToList();
                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 6 && (WarehouseIDs.Contains(x.WarehouseID) || MJR_ST == 1)).Count();
                var data = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 6 && (WarehouseIDs.Contains(x.WarehouseID) || MJR_ST == 1)).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToList();
                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
        }


        public async Task<IActionResult> SHAMELSendForm7(int id)
        {
            var RequestMaster = _context.RequestMasters.Where(a => a.Id == id).FirstOrDefault();


            var ReceiverName = _context.HR_Employees.Where(a => a.nationalid == RequestMaster.NationalID).Select(a => a.name).FirstOrDefault();
            var ManagerNationalName = _context.HR_Employees.Where(a => a.nationalid == RequestMaster.ManagerNationalID).Select(a => a.name).FirstOrDefault();

            var ManagerNational = _context.RequestMasterLogs.Where(a => a.RequestID == id && a.StatusID == 2).FirstOrDefault();

            var entity = _context.Warehouse.Where(a => a.WarehouseID == RequestMaster.WarehouseID).FirstOrDefault(); ;
            var Requestingentity = "";

            if (RequestMaster.RequestBeneficiaryID == 3)
            {
                Requestingentity = _context.Warehouse.Where(a => a.WarehouseID == RequestMaster.ToWarehouseID).Select(a => a.WarehouseName).FirstOrDefault();
            }
            else
            {
                var hrmjrstid = _context.HR_Employees.Where(a => a.nationalid == RequestMaster.NationalID).Select(a => a.hrmjrstid).FirstOrDefault();

                Requestingentity = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == hrmjrstid).Select(a => a.Sec_unt_Nm).FirstOrDefault() + " - " + _context.STP_STVW.Where(a => a.STP_ST_ID == RequestMaster.DepartmentID).Select(a => a.NM_A).FirstOrDefault();
            }

            string ApprovalWardenName = "";
            var Warden = _context.RequestMasterLogs.Where(a => a.RequestID == id && a.StatusID == 6).FirstOrDefault();
            if (Warden is not null)
            {
                ApprovalWardenName = _context.HR_Employees.Where(a => a.nationalid == Warden.NationalID).Select(a => a.name).FirstOrDefault();
            }

            string ApprovalAuthorizedPerson = "";
            var ApprovalAuthorizedPersonData = _context.RequestMasterLogs.Where(a => a.RequestID == id && a.StatusIDOld == 9 && a.StatusID == 8).FirstOrDefault();
            if (ApprovalAuthorizedPersonData is not null)
            {
                ApprovalAuthorizedPerson = _context.HR_Employees.Where(a => a.nationalid == ApprovalAuthorizedPersonData.NationalID).Select(a => a.name).FirstOrDefault();
            }

            var RequestDetails = _context.RequestDetail.Include(a => a.Mensuration).Include(a => a.Item).Where(a => a.RequestID == id).ToList();

            SHAMELFetchData SHAMELFetchData = new(new() { UserName = "e.3411.1", Password = "a123456*" });

            var IsConsumed = false;
            var IsPermanent = false;
            var Stat = false;
            foreach (var Items in RequestDetails)
            {
                if (Items.Item.TypeId == 8)
                {
                    IsConsumed = false;
                    IsPermanent = true;
                }
                else if (Items.Item.TypeId == 9)
                {
                    IsConsumed = true;
                    IsPermanent = false;
                }

                Stat = SHAMELFetchData.SendForm7(new()
                {
                    DocumentDate = Warden.CreationDate.ToString("M/d/yyyy"),
                    Entity = entity.WarehouseName,
                    EntityCode = RequestMaster.WarehouseID.ToString(),
                    IsConsumed = IsConsumed,
                    IsPermanent = IsPermanent,
                    ItemId = Convert.ToInt32(Items.ItemID),
                    ItemName = Items.Item.Name + " ( " + Items.AttributeApprNames + " )",
                    RequestingEntity = Requestingentity,
                    MainDocumentNumber = RequestMaster.NoForm7,
                    Note = "",
                    RequiredQuantity = Convert.ToInt32(Items.Quantity),
                    SpentQuantity = Convert.ToInt32(Items.QuantityApproved),
                    Recordkey = Items.Id,
                    TotalAmount = 0,
                    UnitPrice = 0,
                    UnitId = Items.Mensuration.SHAMELUnitID,
                    WarehouseId = Convert.ToInt32(RequestMaster.WarehouseID),
                    Year = RequestMaster.FinanceYear.ToString(),
                    WarehouseDepartment = "",
                    ApprovalDepartmentDirectorName = ManagerNationalName,
                    ApprovalDepartmentDirectorDateAction = ManagerNational.CreationDate.ToString("M/d/yyyy"),
                    ApprovalDepartmentDirectorSignature = ManagerNational.CreationDate.ToString("M/d/yyyy"),
                    ApprovalWardenName = ApprovalWardenName,
                    ApprovalWardenSignature = Warden.CreationDate.ToString("M/d/yyyy"),
                    ApprovalWardenDateAction = Warden.CreationDate.ToString("M/d/yyyy"),
                    ApprovalChiefName = ApprovalAuthorizedPerson,
                    ApprovalChiefSignature = ApprovalAuthorizedPersonData.CreationDate.ToString("M/d/yyyy"),
                    ApprovalChiefDateAction = ApprovalAuthorizedPersonData.CreationDate.ToString("M/d/yyyy"),
                    ApprovalReceiverName = ReceiverName,
                    ApprovalReceiverSignature = Warden.CreationDate.ToString("M/d/yyyy"),
                    ApprovalReceiverDateAction = Warden.CreationDate.ToString("M/d/yyyy"),
                    ApprovalAuthorizedPerson = ApprovalAuthorizedPerson,
                    ApprovalAuthorizedSignature = ApprovalAuthorizedPersonData.CreationDate.ToString("M/d/yyyy"),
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

        public IActionResult Form7List(int Pages, int Takes, int searchText, string searchval, string deliveryDate, string toDeliveryDate)
        {

            long[] WarehouseIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName()).Select(a => a.WarehouseID).ToArray();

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

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && (x.StatusID == 6) && (WarehouseIDs.Contains(x.WarehouseID) || User.Identity.GetUserName() == "1111111111")).Count();
                var data = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && (x.StatusID == 6) && (WarehouseIDs.Contains(x.WarehouseID) || User.Identity.GetUserName() == "1111111111")).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToList();
                foreach (var item in data)
                {
                    item.DateForm7S = item.DateForm7.ToString("yyyy/MM/dd");
                }
                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);

            }
            if (searchText == 2)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.NationalID == searchval.Trim() && (x.StatusID == 6) && (WarehouseIDs.Contains(x.WarehouseID) || User.Identity.GetUserName() == "1111111111")).Count();
                var data = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.NationalID == searchval.Trim() && (x.StatusID == 6) && (WarehouseIDs.Contains(x.WarehouseID) || User.Identity.GetUserName() == "1111111111")).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToList();
                foreach (var item in data)
                {
                    item.DateForm7S = item.DateForm7.ToString("yyyy/MM/dd");
                }
                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);

            }
            if (searchText == 3)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);


                DateTime deliveryDateG = Convert.ToDateTime(AppHelper.GetGregorianDateString(deliveryDate));

                DateTime toDeliveryDateG = Convert.ToDateTime(AppHelper.GetGregorianDateString(toDeliveryDate));

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => (x.DateForm7 >= deliveryDateG || deliveryDateG == null) && (x.DateForm7 <= toDeliveryDateG || toDeliveryDateG == null) && (x.StatusID == 6) && (WarehouseIDs.Contains(x.WarehouseID) || User.Identity.GetUserName() == "1111111111")).Count();
                var data = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => (x.DateForm7 >= deliveryDateG || deliveryDateG == null) && (x.DateForm7 <= toDeliveryDateG || toDeliveryDateG == null) && (x.StatusID == 6) && (WarehouseIDs.Contains(x.WarehouseID) || User.Identity.GetUserName() == "1111111111")).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToList();

                foreach (var item in data)
                {
                    item.DateForm7S = item.DateForm7.ToString("yyyy/MM/dd");
                }

                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);

            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 6 && (WarehouseIDs.Contains(x.WarehouseID) || User.Identity.GetUserName() == "1111111111")).Count();
                var data = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 6 && (WarehouseIDs.Contains(x.WarehouseID) || User.Identity.GetUserName() == "1111111111")).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToList();

                foreach (var item in data)
                {
                    item.DateForm7S = item.DateForm7.ToString("yyyy/MM/dd");
                }

                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
        }

        public IActionResult ExpendedItemsDetailsList(int Pages, int id)
        {
            Paging pg = new Paging(_httpContextAccessor);
            int offset = 1;
            int skip = 0;
            int total = 0;
            string paging;

            if (Pages == 1)
                skip = 0;
            else
                skip = ((Pages - 1) * 15);

            total = _context.Custdys.Include(a => a.Item).Where(a => a.ResForExchRequestDetailID == id).Count();
            var data = _context.Custdys.Include(a => a.Item).Where(a => a.ResForExchRequestDetailID == id).Skip(skip).Take(15).ToList();
            paging = pg.Pagination(total, Pages, 15, offset, "", "RequestMasters", "/Index", "");
            ViewBag.Paging = paging;

            return View(data);
        }


        public IActionResult ExpendedItems()
        {
            long[] WarehouseIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName()).Select(a => a.WarehouseID).ToArray();

            ViewData["FromWarehouseId"] = new SelectList(_context.Warehouse.Where(a => WarehouseIDs.Contains(a.WarehouseID)), "WarehouseID", "WarehouseName");
            ViewData["ToWarehouseId"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName");
            ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName");
            return View();
        }

        public IActionResult ExpendedItemsList(int Pages, int Takes, string toDeliveryDateH, string deliveryDateH, string NationalID, int ItemId, int GroupId, int ToWarehouseId, int FromWarehouseId, int FromRegionId, int ToRegionId)
        {
            Paging pg = new Paging(_httpContextAccessor);
            int offset = 1;
            int skip = 0;
            int total = 0;
            string paging;

            if (Pages == 1)
                skip = 0;
            else
                skip = ((Pages - 1) * Takes);


            DateTime toDeliveryDateG = new DateTime(2050, 05, 09, 09, 15, 00); ;
            DateTime deliveryDateG = new DateTime(2019, 05, 09, 09, 15, 00); ;
            if (toDeliveryDateH != "" && toDeliveryDateH is not null)
            {
                toDeliveryDateG = Convert.ToDateTime(AppHelper.GetGregorianDateString(toDeliveryDateH));
            }
            if (deliveryDateH != "" && deliveryDateH is not null)
            {
                deliveryDateG = Convert.ToDateTime(AppHelper.GetGregorianDateString(deliveryDateH));
            }


            total = _context.RequestDetail.Include(t => t.RequestMasters).Include(t => t.RequestMasters.FromWarehouse).Include(t => t.RequestMasters.RequestBeneficiarys).Include(t => t.Item).Include(t => t.Item.ItemsGroup).Where(x => (x.StatusID == 2 || x.StatusID == 3) && (x.RequestMasters.StatusID == 6) && (x.RequestMasters.DateForm7 >= deliveryDateG) && (x.RequestMasters.DateForm7 <= toDeliveryDateG) && (x.RequestMasters.NationalID == NationalID || NationalID == null) && (x.RequestMasters.FromWarehouse.HR_MJR_ST_ID == FromRegionId || FromRegionId == 0) && (x.Item.GroupId == GroupId || GroupId == 0) && (x.ItemID == ItemId || ItemId == 0) && (x.RequestMasters.WarehouseID == FromWarehouseId || FromWarehouseId == 0) && (x.RequestMasters.ToWarehouseID == ToWarehouseId || ToWarehouseId == 0)).Count();
            var data = _context.RequestDetail.Include(t => t.RequestMasters).Include(t => t.RequestMasters.FromWarehouse).Include(t => t.RequestMasters.RequestBeneficiarys).Include(t => t.Item).Include(t => t.Item.ItemsGroup).Where(x => (x.StatusID == 2 || x.StatusID == 3) && (x.RequestMasters.StatusID == 6) && (x.RequestMasters.DateForm7 >= deliveryDateG) && (x.RequestMasters.DateForm7 <= toDeliveryDateG) && (x.RequestMasters.NationalID == NationalID || NationalID == null) && (x.RequestMasters.FromWarehouse.HR_MJR_ST_ID == FromRegionId || FromRegionId == 0) && (x.Item.GroupId == GroupId || GroupId == 0) && (x.ItemID == ItemId || ItemId == 0) && (x.RequestMasters.WarehouseID == FromWarehouseId || FromWarehouseId == 0) && (x.RequestMasters.ToWarehouseID == ToWarehouseId || ToWarehouseId == 0)).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToList();

            if (ToRegionId != 0)
            {
                long[] WarehouseIDs = _context.Warehouse.Where(a => a.HR_MJR_ST_ID == ToRegionId).Select(a => a.WarehouseID).ToArray();
                total = _context.RequestDetail.Include(t => t.RequestMasters).Include(t => t.RequestMasters.FromWarehouse).Include(t => t.RequestMasters.RequestBeneficiarys).Include(t => t.Item).Include(t => t.Item.ItemsGroup).Where(x => (x.StatusID == 2 || x.StatusID == 3) && (x.RequestMasters.StatusID == 6) && (x.RequestMasters.NationalID == NationalID || NationalID == null) && (x.RequestMasters.FromWarehouse.HR_MJR_ST_ID == FromRegionId || FromRegionId == 0) && (WarehouseIDs.Contains(x.RequestMasters.ToWarehouseID) || ToRegionId == 0) && (x.Item.GroupId == GroupId || GroupId == 0) && (x.ItemID == ItemId || ItemId == 0) && (x.RequestMasters.WarehouseID == FromWarehouseId || FromWarehouseId == 0) && (x.RequestMasters.ToWarehouseID == ToWarehouseId || ToWarehouseId == 0)).Count();
                data = _context.RequestDetail.Include(t => t.RequestMasters).Include(t => t.RequestMasters.FromWarehouse).Include(t => t.RequestMasters.RequestBeneficiarys).Include(t => t.Item).Include(t => t.Item.ItemsGroup).Where(x => (x.StatusID == 2 || x.StatusID == 3) && (x.RequestMasters.StatusID == 6) && (x.RequestMasters.NationalID == NationalID || NationalID == null) && (x.RequestMasters.FromWarehouse.HR_MJR_ST_ID == FromRegionId || FromRegionId == 0) && (WarehouseIDs.Contains(x.RequestMasters.ToWarehouseID) || ToRegionId == 0) && (x.Item.GroupId == GroupId || GroupId == 0) && (x.ItemID == ItemId || ItemId == 0) && (x.RequestMasters.WarehouseID == FromWarehouseId || FromWarehouseId == 0) && (x.RequestMasters.ToWarehouseID == ToWarehouseId || ToWarehouseId == 0)).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToList();

            }

            paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
            ViewBag.Paging = paging;

            foreach (var item in data)
            {
                item.RequestMasters.ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.RequestMasters.ToWarehouseID).Select(i => i.WarehouseName).FirstOrDefault();
                item.RequestMasters.WarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.RequestMasters.WarehouseID).Select(i => i.WarehouseName).FirstOrDefault();
                item.RequestMasters.FullName = _context.HR_Employees.Where(a => a.nationalid == item.RequestMasters.NationalID).Select(i => i.name).FirstOrDefault();
            }


            return View(data);

        }
        public IActionResult ExportExpendedItemsList(string toDeliveryDateH, string deliveryDateH, string NationalID,
                                                         int ItemId, int GroupId, int ToWarehouseId, int FromWarehouseId, int FromRegionId, int ToRegionId)
        {
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

            // تحويل التاريخ الهجري
            DateTime toDeliveryDateG = new DateTime(2050, 05, 09);
            DateTime deliveryDateG = new DateTime(2019, 05, 09);

            if (!string.IsNullOrEmpty(toDeliveryDateH))
                toDeliveryDateG = Convert.ToDateTime(AppHelper.GetGregorianDateString(toDeliveryDateH));

            if (!string.IsNullOrEmpty(deliveryDateH))
                deliveryDateG = Convert.ToDateTime(AppHelper.GetGregorianDateString(deliveryDateH));


            // ***** جلب البيانات بدون صفحات *****
            var data = _context.RequestDetail
                .Include(t => t.RequestMasters)
                .Include(t => t.RequestMasters.FromWarehouse)
                .Include(t => t.RequestMasters.RequestBeneficiarys)
                .Include(t => t.Item)
                .Include(t => t.Item.ItemsGroup)
                .Where(x =>
                   (x.StatusID == 2 || x.StatusID == 3)
                   && x.RequestMasters.StatusID == 6
                   && x.RequestMasters.DateForm7 >= deliveryDateG
                   && x.RequestMasters.DateForm7 <= toDeliveryDateG
                   && (x.RequestMasters.NationalID == NationalID || NationalID == null)
                   && (x.RequestMasters.FromWarehouse.HR_MJR_ST_ID == FromRegionId || FromRegionId == 0)
                   && (x.Item.GroupId == GroupId || GroupId == 0)
                   && (x.ItemID == ItemId || ItemId == 0)
                   && (x.RequestMasters.WarehouseID == FromWarehouseId || FromWarehouseId == 0)
                   && (x.RequestMasters.ToWarehouseID == ToWarehouseId || ToWarehouseId == 0)
                )
                .OrderByDescending(x => x.Id)
                .ToList();

            // إذا حددت منطقة "إلى"
            if (ToRegionId != 0)
            {
                long[] warehouses = _context.Warehouse
                    .Where(a => a.HR_MJR_ST_ID == ToRegionId)
                    .Select(a => a.WarehouseID)
                    .ToArray();

                data = data
                    .Where(x => warehouses.Contains(x.RequestMasters.ToWarehouseID))
                    .ToList();
            }

            // تعبئة أسماء المستودعات والاسم
            foreach (var item in data)
            {
                item.RequestMasters.ToWarehouseName = _context.Warehouse
                    .Where(a => a.WarehouseID == item.RequestMasters.ToWarehouseID)
                    .Select(i => i.WarehouseName)
                    .FirstOrDefault();

                item.RequestMasters.WarehouseName = _context.Warehouse
                    .Where(a => a.WarehouseID == item.RequestMasters.WarehouseID)
                    .Select(i => i.WarehouseName)
                    .FirstOrDefault();

                item.RequestMasters.FullName = _context.HR_Employees
                    .Where(a => a.nationalid == item.RequestMasters.NationalID)
                    .Select(i => i.name)
                    .FirstOrDefault();
            }


            // ***** إنشاء ملف إكسل *****
            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("ExpendedItems");

            // العناوين
            ws.Cells[1, 1].Value = "م";
            ws.Cells[1, 2].Value = "رقم الطلب";
            ws.Cells[1, 3].Value = "الصنف";
            ws.Cells[1, 4].Value = "السمات";
            ws.Cells[1, 5].Value = "الكمية";
            ws.Cells[1, 6].Value = "اسم الطالب";
            ws.Cells[1, 7].Value = "من مستودع";
            ws.Cells[1, 8].Value = "إلى مستودع";
            ws.Cells[1, 9].Value = "المستفيد";

            int row = 2;

            foreach (var x in data)
            {
                ws.Cells[row, 1].Value = x.Id;
                ws.Cells[row, 2].Value = x.RequestMasters?.Id;
                ws.Cells[row, 3].Value = x.Item?.Name;
                ws.Cells[row, 4].Value = x.AttributeApprNames;
                ws.Cells[row, 5].Value = x.QuantityApproved;
                ws.Cells[row, 6].Value = x.RequestMasters?.FullName;
                ws.Cells[row, 7].Value = x.RequestMasters?.WarehouseName;
                ws.Cells[row, 8].Value = x.RequestMasters?.ToWarehouseName;
                ws.Cells[row, 9].Value = x.RequestMasters?.RequestBeneficiarys?.BeneficiaryName;

                row++;
            }

            ws.Cells.AutoFitColumns();

            var bytes = package.GetAsByteArray();

            return File(bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "ExpendedItems.xlsx");
        }

        public IActionResult RequestsList(int Pages, int Takes, int searchText, string searchval)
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

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && (x.NationalID == User.Identity.GetUserName() || x.ManagerNationalID == User.Identity.GetUserName())).Count();
                var data = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && (x.NationalID == User.Identity.GetUserName() || x.ManagerNationalID == User.Identity.GetUserName())).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToList();
                foreach (var item in data)
                {
                    item.ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.ToWarehouseID).Select(i => i.WarehouseName).FirstOrDefault();
                    item.ProcessingDate = _context.RequestMasterLogs.Where(a => a.RequestID == item.Id && a.StatusID == 8).Select(a => a.CreationDate).FirstOrDefault();
                }
                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;

                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.NationalID == User.Identity.GetUserName() || x.ManagerNationalID == User.Identity.GetUserName()).Count();
                var data = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.NationalID == User.Identity.GetUserName() || x.ManagerNationalID == User.Identity.GetUserName()).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToList();
                foreach (var item in data)
                {
                    item.ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.ToWarehouseID).Select(i => i.WarehouseName).FirstOrDefault();
                    item.ProcessingDate = _context.RequestMasterLogs.Where(a => a.RequestID == item.Id && a.StatusID == 8).Select(a => a.CreationDate).FirstOrDefault();
                }
                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;

                return View(data);
            }
        }
        public IActionResult RequestsListALL(int Pages, int Takes, int searchText, string searchval)
        {
            Paging pg = new Paging(_httpContextAccessor);
            int offset = 1;
            int skip = 0;
            int total = 0;
            string paging;
            long[] WarehouseIDs = null;
            string UserName = User.Identity.GetUserName();
            if (UserName == "1111111111")
            {
                UserName = "1044780490";
            }
            var Data = _context.HR_Employees.Where(a => a.nationalid == EF.Functions.Collate(UserName, "SQL_Latin1_General_CP1_CI_AS")).FirstOrDefault();
            var data1 = _context.Warehouse.Where(a => a.HR_MJR_ST_ID == Data.hrmjrstid && a.WarehouseNatureID == 2).Select(a => a.WarehouseID).ToList();
            if (Data.hrmjrstid == 25)
            {
                data1 = _context.Warehouse.Where(a => a.WarehouseNatureID == 2).Select(a => a.WarehouseID).ToList();
            }
            WarehouseIDs = data1.ToArray();

            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && WarehouseIDs.Contains(x.WarehouseID) && (x.StatusID != 5 && x.StatusID != 7 && x.StatusID != 10 && x.StatusID != 13 && x.StatusID != 14)).Count();
                var data = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && WarehouseIDs.Contains(x.WarehouseID) && (x.StatusID != 5 && x.StatusID != 7 && x.StatusID != 10 && x.StatusID != 13 && x.StatusID != 14)).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToList();
                foreach (var item in data)
                {
                    item.ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.ToWarehouseID).Select(i => i.WarehouseName).FirstOrDefault();
                    item.ProcessingDate = _context.RequestMasterLogs.Where(a => a.RequestID == item.Id && a.StatusID == 8).Select(a => a.CreationDate).FirstOrDefault();
                }
                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;

                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => WarehouseIDs.Contains(x.WarehouseID) && (x.StatusID != 5 && x.StatusID != 7 && x.StatusID != 10 && x.StatusID != 13 && x.StatusID != 14)).Count();
                var data = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => WarehouseIDs.Contains(x.WarehouseID) && (x.StatusID != 5 && x.StatusID != 7 && x.StatusID != 10 && x.StatusID != 13 && x.StatusID != 14)).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToList();
                foreach (var item in data)
                {
                    item.ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.ToWarehouseID).Select(i => i.WarehouseName).FirstOrDefault();
                    item.WarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.WarehouseID).Select(i => i.WarehouseName).FirstOrDefault();
                }
                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;

                return View(data);
            }
        }


        public IActionResult RquestRejectedList(int Pages, int Takes, int searchText, string searchval)
        {
            Paging pg = new Paging(_httpContextAccessor);
            int offset = 1;
            int skip = 0;
            int total = 0;
            string paging;
            long[] WarehouseIDs = null;
            string UserName = User.Identity.GetUserName();
            if (UserName == "1111111111")
            {
                UserName = "1044780490";
            }
            var Data = _context.HR_Employees.Where(a => a.nationalid == EF.Functions.Collate(UserName, "SQL_Latin1_General_CP1_CI_AS")).FirstOrDefault();
            var data1 = _context.Warehouse.Where(a => a.HR_MJR_ST_ID == Data.hrmjrstid && a.WarehouseNatureID == 2).Select(a => a.WarehouseID).ToList();
            if (Data.hrmjrstid == 25)
            {
                data1 = _context.Warehouse.Where(a => a.WarehouseNatureID == 2).Select(a => a.WarehouseID).ToList();
            }
            WarehouseIDs = data1.ToArray();

            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => searchval.Contains(x.Id.ToString()) && WarehouseIDs.Contains(x.WarehouseID) && (x.StatusID == 5 || x.StatusID == 7 || x.StatusID == 10 || x.StatusID == 13 || x.StatusID == 14)).Count();
                var data = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => searchval.Contains(x.Id.ToString()) && WarehouseIDs.Contains(x.WarehouseID) && (x.StatusID == 5 || x.StatusID == 7 || x.StatusID == 10 || x.StatusID == 13 || x.StatusID == 14)).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToList();
                foreach (var item in data)
                {
                    item.ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.ToWarehouseID).Select(i => i.WarehouseName).FirstOrDefault();
                }
                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;

                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => WarehouseIDs.Contains(x.WarehouseID) && (x.StatusID == 5 || x.StatusID == 7 || x.StatusID == 10 || x.StatusID == 13 || x.StatusID == 14)).Count();
                var data = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => WarehouseIDs.Contains(x.WarehouseID) && (x.StatusID == 5 || x.StatusID == 7 || x.StatusID == 10 || x.StatusID == 13 || x.StatusID == 14)).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToList();
                foreach (var item in data)
                {
                    item.ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.ToWarehouseID).Select(i => i.WarehouseName).FirstOrDefault();
                }
                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;

                return View(data);
            }
        }

        public async Task<IActionResult> MyRequestsList(int Pages, int Takes, int searchText, string searchval)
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

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.NationalID == User.Identity.GetUserName()).Count();
                var data = await _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim())).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();

                foreach (var item in data)
                {
                    item.ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.ToWarehouseID).Select(i => i.WarehouseName).FirstOrDefault();
                    item.ProcessingDate = _context.RequestMasterLogs.Where(a => a.RequestID == item.Id && a.StatusID == 8).Select(a => a.CreationDate).FirstOrDefault();
                }


                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.NationalID == User.Identity.GetUserName()).Count();
                var data = await _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.NationalID == User.Identity.GetUserName()).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                foreach (var item in data)
                {
                    item.ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.ToWarehouseID).Select(i => i.WarehouseName).FirstOrDefault();
                    item.ProcessingDate = _context.RequestMasterLogs.Where(a => a.RequestID == item.Id && a.StatusID == 8).Select(a => a.CreationDate).FirstOrDefault();
                }

                return View(data);
            }
        }

        public async Task<IActionResult> DepartmentManagerList(int Pages, int Takes, int searchText, string searchval)
        {
            Paging pg = new Paging(_httpContextAccessor);
            int offset = 1;
            int skip = 0;
            int total = 0;
            string paging;
            long[] WarehouseID = null;
            var data1 = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.WarehouseOfficialTypeID == 4).Select(a => a.WarehouseID).ToList();
            WarehouseID = data1.ToArray();

            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);


                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.StatusID == 1 && ((x.ManagerNationalID == User.Identity.GetUserName() || User.Identity.GetUserName() == "1111111111") || (WarehouseID.Contains(x.ToWarehouseID)))).Count();

                var data = (await _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.StatusID == 1 && ((x.ManagerNationalID == User.Identity.GetUserName() || User.Identity.GetUserName() == "1111111111") || (WarehouseID.Contains(x.ToWarehouseID)))).OrderByDescending(x => x.Id)
                .Join(
                     _context.HR_Employees,  // inner sequence 
                     e => e.NationalID,    // outerKeySelector
                     hr => EF.Functions.Collate(hr.nationalid, "SQL_Latin1_General_CP1_CI_AS"),  // innerKeySelector
                     (e, hr) => new RequestMaster() // result selector
                     {
                         Id = e.Id,
                         NationalID = e.NationalID,
                         StatusName = e.RequestStatuss.StatusName,
                         RequestBeneficiaryName = e.RequestBeneficiarys.BeneficiaryName,
                         FullName = hr.name,
                         UploadAttach = e.UploadAttach,
                         ProcessingDate = _context.RequestMasterLogs.Where(a => a.RequestID == e.Id && a.StatusID == 8).Select(a => a.CreationDate).FirstOrDefault()
                     }).ToListAsync()).Skip(skip).Take(Takes);

                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;

                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);


                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 1 && ((x.ManagerNationalID == User.Identity.GetUserName() || User.Identity.GetUserName() == "1111111111") || (WarehouseID.Contains(x.ToWarehouseID)))).Count();

                var data = (await _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 1 && ((x.ManagerNationalID == User.Identity.GetUserName() || User.Identity.GetUserName() == "1111111111") || (WarehouseID.Contains(x.ToWarehouseID)))).OrderByDescending(x => x.Id)
                .Join(
                _context.HR_Employees,  // inner sequence 
                e => e.NationalID,    // outerKeySelector
                hr => EF.Functions.Collate(hr.nationalid, "SQL_Latin1_General_CP1_CI_AS"),  // innerKeySelector
                (e, hr) => new RequestMaster() // result selector
                {
                    Id = e.Id,
                    NationalID = e.NationalID,
                    StatusName = e.RequestStatuss.StatusName,
                    RequestBeneficiaryName = e.RequestBeneficiarys.BeneficiaryName,
                    FullName = hr.name,
                    UploadAttach = e.UploadAttach,
                    ProcessingDate = _context.RequestMasterLogs.Where(a => a.RequestID == e.Id && a.StatusID == 8).Select(a => a.CreationDate).FirstOrDefault()
                }).ToListAsync()).Skip(skip).Take(Takes);

                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            return View();
        }
        public async Task<IActionResult> TraningManagerApprovementList(int Pages, int Takes, int searchText, string searchval)
        {
            Paging pg = new Paging(_httpContextAccessor);
            int offset = 1;
            int skip = 0;
            int total = 0;
            string paging;
            long[] WarehouseID = null;
            var data1 = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.WarehouseOfficialTypeID == 4).Select(a => a.WarehouseID).ToList();
            WarehouseID = data1.ToArray();

            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);


                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.StatusID == 15).Count();

                var data = (await _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.StatusID == 15).OrderByDescending(x => x.Id)
                .Join(
                     _context.HR_Employees,  // inner sequence 
                     e => e.NationalID,    // outerKeySelector
                     hr => EF.Functions.Collate(hr.nationalid, "SQL_Latin1_General_CP1_CI_AS"),  // innerKeySelector
                     (e, hr) => new RequestMaster() // result selector
                     {
                         Id = e.Id,
                         NationalID = e.NationalID,
                         StatusName = e.RequestStatuss.StatusName,
                         RequestBeneficiaryName = e.RequestBeneficiarys.BeneficiaryName,
                         FullName = hr.name,
                         UploadAttach = e.UploadAttach,
                         ProcessingDate = _context.RequestMasterLogs.Where(a => a.RequestID == e.Id && a.StatusID == 8).Select(a => a.CreationDate).FirstOrDefault()
                     }).ToListAsync()).Skip(skip).Take(Takes);

                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;

                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);


                total = _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 15).Count();

                var data = (await _context.RequestMasters.Include(t => t.RequestStatuss).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 15).OrderByDescending(x => x.Id)
                .Join(
                _context.HR_Employees,  // inner sequence 
                e => e.NationalID,    // outerKeySelector
                hr => EF.Functions.Collate(hr.nationalid, "SQL_Latin1_General_CP1_CI_AS"),  // innerKeySelector
                (e, hr) => new RequestMaster() // result selector
                {
                    Id = e.Id,
                    NationalID = e.NationalID,
                    StatusName = e.RequestStatuss.StatusName,
                    RequestBeneficiaryName = e.RequestBeneficiarys.BeneficiaryName,
                    FullName = hr.name,
                    UploadAttach = e.UploadAttach,
                    ProcessingDate = _context.RequestMasterLogs.Where(a => a.RequestID == e.Id && a.StatusID == 8).Select(a => a.CreationDate).FirstOrDefault()
                }).ToListAsync()).Skip(skip).Take(Takes);

                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            return View();
        }

        public async Task<IActionResult> AddRecipient(int id, string NationalIDRecipient, string NameRecipient)
        {
            if (id == null)
            {
                return NotFound();
            }
            string Mobile = _context.HR_Employees.Where(a => a.nationalid == NationalIDRecipient).Select(a => a.mobail).FirstOrDefault();


            var RequestMaster = await _context.RequestMasters
               .FirstOrDefaultAsync(m => m.Id == id);
            RequestMaster.NationalIDRecipient = NationalIDRecipient;
            RequestMaster.NameRecipient = NameRecipient;
            RequestMaster.MobailRecipient = Mobile;
            string activateCode = GenerateRandomInt(1000, 9999).ToString();
            RequestMaster.ActivateCode = activateCode;

            await _context.SaveChangesAsync();

            string Name = _context.HR_Employees.Where(a => a.nationalid == RequestMaster.NationalID).Select(a => a.name).FirstOrDefault();

            if (RequestMaster.Mobail is not null && RequestMaster.Mobail.Length == 10)
            {
                string WarehouseName = _context.Warehouse.Where(a => a.WarehouseID == RequestMaster.WarehouseID).Select(a => a.WarehouseName).FirstOrDefault();

                //SendMessage(" عزيزي مقدم الطلب تم تجهيز طلب صرف في مستودع " + WarehouseName + " كود تسليم الطلب " + activateCode, RequestMaster.Mobail);
                SendMessage(" عزيزي مستلم الطلب تم تجهيز طلب صرف برقم " + RequestMaster.Id.ToString() + " في  " + WarehouseName + " كود تسليم الطلب : " + RequestMaster.ActivateCode, RequestMaster.MobailRecipient);

            }

            return Json(new { success = 1 });
        }
        public async Task<IActionResult> Confirm(int? id, int Type, string Reason)
        {
            RequestMasterLog RequestMasterLogs = new RequestMasterLog();
            int Oldstatus = 0;
            if (id == null)
            {
                return NotFound();
            }
            var RequestMaster = await _context.RequestMasters
               .FirstOrDefaultAsync(m => m.Id == id);
            RequestMasterLogs.StatusIDOld = RequestMaster.StatusID;
            Oldstatus = RequestMaster.StatusID;
            RequestMaster.StatusID = Type;
            if (Type == 7)
            {
                RequestMaster.ReasonRefuse = Reason;
            }
            RequestMasterLogs.RequestID = (int)id;
            RequestMasterLogs.StatusIDOld = Oldstatus;
            RequestMasterLogs.StatusID = Type;
            RequestMasterLogs.CreationDate = DateTime.Now;
            RequestMasterLogs.NationalID = User.Identity.GetUserName();
            _context.Add(RequestMasterLogs);

            await _context.SaveChangesAsync();

            return Json(new { success = 1 });
        }

        public async Task<IActionResult> ChangeQuantity(int id, int Quantity)
        {
            if (id == null)
            {
                return NotFound();
            }
            var RequestDetailByID = await _context.RequestDetail
               .FirstOrDefaultAsync(m => m.Id == id);

            RequestDetailByID.Quantity = Quantity;


            await _context.SaveChangesAsync();

            return Json(new { success = 1 });
        }



        public async Task<IActionResult> FormMovements()
        {
            long[] WarehouseID = null;
            var data1 = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.WarehouseOfficialTypeID == 19).Select(a => a.WarehouseID).ToList();
            WarehouseID = data1.ToArray();

            int MJR_ST = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.hrmjrstid).FirstOrDefault();

            var data = _context.Movment.Include(t => t.Warehouse).Include(t => t.SupplyDepartment).Include(t => t.MovementType).Include(t => t.MovementStatus).Where(t => t.MovementStatusId == (int)MovementsEnums.MovementsStatus.SupplyDone && (MJR_ST == 1 || WarehouseID.Contains(t.WarehouseId2))).ToList();


            return View(data);
        }

        public async Task<IActionResult> RequestDetails(int? id, int Isconfirm = 0, string DepartmentName2 = "")
        {
            if (id == null)
            {
                return NotFound();
            }
            var RequestMaster = await _context.RequestMasters
                .Include(m => m.RequestStatuss)
                .Include(m => m.RequestBeneficiarys)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (RequestMaster == null)
            {
                return NotFound();
            }

            RequestMaster.WarehouseName = _context.Warehouse.Where(a => a.WarehouseID == RequestMaster.WarehouseID).Select(i => i.WarehouseName).FirstOrDefault();

            var Data = await _context.HR_Employees.Where(a => a.nationalid == RequestMaster.NationalID).ToListAsync();
            // HierarchyList(RequestMaster.DepartmentID);

            if (RequestMaster.RequestBeneficiaryID == 1)
            {
                DepartmentName2 = _context.HR_Employees.Where(a => a.nationalid == RequestMaster.NationalID).Select(a => a.name).FirstOrDefault();
            }
            else if (RequestMaster.RequestBeneficiaryID == 2)
            {
                DepartmentName2 = _context.STP_STVW.Where(a => a.STP_ST_ID == RequestMaster.DepartmentID).Select(a => a.DESC_A).FirstOrDefault();
            }
            else if (RequestMaster.RequestBeneficiaryID == 3)
            {
                DepartmentName2 = _context.Warehouse.Where(a => a.WarehouseID == RequestMaster.ToWarehouseID).Select(a => a.WarehouseName).FirstOrDefault();
            }


            return Json(new { requestmaster = RequestMaster, ComsOfficer = Data, DepartmentName2 = DepartmentName2 });
        }

        //public async Task<IActionResult> HierarchyList(int Id)
        //       {
        //           // جلب سلسلة الإدارات
        //           var hierarchy = GetHierarchyToRoot(Id);

        //           // جلب الإدارة الحالية للموظف
        //           var currentDepartment = hierarchy.LastOrDefault();
        //           // إرسال البيانات إلى الـ View
        //           ViewBag.Departments = hierarchy;
        //           //// إعداد القائمة المنسدلة
        //           //ViewBag.Departments = hierarchy.Select(d => new SelectListItem
        //           //{
        //           //    Value = d.DepartmentID.ToString(),
        //           //    Text = d.DepartmentName
        //           //    //Selected = currentDepartment != null && d.DepartmentID == currentDepartment.DepartmentID
        //           //}).ToList();

        //           // إرسال بيانات الإدارة الحالية (إذا كنت تريد استخدامها)
        //           ViewBag.CurrentDepartmentName = currentDepartment?.DepartmentName;
        //           ViewBag.CurrentDepartmentID = currentDepartment?.DepartmentID;

        //           return View();
        //       }
        public async Task<IActionResult> ItemsQuantitiesList(int Id)
        {
            long[] WarehouseIDs = _context.WarehouseExchangeOfficer.Where(a => a.NationalID == User.Identity.GetUserName() && a.Active == true).Select(a => a.WarehousesId).ToArray();

            var data = _context.RequestDetail.Where(x => x.Id == Id).FirstOrDefault();
            var data2 = await _context.RequestMasters.Where(x => x.Id == data.RequestID).ToListAsync();
            var data3 = await _context.TotalQuantitie.Where(x => x.ItemID == data.ItemID && WarehouseIDs.Contains(x.WarehouseId)).Include(t => t.Item).Include(t => t.Warehouse).Include(t => t.ItemsStatuss).ToListAsync();

            return View(data3);
        }

        public async Task<IActionResult> UnderPreparingItemsQuantitiesList(int Id)
        {
            var data = _context.RequestDetail.Where(x => x.Id == Id).FirstOrDefault();
            var data2 = await _context.RequestMasters.Where(x => x.Id == data.RequestID).ToListAsync();
            var data3 = await _context.ItemsQuantities.Where(x => x.ItemId == data.ItemID).Include(t => t.Item).Include(t => t.Warehouse).ToListAsync();

            return View(data3);
        }

        public async Task<IActionResult> DeliveryItemsDetailsList(int id)
        {
            var data = await _context.RequestDetail.Include(a => a.RequestMasters).Where(x => x.RequestID == id).Include(t => t.ItemsGroup).Include(t => t.Item).Include(t => t.Mensuration).Include(t => t.RequestStatusDetails).ToListAsync();
            return View(data);
        }

        public async Task<IActionResult> RequestDetailsListToConferm(int id)
        {
            var data = await _context.RequestDetail.Include(a => a.RequestMasters).Include(a => a.ReasonsRefuse).Where(x => x.RequestID == id).Include(t => t.ItemsGroup).Include(t => t.Item).Include(t => t.Mensuration).Include(t => t.RequestStatusDetails).ToListAsync();
            int ThisYear = DateTime.Now.Year;
            string AttrIds = "";
            foreach (var item in data)
            {
                try
                {
                    item.ItemsQuantitiesByYear = _context.RequestDetail.Include(a => a.RequestMasters).Include(a => a.ReasonsRefuse).Where(a => a.RequestMasters.NationalID == item.RequestMasters.NationalID && item.RequestMasters.RequestBeneficiaryID == a.RequestMasters.RequestBeneficiaryID && item.ItemID == a.ItemID && (a.StatusID == 3 || a.StatusID == 2) && (a.RequestMasters.StatusID == 3 || a.RequestMasters.StatusID == 6 || a.RequestMasters.StatusID == 8 || a.RequestMasters.StatusID == 9)).Sum(i => i.QuantityApproved);

                    item.HeveParent = _context.Item.Where(x => x.PrntID == item.ItemID).Count();
                    item.QuantitieInReqWarehouse = _context.ItemsQuantities.Where(t => t.ItemId == item.ItemID && t.WarehouseID == item.RequestMasters.ToWarehouseID && t.IsReserved == false).Sum(i => i.InsideQuantity - i.OutsideQuantity);
                }
                catch (Exception x)
                {
                    Exception e = x;
                }
            }
            return View(data);
        }

        public IActionResult UnderPreparingRequestDetailsList(int id, string Barcode)
        {
            if (Barcode == "0" || Barcode is null)
            {
                var data = _context.RequestDetail.Where(x => x.RequestID == id && (x.StatusID == 3 || x.StatusID == 2)).Include(t => t.RequestMasters).Include(t => t.ItemsGroup).Include(t => t.Item).Include(t => t.Mensuration).Include(t => t.RequestStatusDetails).ToList();
                return View(data);
            }
            else
            {
                var RequestDetailUpdated = _context.RequestDetail.Where(x => x.RequestID == id && x.InternalCode == Barcode).FirstOrDefault();
                var data = _context.RequestDetail.Where(x => x.RequestID == id && (x.StatusID == 3 || x.StatusID == 2)).Include(t => t.RequestMasters).Include(t => t.ItemsGroup).Include(t => t.Item).Include(t => t.Mensuration).Include(t => t.RequestStatusDetails).ToList();
                return View(data);
            }
        }


        public JsonResult BookAllItemByQuantity(int DetailID, string Barcode)
        {
            var RequestDetailUpdated = _context.RequestDetail.Where(x => x.Id == DetailID && x.InternalCode == Barcode).FirstOrDefault();
            var CustdysHaveSerialNO = _context.Custdys.Where(x => x.InternalCode == Barcode && x.SerialNumber != null && x.SerialNumber != "").Count();

            var InternalBarCode = _context.Custdys.Where(x => x.BarCode == Barcode).Select(x => x.InternalCode).FirstOrDefault();
            if (InternalBarCode is not null)
            {
                RequestDetailUpdated = _context.RequestDetail.Where(x => x.Id == DetailID && (x.InternalCode == Barcode || x.InternalCode == InternalBarCode)).FirstOrDefault();
                CustdysHaveSerialNO = _context.Custdys.Where(x => x.BarCode == Barcode && x.SerialNumber != null && x.SerialNumber != "").Count();
            }
            var RequestMastersInfo = _context.RequestMasters.Where(x => x.Id == RequestDetailUpdated.RequestID).FirstOrDefault();

            int boolCustdyCount = _context.Custdys.Where(y => y.ResForExchRequestDetailID == RequestDetailUpdated.Id && y.Active == true).Count();

            long Quantity = RequestDetailUpdated.QuantityApproved - boolCustdyCount;




            if (RequestDetailUpdated.FlageBook == true)
            {
                return Json(new { success = 7 });
            }
            if (CustdysHaveSerialNO == 0)
            {
                if (RequestDetailUpdated != null)
                {
                    if (Quantity > (int)RequestDetailUpdated.QuantityApproved)
                    {
                        return Json(new { success = 4 });
                    }
                    else if (Quantity > ((int)RequestDetailUpdated.QuantityApproved - (int)RequestDetailUpdated.QuantityInventory))
                    {
                        return Json(new { success = 5 });
                    }
                    else if ((int)RequestDetailUpdated.QuantityInventory == (int)RequestDetailUpdated.QuantityApproved)
                    {
                        return Json(new { success = 3 });
                    }
                    else
                    {

                        List<StartInsertMovement> StartInsertMovements = new List<StartInsertMovement>();
                        try
                        {
                            using (IDbConnection con = new SqlConnection(Global.ConnectionString))
                            {
                                DynamicParameters parameters = new DynamicParameters();
                                parameters.Add("@UserName", User.Identity.GetUserName());
                                parameters.Add("@DetailsID", RequestDetailUpdated.Id);
                                if (con.State == ConnectionState.Closed) con.Open();
                                var oRequests = con.Query<StartInsertMovement>("BookItemsToExchange", parameters, commandType: CommandType.StoredProcedure).ToList();
                                if (oRequests != null && oRequests.Count() > 0)
                                {
                                    StartInsertMovements = oRequests.ToList();
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            return Json(new { success = 10 });
                        }
                        foreach (var Items10 in StartInsertMovements)
                        {
                            if (Items10.CountItems != 0)
                            {
                                return Json(new { success = 9 });
                            }
                        }

                        //RequestDetailUpdated.FlageBook = true;
                        ////RequestDetailUpdated.QuantityInventory = RequestDetailUpdated.QuantityInventory + Quantity;
                        //for (int i = 0; i < Quantity; i++)
                        //{

                        //    if (_context.Custdys.Where(y => y.ResForExchRequestDetailID == RequestDetailUpdated.Id && y.Active == true).Count() == RequestDetailUpdated.QuantityApproved)
                        //    {
                        //        break;
                        //    }
                        //    else
                        //    {
                        //        var CustdysCount = _context.Custdys.Where(y => y.IsReserved == false && y.ReservedForExchange == false && y.ResForExchRequestDetailID == 0 && y.WarehouseID == RequestMastersInfo.WarehouseID && y.InternalCode == RequestDetailUpdated.InternalCode && y.Active == true && (y.BarCode == Barcode || y.InternalCode == Barcode)).Count();

                        //        if (CustdysCount == 0)
                        //        {
                        //            RequestDetailUpdated.FlageBook = false;
                        //            _context.SaveChanges();

                        //            return Json(new { success = 8 });
                        //        }

                        //        var CustdysSelection = _context.Custdys.Where(y => y.IsReserved == false && y.ReservedForExchange == false && y.ResForExchRequestDetailID == 0 && y.WarehouseID == RequestMastersInfo.WarehouseID && y.InternalCode == RequestDetailUpdated.InternalCode && y.Active == true && (y.BarCode == Barcode || y.InternalCode == Barcode)).FirstOrDefault();

                        //        CustdysSelection.ReservedForExchange = true;
                        //        CustdysSelection.ResForExchRequestDetailID = RequestDetailUpdated.Id;
                        //        CustdysSelection.ResForExchRequestMasterID = RequestDetailUpdated.RequestID;
                        //        CustdysSelection.ModifiedDate = DateTime.Now;
                        //        CustdysSelection.ModifiedBy = User.Identity.GetUserName();

                        //        _context.SaveChanges();
                        //        RequestDetailUpdated.QuantityInventory = _context.Custdys.Where(y => y.ResForExchRequestDetailID == RequestDetailUpdated.Id && y.Active == true).Count();
                        //        _context.SaveChanges();
                        //    }
                        //}

                        //RequestDetailUpdated.FlageBook = false;
                        //_context.SaveChanges();
                        return Json(new { success = 1 });
                    }
                }
                else
                {
                    return Json(new { success = 2 });
                }
            }
            else
            {
                return Json(new { success = 6 });

            }
        }

        public JsonResult selectionItemByInternalCode(int id, string Barcode, int Custdyid)
        {

            var CustdysSelection2 = _context.Custdys.Where(x => x.ID == Custdyid).FirstOrDefault();

            var RequestDetailUpdated = _context.RequestDetail.Where(x => x.RequestID == id && x.InternalCode == CustdysSelection2.InternalCode).FirstOrDefault();
            if (RequestDetailUpdated != null)
            {
                if ((int)RequestDetailUpdated.QuantityInventory != (int)RequestDetailUpdated.QuantityApproved)
                {
                    RequestDetailUpdated.QuantityInventory = RequestDetailUpdated.QuantityInventory + 1;

                    var CustdysSelection = _context.Custdys.Where(y => y.ID == Custdyid).FirstOrDefault();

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

        public JsonResult CheckBarcode(string barcodeno, int id)
        {
            var InternalBarCode = _context.Custdys.Where(x => x.BarCode == barcodeno).Select(x => x.InternalCode).FirstOrDefault();
            var RequestDetailUpdated = _context.RequestDetail.Where(x => x.RequestID == id && (x.InternalCode == barcodeno || x.InternalCode == InternalBarCode) && (x.StatusID == 2 || x.StatusID == 3)).FirstOrDefault();

            if (RequestDetailUpdated == null)
            {
                return Json(new { success = 1, detailid = 0 });
            }
            else
            {
                return Json(new { success = 2, detailid = RequestDetailUpdated.Id });
            }

        }

        public IActionResult ConfermUnderPreparingList(int Pages, int Takes, int searchText, string searchval, string SerialNo, long warehouseid)
        {
            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            int offset = 1;
            string paging;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.Custdys.Include(t => t.Item).Where(x => (x.InternalCode == searchval || x.BarCode == searchval) && x.IsReserved == false && (x.CustdyById == 1 || x.CustdyById == 7 || x.CustdyById == 2) && x.ReservedForExchange == false && x.WarehouseID == warehouseid).Count();
                var data = _context.Custdys.Include(t => t.Item).Where(x => (x.InternalCode == searchval || x.BarCode == searchval) && x.IsReserved == false && (x.CustdyById == 1 || x.CustdyById == 7 || x.CustdyById == 2) && x.ReservedForExchange == false && x.WarehouseID == warehouseid).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToList();

                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            else if (searchText == 2)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.Custdys.Include(t => t.Item).Where(x => (x.InternalCode == searchval || x.BarCode == searchval) && x.SerialNumber.Contains(SerialNo) && x.IsReserved == false && (x.CustdyById == 1 || x.CustdyById == 7 || x.CustdyById == 2) && x.ReservedForExchange == false && x.WarehouseID == warehouseid).Count();
                var data = _context.Custdys.Include(t => t.Item).Where(x => (x.InternalCode == searchval || x.BarCode == searchval) && x.SerialNumber.Contains(SerialNo) && x.IsReserved == false && (x.CustdyById == 1 || x.CustdyById == 7 || x.CustdyById == 2) && x.ReservedForExchange == false && x.WarehouseID == warehouseid).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToList();

                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            else if (searchText == 3)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.Custdys.Include(t => t.Item).Where(x => x.ResForExchRequestMasterID.ToString() == searchval).Count();
                var data = _context.Custdys.Include(t => t.Item).Where(x => x.ResForExchRequestMasterID.ToString() == searchval).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToList();

                paging = pg.Pagination(total, Pages, Takes, offset, "", "RequestMasters", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            return View();
        }
        public async Task<IActionResult> MyRequestDetailsList(int id)
        {
            var data = await _context.RequestDetail.Where(x => x.RequestID == id).Include(t => t.ItemsGroup).Include(t => t.ReasonsRefuse).Include(t => t.RequestStatusDetails).Include(t => t.Item).Include(t => t.Mensuration).Where(x => x.RequestID == id).Include(t => t.Item).ToListAsync();
            return View(data);
        }
        public async Task<IActionResult> RequestDetailsListALL(int id)
        {
            var data = await _context.RequestDetail.Where(x => x.RequestID == id).Include(t => t.ItemsGroup).Include(t => t.ReasonsRefuse).Include(t => t.RequestStatusDetails).Include(t => t.Item).Include(t => t.Mensuration).Where(x => x.RequestID == id).Include(t => t.Item).ToListAsync();
            return View(data);
        }

        public async Task<IActionResult> GetWarehouseID(int id)
        {
            var data = _context.RequestMasters.Where(x => x.Id == id).FirstOrDefault();

            data.ToWarehouseName = _context.Warehouse.Where(x => x.WarehouseID == data.ToWarehouseID).Select(x => x.WarehouseName).FirstOrDefault();
            return Json(data);
        }



        public int GetManeger(long STP_ST_ID)
        {
            int? hrempid = _context.STP_STVW.Where(a => a.STP_ST_ID == STP_ST_ID).Select(a => a.managerId).FirstOrDefault();

            //string NationalIdMNG = _context.HR_Employees.Where(a => a.stpstid == STP_ST_ID && a.ismanager == true).Select(a => a.nationalid).FirstOrDefault();

            if (hrempid == -1)
            {
                for (int i = 0; i < 10; i++)
                {
                    int? PRNT_ST_ID = _context.STP_STVW.Where(a => a.STP_ST_ID == STP_ST_ID).Select(a => a.PRNT_ST_ID).FirstOrDefault();
                    int? NationalIdMNGPrnt = _context.STP_STVW.Where(a => a.STP_ST_ID == PRNT_ST_ID).Select(a => a.managerId).FirstOrDefault();

                    if (NationalIdMNGPrnt is not null)
                    {
                        hrempid = NationalIdMNGPrnt;
                        i = 10;
                    }
                    else
                    {
                        STP_ST_ID = Convert.ToInt64(PRNT_ST_ID);
                    }
                }
            }

            return (int)hrempid;
        }


        public JsonResult GetEmployeeInfo(int RequestBeneficiarysID, int currentDepartment2)
        {
            string UserName = User.Identity.GetUserName();
            var Data = _context.HR_Employees.Where(a => a.nationalid == EF.Functions.Collate(UserName, "SQL_Latin1_General_CP1_CI_AS")).FirstOrDefault();
            if (RequestBeneficiarysID == 3)
            {
                Data.CountOfRequest = _context.RequestMasters.Where(a => a.NationalID == UserName && a.RequestBeneficiaryID == 3 && a.StatusID != 4 && a.StatusID != 5 && a.StatusID != 6 && a.StatusID != 7 && a.StatusID != 8).Count();
            }
            else
            {
                Data.CountOfRequest = _context.RequestMasters.Where(a => a.NationalID == UserName && a.RequestBeneficiaryID != 3 && a.StatusID != 4 && a.StatusID != 5 && a.StatusID != 6 && a.StatusID != 7 && a.StatusID != 8).Count();
                // string NationalIdMNG = GetManeger(Data.stpstid);
                int NationalIdMNG = GetManeger(currentDepartment2);
                if (NationalIdMNG > 0)
                {
                    var HR_EmployeesMng = _context.HR_Employees.Where(a => a.hrempid == NationalIdMNG).FirstOrDefault();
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
            }



            return Json(Data);
        }




        // وظيفة مساعدة لجلب الإدارات من المستوى الحالي إلى الجذر
        private List<DepartmentNode> GetHierarchyToRoot(long? departmentId)
        {
            var hierarchy = new List<DepartmentNode>();

            // البحث بشكل متكرر للأب حتى الوصول إلى الجذر
            while (departmentId != null)
            {
                var currentDepartment = _context.STP_STVW
                    .Where(d => d.STP_ST_ID == departmentId)
                    .Select(d => new DepartmentNode
                    {
                        DepartmentID = d.STP_ST_ID,   // رقم الإدارة
                        DepartmentName = d.NM_A,     // اسم الإدارة
                        ParentID = d.PRNT_ST_ID,      // معرف الأب
                        lvl = d.LVL,                   // مستوى الادارة
                        HR_MJR_ST_ID = d.HR_MJR_ST_ID   // معرف القوة

                    })
                    .FirstOrDefault();

                if (currentDepartment == null)
                    break;

                // إضافة الإدارة الحالية إلى السلسلة
                hierarchy.Add(currentDepartment);

                // تحديث معرف الإدارة إلى معرف الأب
                departmentId = currentDepartment.ParentID;
            }

            // عكس الترتيب بحيث تكون الإدارة الجذرية أولاً
            hierarchy.Reverse();

            return hierarchy;
        }
        public List<AllRequests> GetAllRequests(int ID, string NationalID)
        {
            List<AllRequests> AllRequestss = new List<AllRequests>();

            try
            {
                using (IDbConnection con = new SqlConnection(Global.ConnectionString))
                {
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@UserName", User.Identity.GetUserName());
                    parameters.Add("@ReqID", ID);
                    parameters.Add("@NationalID", NationalID);
                    if (con.State == ConnectionState.Closed) con.Open();
                    var oRequests = con.Query<AllRequests>("GetRequestsByNationalID", parameters, commandType: CommandType.StoredProcedure).ToList();
                    if (oRequests != null && oRequests.Count() > 0)
                    {
                        AllRequestss = oRequests.ToList();
                    }
                    return AllRequestss;
                }
            }
            catch (Exception e)
            {
                return AllRequestss;
            }
        }

        public async Task<IActionResult> AllRequestsList(int ID, string NationalID)
        {
            try
            {
                ViewBag.AllRequestss = GetAllRequests(ID, NationalID);

                return View();
            }
            catch
            {

            }
            return View();
        }

        public List<Allforms> GetAllForms(int ID)
        {
            List<Allforms> Allformss = new List<Allforms>();

            try
            {
                using (IDbConnection con = new SqlConnection(Global.ConnectionString))
                {
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@UserName", User.Identity.GetUserName());
                    parameters.Add("@ReqID", ID);
                    if (con.State == ConnectionState.Closed) con.Open();
                    var oRequests = con.Query<Allforms>("GetAllForms", parameters, commandType: CommandType.StoredProcedure).ToList();
                    if (oRequests != null && oRequests.Count() > 0)
                    {
                        Allformss = oRequests.ToList();
                    }
                    return Allformss;
                }
            }
            catch (Exception e)
            {
                return Allformss;
            }
        }

        public async Task<IActionResult> AllFormsList(int ID)
        {
            try
            {
                ViewBag.AllForms = GetAllForms(ID);

                return View();
            }
            catch
            {

            }
            return View();
        }

        public JsonResult GetMngWarehouse(long WarehouseID)
        {
            string NationalIdMNG = _context.WarehouseOfficial.Where(a => a.WarehouseID == WarehouseID && a.WarehouseOfficialTypeID == 4 && a.Active == true).Select(a => a.HR_EMP_ID).FirstOrDefault();

            var Data = _context.HR_Employees.Where(a => a.nationalid == EF.Functions.Collate(NationalIdMNG, "SQL_Latin1_General_CP1_CI_AS")).FirstOrDefault();
            if (Data is not null)
            {
                Data.ManagerName = Data.hrgrdname + " / " + Data.name;
                Data.ManagerID = Data.nationalid;
                Data.ManagerFlage = 1;
            }

            return Json(Data);
        }
        public JsonResult GetRegionMngWarehouse(long WarehouseID)
        {
            int Stp_ST_ID = _context.Warehouse.Where(a => a.WarehouseID == WarehouseID).Select(a => a.Stp_ST_ID).FirstOrDefault();
            int? MAnagerSTP_ST_ID = _context.STP_STVW.Where(a => a.STP_ST_ID == Stp_ST_ID).Select(a => a.managerId).FirstOrDefault();
            var Data = _context.HR_Employees.Where(a => a.hrempid == MAnagerSTP_ST_ID).FirstOrDefault();
            //var Data = _context.HR_Employees.Where(a => a.nationalid == EF.Functions.Collate(NationalIdMNG, "SQL_Latin1_General_CP1_CI_AS")).FirstOrDefault();
            if (Data is not null)
            {
                Data.ManagerName = Data.hrgrdname + " / " + Data.name;
                Data.ManagerID = Data.nationalid;
                Data.ManagerFlage = 1;
            }

            return Json(Data);
        }

        //public IActionResult CahngWarehouseID(long WarehouseID)
        //{
        //    int MJR_ST = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.hrmjrstid).FirstOrDefault();
        //    ViewData["WarehouseID"] = new SelectList(_context.Warehouse.Where(a => (a.HR_MJR_ST_ID == MJR_ST || a.HR_MJR_ST_ID == 5) && a.WarehouseNatureID == 2 && a.IsActive == true && a.Mechanisms == false && a.WarehouseID != WarehouseID), "WarehouseID", "WarehouseName");
        //    return View();
        //}
        public JsonResult GetCahngeWarehouseID(int Id)
        {

            if (Id == 0)
                return Json(false);

            var departmentId = _context.Warehouse
                            .Where(w => w.WarehouseID == Id)
                            .Select(w => w.SupplyDepartmentID)
                            .FirstOrDefault();

            if (departmentId == 0)
            {
                // إذا لم يوجد مستودع بهذا الـ ID
                return Json(new { success = false, message = "المستودع غير موجود", data = new List<object>() });
            }


            int MJR_ST = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.hrmjrstid).FirstOrDefault();
            var ranks = _context.Warehouse.Where(x => (x.HR_MJR_ST_ID == MJR_ST || x.HR_MJR_ST_ID == 25) && x.WarehouseNatureID == 2 && x.IsActive == true && x.Mechanisms == false && x.WarehouseID != Id && x.SupplyDepartmentID == departmentId).Select(c => new
            {
                ID = c.WarehouseID,
                Text = c.WarehouseName
            });


            return Json(ranks);
        }
        public JsonResult GetEmployeeInfo2(int id)
        {
            var data = _context.RequestMasters.Where(x => x.Id == id).FirstOrDefault();
            string UserName = data.NationalID;
            var Data = _context.HR_Employees.Where(a => a.nationalid == UserName).FirstOrDefault();
            if (data.NameRecipient == null)
            {
                Data.ManagerName = Data.name;
            }
            else
            {
                Data.ManagerName = data.NameRecipient;
            }

            return Json(Data);
        }

        // GET: Stock/RequestMasters/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var requestMaster = await _context.RequestMasters
                .Include(r => r.RequestStatuss)
                .Include(r => r.RequestBeneficiarys)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (requestMaster == null)
            {
                return NotFound();
            }

            return View(requestMaster);
        }

        public JsonResult GetAttrebutes(int ID, string attrebutesValuesID, string attrebutesValuesName, string attrebutesID)
        {
            var Data = _context.AttributesValue.Include(a => a.Attribute).Where(a => a.AttributesValueID == ID).FirstOrDefault();
            var Attrebute = _context.AttributesValue.Where(a => a.AttributesValueID == Data.AttributesValueID).FirstOrDefault();


            if (attrebutesValuesName == null)
            {
                Data.PAssNames = Data.Attribute.AttributeName + '/' + Data.AttributeValueName;
                Data.PassIDs = Data.AttributesValueID.ToString();
                Data.passMIDs = Data.AttributeID.ToString();
            }
            else
            {
                if ((attrebutesID.Contains("-" + Attrebute.AttributeID + "-") == true || attrebutesID.Contains(Attrebute.AttributeID + "-") || attrebutesID.Contains("-" + Attrebute.AttributeID)) && (attrebutesValuesName.Contains("-" + Data.Attribute.AttributeName + '/' + Data.AttributeValueName + "-") == false && attrebutesValuesName.Contains(Data.Attribute.AttributeName + '/' + Data.AttributeValueName + "-") == false && attrebutesValuesName.Contains("-" + Data.Attribute.AttributeName + '/' + Data.AttributeValueName) == false))
                {
                    Data.PAssNames = attrebutesValuesName;
                    Data.PassIDs = attrebutesValuesID;
                    Data.passMIDs = attrebutesID;
                }
                else if (attrebutesID == Attrebute.AttributeID.ToString() && attrebutesValuesName != Data.Attribute.AttributeName + '/' + Data.AttributeValueName)
                {
                    Data.PAssNames = attrebutesValuesName;
                    Data.PassIDs = attrebutesValuesID;
                    Data.passMIDs = attrebutesID;
                }
                else
                {

                    if (attrebutesValuesName.Contains("-" + Data.Attribute.AttributeName + '/' + Data.AttributeValueName + "-") == true || attrebutesValuesName.Contains(Data.Attribute.AttributeName + '/' + Data.AttributeValueName + "-") == true)
                    {
                        attrebutesValuesName = attrebutesValuesName.Replace(Data.Attribute.AttributeName + '/' + Data.AttributeValueName + "-", "");
                        attrebutesValuesID = attrebutesValuesID.Replace(Data.AttributesValueID + "-", "");
                        attrebutesID = attrebutesID.Replace(Data.AttributeID + "-", "");

                        Data.PAssNames = attrebutesValuesName;
                        Data.PassIDs = attrebutesValuesID;
                        Data.passMIDs = attrebutesID;
                    }
                    else if (attrebutesValuesName.Contains("-" + Data.Attribute.AttributeName + '/' + Data.AttributeValueName))
                    {

                        attrebutesValuesName = attrebutesValuesName.Replace("-" + Data.Attribute.AttributeName + '/' + Data.AttributeValueName, "");
                        attrebutesValuesID = attrebutesValuesID.Replace("-" + Data.AttributesValueID, "");
                        attrebutesID = attrebutesID.Replace("-" + Data.AttributeID, "");

                        Data.PAssNames = attrebutesValuesName;
                        Data.PassIDs = attrebutesValuesID;
                        Data.passMIDs = attrebutesID;
                    }
                    else if (attrebutesValuesName == Data.Attribute.AttributeName + '/' + Data.AttributeValueName)
                    {
                        Data.PAssNames = "";
                        Data.PassIDs = "";
                        Data.passMIDs = "";
                    }
                    else
                    {
                        Data.PAssNames = attrebutesValuesName + '-' + Data.Attribute.AttributeName + '/' + Data.AttributeValueName;
                        Data.PassIDs = attrebutesValuesID + '-' + Data.AttributesValueID.ToString();
                        Data.passMIDs = attrebutesID + '-' + Data.AttributeID.ToString();

                    }
                }
            }

            return Json(Data);
        }


        public JsonResult GetItemsAttrebutes(int Id)
        {
            if (Id == 0)
                return Json(false);

            var ranks = _context.ItemsAttributesValue.Include(x => x.Attribute).Where(y => y.ItemID == Id && y.IsActive == true).Select(c => new
            {
                ID = c.AttributeValueID,
                Text = c.Attribute.AttributeName + " : " + c.AttributesValue.AttributeValueName
            });


            return Json(ranks);
        }
        public JsonResult GetItemTypeForItem(int Id)
        {
            if (Id == 0)
                return Json(0);

            var ItemType = _context.Item.Where(i => i.ItemID == Id).Select(c => new
            {
                ID = c.CustdysByid
            }).FirstOrDefault();


            return Json(ItemType);
        }

        [Authorize(Roles = "RequestStorekeeperOrder")]
        public IActionResult AddNewToWarehouse()
        {
            int MJR_ST = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.hrmjrstid).FirstOrDefault();
            long STP_ST_ID = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.stpstid).FirstOrDefault();


            long[] WarehouseIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.WarehouseOfficialTypeID == 5).Select(a => a.WarehouseID).ToArray();
            ViewData["RequestBeneficiaryID"] = new SelectList(_context.RequestBeneficiarys.Where(a => a.Id == 3), "Id", "BeneficiaryName");
            ViewData["ItemId"] = new SelectList(_context.Item.Where(x => x.IsActive == true && x.ItemID != 8), "ItemID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup.Where(x => x.IsActive == true && x.Mechanisms == false && x.SpareParts == false), "Id", "ItemsGroupName");
            ViewData["WarehouseID"] = new SelectList(_context.Warehouse.Where(a => (a.HR_MJR_ST_ID == MJR_ST || a.HR_MJR_ST_ID == 25) && a.WarehouseNatureID == 2 && a.IsActive == true && a.Mechanisms == false), "WarehouseID", "WarehouseName");
            ViewData["ToWarehouseID"] = new SelectList(_context.Warehouse.Where(a => WarehouseIDs.Contains(a.WarehouseID) && a.WarehouseNatureID == 2 && a.Mechanisms == false), "WarehouseID", "WarehouseName");
            ViewData["ItemDescriptionId"] = new SelectList(_context.ItemDescriptions, "ID", "Description");
            return View();
        }

        // POST: Stock/RequestMasters/AddNewToWarehouse
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddNewToWarehouse(RequestMaster RequestMasters)
        {

            var nvcFile = HttpContext.Request.Form.Files;
            string ImageItems = "";

            foreach (var item in nvcFile)
            {
                ImageItems = DateTime.Now.ToString("MMddHHmmffff") + item.FileName;
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Attachments\\" + ImageItems);

                using (System.IO.Stream stream = new FileStream(path, FileMode.Create))
                {
                    item.CopyTo(stream);
                }
            }
            RequestMasters.UploadAttach = ImageItems;
            RequestMasters.NationalID = User.Identity.GetUserName();
            var Data = _context.HR_Employees.Where(a => a.nationalid == RequestMasters.NationalID).FirstOrDefault();
            RequestMasters.DepartmentIDLVL1 = Data.stpstidlvl1;
            RequestMasters.CreationDate = DateTime.Now;
            RequestMasters.CreatedBy = User.Identity.GetUserName();
            RequestMasters.StatusID = 1;
            RequestMasters.RequestType = 1;
            RequestMasters.GroupID = 2; // default value
            _context.Add(RequestMasters);

            await _context.SaveChangesAsync();

            RequestMasterLog RequestMasterLogs = new RequestMasterLog();
            RequestMasterLogs.RequestID = RequestMasters.Id;
            RequestMasterLogs.StatusID = 1;
            RequestMasterLogs.StatusIDOld = 0;
            RequestMasterLogs.CreationDate = DateTime.Now;
            RequestMasterLogs.NationalID = User.Identity.GetUserName();
            _context.Add(RequestMasterLogs);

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

                        RequestDetail RequestDetails = new RequestDetail();

                        var lines = item.Value.Split(',');
                        long Qty = Convert.ToInt64(lines[3]);
                        int GroupId = Convert.ToInt32(lines[4]);
                        long ItemId = Convert.ToInt64(lines[5]);
                        int Unit = Convert.ToInt32(lines[6]);
                        string AttributeIds = "";
                        string AttributeNames = "";
                        string Notes = "";

                        if (lines.Length == 10)
                        {
                            AttributeIds = lines[7];
                            AttributeNames = lines[8];
                            Notes = lines[9];
                        }
                        else if (lines.Length == 9)
                        {
                            AttributeIds = lines[7];
                            AttributeNames = lines[8];
                        }
                        else if (lines.Length == 8)
                        {
                            Notes = lines[7];
                        }

                        if (AttributeIds != "")
                        {
                            Regex nymber = new Regex(@"^\d+");
                            var sp = AttributeIds.Split('-').OrderBy(x => Convert.ToInt32(nymber.Match(x).Value)).ThenBy(x => nymber.Replace(x, ""));

                            AttributeIds = "";
                            AttributeNames = "";
                            foreach (var t in sp)
                            {
                                var AttName = _context.AttributesValue.Where(x => x.AttributesValueID == Convert.ToInt32(t)).Select(x => x.AttributeValueName).FirstOrDefault();
                                if (AttributeIds == "")
                                {
                                    AttributeIds = t;
                                    AttributeNames = AttName;
                                }
                                else
                                {
                                    AttributeIds = AttributeIds + "-" + t;
                                    AttributeNames = AttributeNames + "-" + AttName;
                                }
                            }
                        }

                        RequestDetails.StatusID = 1;
                        RequestDetails.GroupID = GroupId;
                        RequestDetails.Notes = Notes;
                        RequestDetails.ItemID = ItemId;
                        RequestDetails.AttributeIds = AttributeIds;
                        RequestDetails.AttributeNames = AttributeNames;
                        RequestDetails.Quantity = Qty;
                        RequestDetails.QuantityApproved = 0;
                        RequestDetails.UnitID = Unit;
                        RequestDetails.ReasonRefuseID = 1;
                        RequestDetails.RequestID = RequestMasters.Id;
                        RequestDetails.CreationDate = DateTime.Now;
                        _context.RequestDetail.Add(RequestDetails);

                        _context.SaveChanges();

                        RequestDetailsLog RequestDetailsLogs = new RequestDetailsLog();
                        RequestDetailsLogs.RequestMasterID = RequestMasters.Id;
                        RequestDetailsLogs.RequestDetailsID = RequestDetails.Id;
                        RequestDetailsLogs.StatusID = 1;
                        RequestDetailsLogs.StatusIDOld = 0;
                        RequestDetailsLogs.CreationDate = DateTime.Now;
                        RequestDetailsLogs.NationalID = User.Identity.GetUserName();
                        _context.Add(RequestDetailsLogs);

                        _context.SaveChanges();
                    }

                }
            }

            //SendMessage("تم رفع طلب صرف جديد باسمك", "0508164379"); 
            ViewData["ItemId"] = new SelectList(_context.Item.Where(x => x.IsActive == true && x.ItemID != 8), "ItemID", "Name");
            ViewData["ItemDescriptionId"] = new SelectList(_context.ItemDescriptions, "ID", "Description");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup.Where(x => x.IsActive == true && x.Mechanisms == false && x.SpareParts == false), "Id", "ItemsGroupName");



            return RedirectToAction(nameof(MyRequests));
        }


        public JsonResult GetDepartment(long id)
        {
            var ItemsOfDepartmentByID = _context.ItemsOfDepartment.Include(a => a.SupplyDepartment).Where(a => a.ItemID == id && a.IsActive == true).FirstOrDefault();

            var Success = 2;
            var DepartmentID = 0;
            var DepartmentName = "";

            if (ItemsOfDepartmentByID is not null)
            {
                DepartmentID = ItemsOfDepartmentByID.SupplyDepartmentsID;
                DepartmentName = ItemsOfDepartmentByID.SupplyDepartment.Name;
                Success = 1;
            }

            return Json(new { success = Success, departmentid = DepartmentID, departmentname = DepartmentName });
        }
        public JsonResult GetGroupsByWarehouseID(int Id)
        {
            if (Id == 0)
                return Json(false);

            var departmentId = _context.Warehouse
                            .Where(w => w.WarehouseID == Id)
                            .Select(w => w.SupplyDepartmentID)
                            .FirstOrDefault();

            if (departmentId == 0)
            {
                // إذا لم يوجد مستودع بهذا الـ ID
                return Json(new { success = false, message = "المستودع غير موجود", data = new List<object>() });
            }
            var ranks = _context.ItemsGroup.Where(y => y.SupplyDepartmentID == departmentId).Select(c => new
            {
                ID = c.Id,
                Text = c.ItemsGroupName
            });

            return Json(ranks);
        }


        public IActionResult AddNew()
        {


            int MJR_ST = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.hrmjrstid).FirstOrDefault();
            long STP_ST_ID = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.stpstid).FirstOrDefault();
            var STP_PRISNCount = _context.STP_STVW.Where(a => a.STP_ST_ID == STP_ST_ID).Count();
            var STP_PRISN = _context.STP_STVW.Where(a => a.STP_ST_ID == STP_ST_ID).FirstOrDefault();
            if ((User.IsInRole("Requests")))
            {
                ViewData["RequestBeneficiaryID"] = new SelectList(_context.RequestBeneficiarys.Where(a => a.Id != 3).OrderByDescending(x => x.Id), "Id", "BeneficiaryName"); /*a.Id == 1 ||*/
            }
            else
            {
                ViewData["RequestBeneficiaryID"] = new SelectList(_context.RequestBeneficiarys.Where(a => a.Id == 1 || a.Id == 0), "Id", "BeneficiaryName");/*a.Id == 1 ||*/
            }

            ViewData["GroupId"] = new SelectList(_context.ItemsGroup.Where(x => x.IsActive == true && x.Mechanisms == false && x.SpareParts == false), "Id", "ItemsGroupName");

            //if (STP_PRISN.STP_PRISN_ID != null && STP_PRISN.STP_PRISN_ID > 1)
            //{
            ViewData["WarehouseID"] = new SelectList(_context.Warehouse.Where(a => a.IsActive == true && a.Mechanisms == false && a.HR_MJR_ST_ID == MJR_ST && a.PRISN_ID == STP_PRISN.STP_PRISN_ID && a.WarehouseNatureID == 2), "WarehouseID", "WarehouseName");
            int WarehouseCount = _context.Warehouse.Where(a => a.IsActive == true && a.Mechanisms == false && a.HR_MJR_ST_ID == MJR_ST && a.PRISN_ID == STP_PRISN.STP_PRISN_ID && a.WarehouseNatureID == 2).Count();
            if (WarehouseCount == 0)
            {
                ViewData["WarehouseID"] = new SelectList(_context.Warehouse.Where(a => a.IsActive == true && a.Mechanisms == false && a.HR_MJR_ST_ID == MJR_ST && a.WarehouseNatureID == 2), "WarehouseID", "WarehouseName");
            }
            //}
            //else
            //{
            //    ViewData["WarehouseID"] = new SelectList(_context.Warehouse.Where(a => a.IsActive == true && a.Mechanisms == false && a.WarehouseNatureID == 2), "WarehouseID", "WarehouseName");
            //}
            ViewData["ItemDescriptionId"] = new SelectList(_context.ItemDescriptions, "ID", "Description");


            // جلب سلسلة الإدارات
            var hierarchy = GetHierarchyToRoot(STP_ST_ID);

            // جلب الإدارة الحالية للموظف
            var currentDepartment = hierarchy.LastOrDefault();
            // جلب الإدارة الحالية للموظف
            var currentDepartment2 = hierarchy.Where(a => (a.lvl == "2" && a.HR_MJR_ST_ID == 25) || (a.lvl == "3" && a.HR_MJR_ST_ID != 25)).FirstOrDefault();
            ViewBag.currentDepartment2 = currentDepartment2.DepartmentID;
            ViewBag.currentDepartmentName2 = currentDepartment2.DepartmentName;

            // إرسال البيانات إلى الـ View
            ViewBag.Departments = hierarchy;
            //// إعداد القائمة المنسدلة
            //ViewBag.Departments = hierarchy.Select(d => new SelectListItem
            //{
            //    Value = d.DepartmentID.ToString(),
            //    Text = d.DepartmentName
            //    //Selected = currentDepartment != null && d.DepartmentID == currentDepartment.DepartmentID
            //}).ToList();

            // إرسال بيانات الإدارة الحالية (إذا كنت تريد استخدامها)
            ViewBag.CurrentDepartmentName = currentDepartment?.DepartmentName;
            ViewBag.CurrentDepartmentID = currentDepartment?.DepartmentID;
            return View();
        }

        // POST: Stock/RequestMasters/AddNew
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddNew(RequestMaster RequestMasters)
        {

            var nvcFile = HttpContext.Request.Form.Files;
            string ImageItems = "";

            foreach (var item in nvcFile)
            {
                ImageItems = DateTime.Now.ToString("MMddHHmmffff") + item.FileName;
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Attachments\\" + ImageItems);

                using (System.IO.Stream stream = new FileStream(path, FileMode.Create))
                {
                    item.CopyTo(stream);
                }
            }
            RequestMasters.UploadAttach = ImageItems;
            RequestMasters.NationalID = User.Identity.GetUserName();
            var Data = _context.HR_Employees.Where(a => a.nationalid == RequestMasters.ManagerNationalID).FirstOrDefault();
            RequestMasters.DepartmentIDLVL1 = Data.stpstidlvl1;
            RequestMasters.CreationDate = DateTime.Now;
            RequestMasters.CreatedBy = User.Identity.GetUserName();
            RequestMasters.StatusID = 1;
            RequestMasters.RequestType = 1;
            RequestMasters.GroupID = 2; // default value
            var Data2 = _context.HR_Employees.Where(a => a.nationalid == RequestMasters.NationalID).FirstOrDefault();

            var hierarchy = GetHierarchyToRoot(Data2.stpstid);

            foreach (var item in hierarchy)
            {
                if (RequestMasters.DepartmentName1 is null && item.DepartmentID != 12928)
                {
                    RequestMasters.DepartmentID1 = Convert.ToInt32(item.DepartmentID);
                    RequestMasters.DepartmentName1 = item.DepartmentName;
                }
                else if (RequestMasters.DepartmentName2 is null && item.DepartmentID != 12928)
                {
                    RequestMasters.DepartmentID2 = Convert.ToInt32(item.DepartmentID);
                    RequestMasters.DepartmentName2 = item.DepartmentName;
                }
                else if (RequestMasters.DepartmentName3 is null && item.DepartmentID != 12928)
                {
                    RequestMasters.DepartmentID3 = Convert.ToInt32(item.DepartmentID);
                    RequestMasters.DepartmentName3 = item.DepartmentName;
                }
                else if (RequestMasters.DepartmentName4 is null && item.DepartmentID != 12928)
                {
                    RequestMasters.DepartmentID4 = Convert.ToInt32(item.DepartmentID);
                    RequestMasters.DepartmentName4 = item.DepartmentName;
                }
                else if (RequestMasters.DepartmentName5 is null && item.DepartmentID != 12928)
                {
                    RequestMasters.DepartmentID5 = Convert.ToInt32(item.DepartmentID);
                    RequestMasters.DepartmentName5 = item.DepartmentName;
                }
            }
            // 16710 ذهبان
            // 16731 مكة
            // 16752 مدينة
            // 16683 رياض
            // 16656 الشرقية

            if (new[] { 16710, 16731, 16752, 16683, 16656 }.Contains(RequestMasters.DepartmentID3))
            {
                RequestMasters.StatusID = 15;
            }
            _context.Add(RequestMasters);


            await _context.SaveChangesAsync();

            RequestMasterLog RequestMasterLogs = new RequestMasterLog();
            RequestMasterLogs.RequestID = RequestMasters.Id;
            RequestMasterLogs.StatusID = 1;
            RequestMasterLogs.StatusIDOld = 0;
            RequestMasterLogs.CreationDate = DateTime.Now;
            RequestMasterLogs.NationalID = User.Identity.GetUserName();
            _context.Add(RequestMasterLogs);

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

                        RequestDetail RequestDetails = new RequestDetail();

                        var lines = item.Value.Split(',');
                        long Qty = Convert.ToInt64(lines[3]);
                        int GroupId = Convert.ToInt32(lines[4]);
                        long ItemId = Convert.ToInt64(lines[5]);
                        int Unit = Convert.ToInt32(lines[6]);
                        string AttributeIds = "";
                        string AttributeNames = "";
                        string Notes = "";
                        var nationalIdRecipient = "";

                        if (lines.Length == 10)
                        {
                            AttributeIds = lines[7];
                            AttributeNames = lines[8];
                            //Notes = lines[9];
                            var parts = lines[9].ToString().Split('|');
                            Notes = parts[0].Trim();
                            nationalIdRecipient = parts[1].Trim();
                        }
                        else if (lines.Length == 9)
                        {
                            AttributeIds = lines[7];
                            AttributeNames = lines[8];
                        }
                        else if (lines.Length == 8)
                        {
                            //Notes = lines[7];
                            var parts = lines[7].ToString().Split('|');
                            Notes = parts[0].Trim();
                            nationalIdRecipient = parts[1].Trim();
                        }

                        if (AttributeIds != "")
                        {
                            Regex nymber = new Regex(@"^\d+");
                            var sp = AttributeIds.Split('-').OrderBy(x => Convert.ToInt32(nymber.Match(x).Value)).ThenBy(x => nymber.Replace(x, ""));

                            AttributeIds = "";
                            AttributeNames = "";
                            foreach (var t in sp)
                            {
                                var AttName = _context.AttributesValue.Include(x => x.Attribute).Where(x => x.AttributesValueID == Convert.ToInt32(t)).Select(x => x.AttributeValueName + '/' + x.Attribute.AttributeName).FirstOrDefault();
                                if (AttributeIds == "")
                                {
                                    AttributeIds = t;
                                    AttributeNames = AttName;
                                }
                                else
                                {
                                    AttributeIds = AttributeIds + "-" + t;
                                    AttributeNames = AttributeNames + "-" + AttName;
                                }
                            }
                        }
                        if (long.TryParse(nationalIdRecipient, out long id))
                        {
                            RequestDetails.NationalIDRecipient = id;
                        }
                        else
                        {
                            RequestDetails.NationalIDRecipient = null;
                        }
                        RequestDetails.StatusID = 1;
                        RequestDetails.GroupID = GroupId;
                        RequestDetails.Notes = Notes;
                        RequestDetails.ItemID = ItemId;
                        RequestDetails.AttributeIds = AttributeIds;
                        RequestDetails.AttributeNames = AttributeNames;
                        RequestDetails.Quantity = Qty;
                        RequestDetails.QuantityApproved = 0;
                        RequestDetails.UnitID = Unit;
                        RequestDetails.ReasonRefuseID = 1;
                        RequestDetails.RequestID = RequestMasters.Id;
                        RequestDetails.CreationDate = DateTime.Now;

                        _context.RequestDetail.Add(RequestDetails);
                        RequestMasters.GroupID = GroupId;
                        _context.SaveChanges();

                        RequestDetailsLog RequestDetailsLogs = new RequestDetailsLog();
                        RequestDetailsLogs.RequestMasterID = RequestMasters.Id;
                        RequestDetailsLogs.RequestDetailsID = RequestDetails.Id;
                        RequestDetailsLogs.StatusID = 1;
                        RequestDetailsLogs.StatusIDOld = 0;
                        RequestDetailsLogs.CreationDate = DateTime.Now;
                        RequestDetailsLogs.NationalID = User.Identity.GetUserName();
                        _context.Add(RequestDetailsLogs);

                        _context.SaveChanges();



                    }
                }
            }

            //SendMessage("تم رفع طلب صرف جديد أرجو الدخول لخدمة المستوعات من البوابة الداخلية لإكمال الإجراء", "0554169466");

            var DataManager = _context.HR_Employees.Where(a => a.nationalid == RequestMasters.ManagerNationalID).FirstOrDefault();

            // SendMessage("تم رفع طلب صرف جديد من قبل موظف أرجو الدخول لنظام المستودعات من البوابة الداخلية لإكمال الإجراء", DataManager.mobail);

            ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Name");
            ViewData["ItemDescriptionId"] = new SelectList(_context.ItemDescriptions, "ID", "Description");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup.Where(x => x.IsActive == true && x.Mechanisms == false && x.SpareParts == false), "Id", "ItemsGroupName");
            return RedirectToAction(nameof(MyRequests));
        }

        public async Task<bool> SendMessage(string MassegeBody, string PhoneNumbers)
        {

            RICHSMS Sendsms = new RICHSMS();
            string[] Numbers = { PhoneNumbers };
            await Sendsms.SendSMSToList("FSF-it", Numbers, MassegeBody);
            return true;
        }

        // GET: Stock/RequestMasters/Create
        public IActionResult Create()
        {
            ViewData["RequestBeneficiaryID"] = new SelectList(_context.RequestBeneficiarys, "Id", "BeneficiaryName");
            ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup.Where(x => x.IsActive == true && x.Mechanisms == false && x.SpareParts == false), "Id", "ItemsGroupName");
            return View();
        }

        // POST: Stock/RequestMasters/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RequestMaster RequestMasters)
        {

            RequestMasters.NationalID = User.Identity.GetUserName();
            var Data = _context.HR_Employees.Where(a => a.nationalid == RequestMasters.NationalID).FirstOrDefault();
            RequestMasters.DepartmentIDLVL1 = Data.stpstidlvl1;
            RequestMasters.CreationDate = DateTime.Now;
            RequestMasters.CreatedBy = User.Identity.GetUserName();
            RequestMasters.StatusID = 1;
            _context.Add(RequestMasters);
            await _context.SaveChangesAsync();

            ViewData["RequestBeneficiaryID"] = new SelectList(_context.Item, "Id", "BeneficiaryName");
            ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup.Where(x => x.IsActive == true && x.Mechanisms == false && x.SpareParts == false), "Id", "ItemsGroupName");

            var nvc = HttpContext.Request.Form.ToDictionary(x => x.Key, x => x.Value.ToString());
            foreach (var item in nvc)
            {
                int count = item.Key.Length;
                if (count > 8)
                {
                    string Key = item.Key.Substring(0, 8);
                    if (Key == "tblValue")
                    {

                        RequestDetail RequestDetails = new RequestDetail();

                        var lines = item.Value.Split(',');

                        int GroupId = Convert.ToInt32(lines[5]);
                        long ItemId = Convert.ToInt64(lines[6]);
                        string Desc = lines[2];
                        int Unit = Convert.ToInt32(lines[7]);
                        long Qty = Convert.ToInt64(lines[4]);

                        RequestDetails.StatusID = 1;
                        RequestDetails.GroupID = GroupId;
                        RequestDetails.ItemID = ItemId;
                        RequestDetails.Description = Desc;
                        RequestDetails.Quantity = Qty;
                        RequestDetails.QuantityApproved = 0;
                        RequestDetails.UnitID = Unit;
                        RequestDetails.RequestID = RequestMasters.Id;
                        RequestDetails.CreationDate = DateTime.Now;

                        _context.RequestDetail.Add(RequestDetails);
                        _context.SaveChanges();

                    }
                }
            }
            ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup.Where(x => x.IsActive == true && x.Mechanisms == false && x.SpareParts == false), "Id", "ItemsGroupName");
            return RedirectToAction(nameof(MyRequests));
        }


        // GET: Stock/RequestMasters/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var requestMaster = await _context.RequestMasters.FindAsync(id);
            if (requestMaster == null)
            {
                return NotFound();
            }
            ViewData["WarehouseID"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName", requestMaster.WarehouseID);
            return View(requestMaster);
        }

        // POST: Stock/RequestMasters/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,StatusID,NationalID,DepartmentID,LevelName,HR_JB_ID,Mobail,WarehouseID,ReasonRefuse,RequestType,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] RequestMaster requestMaster)
        {
            if (id != requestMaster.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(requestMaster);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RequestMasterExists(requestMaster.Id))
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
            ViewData["WarehouseID"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName", requestMaster.WarehouseID);
            return View(requestMaster);
        }

        // GET: Stock/RequestMasters/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var requestMaster = await _context.RequestMasters
                .Include(r => r.RequestStatuss)
                .Include(r => r.RequestBeneficiarys)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (requestMaster == null)
            {
                return NotFound();
            }

            return View(requestMaster);
        }

        // POST: Stock/RequestMasters/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var requestMaster = await _context.RequestMasters.FindAsync(id);
            _context.RequestMasters.Remove(requestMaster);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RequestMasterExists(int id)
        {
            return _context.RequestMasters.Any(e => e.Id == id);
        }

        [HttpGet]
        public async Task<IActionResult> PrintRequest(int id)
        {
            try
            {
                // ===== Manager info =====
                int? managerId = _context.STP_STVW
                    .Where(a => a.STP_ST_ID == 17214)
                    .Select(a => a.managerId)
                    .FirstOrDefault();

                var managerInfo = _context.HR_Employees
                    .Where(e => e.hrempid == managerId)
                    .Select(e => new
                    {
                        Name = e.name,
                        Grade = e.hrgrdname
                    })
                    .FirstOrDefault();

                // ===== Request master =====
                var data = await _context.RequestMasters
                    .FirstOrDefaultAsync(a => a.Id == id);

                if (data == null)
                    return NotFound();

                // ===== Items =====
                var requestItems = await _context.RequestDetail
                    .Include(rd => rd.Item)
                    .Include(rd => rd.Mensuration)
                    .Where(rd => rd.RequestID == id)
                    .Select(rd => new PrintRequestItemDto
                    {
                        itemName = rd.Item != null ? rd.Item.Name : null,
                        itemUnit = rd.Mensuration != null ? rd.Mensuration.MensurationName : null,

                        requestedQuantity = rd.Quantity,
                        acceptedQuantity = rd.QuantityApproved,
                        //balance = rd.Quantity - rd.QuantityApproved,
                        balance =
                                (
                                    _context.ItemsQuantities
                                        .Where(t =>
                                            t.ItemId == rd.ItemID &&
                                            t.WarehouseID == data.WarehouseID &&
                                            t.IsReserved == false)
                                        .Sum(i => (int?)i.InsideQuantity - i.OutsideQuantity) ?? 0
                                )
                                -
                                (
                                    _context.RequestDetail
                                        .Where(t =>
                                            t.ItemID == rd.ItemID &&
                                            t.RequestMasters.WarehouseID == data.WarehouseID &&
                                            t.RequestMasters.StatusID != 6 &&
                                            t.RequestMasters.StatusID != 9 &&
                                            t.RequestMasters.StatusID != 12 &&
                                            (t.StatusID == 2 || t.StatusID == 3))
                                        .Sum(i => (int?)i.QuantityApproved) ?? 0
                                ),
                        //previouslySpent = rd.ItemsQuantitiesByYear,
                        previouslySpent =
                                _context.RequestDetail
                                    .Where(a =>
                                        a.RequestMasters.NationalID == rd.RequestMasters.NationalID &&
                                        a.RequestMasters.RequestBeneficiaryID == rd.RequestMasters.RequestBeneficiaryID &&
                                        a.ItemID == rd.ItemID &&
                                        (a.StatusID == 2 || a.StatusID == 3) &&
                                        new[] { 3, 6, 8, 9 }.Contains(a.RequestMasters.StatusID)
                                    )
                                    .Sum(i => (int?)i.QuantityApproved) ?? 0,

                        recipIdentidentityNumber = rd.NationalIDRecipient != null
                            ? rd.NationalIDRecipient.ToString()
                            : null,

                        recipientName = rd.NationalIDRecipient != null
                            ? _context.HR_Employees
                                .Where(e => e.nationalid == rd.NationalIDRecipient.ToString())
                                .Select(x => x.name)
                                .FirstOrDefault()
                            : null
                    })
                    .ToListAsync();

                var requestedDepartment = "";
                if (!string.IsNullOrWhiteSpace(data.DepartmentName) &&
                            !string.IsNullOrWhiteSpace(data.DepartmentName2))
                {
                    requestedDepartment = $"{data.DepartmentName} > {data.DepartmentName2}";
                }
                else if (!string.IsNullOrWhiteSpace(data.DepartmentName))
                {
                    requestedDepartment = data.DepartmentName;
                }
                else if (!string.IsNullOrWhiteSpace(data.DepartmentName2))
                {
                    requestedDepartment = data.DepartmentName2;
                }


                // ===== Final DTO =====
                var model = new PrintRequestDto
                {
                    requestNumber = data.Id,
                    requestDate = data.CreationDate,
                    requestedPart = requestedDepartment,
                    requestedJustification = data.ReasonRequest,
                    managerName = managerInfo?.Name,
                    managerGrade = managerInfo?.Grade,
                    warehouseName = _context.Warehouse.Where(x => x.WarehouseID == data.WarehouseID).FirstOrDefault().WarehouseName,
                    requestItems = requestItems
                };
                var jsonString = JsonSerializer.Serialize(model);
                // IMPORTANT: return PARTIAL VIEW
                return PartialView("PrintRequest", model);
            }
            catch
            {
                return StatusCode(500, "حدث خطأ أثناء معالجة الطلب");
            }
        }

    }
}
