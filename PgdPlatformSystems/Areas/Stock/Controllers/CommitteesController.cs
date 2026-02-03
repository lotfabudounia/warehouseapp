using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using EmployeeInfo.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using PgdPlatformSystems.Areas.Stock.Models;
using RestSharp;
using Stocks.Services.Data;
using Stocks.Services.Data.Entities;


namespace PgdPlatformSystems.Areas.Stock.Controllers
{
    [Area("Stock")]
    public class CommitteesController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StocksDbContext _context;
        private readonly HttpClient _httpClient;
        public CommitteesController(StocksDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
            _httpClient = new HttpClient();
        }

        // GET: Stock/Committees
        public async Task<IActionResult> Index()
        {
            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }

        public async Task<Datum[]> GetApiResponseAsync(string id)
        {
            // Configure request headers

            string BaseUrl = "https://tsodoweb.fsf.gov.sa/fsf/api/GetAllEmployees?identificationId=" + id;
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            _httpClient.DefaultRequestHeaders.Add("ClientId", "J5VMK1yuAIBweLdL5eXnU4akvszcZl");
            _httpClient.DefaultRequestHeaders.Add("ClientSecret", "1ZBWR696Y8q4aUj6KsDBNbI3xkLkOu");
            _httpClient.DefaultRequestHeaders.Add("x-Gateway-APIKey", "Cmy1DoQFAZptt1vD4iOxegLDXeFgZ3");

            // Call the API HttpResponseMessage
            var response = await _httpClient.GetAsync(BaseUrl);
            if (response.IsSuccessStatusCode)
            {
                // Read the response content and deserialize it
                string content = await response.Content.ReadAsStringAsync();
                var result = System.Text.Json.JsonSerializer.Deserialize<GetAllEmpAPI>(content);
                return result.data;
            }
            else { throw new HttpRequestException($"Request failed with status code {response.StatusCode}"); }
        }

        [AcceptVerbs("Get", "Post")]
        public async Task<JsonResult> GetEmployeeInfo(string ID)
        {
            //var Data = await GetApiResponseAsync(ID);
            //return Json(Data.FirstOrDefault());
            var Data = _context.HR_Employees.Where(a => a.nationalid == ID).FirstOrDefault();

            string NationalIdMNG = GetManeger(Data.stpstid, ID);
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

        [AcceptVerbs("Get", "Post")]
        public async Task<JsonResult> GetEmployeeInfo3(int DepartmentID, string ID)
        {
            //var Data = await GetApiResponseAsync(ID);
            //return Json(Data.FirstOrDefault());
            var Data = _context.HR_Employees.Where(a => a.stpstid == DepartmentID && a.nationalid == ID).FirstOrDefault();

            //string NationalIdMNG = GetManeger(Data.stpstid, ID);
            //if (NationalIdMNG is not null)
            //{
            //    var HR_EmployeesMng = _context.HR_Employees.Where(a => a.nationalid == NationalIdMNG).FirstOrDefault();
            //    if (HR_EmployeesMng is not null)
            //    {
            //        Data.ManagerName = HR_EmployeesMng.hrgrdname + " / " + HR_EmployeesMng.name;
            //        Data.ManagerID = HR_EmployeesMng.nationalid;
            //        Data.ManagerFlage = 1;
            //    }
            //    else
            //    {
            //        Data.ManagerFlage = 0;
            //    }
            //}
            //else
            //{
            //    Data.ManagerFlage = 0;
            //}



            return Json(Data);
        }

        public string GetManeger(int STP_ST_ID, string NationalID)
        {
            string NationalIdMNG = _context.HR_Employees.Where(a => a.stpstid == STP_ST_ID && a.ismanager == true).Select(a => a.nationalid).FirstOrDefault();

            if (NationalIdMNG is null || NationalIdMNG == NationalID)
            {
                for (int i = 0; i < 10; i++)
                {
                    int? PRNT_ST_ID = _context.STP_STVW.Where(a => a.STP_ST_ID == STP_ST_ID).Select(a => a.PRNT_ST_ID).FirstOrDefault();
                    string NationalIdMNGPrnt = _context.HR_Employees.Where(a => a.stpstid == PRNT_ST_ID && a.ismanager == true).Select(a => a.nationalid).FirstOrDefault();

                    if (NationalIdMNG is not null)
                    {
                        NationalIdMNG = NationalIdMNGPrnt;
                        i = 10;
                    }
                }
            }
            return NationalIdMNG;
        }

        public JsonResult CheckEmployee(string ID)
        {
            var Data = _context.HR_Employees.Where(a => a.nationalid == ID);
            var Committees = _context.Committee.Where(a => a.HR_EMP_NO == ID).Count();
            var success = 1;
            if (Data == null)
            {
                success = 2;
            }
            if (Committees > 0)
            {
                success = 3;
            }
            return Json(new { success });
        }

        public async Task<IActionResult> StocksCommitteesList(int Pages, int Takes, int searchText, string searchval)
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
                            total = (await _context.Committee.Where(x => x.CommitteeResponsibilitie.Name.Contains(searchval.Trim())).ToListAsync()).Count();

                            var data = (await _context.Committee.Where(x => x.CommitteeResponsibilitie.Name.Contains(searchval.Trim())).Join(
                              _context.HR_Employees,  // inner sequence 
                              e => e.HR_EMP_NO,    // outerKeySelector
                              hr => EF.Functions.Collate(hr.nationalid, "SQL_Latin1_General_CP1_CI_AS"),  // innerKeySelector
                              (e, hr) => new Committees() // result selector
                              {
                                  ID = e.ID,
                                  HR_EMP_NO = e.HR_EMP_NO,
                                  EmpName = hr.name,
                                  CreatedBy = e.CommitteeResponsibilitie.Name,
                                  MJR_NAME = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == e.HR_MJR_ST_ID).Select(a => a.Sec_unt_Nm).FirstOrDefault()
                              }).ToListAsync()).Skip(skip).Take(Takes);
                            // var data =(await _context.Committee.Include(t => t.CommitteeResponsibilitie).Where(x => x.CommitteeResponsibilitie.Name.Contains(searchval)).ToListAsync()).Skip(skip).Take(Takes);
                            paging = pg.Pagination(total, Pages, Takes, offset, "", "Committees", "/Index", "");
                            ViewBag.Paging = paging;
                            return View(data);
                        case 2:

                            total = (await _context.Committee.Where(x => x.HR_EMP_NO.Contains(searchval.Trim())).ToListAsync()).Count();

                            var data2 = (await _context.Committee.Where(x => x.HR_EMP_NO.Contains(searchval.Trim())).Join(
                             _context.HR_Employees,  // inner sequence 
                             e => e.HR_EMP_NO,    // outerKeySelector
                             hr => EF.Functions.Collate(hr.nationalid, "SQL_Latin1_General_CP1_CI_AS"),  // innerKeySelector
                             (e, hr) => new Committees() // result selector
                             {
                                 ID = e.ID,
                                 HR_EMP_NO = e.HR_EMP_NO,
                                 EmpName = hr.name,
                                 CreatedBy = e.CommitteeResponsibilitie.Name,
                                 MJR_NAME = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == e.HR_MJR_ST_ID).Select(a => a.Sec_unt_Nm).FirstOrDefault()
                             }).ToListAsync()).Skip(skip).Take(Takes);

                            //var data2 =(await _context.Committee.Include(t => t.CommitteeResponsibilitie).Where(x => x.HR_EMP_NO.ToString().Contains(searchval)).ToListAsync()).Skip(skip).Take(Takes);
                            paging = pg.Pagination(total, Pages, Takes, offset, "", "Committees", "/Index", "");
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
                    total = (await _context.Committee.ToListAsync()).Count();
                    var data = (await _context.Committee.Include(a => a.CommitteeEmpState).Join(
                             _context.HR_Employees,  // inner sequence 
                             e => e.HR_EMP_NO,    // outerKeySelector
                             hr => EF.Functions.Collate(hr.nationalid, "SQL_Latin1_General_CP1_CI_AS"),  // innerKeySelector
                             (e, hr) => new Committees() // result selector
                             {
                                 ID = e.ID,
                                 HR_EMP_NO = e.HR_EMP_NO,
                                 EmpName = hr.name,
                                 CreatedBy = e.CommitteeResponsibilitie.Name,
                                 MJR_NAME = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == e.HR_MJR_ST_ID).Select(a => a.Sec_unt_Nm).FirstOrDefault(),
                                CommitteeEmpState=e.CommitteeEmpState
                             }).ToListAsync()).Skip(skip).Take(Takes);

                    // var data =(await _context.Committee.Include(t => t.CommitteeResponsibilitie).ToListAsync()).Skip(skip).Take(Takes);
                    paging = pg.Pagination(total, Pages, Takes, offset, "", "Committees", "/Index", "");
                    ViewBag.Paging = paging;
                    return View(data);
                }
            }


            catch (Exception e) { }
            return View();

        }

        // GET: Stock/Committees/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            ViewData["CommitteeResponsibilitieId"] = new SelectList(_context.CommitteeResponsibilitie, "ID", "Name");
            var committees = await _context.Committee
                .Include(c => c.CommitteeResponsibilitie)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (committees == null)
            {
                return NotFound();
            }

            return View(committees);
        }

        public JsonResult GetMJR_STID()
        {

            int hrmjrstid = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.hrmjrstid).FirstOrDefault();
            var ranks = _context.HR_MJR_STS.Where(y => y.IsVisible == true && y.HR_MJR_ST_ID != 22).Select(c => new
            {
                ID = c.HR_MJR_ST_ID,
                Text = c.Sec_unt_Nm
            });

            if (hrmjrstid != 1)
            {
                ranks = _context.HR_MJR_STS.Where(y => y.IsVisible == true && y.HR_MJR_ST_ID != 22 && y.HR_MJR_ST_ID == hrmjrstid).Select(c => new
                {
                    ID = c.HR_MJR_ST_ID,
                    Text = c.Sec_unt_Nm
                });
            }
            return Json(ranks);
        }

        public JsonResult GetCommitteeResponsibilitie(int Id)
        {
            if (Id == 0)
                return Json(false);

            var HaveData = _context.Committee.Where(e => e.CommitteeResponsibilitieId == 1 && e.HR_MJR_ST_ID == Id).Count();
            if (HaveData > 0)
            {
                var ranks = _context.CommitteeResponsibilitie.Where(y => y.ID == 2).Select(c => new
                {
                    ID = c.ID,
                    Text = c.Name
                });
                return Json(ranks);
            }
            else
            {
                var ranks = _context.CommitteeResponsibilitie.Select(c => new
                {
                    ID = c.ID,
                    Text = c.Name
                });
                return Json(ranks);
            }
        }

        public JsonResult GetCommitteeResponsibilitieByCommID(int Id)
        {
            if (Id == 0)
                return Json(false);

            var HaveData = _context.Committee.Where(e => e.CommitteeResponsibilitieId == 1 && e.HR_MJR_ST_ID == Id).Count();
            if (HaveData > 0)
            {
                var ranks = _context.CommitteeResponsibilitie.Where(y => y.ID == 2).Select(c => new
                {
                    ID = c.ID,
                    Text = c.Name
                });
                return Json(ranks);
            }
            else
            {
                var ranks = _context.CommitteeResponsibilitie.Select(c => new
                {
                    ID = c.ID,
                    Text = c.Name
                });
                return Json(ranks);
            }
        }

        public JsonResult GetMJR_STIDBycommID(int id)
        {

            int hrmjrstid = _context.Committee.Where(a => a.ID == id).Select(a => a.HR_MJR_ST_ID).FirstOrDefault();
            var ranks = _context.HR_MJR_STS.Where(y => y.IsVisible == true && y.HR_MJR_ST_ID == hrmjrstid).Select(c => new
            {
                ID = c.HR_MJR_ST_ID,
                Text = c.Sec_unt_Nm
            });

            return Json(ranks);
        }

        // GET: Stock/Committees/Create
        public async Task<IActionResult> Create()
        {
            if (await _context.Committee.AnyAsync(e => e.CommitteeResponsibilitieId == 1))
            {
                ViewData["CommitteeResponsibilitieId"] = new SelectList(_context.CommitteeResponsibilitie.Where(e => e.ID == 2), "ID", "Name");
            }
            else
            {
                ViewData["CommitteeResponsibilitieId"] = new SelectList(_context.CommitteeResponsibilitie, "ID", "Name");

            }
                ViewData["CommitteeEmpStateId"] = new SelectList(_context.CommitteeEmpState, "ID", "Name");
            return View();
        }
        public async Task<IActionResult> CheckExistingID(string HR_EMP_NO)
        {
            bool existance = false;
            existance = await _context.Committee.AnyAsync(e => e.HR_EMP_NO == HR_EMP_NO);
            return Json(existance);
        }

        // POST: Stock/Committees/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Committees committees)
        {
            if (ModelState.IsValid)
            {
                committees.CreationDate = DateTime.Now;
                _context.Add(committees);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CommitteeResponsibilitieId"] = new SelectList(_context.CommitteeResponsibilitie, "ID", "Name", committees.CommitteeResponsibilitieId);
            return View(committees);
        }

        // GET: Stock/Committees/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var committees = await _context.Committee.FindAsync(id);
            var hr = await _context.HR_Employees.FirstOrDefaultAsync(e => e.nationalid == committees.HR_EMP_NO);
            committees.LevelName = hr.ctgryname;
            committees.EmpName = hr.name;

            if (committees == null)
            {
                return NotFound();
            }
            ViewData["CommitteeResponsibilitieId"] = new SelectList(_context.CommitteeResponsibilitie, "ID", "Name", committees.CommitteeResponsibilitieId);
            ViewData["CommitteeState"] = new SelectList(_context.CommitteeEmpState, "ID", "Name", committees.CommitteeEmpStateID);
            return View(committees);
        }

        // POST: Stock/Committees/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Committees committees)
        {
            if (id != committees.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(committees);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CommitteesExists(committees.ID))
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
            ViewData["CommitteeResponsibilitieId"] = new SelectList(_context.CommitteeResponsibilitie, "ID", "Name", committees.CommitteeResponsibilitieId);
            return View(committees);
        }

        // GET: Stock/Committees/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var committees = await _context.Committee
                .Include(c => c.CommitteeResponsibilitie)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (committees == null)
            {
                return NotFound();
            }

            return View(committees);
        }

        // POST: Stock/Committees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var committees = await _context.Committee.FindAsync(id);
            _context.Committee.Remove(committees);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CommitteesExists(int id)
        {
            return _context.Committee.Any(e => e.ID == id);
        }
    }
}
