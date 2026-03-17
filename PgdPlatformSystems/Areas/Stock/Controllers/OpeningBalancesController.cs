using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using EmployeeInfo.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QRCoder;
using Stocks.Services.Data;
using Stocks.Services.Data.Entities;
using PgdPlatformSystems.Models;
using System.Text.RegularExpressions;

namespace PgdPlatformSystems.Areas.Stock.Controllers
{
    [Area("Stock")]
    public class OpeningBalancesController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StocksDbContext _context;

        public OpeningBalancesController(StocksDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }



        public JsonResult ActionSerialNumbertems(int idDetail, string SerialNO)
        {
            var success = 1;
            var CustdysBySerialNo = _context.Custdys.Where(a => a.SerialNumber == SerialNO).Count();
            var CustdysByOpenID = _context.Custdys.Where(a => a.TransactionID == idDetail && a.CustdyById == 7 && a.SerialNumber == null).Count();
            var CustdysAddSerialNo = _context.Custdys.Where(a => a.TransactionID == idDetail && a.CustdyById == 7 && a.SerialNumber == null).FirstOrDefault();

            if (CustdysBySerialNo > 0)
            {
                success = 2;
            }
            else if (CustdysByOpenID == 0)
            {
                success = 3;
            }
            else
            {
                CustdysAddSerialNo.SerialNumber = SerialNO;
                _context.SaveChanges();
                success = 1;

                var CustdysAddSerialNoNull = _context.Custdys.Where(a => a.TransactionID == idDetail && a.CustdyById == 7 && a.SerialNumber == null).Count();

                if (CustdysAddSerialNoNull == 0)
                {
                    success = 4;
                }
            }
            return Json(new { success });
        }


        //public IActionResult SerialNumberCustdyList(int OpeningBalanceID)
        //{
        //    var data = _context.Custdys.Include(t => t.Item).Where(a => a.TransactionID == OpeningBalanceID && a.CustdyById == 7).ToList();


        //    return View(data);
        //}

        public async Task<IActionResult> SerialNumberCustdyList(int Pages, int Takes, int searchText, string searchval, int OpeningBalanceID)
        {
            Paging pg = new Paging(_httpContextAccessor);
            int offset = 1;
            int skip = 0;
            int total = 0;
            string paging;

            //if (searchText == 1)
            //{
            //    if (Pages == 1)
            //        skip = 0;
            //    else
            //        skip = ((Pages - 1) * Takes);

            //    total = _context.Custdys.Include(t => t.Item).Where(a => a.TransactionID == OpeningBalanceID && a.SerialNumber == searchval && a.CustdyById == 7).Count();
            //    var data = await _context.Custdys.Include(t => t.Item).Where(a => a.TransactionID == OpeningBalanceID && a.SerialNumber == searchval && a.CustdyById == 7).OrderBy(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
            //    paging = pg.Pagination(total, Pages, Takes, offset, "", "OpeningBalances", "/Index", "");
            //    ViewBag.Paging = paging;

            //    return View(data);
            //}
            //else
            //{
            if (Pages == 1)
                skip = 0;
            else
                skip = ((Pages - 1) * Takes);

            total = _context.Custdys.Include(t => t.Item).Where(a => a.TransactionID == OpeningBalanceID && a.CustdyById == 7).Count();
            var data = await _context.Custdys.Include(t => t.Item).Where(a => a.TransactionID == OpeningBalanceID && a.CustdyById == 7).OrderBy(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
            paging = pg.Pagination(total, Pages, Takes, offset, "", "OpeningBalances", "/Index", "");
            ViewBag.Paging = paging;

            return View(data);
            //}
        }

        public JsonResult ActionDeleteSerialNumber(int id)
        {
            var CustdysAddSerialNo = _context.Custdys.Where(a => a.ID == id).FirstOrDefault();
            CustdysAddSerialNo.SerialNumber = null;
            _context.SaveChanges();

            var success = 1;
            return Json(new { success });
        }


        //[ClaimRequirement(ClaimTypes.Role, "OpeningBalance.OpeningBalance1")]
        public async Task<IActionResult> WarehousesList(int Pages, int Takes, int searchText, string searchval)
        {
            //long[] WareID = new long[] { 49,157}; 
            //long[] WarehouseID = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.WarehouseOfficialTypeID == 5 && WareID.Contains(a.WarehouseID)).Select(a => a.WarehouseID).ToArray();

            long[] WarehouseID = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.WarehouseOfficialTypeID == 5).Select(a => a.WarehouseID).ToArray();
            var hrmjrstid = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.hrmjrstid).FirstOrDefault();

            ViewData["FromWarehousesID"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseNatureID == 4 && WarehouseID.Contains(x.WarehouseID)), "WarehouseID", "WarehouseName");

            //if (WarehouseID is not null)
            //{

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

                        total = _context.Warehouse.Include(t => t.WarehousesCategory).Include(t => t.WarehouseNature).Where(x => x.Mechanisms == false && x.WarehouseName.Contains(searchval) && WarehouseID.Contains(x.WarehouseID)).Count();
                        var data = _context.Warehouse.Include(t => t.WarehousesCategory).Include(t => t.WarehouseNature).Where(x => x.Mechanisms == false && x.WarehouseName.Contains(searchval) && WarehouseID.Contains(x.WarehouseID)).Skip(skip).Take(Takes).ToList();

                        if (User.Identity.GetUserName() == "1111111111")
                        {
                            total = _context.Warehouse.Include(t => t.WarehousesCategory).Include(t => t.WarehouseNature).Where(x => x.Mechanisms == false && x.WarehouseName.Contains(searchval)).Count();
                            data = _context.Warehouse.Include(t => t.WarehousesCategory).Include(t => t.WarehouseNature).Where(x => x.Mechanisms == false && x.WarehouseName.Contains(searchval)).Skip(skip).Take(Takes).ToList();
                        }

                        foreach (var item in data)
                        {
                            item.Stp_ST_Name = _context.STP_STVW.Where(a => a.STP_ST_ID == item.Stp_ST_ID).Select(i => i.NM_A).FirstOrDefault();
                            item.HR_MJR_ST_Name = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == item.HR_MJR_ST_ID).Select(i => i.Sec_unt_Nm).FirstOrDefault();
                            if (item.PRISN_ID != 0)
                            {
                                item.PRISN_Name = _context.STP_PRISN_VW.Where(a => a.STP_PRISN_ID == item.PRISN_ID).Select(i => i.NM_A).FirstOrDefault();
                            }
                        }

                        paging = pg.Pagination(total, Pages, Takes, offset, "", "Warehouses", "/Index", "");
                        ViewBag.Paging = paging;
                        return View(data);
                    case 2:
                        total = _context.Warehouse.Include(t => t.WarehousesCategory).Include(t => t.WarehouseNature).Where(x => x.Mechanisms == false && x.Stp_ST_Name.Contains(searchval) && WarehouseID.Contains(x.WarehouseID)).Count();
                        var data2 = _context.Warehouse.Include(t => t.WarehousesCategory).Include(t => t.WarehouseNature).Where(x => x.Mechanisms == false && x.Stp_ST_Name.Contains(searchval) && WarehouseID.Contains(x.WarehouseID)).Skip(skip).Take(Takes).ToList();

                        if (User.Identity.GetUserName() == "1111111111")
                        {
                            total = _context.Warehouse.Include(t => t.WarehousesCategory).Include(t => t.WarehouseNature).Where(x => x.Mechanisms == false && x.Stp_ST_Name.Contains(searchval)).Count();
                            data2 = _context.Warehouse.Include(t => t.WarehousesCategory).Include(t => t.WarehouseNature).Where(x => x.Mechanisms == false && x.Stp_ST_Name.Contains(searchval)).Skip(skip).Take(Takes).ToList();

                        }

                        foreach (var item in data2)
                        {
                            item.Stp_ST_Name = _context.STP_STVW.Where(a => a.STP_ST_ID == item.Stp_ST_ID).Select(i => i.NM_A).FirstOrDefault();
                            item.HR_MJR_ST_Name = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == item.HR_MJR_ST_ID).Select(i => i.Sec_unt_Nm).FirstOrDefault();
                            if (item.PRISN_ID != 0)
                            {
                                item.PRISN_Name = _context.STP_PRISN_VW.Where(a => a.STP_PRISN_ID == item.PRISN_ID).Select(i => i.NM_A).FirstOrDefault();
                            }
                        }

                        paging = pg.Pagination(total, Pages, Takes, offset, "", "Warehouses", "/Index", "");
                        ViewBag.Paging = paging;
                        return View(data2);
                }
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);
                total = _context.Warehouse.Include(t => t.WarehousesCategory).Include(t => t.WarehouseNature).Where(t => t.Mechanisms == false && t.WarehouseNatureID != 3 && WarehouseID.Contains(t.WarehouseID)).Count();
                var data = _context.Warehouse.Include(t => t.WarehousesCategory).Include(t => t.WarehouseNature).Where(t => t.Mechanisms == false && t.WarehouseNatureID != 3 && WarehouseID.Contains(t.WarehouseID)).Skip(skip).Take(Takes).ToList();

                if (User.Identity.GetUserName() == "1111111111")
                {
                    total = _context.Warehouse.Include(t => t.WarehousesCategory).Include(t => t.WarehouseNature).Where(t => t.Mechanisms == false && t.WarehouseNatureID != 3).Count();
                    data = _context.Warehouse.Include(t => t.WarehousesCategory).Include(t => t.WarehouseNature).Where(t => t.Mechanisms == false && t.WarehouseNatureID != 3).Skip(skip).Take(Takes).ToList();

                }

                foreach (var item in data)
                {
                    item.Stp_ST_Name = _context.STP_STVW.Where(a => a.STP_ST_ID == item.Stp_ST_ID).Select(i => i.NM_A).FirstOrDefault();
                    item.HR_MJR_ST_Name = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == item.HR_MJR_ST_ID).Select(i => i.Sec_unt_Nm).FirstOrDefault();
                    if (item.PRISN_ID != 0)
                    {
                        item.PRISN_Name = _context.STP_PRISN_VW.Where(a => a.STP_PRISN_ID == item.PRISN_ID).Select(i => i.NM_A).FirstOrDefault();
                    }
                }

                paging = pg.Pagination(total, Pages, Takes, offset, "", "Warehouses", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            return View();

            //}

            //return View();
        }

        public JsonResult GetAttributes(int Id)
        {
            if (Id == 0)
                return Json(false);

            var ranks = _context.ItemsAttributesValue.Include(y => y.Attribute).Include(y => y.AttributesValue).Where(y => y.ItemID == Id && y.IsActive == true).Select(c => new
            {
                ID = c.AttributeValueID,
                Text = c.Attribute.AttributeName + '/' + c.AttributesValue.AttributeValueName
            }).OrderBy(a => a.Text);


            return Json(ranks);
        }



        public JsonResult OpenItem(int id)
        {
            var Data = _context.Warehouse.Where(a => a.WarehouseID == id).FirstOrDefault();
            return Json(Data);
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



        //public IActionResult OpeningBalancesList(int Pages, int Takes, long id, long itemID, long groupId, long attributesValueID)
        //{
        //    Paging pg = new Paging(_httpContextAccessor);
        //    int offset = 1;
        //    int skip = 0;
        //    int total = 0;
        //    string paging;

        //    if (Pages == 1)
        //        skip = 0;
        //    else
        //        skip = ((Pages - 1) * Takes);


        //    total = _context.OpeningBalance.Include(t => t.Item.ItemsGroup).Include(t => t.Item).Include(t => t.Warehouse).Include(t => t.Mensuration).Where(x => x.WarehouseId == id).Count();

        //    var data = _context.OpeningBalance.Include(t => t.Item.ItemsGroup).Include(t => t.Item).Include(t => t.Warehouse).Include(t => t.Mensuration).Where(x => x.WarehouseId == id).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToList();


        //    if (groupId != 0)
        //    {
        //        if (itemID != 0)
        //        {
        //            total = _context.OpeningBalance.Include(t => t.Item.ItemsGroup).Include(t => t.Item).Include(t => t.Warehouse).Include(t => t.Mensuration).Where(x => x.WarehouseId == id).Count();

        //            data = _context.OpeningBalance.Include(t => t.Item.ItemsGroup).Include(t => t.Item).Include(t => t.Warehouse).Include(t => t.Mensuration).Where(x => x.WarehouseId == id && x.Item.GroupId == groupId && x.ItemId == itemID).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToList();

        //        }
        //        else
        //        {
        //            total = _context.OpeningBalance.Include(t => t.Item.ItemsGroup).Include(t => t.Item).Include(t => t.Warehouse).Include(t => t.Mensuration).Where(x => x.WarehouseId == id).Count();

        //            data = _context.OpeningBalance.Include(t => t.Item.ItemsGroup).Include(t => t.Item).Include(t => t.Warehouse).Include(t => t.Mensuration).Where(x => x.WarehouseId == id && x.Item.GroupId == groupId).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToList();

        //        }
        //    }

        //    foreach (var item in data)
        //    {
        //        item.EmpName = _context.HR_Employees.Where(a => a.nationalid == item.CreatedBy).Select(a => a.name).FirstOrDefault();
        //        item.QuanCustdyByOpemID = _context.Custdys.Where(a => a.TransactionID == item.ID && a.CustdyById == 7 && a.Active == true).Count();
        //        item.QuanNotActiveCustdyByOpemID = _context.Custdys.Where(a => a.TransactionID == item.ID && a.CustdyById == 7 && (a.Active == false || a.ReservedForExchange == true)).Count();
        //        item.QuanBookFromCustdyByOpemID = _context.Custdys.Where(a => a.WarehouseID == item.WarehouseId && a.ItemID == item.ItemId && a.AttributeIds == item.AttributeValueID && a.Active == true && a.ReservedForExchange == true).Count();
        //        item.QuanCustdy = _context.Custdys.Where(a => a.WarehouseID == item.WarehouseId && a.ItemID == item.ItemId && a.AttributeIds == item.AttributeValueID && a.Active == true && a.ReservedForExchange == false).Count();
        //    }
        //    paging = pg.Pagination(total, Pages, 5, offset, "", "OpeningBalances", "/Index", "");
        //    ViewBag.Paging = paging;
        //    return View(data);
        //}
        public IActionResult OpeningBalancesList(int Pages, int Takes, long id, long itemID, long groupId, long attributesValueID)
        {
            Paging pg = new Paging(_httpContextAccessor);
            int offset = 1;
            int skip = (Pages <= 1) ? 0 : ((Pages - 1) * Takes);

            // فلترة الأساسية
            var query = _context.OpeningBalance
                .Include(t => t.Item.ItemsGroup)
                .Include(t => t.Item)
                .Include(t => t.Warehouse)
                .Include(t => t.Mensuration)
                .Where(x => x.WarehouseId == id);

            if (groupId != 0)
            {
                query = query.Where(x => x.Item.GroupId == groupId);
                if (itemID != 0)
                    query = query.Where(x => x.ItemId == itemID);
            }

            int total = query.Count();

            var data = query.OrderByDescending(x => x.ID)
                            .Skip(skip)
                            .Take(Takes)
                            .ToList();

            // --- تجهيز مفاتيح للبحث في Custdys ---
            var openingBalanceIds = data.Select(d => d.ID).ToList();
            var itemIds = data.Select(d => d.ItemId).Distinct().ToList();
            var attrIds = data.Select(d => d.AttributeValueID).Distinct().ToList();

            // 1) تجميع حسب TransactionID للحقول المرتبطة ب CustdyById == 7 (معايير الكود الأصلي)
            var custdysByTransaction = _context.Custdys
                .Where(c => openingBalanceIds.Contains(c.TransactionID) && c.CustdyById == 7)
                .GroupBy(c => c.TransactionID)
                .Select(g => new
                {
                    TransactionID = g.Key,
                    QuanCustdyByOpemID = g.Count(c => c.Active == true),
                    QuanNotActiveCustdyByOpemID = g.Count(c => c.Active == false || c.ReservedForExchange == true)
                })
                .ToDictionary(x => x.TransactionID, x => x);

            // 2) تجميع حسب (ItemID, AttributeIds) داخل نفس المستودع للحسابات الإجمالية (مثل QuanCustdy و QuanBookFromCustdyByOpemID)
            // نفلتر أولًا على نفس الـ WarehouseId لتقليل الناتج لأن هذا هو المطلوب في الكود الأصلي
            var custdysByItemAttr = _context.Custdys
                .Where(c => c.WarehouseID == id
                            && itemIds.Contains(c.ItemID)
                            && attrIds.Contains(c.AttributeIds)
                            && c.Active == true) // لأن كلا الحقلين يحسبان فقط Active == true
                .GroupBy(c => new { c.ItemID, c.AttributeIds })
                .Select(g => new
                {
                    ItemID = g.Key.ItemID,
                    AttributeIds = g.Key.AttributeIds,
                    QuanBookFromCustdyByOpemID = g.Count(c => c.ReservedForExchange == true),
                    QuanCustdy = g.Count(c => c.ReservedForExchange == false)
                })
                .ToDictionary(x => (x.ItemID, x.AttributeIds), x => x);

            // نجلب أسماء الموظفين دفعة واحدة
            var createdByIds = data.Select(d => d.CreatedBy).Distinct().ToList();
            var employees = _context.HR_Employees
                .Where(e => createdByIds.Contains(e.nationalid))
                .ToDictionary(e => e.nationalid, e => e.name);

            // ربط النتائج بالـ OpeningBalance
            foreach (var item in data)
            {
                // اسم الموظف
                item.EmpName = employees.ContainsKey(item.CreatedBy) ? employees[item.CreatedBy] : "";

                // حقول المعاملة (Transaction-level) — CustdyById == 7
                if (custdysByTransaction.TryGetValue(item.ID, out var tx))
                {
                    item.QuanCustdyByOpemID = tx.QuanCustdyByOpemID;
                    item.QuanNotActiveCustdyByOpemID = tx.QuanNotActiveCustdyByOpemID;
                }
                else
                {
                    item.QuanCustdyByOpemID = 0;
                    item.QuanNotActiveCustdyByOpemID = 0;
                }

                // حقول التجميع على مستوى الصنف/الخاصية داخل المستودع
                var key = (item.ItemId, item.AttributeValueID);
                if (custdysByItemAttr.TryGetValue(key, out var ia))
                {
                    item.QuanBookFromCustdyByOpemID = ia.QuanBookFromCustdyByOpemID;
                    item.QuanCustdy = ia.QuanCustdy;
                }
                else
                {
                    item.QuanBookFromCustdyByOpemID = 0;
                    item.QuanCustdy = 0;
                }
            }

            // Pagination
            var paging = pg.Pagination(total, Pages, 5, offset, "", "OpeningBalances", "/Index", "");
            ViewBag.Paging = paging;

            return View(data);
        }


        public JsonResult EditBalance(long EditOpeningBalanceID, string EditAttrebutesValuesID, string EditAttrebutesValuesName, long EditQuantity)
        {

            var OpeningBalances = _context.OpeningBalance.Where(a => a.ID == EditOpeningBalanceID).FirstOrDefault();
            var OldAttrebutesValuesID = OpeningBalances.AttributeValueID;
            long OldQuantity = _context.Custdys.Where(a => a.TransactionID == EditOpeningBalanceID && a.CustdyById == 7 && a.WarehouseID == OpeningBalances.WarehouseId).Count();
            var success = "1";

            var openingBalanceCount = _context.OpeningBalance.Where(a => a.ItemId == OpeningBalances.ItemId && a.WarehouseId == OpeningBalances.WarehouseId).ToList();

            foreach (var itemopeningBalance in openingBalanceCount)
            {
                if (EditAttrebutesValuesID == itemopeningBalance.AttributeValueID && itemopeningBalance.ID != EditOpeningBalanceID)
                {
                    success = "2";
                    return Json(new { success });
                }
            }

            try
            {
                var Item = _context.Item.Where(a => a.ItemID == OpeningBalances.ItemId).FirstOrDefault();

                OpeningBalances.AttributeValueID = EditAttrebutesValuesID;
                OpeningBalances.AttributeValueName = EditAttrebutesValuesName;
                OpeningBalances.Quantity = EditQuantity;
                OpeningBalances.MensurationID = Item.MensurationRequestsID;
                OpeningBalances.ModifiedDate = DateTime.Now;
                OpeningBalances.ModifiedBy = User.Identity.GetUserName();


                var ItemQuantitie = _context.ItemsQuantities.Where(a => a.TransactionID == EditOpeningBalanceID && a.TypeID == 4).FirstOrDefault();

                ItemQuantitie.AttributeIds = EditAttrebutesValuesID;
                ItemQuantitie.AttributeNames = EditAttrebutesValuesName;
                ItemQuantitie.InsideQuantity = EditQuantity;
                ItemQuantitie.ModifiedBy = User.Identity.GetUserName();
                ItemQuantitie.ModifiedDate = DateTime.Now;
                //_context.SaveChanges();

                var TotalQuantitieOld = _context.TotalQuantitie.Where(a => a.ItemID == OpeningBalances.ItemId && a.BarCode == ItemQuantitie.BarCode && a.WarehouseId == OpeningBalances.WarehouseId && a.AttributeIds == EditAttrebutesValuesID).FirstOrDefault();

                if (TotalQuantitieOld != null)
                {
                    TotalQuantitiesLogs TotalQuantitiesLog = new TotalQuantitiesLogs();
                    TotalQuantitiesLog.TotalQuantitiesId = TotalQuantitieOld.ID;
                    TotalQuantitiesLog.OldQuantitie = TotalQuantitieOld.Quantitie;
                    TotalQuantitieOld.Quantitie = EditQuantity;
                    TotalQuantitiesLog.NewQuantitie = EditQuantity;
                    TotalQuantitiesLog.LastDateUpdate = DateTime.Now;
                    TotalQuantitieOld.AttributeIds = EditAttrebutesValuesID;
                    TotalQuantitieOld.AttributeNames = EditAttrebutesValuesName;

                    _context.Add(TotalQuantitiesLog);
                    //_context.SaveChanges();
                }
                else
                {
                    TotalQuantities TotalQuantitie = new TotalQuantities();
                    TotalQuantitie.ItemID = OpeningBalances.ItemId;

                    TotalQuantitie.AttributeIds = EditAttrebutesValuesID;
                    TotalQuantitie.AttributeNames = EditAttrebutesValuesName;

                    TotalQuantitie.WarehouseId = OpeningBalances.WarehouseId;
                    TotalQuantitie.BarCode = ItemQuantitie.BarCode;
                    TotalQuantitie.Quantitie = EditQuantity;
                    TotalQuantitie.ItemStatusID = 1;
                    TotalQuantitie.LastUpdate = DateTime.Now;
                    TotalQuantitie.LastUserUpdate = User.Identity.GetUserName();
                    _context.Add(TotalQuantitie);
                    _context.SaveChanges();

                    TotalQuantitiesLogs TotalQuantitiesLog = new TotalQuantitiesLogs();
                    TotalQuantitiesLog.TotalQuantitiesId = TotalQuantitie.ID;
                    TotalQuantitiesLog.OldQuantitie = 0;
                    TotalQuantitiesLog.NewQuantitie = EditQuantity;
                    TotalQuantitiesLog.LastDateUpdate = DateTime.Now;

                    _context.Add(TotalQuantitiesLog);
                    //_context.SaveChanges();
                }


                if (EditQuantity > OldQuantity)
                {
                    var CustdysOld = _context.Custdys.Where(a => a.TransactionID == EditOpeningBalanceID && a.CustdyById == 7 && a.WarehouseID == OpeningBalances.WarehouseId).ToList();

                    if (OldAttrebutesValuesID != EditAttrebutesValuesID)
                    {
                        foreach (var itemToEdit in CustdysOld)
                        {
                            var CustdysEdit = _context.Custdys.Where(a => a.ID == itemToEdit.ID).FirstOrDefault();
                            CustdysEdit.AttributeIds = EditAttrebutesValuesID;
                            CustdysEdit.AttributeNames = EditAttrebutesValuesName;
                        }
                    }



                    for (int i = 0; i < EditQuantity - OldQuantity; i++)
                    {
                        Custdy Custdys = new Custdy();
                        Custdys.TransactionID = OpeningBalances.ID;
                        Custdys.FiscalYear = DateTime.Now.Year.ToString();
                        Custdys.NationalID = User.Identity.GetUserName();
                        Custdys.ItemID = OpeningBalances.ItemId;
                        Custdys.Quantity = 1;
                        Custdys.BarCode = ItemQuantitie.BarCode;
                        Custdys.ItemStatusID = 1;
                        Custdys.AttributeIds = EditAttrebutesValuesID;
                        Custdys.AttributeNames = EditAttrebutesValuesName;
                        Custdys.CustdyById = 7;
                        Custdys.WarehouseID = OpeningBalances.WarehouseId;
                        Custdys.Active = true;
                        Custdys.StartDate = DateTime.Now;
                        Custdys.CreationDate = DateTime.Now;
                        Custdys.CreatedBy = User.Identity.GetUserName();
                        _context.Add(Custdys);
                        _context.SaveChanges();

                        var CustdysByID = _context.Custdys.Where(a => a.ID == Custdys.ID).FirstOrDefault();

                        CustdysByID.BarCodeInternal = ItemQuantitie.BarCode + '/' + DateTime.Now.Year.ToString() + '/' + Custdys.ID;

                        _context.SaveChanges();
                    }
                }
                else
                {
                    for (int i = 0; i < OldQuantity - EditQuantity; i++)
                    {
                        var requestMaster = _context.Custdys.Where(a => a.TransactionID == EditOpeningBalanceID && a.CustdyById == 7 && a.WarehouseID == OpeningBalances.WarehouseId).OrderByDescending(x => x.ID).FirstOrDefault();
                        _context.Custdys.Remove(requestMaster);
                        _context.SaveChanges();
                    }

                    var CustdysOld = _context.Custdys.Where(a => a.TransactionID == EditOpeningBalanceID && a.CustdyById == 7 && a.WarehouseID == OpeningBalances.WarehouseId).ToList();

                    if (OldAttrebutesValuesID != EditAttrebutesValuesID)
                    {
                        foreach (var itemToEdit2 in CustdysOld)
                        {
                            var CustdysEdit = _context.Custdys.Where(a => a.ID == itemToEdit2.ID).FirstOrDefault();
                            CustdysEdit.AttributeIds = EditAttrebutesValuesID;
                            CustdysEdit.AttributeNames = EditAttrebutesValuesName;
                            _context.SaveChangesAsync();
                        }
                    }
                }

            }
            catch (Exception ee)
            {
                _context.SaveChanges();
                success = ee.ToString();
            }

            _context.SaveChanges();
            return Json(new { success });
        }


        //public JsonResult DeleteBalance(long ID)
        //{

        //    var OpeningBalances = _context.OpeningBalance.Where(a => a.ID == ID).FirstOrDefault();
        //    long OldQuantity = _context.Custdys.Where(a => a.TransactionID == ID && a.CustdyById == 7 && a.Active == true && a.ReservedForExchange == true).Count();
        //    var success = "1";


        //    if (OldQuantity > 0)
        //    {
        //        success = "2";
        //        return Json(new { success });
        //    }
        //    else
        //    {
        //        var custdys = _context.Custdys.Where(a => a.TransactionID == ID && a.CustdyById == 7 && a.Active == true && a.ReservedForExchange == false).ToList();
        //        var ActivecustdysCount = _context.Custdys.Where(a => a.TransactionID == ID && a.CustdyById == 7 && a.Active == true && a.ReservedForExchange == false).Count();

        //        foreach (var itemToDeletecustdy in custdys)
        //        {
        //            var custdysByID = _context.Custdys.Where(a => a.ID == itemToDeletecustdy.ID).FirstOrDefault();
        //            _context.Custdys.Remove(custdysByID);
        //        }

        //        var openingBalance = _context.OpeningBalance.Where(a => a.ID == ID).FirstOrDefault();


        //        var itemsQuantities = _context.ItemsQuantities.Where(a => a.TransactionID == ID && a.TypeID == 4).FirstOrDefault();


        //        var totalQuantitie = _context.TotalQuantitie.Where(a => a.WarehouseId == openingBalance.WarehouseId && a.InternalCode == itemsQuantities.InternalCode).FirstOrDefault();
        //        totalQuantitie.Quantitie = totalQuantitie.Quantitie - ActivecustdysCount;

        //        itemsQuantities.OldInsideQuantity = itemsQuantities.InsideQuantity;


        //        itemsQuantities.InsideQuantity = itemsQuantities.InsideQuantity - ActivecustdysCount;
        //        itemsQuantities.ModifiedBy = User.Identity.GetUserName();
        //        itemsQuantities.ModifiedDate = DateTime.Now;
        //        _context.OpeningBalance.Remove(openingBalance);
        //        //_context.ItemsQuantities.Remove(itemsQuantities);
        //        _context.SaveChanges();
        //        //}

        //        return Json(new { success });
        //    }

        //}

        public JsonResult DeleteBalance(long ID)
        {
            string success = "1";

            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    // --- جلب بيانات OpeningBalance ---
                    var openingBalance = _context.OpeningBalance.FirstOrDefault(a => a.ID == ID);
                    if (openingBalance == null)
                    {
                        success = "Opening balance not found";
                        return Json(new { success });
                    }

                    // --- التحقق إذا فيه كميات محجوزة (ReservedForExchange) ---
                    long reservedCount = _context.Custdys
                        .LongCount(a => a.TransactionID == ID && a.CustdyById == 7 && a.Active && a.ReservedForExchange);

                    if (reservedCount > 0)
                    {
                        success = "2"; // يعني فيه كميات محجوزة لا يمكن الحذف
                        return Json(new { success });
                    }

                    // --- جلب جميع السجلات المراد حذفها مرة واحدة ---
                    var custdysToDelete = _context.Custdys
                        .Where(a => a.TransactionID == ID && a.CustdyById == 7 && a.Active && !a.ReservedForExchange)
                        .ToList();

                    int deleteCount = custdysToDelete.Count;

                    if (deleteCount == 0)
                    {
                        success = "No active Custdy records to delete";
                        return Json(new { success });
                    }

                    // --- حذف السجلات دفعة واحدة ---
                    _context.Custdys.RemoveRange(custdysToDelete);

                    // --- تحديث ItemsQuantities ---
                    var itemsQuantities = _context.ItemsQuantities
                        .FirstOrDefault(a => a.TransactionID == ID && a.TypeID == 4);

                    if (itemsQuantities != null)
                    {
                        itemsQuantities.OldInsideQuantity = itemsQuantities.InsideQuantity;
                        itemsQuantities.InsideQuantity -= deleteCount;
                        itemsQuantities.ModifiedBy = User.Identity.GetUserName();
                        itemsQuantities.ModifiedDate = DateTime.Now;
                    }

                    // --- تحديث TotalQuantitie وجدول السجلات ---
                    var totalQuantitie = _context.TotalQuantitie
                        .FirstOrDefault(a => a.WarehouseId == openingBalance.WarehouseId && a.InternalCode == itemsQuantities.InternalCode);

                    if (totalQuantitie != null)
                    {
                        long oldQty = totalQuantitie.Quantitie;
                        totalQuantitie.Quantitie -= deleteCount;

                        // إضافة سجل إلى TotalQuantitiesLogs
                        var log = new TotalQuantitiesLogs
                        {
                            TotalQuantitiesId = totalQuantitie.ID,
                            OldQuantitie = oldQty,
                            NewQuantitie = totalQuantitie.Quantitie,
                            LastDateUpdate = DateTime.Now
                        };
                        _context.TotalQuantitiesLog.Add(log);
                    }

                    // --- حذف OpeningBalance نفسه ---
                    _context.OpeningBalance.Remove(openingBalance);

                    // حفظ جميع التغييرات دفعة واحدة
                    _context.SaveChanges();

                    // تأكيد المعاملة
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    // في حال حدوث أي خطأ نرجع المعاملة
                    transaction.Rollback();
                    success = ex.ToString();
                }
            }

            return Json(new { success });
        }


        //public JsonResult AddBalance(long WarehouseID, long ItemID, string AttributesValueID, string AttributesValueNames, long Quantity, string BarCode)
        //{
        //    OpeningBalance OpeningBalances = new OpeningBalance();

        //    if (AttributesValueID != "")
        //    {
        //        Regex nymber = new Regex(@"^\d+");
        //        var sp = AttributesValueID.Split('-').OrderBy(x => Convert.ToInt32(nymber.Match(x).Value)).ThenBy(x => nymber.Replace(x, ""));

        //        AttributesValueID = "";
        //        AttributesValueNames = "";
        //        foreach (var t in sp)
        //        {
        //            var AttName = _context.AttributesValue.Include(x => x.Attribute).Where(x => x.AttributesValueID == Convert.ToInt32(t)).Select(x => x.AttributeValueName + '/' + x.Attribute.AttributeName).FirstOrDefault();
        //            if (AttributesValueID == "")
        //            {
        //                AttributesValueID = t;
        //                AttributesValueNames = AttName;
        //            }
        //            else
        //            {
        //                AttributesValueID = AttributesValueID + "-" + t;
        //                AttributesValueNames = AttributesValueNames + "-" + AttName;
        //            }
        //        }
        //    }
        //    var InternalCode = ItemID.ToString() + AttributesValueID.Replace("-", "");
        //    var openingBalance = _context.OpeningBalance.Where(a => a.InternalCode == InternalCode && a.ItemId == ItemID && a.WarehouseId == WarehouseID).Count();
        //    var success = "1";
        //    //if (openingBalance > 0 && WarehouseID != 6)
        //    //{
        //    //    success = "2";
        //    //    return Json(new { success });
        //    //}
        //    try
        //    {
        //        var Item = _context.Item.Where(a => a.ItemID == ItemID).FirstOrDefault();


        //        OpeningBalances.InternalCode = InternalCode;
        //        OpeningBalances.ItemId = ItemID;
        //        OpeningBalances.WarehouseId = WarehouseID;
        //        OpeningBalances.AttributeValueID = AttributesValueID;
        //        OpeningBalances.AttributeValueName = AttributesValueNames;
        //        OpeningBalances.Quantity = Quantity;
        //        if (BarCode is null)
        //        {
        //            OpeningBalances.BarCode = "";
        //        }
        //        else
        //        {
        //            OpeningBalances.BarCode = BarCode;
        //        }
        //        OpeningBalances.MensurationID = Item.MensurationRequestsID;
        //        OpeningBalances.CreationDate = DateTime.Now;
        //        OpeningBalances.CreatedBy = User.Identity.GetUserName();
        //        _context.Add(OpeningBalances);
        //        _context.SaveChanges();


        //        ItemQuantities ItemQuantitie = new ItemQuantities();
        //        ItemQuantitie.TypeID = 4;
        //        ItemQuantitie.ItemId = ItemID;
        //        ItemQuantitie.InternalCode = InternalCode;
        //        ItemQuantitie.AttributeIds = AttributesValueID;
        //        ItemQuantitie.AttributeNames = AttributesValueNames;
        //        ItemQuantitie.WarehouseID = WarehouseID;
        //        ItemQuantitie.NationalID = User.Identity.GetUserName();
        //        ItemQuantitie.DepartmentID = 0;
        //        ItemQuantitie.ItemStatusID = 1;
        //        ItemQuantitie.TransactionID = Convert.ToInt32(OpeningBalances.ID);
        //        ItemQuantitie.InsideQuantity = Quantity;
        //        if (BarCode is null)
        //        {
        //            ItemQuantitie.BarCode = "00" + ItemID.ToString() + AttributesValueID.Replace("-", "");
        //        }
        //        else
        //        {
        //            ItemQuantitie.BarCode = BarCode;
        //        }

        //        ItemQuantitie.OutsideQuantity = 0;
        //        ItemQuantitie.IsReserved = false;
        //        ItemQuantitie.CreatedBy = User.Identity.GetUserName();
        //        ItemQuantitie.CreationDate = DateTime.Now;
        //        _context.ItemsQuantities.Add(ItemQuantitie);


        //        for (int i = 0; i < Quantity; i++)
        //        {
        //            if (_context.Custdys.Where(x => x.WarehouseID == WarehouseID && x.InternalCode == InternalCode && x.CustdyById == 7 && x.TransactionID == OpeningBalances.ID).Count() == Quantity)
        //            {
        //                break;
        //            }

        //            Custdy Custdys = new Custdy();
        //            Custdys.TransactionID = OpeningBalances.ID;
        //            Custdys.FiscalYear = DateTime.Now.Year.ToString();
        //            Custdys.NationalID = User.Identity.GetUserName();
        //            Custdys.ItemID = ItemID;
        //            Custdys.Quantity = 1;
        //            if (BarCode is null)
        //            {
        //                Custdys.BarCode = ItemQuantitie.BarCode;
        //            }
        //            else
        //            {
        //                Custdys.BarCode = BarCode;
        //            }

        //            Custdys.ItemStatusID = 1;
        //            Custdys.InternalCode = InternalCode;
        //            Custdys.AttributeIds = AttributesValueID;
        //            Custdys.AttributeNames = AttributesValueNames;
        //            Custdys.CustdyById = 7;
        //            Custdys.WarehouseID = WarehouseID;
        //            Custdys.Active = true;
        //            Custdys.StartDate = DateTime.Now;
        //            Custdys.CreationDate = DateTime.Now;
        //            Custdys.CreatedBy = User.Identity.GetUserName();
        //            _context.Add(Custdys);
        //            _context.SaveChanges();

        //            var CustdysByID = _context.Custdys.Where(a => a.ID == Custdys.ID).FirstOrDefault();

        //            if (BarCode is null)
        //            {
        //                CustdysByID.BarCodeInternal = ItemQuantitie.BarCode + '/' + DateTime.Now.Year.ToString() + '/' + Custdys.ID;
        //            }
        //            else
        //            {
        //                CustdysByID.BarCodeInternal = BarCode + '/' + DateTime.Now.Year.ToString() + '/' + Custdys.ID;
        //            }

        //            _context.SaveChanges();
        //        }


        //        var TotalQuantitieOld = _context.TotalQuantitie.Where(a => a.InternalCode == InternalCode && a.WarehouseId == WarehouseID).FirstOrDefault();

        //        if (TotalQuantitieOld != null)
        //        {
        //            TotalQuantitiesLogs TotalQuantitiesLog = new TotalQuantitiesLogs();
        //            TotalQuantitiesLog.TotalQuantitiesId = TotalQuantitieOld.ID;
        //            TotalQuantitiesLog.OldQuantitie = TotalQuantitieOld.Quantitie;

        //            TotalQuantitieOld.Quantitie = TotalQuantitieOld.Quantitie + Quantity;

        //            TotalQuantitiesLog.NewQuantitie = TotalQuantitieOld.Quantitie;
        //            TotalQuantitiesLog.LastDateUpdate = DateTime.Now;

        //            _context.Add(TotalQuantitiesLog);
        //        }
        //        else
        //        {
        //            TotalQuantities TotalQuantitie = new TotalQuantities();
        //            TotalQuantitie.ItemID = ItemID;

        //            TotalQuantitie.InternalCode = InternalCode;
        //            TotalQuantitie.AttributeIds = AttributesValueID;
        //            TotalQuantitie.AttributeNames = AttributesValueNames;

        //            TotalQuantitie.WarehouseId = WarehouseID;
        //            TotalQuantitie.BarCode = ItemQuantitie.BarCode;
        //            TotalQuantitie.Quantitie = Quantity;
        //            TotalQuantitie.ItemStatusID = 1;
        //            TotalQuantitie.LastUpdate = DateTime.Now;
        //            TotalQuantitie.LastUserUpdate = User.Identity.GetUserName();
        //            _context.Add(TotalQuantitie);
        //            _context.SaveChanges();

        //            TotalQuantitiesLogs TotalQuantitiesLog = new TotalQuantitiesLogs();
        //            TotalQuantitiesLog.TotalQuantitiesId = TotalQuantitie.ID;
        //            TotalQuantitiesLog.OldQuantitie = 0;
        //            TotalQuantitiesLog.NewQuantitie = Quantity;
        //            TotalQuantitiesLog.LastDateUpdate = DateTime.Now;

        //            _context.Add(TotalQuantitiesLog);
        //        }
        //        _context.SaveChanges();
        //    }
        //    catch (Exception ee)
        //    {
        //        success = ee.ToString();
        //    }

        //    return Json(new { success });
        //}

        public JsonResult AddBalance(long WarehouseID, long ItemID, string AttributesValueID, string AttributesValueNames, long Quantity, string BarCode)
        {
            string success = "1";

            try
            {
                // --- تجهيز Attributes دفعة واحدة ---
                List<int> attrIds = new List<int>();
                if (!string.IsNullOrEmpty(AttributesValueID))
                {
                    Regex number = new Regex(@"^\d+");
                    attrIds = AttributesValueID.Split('-').Select(x => Convert.ToInt32(number.Match(x).Value)).ToList();

                    var attrDict = _context.AttributesValue
                        .Include(x => x.Attribute)
                        .Where(x => attrIds.Contains((int)x.AttributesValueID))
                        .ToDictionary(x => x.AttributesValueID, x => x.AttributeValueName + "/" + x.Attribute.AttributeName);

                    // ترتيب وتركيب AttributesValueID و AttributesValueNames
                    var sortedAttrIds = attrIds.OrderBy(x => x).ToList();
                    AttributesValueID = string.Join("-", sortedAttrIds);
                    AttributesValueNames = string.Join("-", sortedAttrIds.Select(id => attrDict[id]));
                }

                // --- تجهيز InternalCode ---
                var InternalCode = ItemID.ToString() + AttributesValueID.Replace("-", "");

                // --- تحقق إذا كان هناك سجل موجود ---
                bool exists = _context.OpeningBalance.Any(a => a.InternalCode == InternalCode && a.ItemId == ItemID && a.WarehouseId == WarehouseID);

                var Item = _context.Item.FirstOrDefault(a => a.ItemID == ItemID);

                // --- إضافة OpeningBalance ---
                var openingBalance = new OpeningBalance
                {
                    InternalCode = InternalCode,
                    ItemId = ItemID,
                    WarehouseId = WarehouseID,
                    AttributeValueID = AttributesValueID,
                    AttributeValueName = AttributesValueNames,
                    Quantity = Quantity,
                    BarCode = BarCode ?? "",
                    MensurationID = (int)(Item?.MensurationRequestsID),
                    CreationDate = DateTime.Now,
                    CreatedBy = User.Identity.GetUserName()
                };
                _context.OpeningBalance.Add(openingBalance);
                _context.SaveChanges(); // حفظ أوليًا لإعطاء ID للمعاملة

                // --- إضافة ItemQuantities ---
                var itemQuantities = new ItemQuantities
                {
                    TypeID = 4,
                    ItemId = ItemID,
                    InternalCode = InternalCode,
                    AttributeIds = AttributesValueID,
                    AttributeNames = AttributesValueNames,
                    WarehouseID = WarehouseID,
                    NationalID = User.Identity.GetUserName(),
                    DepartmentID = 0,
                    ItemStatusID = 1,
                    TransactionID = (int)openingBalance.ID,
                    InsideQuantity = Quantity,
                    OutsideQuantity = 0,
                    IsReserved = false,
                    BarCode = BarCode ?? "00" + ItemID.ToString() + AttributesValueID.Replace("-", ""),
                    CreatedBy = User.Identity.GetUserName(),
                    CreationDate = DateTime.Now
                };
                _context.ItemsQuantities.Add(itemQuantities);

                // --- إضافة Custdys دفعة واحدة ---
                var custdysList = new List<Custdy>();
                string baseBarCode = BarCode ?? itemQuantities.BarCode;
                for (int i = 0; i < Quantity; i++)
                {
                    custdysList.Add(new Custdy
                    {
                        TransactionID = openingBalance.ID,
                        FiscalYear = DateTime.Now.Year.ToString(),
                        NationalID = User.Identity.GetUserName(),
                        ItemID = ItemID,
                        Quantity = 1,
                        BarCode = baseBarCode,
                        ItemStatusID = 1,
                        InternalCode = InternalCode,
                        AttributeIds = AttributesValueID,
                        AttributeNames = AttributesValueNames,
                        CustdyById = 7,
                        WarehouseID = WarehouseID,
                        RequestBeneficiaryID=3,
                        Active = true,
                        StartDate = DateTime.Now,
                        CreationDate = DateTime.Now,
                        CreatedBy = User.Identity.GetUserName()
                    });
                }

                _context.Custdys.AddRange(custdysList);
                _context.SaveChanges(); // حفظ لإعطاء Custdy.ID لكل صف

                // --- تحديث BarCodeInternal بعد الحفظ (Custdy.ID الحقيقي) ---
                foreach (var c in custdysList)
                {
                    c.BarCodeInternal = $"{c.BarCode}/{DateTime.Now.Year}/{c.ID}";
                }
                _context.SaveChanges(); // تحديث BarCodeInternal دفعة واحدة

                // --- تحديث أو إضافة TotalQuantities و TotalQuantitiesLogs ---
                var totalQuantityOld = _context.TotalQuantitie
                    .FirstOrDefault(a => a.InternalCode == InternalCode && a.WarehouseId == WarehouseID);

                if (totalQuantityOld != null)
                {
                    // تحديث السجل الحالي
                    var oldQuantity = totalQuantityOld.Quantitie;
                    totalQuantityOld.Quantitie += Quantity;
                    totalQuantityOld.LastUpdate = DateTime.Now;
                    totalQuantityOld.LastUserUpdate = User.Identity.GetUserName();

                    // إنشاء Log
                    var log = new TotalQuantitiesLogs
                    {
                        TotalQuantitiesId = totalQuantityOld.ID,
                        OldQuantitie = oldQuantity,
                        NewQuantitie = totalQuantityOld.Quantitie,
                        LastDateUpdate = DateTime.Now
                    };
                    _context.Add(log);
                }
                else
                {
                    // إضافة سجل جديد
                    var totalQuantitie = new TotalQuantities
                    {
                        ItemID = ItemID,
                        InternalCode = InternalCode,
                        AttributeIds = AttributesValueID,
                        AttributeNames = AttributesValueNames,
                        WarehouseId = WarehouseID,
                        BarCode = baseBarCode,
                        Quantitie = Quantity,
                        ItemStatusID = 1,
                        LastUpdate = DateTime.Now,
                        LastUserUpdate = User.Identity.GetUserName()
                    };

                    // نحفظ السجل أولًا ليأخذ ID
                    _context.TotalQuantitie.Add(totalQuantitie);
                    _context.SaveChanges();

                    // بعدها ننشئ Log باستخدام الـ ID الصحيح
                    var log = new TotalQuantitiesLogs
                    {
                        TotalQuantitiesId = totalQuantitie.ID,
                        OldQuantitie = 0,
                        NewQuantitie = Quantity,
                        LastDateUpdate = DateTime.Now
                    };
                    _context.Add(log);
                }


                _context.SaveChanges(); // حفظ كل التغييرات النهائية
            }
            catch (Exception ee)
            {
                success = ee.ToString();
            }

            return Json(new { success });
        }

        // GET: Stock/OpeningBalances

        //[ClaimRequirement(ClaimTypes.Role, "OpeningBalance.OpeningBalance")]
        public async Task<IActionResult> Index()
        {
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup.Where(x => x.IsActive == true && x.Mechanisms == false && x.SpareParts == false), "Id", "ItemsGroupName");

            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }


        public JsonResult GetWarehouse(int Id)
        {
            if (Id == 0)
                return Json(false);

            var ranks = _context.Warehouse.Where(y => y.HR_MJR_ST_ID == Id).Select(c => new
            {
                ID = c.WarehouseID,
                Text = c.WarehouseName
            });


            return Json(ranks);
        }


        // GET: Stock/OpeningBalances/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var openingBalance = await _context.OpeningBalance
                .Include(o => o.Item)
                .Include(o => o.Mensuration)
                .Include(o => o.Warehouse)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (openingBalance == null)
            {
                return NotFound();
            }

            return View(openingBalance);
        }

        // GET: Stock/OpeningBalances/Create
        public IActionResult Create()
        {
            ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Code");
            ViewData["MensurationID"] = new SelectList(_context.Mensuration, "MensurationID", "MensurationName");
            ViewData["WarehouseId"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName");
            return View();
        }

        // POST: Stock/OpeningBalances/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,WarehouseId,ItemId,MensurationID,Quantity,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] OpeningBalance openingBalance)
        {
            if (ModelState.IsValid)
            {
                _context.Add(openingBalance);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Code", openingBalance.ItemId);
            ViewData["MensurationID"] = new SelectList(_context.Mensuration, "MensurationID", "MensurationName", openingBalance.MensurationID);
            ViewData["WarehouseId"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName", openingBalance.WarehouseId);
            return View(openingBalance);
        }

        // GET: Stock/OpeningBalances/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var openingBalance = await _context.OpeningBalance.FindAsync(id);
            if (openingBalance == null)
            {
                return NotFound();
            }
            ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Code", openingBalance.ItemId);
            ViewData["MensurationID"] = new SelectList(_context.Mensuration, "MensurationID", "MensurationName", openingBalance.MensurationID);
            ViewData["WarehouseId"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName", openingBalance.WarehouseId);
            return View(openingBalance);
        }

        // POST: Stock/OpeningBalances/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("ID,WarehouseId,ItemId,MensurationID,Quantity,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] OpeningBalance openingBalance)
        {
            if (id != openingBalance.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(openingBalance);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OpeningBalanceExists(openingBalance.ID))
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
            ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Code", openingBalance.ItemId);
            ViewData["MensurationID"] = new SelectList(_context.Mensuration, "MensurationID", "MensurationName", openingBalance.MensurationID);
            ViewData["WarehouseId"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName", openingBalance.WarehouseId);
            return View(openingBalance);
        }

        // GET: Stock/OpeningBalances/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var openingBalance = await _context.OpeningBalance
                .Include(o => o.Item)
                .Include(o => o.Mensuration)
                .Include(o => o.Warehouse)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (openingBalance == null)
            {
                return NotFound();
            }

            return View(openingBalance);
        }

        // POST: Stock/OpeningBalances/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var openingBalance = await _context.OpeningBalance.FindAsync(id);
            _context.OpeningBalance.Remove(openingBalance);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OpeningBalanceExists(long id)
        {
            return _context.OpeningBalance.Any(e => e.ID == id);
        }

        [HttpPut]
        public IActionResult ArchiveItem(int itemId, int warehouseId)
        {
            try
            {
                var openingBalanceItem = _context.OpeningBalance.Where(x => x.ItemId == itemId && x.WarehouseId == warehouseId).ToList();
                if (openingBalanceItem != null && openingBalanceItem.Any())
                {
                    foreach (var item in openingBalanceItem)
                    {
                        if (item == null)
                            return Json(new { success = 0 });

                        item.IsArchived = !item.IsArchived;
                        item.ArchivedBy = User.Identity.GetUserName();
                        item.ArchivedDate=DateTime.Now;
                    }
                    _context.SaveChanges();
                }
                return Json(new { success = 1 });
            }
            catch
            {
                return Json(new { success = 0 });
            }
        }
    }
}
