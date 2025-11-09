using Main.Services.Data;
using Main.Services.Data.Entities;
using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PgdPlatformSystems.Areas.Stock.ViewModels;
using PgdPlatformSystems.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Humanizer.On;
using IdentityResult = Microsoft.AspNetCore.Identity.IdentityResult;

namespace PgdPlatformSystems.Areas.Stock.Controllers
{
    [Area("Stock")]
    public class UsersGroupController : Controller
    {
        private readonly Microsoft.AspNetCore.Identity.RoleManager<ApplicationRole> _roleManager;
        private Microsoft.AspNetCore.Identity.UserManager<ApplicationUser> _userManager;

        public MainDbContext DbContext { get; }

        public UsersGroupController(Microsoft.AspNetCore.Identity.RoleManager<ApplicationRole> roleManager, Microsoft.AspNetCore.Identity.UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public IActionResult Index()
        {
            var roles = _roleManager.Roles
           .Select(r => new RoleVm {Id=r.Id, Name = r.Name, TitleAr = r.TitleAr })
            .ToList();
            return View(roles);
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers(string searchUser, string searchRole)
        {

            var allUsers = await _userManager.Users.ToListAsync();
            var allRoles = await _roleManager.Roles.ToListAsync();


            var users = new List<UserWithRolesVm>();

            foreach (var user in allUsers)
            {
                var roleNames = await _userManager.GetRolesAsync(user);

                var groups = allRoles
                    .Where(r => roleNames.Contains(r.Name))
                    .Select(r => new RoleVm
                    {
                        Id = r.Id,
                        Name = r.Name,
                        TitleAr = r.TitleAr
                    })
                    .ToList();

                users.Add(new UserWithRolesVm
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    FullName = user.FullName,
                    Groups = groups
                });
            }


            if (!string.IsNullOrEmpty(searchUser))
            {
                users = users
                    .Where(u =>
                        (u.UserName?.Contains(searchUser) ?? false) ||
                        (u.FullName?.Contains(searchUser) ?? false))
                    .ToList();
            }


            if (!string.IsNullOrEmpty(searchRole))
            {
                users = users
                    .Where(u => u.Groups.Any(g =>
                         g.Name.Contains(searchRole) ||
                        (g.TitleAr?.Contains(searchRole) ?? false)))
                    .ToList();
            }

            return Json(users);
        }

        [HttpPost]
        public async Task<IActionResult> RemoveUserFromRole(string userId, string roleName)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(roleName))
                return BadRequest("بيانات غير صالحة.");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound("المستخدم غير موجود.");

            var result = await _userManager.RemoveFromRoleAsync(user, roleName);
            if (!result.Succeeded)
                return StatusCode(500, "فشل حذف المستخدم من الصلاحية.");

            return Ok(new { message = "تم حذف المستخدم من الصلاحية بنجاح" });
        }
    }
}
