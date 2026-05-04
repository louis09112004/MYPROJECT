using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace SV22T1020446.Shop.AppCodes
{
    public class WebUserData
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; } = "";
        public string Email { get; set; } = "";

        public static WebUserData? Parse(ClaimsPrincipal principal)
        {
            var customerIDClaim = principal.FindFirst("CustomerID")?.Value;
            var customerNameClaim = principal.FindFirst("CustomerName")?.Value;
            var emailClaim = principal.FindFirst(ClaimTypes.Email)?.Value;

            if (string.IsNullOrEmpty(customerIDClaim)) return null;

            return new WebUserData
            {
                CustomerID = int.Parse(customerIDClaim),
                CustomerName = customerNameClaim ?? "",
                Email = emailClaim ?? ""
            };
        }
    }

    public static class ClaimsPrincipalExtensions
    {
        public static WebUserData? GetUserData(this ClaimsPrincipal principal)
        {
            return WebUserData.Parse(principal);
        }
    }
}
