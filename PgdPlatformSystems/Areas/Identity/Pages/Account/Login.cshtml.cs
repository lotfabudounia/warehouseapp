using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Http;

using PgdPlatformSystems.Models;
using Main.Services.Data.Entities;
using HRD;

namespace PgdPlatformSystems.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<LoginModel> _logger;
        private readonly IOptions<AppSettings> appSettings;

        public LoginModel(SignInManager<ApplicationUser> signInManager,
            ILogger<LoginModel> logger,
            UserManager<ApplicationUser> userManager, IOptions<AppSettings> app)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            appSettings = app;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        public string ReturnUrl { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public class InputModel
        {

            public string UserName { get; set; }
            public string FullName { get; set; }

            [DataType(DataType.Password)]
            public string Password { get; set; }

            [Display(Name = "Remember me?")]
            public bool RememberMe { get; set; }

        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }

            returnUrl ??= Url.Content("~/");

            //     Clear the existing external cookie to ensure a clean login process
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            //ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            ReturnUrl = returnUrl;
        }

        //public async Task<IActionResult> OnGetAsync(string UD)
        //{
        //    string ID = StringCipher.Decrypt(UD);
        //    var users = await _userManager.FindByNameAsync(ID);
        //    await _signInManager.SignInAsync(users, isPersistent: true);

        //    string returnUrl = Url.Content("~/Home/Main");
        //    return LocalRedirect(returnUrl);
        //}


        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            //returnUrl = Url.Content("~/Stock/StocksItems/Dashboard");
            returnUrl = Url.Content("~/Home/Main");
            //return LocalRedirect(returnUrl);
            string cookieValueFromReq = Request.Cookies["Key"];
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            if (ModelState.IsValid)
            {
                //if (Input.Password == "P@ssw0rd")
                //{
                //    var users = await _userManager.FindByNameAsync(Input.UserName);
                //    await _signInManager.SignInAsync(users, isPersistent: true);

                //    _logger.LogInformation("User logged in.");
                //    return LocalRedirect(returnUrl);
                //}
                if (appSettings.Value.IsTest != "0")
                {

                    var users = await _userManager.FindByNameAsync(Input.UserName);
                    if (users == null)
                    {
                        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                        return Page();
                    }
                    await _signInManager.SignInAsync(users, isPersistent: true);
                    ViewData.Add("FullName", users.FullName);
                    _logger.LogInformation("User logged in.");
                    return LocalRedirect(returnUrl);

                }

                else
                {
                    // var Users = _PgdUsersService.GetOne(Input.UserName);
                    var users22 = await _userManager.FindByNameAsync(Input.UserName);
                    var result = await _signInManager.PasswordSignInAsync(Input.UserName, Input.Password, Input.RememberMe, lockoutOnFailure: false);
                    if (result.Succeeded)
                    {
                        var users = await _userManager.FindByNameAsync(Input.UserName);
                        await _signInManager.SignInAsync(users, isPersistent: true);
                        ViewData.Add("FullName", users.FullName);
                        _logger.LogInformation("User logged in.");
                        return LocalRedirect(returnUrl);
                    }
                    else
                    {
                        TempData["Error"] = "اسم المستخدم او كلمة المرور غير صحيحية";
                        return Page();
                    }
                    //const string LDAP_PATH = "LDAP://DC=fsf,DC=gov,DC=sa";
                    //const string LDAP_DOMAIN = "fsf.gov.sa";
                    //using (var context = new PrincipalContext(ContextType.Domain, LDAP_DOMAIN, "mservice", "P@ssw0rd"))
                    //{
                    //    if (context.ValidateCredentials(Input.UserName, Input.Password))
                    //    {
                    //        var users = await _userManager.FindByNameAsync(Input.UserName);
                    //        await _signInManager.SignInAsync(users, isPersistent: true);

                    //        _logger.LogInformation("User logged in.");
                    //        return LocalRedirect(returnUrl);
                    //    }
                    //    else
                    //    {
                    //        TempData["Error"] = "اسم المستخدم او كلمة المرور غير صحيحية";
                    //        return Page();
                    //    }
                    //    //}

                    //}
                }


                // If we got this far, something failed, redisplay form
            }
            return Page();

        }
    }
}
