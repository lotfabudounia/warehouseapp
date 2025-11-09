using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeInfo.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Stocks.Services.Data;
using Stocks.Services.Data.Entities;
using PgdPlatformSystems.Services;

namespace PgdPlatformSystems.Areas.Stock.Controllers
{
    [Area("Stock")]
    public class ItemsGroupsController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StocksDbContext _context;

        public ItemsGroupsController(StocksDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        // GET: Stock/ItemsGroups
        public async Task<IActionResult> Index()
        {
            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }


        public JsonResult SendGroup(int? id)
        {
            var ItemsGroup = _context.ItemsGroup.Where(x => x.Id == id).FirstOrDefault();
            SHAMELFetchData SHAMELFetchData = new(new() { UserName = "e.3411.1", Password = "a123456*" });

            var GetGroup = SHAMELFetchData.GetCategories();

            foreach (var item in GetGroup)
            {
                if (item.Id == id)
                {
                    return Json(new { success = 3 });
                }
            }

            var Stat = SHAMELFetchData.AddCategories(new()
            {
                CategoryId = Convert.ToInt32(ItemsGroup.Id), 
                NameAr = ItemsGroup.ItemsGroupName,
                NameEn = ItemsGroup.ItemsGroupName, 
            });
            if (Stat == true)
            {
                return Json(new { success = 1 });
            }
            else
            {
                return Json(new { success = 2 });
            }

        }

        public async Task<IActionResult> StocksItemsGroupsList(int Pages, int Takes, int searchText, string searchval)
        {
            Paging pg = new Paging(_httpContextAccessor);
            int offset = 1;
            int skip = 0;
            string paging;
            int total = 0;


            SHAMELFetchData SHAMELFetchData = new(new() { UserName = "e.3411.1", Password = "a123456*" });
            //var GetGroup = SHAMELFetchData.GetCategories();

            if (searchText > 0)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);
                switch (searchText)
                {
                    case 1:
                        total = _context.ItemsGroup.Include(t => t.GroupCategory).Where(x => x.ItemsGroupName.Contains(searchval)).Count();
                        var data = _context.ItemsGroup.Include(t => t.GroupCategory).Where(x => x.ItemsGroupName.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "ItemsGroups", "/Index", "");
                        ViewBag.Paging = paging;
                         
                        foreach (var item in data)
                        {
                            item.FalgSHAMEL = true;
                            //if (GetGroup.Where(a => a.Id == item.Id).Count() > 0)
                            //{
                            //    item.FalgSHAMEL = true;
                            //} 
                            //else
                            //{
                            //    item.FalgSHAMEL = false;
                            //}
                        }

                        return View(data);
                    case 2:
                        total = _context.ItemsGroup.Include(t => t.GroupCategory).Where(x => x.GroupCategory.GroupCategoryName.Contains(searchval)).Count();
                        var data2 = _context.ItemsGroup.Include(t => t.GroupCategory).Where(x => x.GroupCategory.GroupCategoryName.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "ItemsGroups", "/Index", "");
                        ViewBag.Paging = paging;
                         
                        foreach (var item in data2)
                        {
                            item.FalgSHAMEL = true;
                            //if (GetGroup.Where(a => a.Id == item.Id).Count() > 0)
                            //{
                            //    item.FalgSHAMEL = true;
                            //}
                            //else
                            //{
                            //    item.FalgSHAMEL = false;
                            //}
                        }

                        return View(data2);
                }

            }
            else
            {


                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);
                total = _context.ItemsGroup.Include(t => t.GroupCategory).Count();
                var data = _context.ItemsGroup.Include(t => t.GroupCategory).Skip(skip).Take(Takes);
                paging = pg.Pagination(total, Pages, Takes, offset, "", "ItemsGroups", "/Index", "");
                ViewBag.Paging = paging;
                 
                foreach (var item in data)
                {
                    item.FalgSHAMEL = true;
                    //if (GetGroup.Where(a => a.Id == item.Id).Count() > 0)
                    //{
                    //    item.FalgSHAMEL = true;
                    //}
                    //else
                    //{
                    //    item.FalgSHAMEL = false;
                    //}
                }

                return View(data);
            }
            return View();

        }
        // GET: Stock/ItemsGroups/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            ViewData["GroupCategoryId"] = new SelectList(_context.GroupCategory, "GroupCategoryId", "GroupCategoryName");
            ViewData["SupplyDepartmentId"] = new SelectList(_context.SupplyDepartments, "ID", "Name");
            var itemsGroups = await _context.ItemsGroup
                .Include(i => i.GroupCategory)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (itemsGroups == null)
            {
                return NotFound();
            }

            return View(itemsGroups);
        }

        // GET: Stock/ItemsGroups/Create
        public IActionResult Create()
        {
            ViewData["GroupCategoryId"] = new SelectList(_context.GroupCategory, "GroupCategoryId", "GroupCategoryName");
            ViewData["SupplyDepartmentId"] = new SelectList(_context.SupplyDepartments, "ID", "Name");
            return View();
        }

        // POST: Stock/ItemsGroups/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Code,ItemsGroupName,Description,GroupCategoryId,TypeGroup,Note,IsActive,SpareParts,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] ItemsGroups itemsGroups)
        {
            itemsGroups.Mechanisms = false;
            if (ModelState.IsValid)
            {
                itemsGroups.CreationDate = DateTime.Now;
                _context.Add(itemsGroups);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GroupCategoryId"] = new SelectList(_context.GroupCategory, "GroupCategoryId", "GroupCategoryName", itemsGroups.GroupCategoryId);
            ViewData["SupplyDepartmentId"] = new SelectList(_context.SupplyDepartments, "ID", "Name", itemsGroups.SupplyDepartmentID);
            return View(itemsGroups);
        }

        // GET: Stock/ItemsGroups/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var itemsGroups = await _context.ItemsGroup.FindAsync(id);
            if (itemsGroups == null)
            {
                return NotFound();
            }
            ViewData["GroupCategoryId"] = new SelectList(_context.GroupCategory, "GroupCategoryId", "GroupCategoryName", itemsGroups.GroupCategoryId);
            ViewData["SupplyDepartmentId"] = new SelectList(_context.SupplyDepartments, "ID", "Name", itemsGroups.SupplyDepartmentID);
            return View(itemsGroups);
        }

        // POST: Stock/ItemsGroups/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Code,ItemsGroupName,Description,GroupCategoryId,TypeGroup,Note,IsActive,Mechanisms,SpareParts,CreationDate,CreatedBy,ModifiedDate,ModifiedBy,SupplyDepartmentID")] ItemsGroups itemsGroups)
        {
            if (id != itemsGroups.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(itemsGroups);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ItemsGroupsExists(itemsGroups.Id))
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
            ViewData["GroupCategoryId"] = new SelectList(_context.GroupCategory, "GroupCategoryId", "GroupCategoryName", itemsGroups.GroupCategoryId);
            ViewData["SupplyDepartmentId"] = new SelectList(_context.SupplyDepartments, "ID", "Name", itemsGroups.SupplyDepartmentID);
            return View(itemsGroups);
        }

        // GET: Stock/ItemsGroups/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var itemsGroups = await _context.ItemsGroup
                .Include(i => i.GroupCategory)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (itemsGroups == null)
            {
                return NotFound();
            }

            return View(itemsGroups);
        }

        // POST: Stock/ItemsGroups/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var itemsGroups = await _context.ItemsGroup.FindAsync(id);
            _context.ItemsGroup.Remove(itemsGroups);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ItemsGroupsExists(int id)
        {
            return _context.ItemsGroup.Any(e => e.Id == id);
        }
    }
}
