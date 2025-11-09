using BitMiracle.LibTiff.Classic;
using EmployeeInfo.Models;
using Main.Services.Data;
using Main.Services.Data.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PgdPlatformSystems.Areas.Stock.ViewModels;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PgdPlatformSystems.Areas.Stock.Controllers
{
    [Area("Stock")]
    public class ManageUserRolesController : Controller
    {
      
        private readonly IHttpContextAccessor _httpContextAccessor;
        private RoleManager<ApplicationRole> _roleManager;
        private UserManager<ApplicationUser> _userManager;
        private MainDbContext _context;
        public ManageUserRolesController(
            RoleManager<ApplicationRole> roleManager,
                  UserManager<ApplicationUser> userManager,
           MainDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }
        // GET: ManageUserRolesController
        public async Task<IActionResult> Index()
        {
            //var users = await _userManager.Users.ToListAsync();
            //return View(users);
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        public IActionResult UsersList(int Pages, int Takes, int searchText, string searchval)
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
                        total = _userManager.Users.Where(x => x.UserName.Contains(searchval)).Count();
                        var data = _userManager.Users.Where(x => x.UserName.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "ManageUserRoles", "/Index", "");
                        ViewBag.Paging = paging;
                        return View(data);
                    case 2:
                        total = _userManager.Users.Where(x => x.FirstName.Contains(searchval) || x.LastName.Contains(searchval)).Count();
                        var data2 = _userManager.Users.Where(x => x.FirstName.Contains(searchval) || x.LastName.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "ManageUserRoles", "/Index", "");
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
                total = _userManager.Users.Count();
                var data = _userManager.Users.Skip(skip).Take(Takes);
                paging = pg.Pagination(total, Pages, Takes, offset, "", "ManageUserRoles", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            return View();

        }

        // POST: Stock/ManageUserRoles/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.




        // GET: ManageUserRolesController/Edit/5
        [HttpGet]
        public async Task<ViewResult> Edit(string id)
        {

            ManageUserRoleViewModel itemViewModel = new ManageUserRoleViewModel();
            var users = _context.Users.Where(x => x.Id == id).SingleOrDefault();
            var userInRole = _context.UserRoles.Where(x => x.UserId == id).Select(x => x.RoleId).ToList();
            itemViewModel.applicationUser = users;
            itemViewModel.applicationRoles = await _roleManager.Roles.Select(x => new SelectListItem()
            {
                Text = x.TitleAr,
                Value = x.Id,
                Selected = userInRole.Contains(x.Id)
            }).ToListAsync();
            return View(itemViewModel);
        }
                // POST: ManageUserRolesController/Edit/5
        [HttpPost]
        public async Task<ActionResult> Edit(ManageUserRoleViewModel itemViewModel)
        {
            var AlreadyExists = _context.UserRoles.Where(x => x.UserId == itemViewModel.UserId).Select(x => x.RoleId).ToList();
            var toAdd = itemViewModel.SelectedRoles.Except(AlreadyExists);
            var toRemove = AlreadyExists.Except(itemViewModel.SelectedRoles);
            foreach (var item in toRemove)
            {
                _context.UserRoles.Remove(new ApplicationUserRole 
                {
                    RoleId = item,
                    UserId = itemViewModel.UserId
                });
            }
            foreach (var item in toAdd)
            {
                _context.UserRoles.Add(new ApplicationUserRole
                {
                    RoleId = item,
                    UserId = itemViewModel.UserId

                });
            }
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

       
        [HttpPost]
        public async Task<IActionResult> ResetPassword(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // 1️⃣ توليد كلمة مرور عشوائية قوية
            string newPassword = "Aa@1589632";// GenerateStrongPassword(12);

            // 2️⃣ إزالة الكلمة القديمة (إن وجدت)
            var removeResult = await _userManager.RemovePasswordAsync(user);
            if (!removeResult.Succeeded)
            {
                TempData["ResetError"] = $"فشل في إزالة كلمة المرور القديمة للمستخدم {user.UserName}";
                return RedirectToAction(nameof(Index));
            }

            // 3️⃣ إضافة الكلمة الجديدة
            var addResult = await _userManager.AddPasswordAsync(user, newPassword);
            if (!addResult.Succeeded)
            {
                // نعرض الأخطاء الفعلية
                var errors = string.Join(", ", addResult.Errors.Select(e => e.Description));
               // return BadRequest($"فشل تعيين كلمة المرور: {errors}"){user.UserName} ;
                TempData["ResetError"] = $"فشل في تعيين كلمة المرور الجديدة للمستخدم : {errors} ";
                return RedirectToAction(nameof(Index));
            }
            await _userManager.UpdateSecurityStampAsync(user);  
            // 4️⃣ عرضها للمشرف مؤقتًا
            TempData["ResetSuccess"] = $"تمت إعادة تعيين كلمة المرور للمستخدم {user.UserName} إلى: {newPassword}";

            return RedirectToAction(nameof(Index));
        }

        private string GenerateStrongPassword(int length)
        {
            const string validChars = "ABCDEFGHJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*?_-";
            var password = new StringBuilder();
            using (var rng = RandomNumberGenerator.Create())
            {
                var bytes = new byte[length];
                rng.GetBytes(bytes);
                foreach (var b in bytes)
                {
                    password.Append(validChars[b % validChars.Length]);
                }
            }
            return password.ToString();
        }



    }
}
