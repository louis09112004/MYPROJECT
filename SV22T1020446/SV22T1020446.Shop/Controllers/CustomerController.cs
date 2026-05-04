using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020446.BusinessLayers;
using SV22T1020446.Models.Partner;
using SV22T1020446.Shop.AppCodes;
using SV22T1020446.Shop.Models;

namespace SV22T1020446.Shop.Controllers
{
    public class CustomerController : Controller
    {
        private int GetCustomerId()
        {
            var customerIDClaim = User.FindFirst("CustomerID")?.Value;
            if (int.TryParse(customerIDClaim, out int customerID))
                return customerID;
            return 0;
        }

        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var customerID = GetCustomerId();
            if (customerID == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            var customer = await PartnerDataService.GetCustomerAsync(customerID);
            if (customer == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var model = new ProfileEditViewModel
            {
                CustomerID = customer.CustomerID,
                CustomerName = customer.CustomerName,
                ContactName = customer.ContactName,
                Email = customer.Email,
                Phone = customer.Phone ?? "",
                Address = customer.Address ?? "",
                Province = customer.Province ?? ""
            };

            return View(model);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> UpdateProfile(ProfileEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Profile", model);
            }

            var customerID = GetCustomerId();
            if (customerID == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            var customer = await PartnerDataService.GetCustomerAsync(customerID);
            if (customer == null)
            {
                return RedirectToAction("Login", "Account");
            }

            customer.CustomerName = model.CustomerName;
            customer.ContactName = model.ContactName;
            customer.Email = model.Email;
            customer.Phone = model.Phone;
            customer.Address = model.Address;
            customer.Province = model.Province;

            var success = await PartnerDataService.UpdateCustomerAsync(customer);

            if (success)
            {
                TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = "Cập nhật thông tin thất bại. Vui lòng thử lại.";
            }

            return RedirectToAction("Profile");
        }
    }
}
