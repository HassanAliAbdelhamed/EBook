using EBook.DTO;
using EBook.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EBook.Controllers.Login
{
    public class LoginController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;

        public LoginController(UserManager<ApplicationUser> _userManager, SignInManager<ApplicationUser> _signInManager)
        {
            userManager = _userManager;
            signInManager = _signInManager;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return PartialView();
        }

        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Index", "Login");
        }

        [HttpPost]
        public async Task<IActionResult> Index(UserLoginDTO _userLogin)
        {
            if (ModelState.IsValid)
            {
                bool result = false;
                try
                {

                var AppUser = await userManager.FindByEmailAsync(_userLogin.Email);
                //await userManager.AddToRoleAsync(AppUser, "Admin");
                    if (AppUser != null)
                {
                    result = await userManager.CheckPasswordAsync(AppUser, _userLogin.Password);
                }
                if (result)
                {
                    await signInManager.SignInAsync(AppUser, isPersistent: _userLogin.RememberMe);
                        if (User.Identity.IsAuthenticated && User.IsInRole("Admin")){
                            return RedirectToAction("Index", "Book");
                        }
                        return RedirectToAction("Index", "anynomous");
                    }
                    else
                {
                    ModelState.AddModelError("LoginError", "Invalid Username Or Password");
                    return PartialView(_userLogin);
                }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("LoginError", "Invalid Username Or Password");
                    return PartialView(_userLogin);
                }
            }
            return PartialView();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> Register(UserDTO _userDto)
        {
            if (ModelState.IsValid)
            {
                ApplicationUser applicationUser = new ApplicationUser
                {
                    UserName = _userDto.UserName,
                    Email = _userDto.Email,
                };

                IdentityResult result = await userManager.CreateAsync(applicationUser, _userDto.Password);
                if (result.Succeeded)
                {
                    await signInManager.SignInAsync(applicationUser, isPersistent: false);
                    await userManager.AddToRoleAsync(applicationUser, "User");
                    return PartialView("Index");
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("Error In Register", error.Description);
                    }
                }
                return PartialView("Register", _userDto);
            }
            return PartialView(_userDto);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ExternalLogin(string provider, string returnUrl = null)
        {
            var redirectUrl = Url.Action("ExternalLoginCallback", "Login", new { ReturnUrl = returnUrl });
            var properties = signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
            return Challenge(properties, provider);
        }

        [AllowAnonymous]
        public async Task<IActionResult> ExternalLoginCallback(string returnUrl = null, string remoteError = null)
        {
            returnUrl ??= Url.Content("~/");
            if (remoteError != null)
                return RedirectToAction(nameof(Login));

            var info = await signInManager.GetExternalLoginInfoAsync();
            if (info == null)
                return RedirectToAction(nameof(Login));

            var result = await signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, false);
            if (result.Succeeded)
                return RedirectToAction("Index", "anynomous");

            var email = info.Principal.FindFirstValue(ClaimTypes.Email);
            if (email != null)
            {
                var user = new ApplicationUser { UserName = email, Email = email };
                var createResult = await userManager.CreateAsync(user);
                if (createResult.Succeeded)
                {
                    await userManager.AddLoginAsync(user, info);
                    await signInManager.SignInAsync(user, false);
                    return RedirectToAction("Index", "anynomous");
                }
            }

            return RedirectToAction("Login");
        }

    }
}
