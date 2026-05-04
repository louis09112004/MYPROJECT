using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using SV22T1020446.BusinessLayers;
using SV22T1020446.Models.Partner;
using SV22T1020446.Shop.AppCodes;
using SV22T1020446.Shop.Models;
using System.Security.Claims;

namespace SV22T1020446.Shop.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var passwordHash = CryptHelper.MD5Hash(model.Password);
            var customer = await PartnerDataService.AuthenticateCustomerAsync(model.Email, passwordHash);

            if (customer == null)
            {
                ModelState.AddModelError("", "Email hoặc mật khẩu không đúng");
                return View(model);
            }

            // Create claims
            var claims = new List<Claim>
            {
                new Claim("CustomerID", customer.CustomerID.ToString()),
                new Claim("CustomerName", customer.CustomerName),
                new Claim(ClaimTypes.Email, customer.Email)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = model.RememberMe,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity), authProperties);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }
            return View(new CustomerRegisterViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Register(CustomerRegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check if email already exists
            var existingCustomer = await PartnerDataService.GetCustomerByEmailAsync(model.Email);
            if (existingCustomer != null)
            {
                ModelState.AddModelError("Email", "Email đã được sử dụng");
                return View(model);
            }

            var customer = new Customer
            {
                CustomerName = model.CustomerName,
                ContactName = model.ContactName,
                Email = model.Email,
                Phone = model.Phone,
                Address = model.Address,
                Province = model.Province,
                IsLocked = false
            };

            var passwordHash = CryptHelper.MD5Hash(model.Password);
            var customerID = await PartnerDataService.RegisterCustomerAsync(customer, passwordHash);

            if (customerID <= 0)
            {
                ModelState.AddModelError("", "Đăng ký không thành công. Vui lòng thử lại.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Đăng ký thành công! Vui lòng đăng nhập.";
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult ChangePassword()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Login");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userData = User.GetUserData();
            if (userData == null)
            {
                return RedirectToAction("Login");
            }

            var oldPasswordHash = CryptHelper.MD5Hash(model.CurrentPassword);
            var newPasswordHash = CryptHelper.MD5Hash(model.NewPassword);

            var success = await PartnerDataService.ChangeCustomerPasswordAsync(userData.CustomerID, oldPasswordHash, newPasswordHash);

            if (!success)
            {
                ModelState.AddModelError("CurrentPassword", "Mật khẩu hiện tại không đúng");
                return View(model);
            }

            TempData["SuccessMessage"] = "Đổi mật khẩu thành công!";
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
