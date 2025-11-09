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
using Stocks.Services.Data;
using Stocks.Services.Data.Entities;

namespace PgdPlatformSystems.Areas.Stock.Controllers
{
    [Area("Stock")]
    public class VehiclesCivilCommitteesController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StocksDbContext _context;

        public VehiclesCivilCommitteesController(StocksDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        // GET: Stock/VehiclesCivilCommittees
        public async Task<IActionResult> Index()
        {
            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }



        public async Task<IActionResult> VehiclesCivilCommitteesList(int Pages, int Takes, int searchText, string searchval)
        {
            Paging pg = new Paging(_httpContextAccessor);
            int offset = 1;
            int skip = 0;
            string paging;
            int total = 0;

            try
            {
                if (searchText > 0)
                {
                    if (Pages == 1)
                        skip = 0;
                    else
                        skip = ((Pages - 1) * Takes);
                    switch (searchText)
                    {
                        case 1:
                            total = _context.VehiclesCivilCommittee.Include(t => t.VehiclesCivilCommitteeFrom).Where(x => x.VehiclesCivilCommitteeFrom.Name.Contains(searchval.Trim())).Count();
                            var data = await _context.VehiclesCivilCommittee.Include(t => t.VehiclesCivilCommitteeFrom).Where(x => x.VehiclesCivilCommitteeFrom.Name.Contains(searchval.Trim())).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                            
                            return View(data);
                        case 2: 
                            total = _context.VehiclesCivilCommittee.Include(t => t.VehiclesCivilCommitteeFrom).Where(x => x.FullName.Contains(searchval.Trim())).Count();
                            var data2 = await _context.VehiclesCivilCommittee.Include(t => t.VehiclesCivilCommitteeFrom).Where(x => x.FullName.Contains(searchval.Trim())).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();

                            return View(data2);

                        case 3:
                            total = _context.VehiclesCivilCommittee.Include(t => t.VehiclesCivilCommitteeFrom).Where(x => x.NationalID.Contains(searchval.Trim())).Count();
                            var data3 = await _context.VehiclesCivilCommittee.Include(t => t.VehiclesCivilCommitteeFrom).Where(x => x.NationalID.Contains(searchval.Trim())).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();

                            return View(data3); 
                    }

                }
                else
                {


                    if (Pages == 1)
                        skip = 0;
                    else
                        skip = ((Pages - 1) * Takes);
                    total = _context.VehiclesCivilCommittee.Include(t => t.VehiclesCivilCommitteeFrom).Count();
                    var data = await _context.VehiclesCivilCommittee.Include(t => t.VehiclesCivilCommitteeFrom).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();

                    return View(data);
                }
            }


            catch (Exception e) { }
            return View();

        }

        public JsonResult CheckEmployee(string ID)
        {
            var Data = _context.HR_Employees.Where(a => a.nationalid == ID);
            var VehiclesCivilCommittee = _context.VehiclesCivilCommittee.Where(a => a.NationalID == ID).Count();
            var success = 1;
            if (Data == null)
            {
                success = 2;
            }
            if (VehiclesCivilCommittee > 0)
            {
                success = 3;
            }
            return Json(new { success });
        }

        // GET: Stock/VehiclesCivilCommittees/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehiclesCivilCommittee = await _context.VehiclesCivilCommittee
                .FirstOrDefaultAsync(m => m.Id == id);
            if (vehiclesCivilCommittee == null)
            {
                return NotFound();
            }

            return View(vehiclesCivilCommittee);
        }

        // GET: Stock/VehiclesCivilCommittees/Create
        public IActionResult Create()
        {
            ViewData["VehiclesCivilCommitteeFromID"] = new SelectList(_context.VehiclesCivilCommitteeFroms, "Id", "Name");  
            ViewData["MJR_ST_ID"] = new SelectList(_context.STP_STVW.Where(a => a.PRNT_ST_ID == 1 && (a.VSBL == true && a.HR_MJR_ST_ID != 1) || (a.STP_ST_ID == 1)), "STP_ST_ID", "NM_A");

            return View();
        }

        // POST: Stock/VehiclesCivilCommittees/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VehiclesCivilCommittee vehiclesCivilCommittee)
        {
            if (ModelState.IsValid)
            {

                var HR_EmployeesByID = _context.HR_Employees.Where(e => e.nationalid == vehiclesCivilCommittee.NationalID).FirstOrDefault();
                var STP_STVWName = _context.STP_STVW.Where(e => e.STP_ST_ID == vehiclesCivilCommittee.MJR_ST_ID).FirstOrDefault();

                vehiclesCivilCommittee.FullName = HR_EmployeesByID.name;
                vehiclesCivilCommittee.LevelID = HR_EmployeesByID.hrgrdid;
                vehiclesCivilCommittee.LevelName = HR_EmployeesByID.hrgrdname;
                vehiclesCivilCommittee.MJR_ST_ID = vehiclesCivilCommittee.MJR_ST_ID; 
                vehiclesCivilCommittee.MJR_ST_NAME = STP_STVWName.NM_A;


                vehiclesCivilCommittee.CreatedBy = User.Identity.GetUserName();
                vehiclesCivilCommittee.CreationDate = DateTime.Now;

                _context.Add(vehiclesCivilCommittee);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(vehiclesCivilCommittee);
        }

        // GET: Stock/VehiclesCivilCommittees/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehiclesCivilCommittee = await _context.VehiclesCivilCommittee.FindAsync(id);
            if (vehiclesCivilCommittee == null)
            {
                return NotFound();
            }
            return View(vehiclesCivilCommittee);
        }

        // POST: Stock/VehiclesCivilCommittees/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("Id,NationalID,FullName,LevelID,LevelName,MJR_ST_ID,MJR_ST_NAME,Active,CreatedBy,CreationDate,ModifiedBy,ModifiedDate")] VehiclesCivilCommittee vehiclesCivilCommittee)
        {
            if (id != vehiclesCivilCommittee.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(vehiclesCivilCommittee);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VehiclesCivilCommitteeExists(vehiclesCivilCommittee.Id))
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
            return View(vehiclesCivilCommittee);
        }

        // GET: Stock/VehiclesCivilCommittees/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehiclesCivilCommittee = await _context.VehiclesCivilCommittee
                .FirstOrDefaultAsync(m => m.Id == id);
            if (vehiclesCivilCommittee == null)
            {
                return NotFound();
            }

            return View(vehiclesCivilCommittee);
        }

        // POST: Stock/VehiclesCivilCommittees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var vehiclesCivilCommittee = await _context.VehiclesCivilCommittee.FindAsync(id);
            _context.VehiclesCivilCommittee.Remove(vehiclesCivilCommittee);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VehiclesCivilCommitteeExists(long id)
        {
            return _context.VehiclesCivilCommittee.Any(e => e.Id == id);
        }
    }
}
