using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace SV22T1020446.Admin
{
    /// <summary>
    /// Thông tin tài kho?n ngý?i dùng ðý?c lýu trong phiên ðãng nh?p (cookie)
    /// </summary>
    public class WebUserData
    {
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public string? DisplayName { get; set; }
        public string? Email { get; set; }
        public string? Photo { get; set; }        
        public List<string>? Roles { get; set; }

        /// <summary>
        /// L?y danh sách các Claim ch?a thông tin c?a user
        /// </summary>
        /// <returns></returns>
        private List<Claim> Claims
        {
            get
            {
                List<Claim> claims = new List<Claim>()
                {
                    new Claim(nameof(UserId), UserId ?? ""),
                    new Claim(nameof(UserName), UserName ?? ""),
                    new Claim(nameof(DisplayName), DisplayName ?? ""),
                    new Claim(nameof(Email), Email ?? ""),
                    new Claim(nameof(Photo), Photo ?? "")                    
                };
                if (Roles != null)
                    foreach (var role in Roles)
                        claims.Add(new Claim(ClaimTypes.Role, role));
                return claims;
            }
        }

        /// <summary>
        /// T?o Principal d?a trên thông tin c?a ngý?i dùng
        /// </summary>
        /// <returns></returns>
        public ClaimsPrincipal CreatePrincipal()
        {
            var claimIdentity = new ClaimsIdentity(Claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var claimPrincipal = new ClaimsPrincipal(claimIdentity);
            return claimPrincipal;
        }
    }

    /// <summary>
    /// Ð?nh ngh?a tên c?a các role s? d?ng trong phân quy?n ch?c nãng cho nhân viên
    /// </summary>
    public class WebUserRoles
    {        
        /// <summary>
        /// Qu?n tr?
        /// </summary>
        public const string Administrator = "admin";  
        /// <summary>
        /// Qu?n l? d? li?u
        /// </summary>
        public const string DataManager = "datamanager";
        /// <summary>
        /// Qu?n l? bán hàng
        /// </summary>
        public const string Sales = "sales";
    }

    /// <summary>
    /// Extension các phýõng th?c cho các ð?i tý?ng liên quan ð?n xác th?c tài kho?n ngý?i dùng
    /// </summary>
    public static class WebUserExtensions
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="principal"></param>
        /// <returns></returns>
        public static WebUserData? GetUserData(this ClaimsPrincipal principal)
        {
            try
            {
                if (principal == null || principal.Identity == null || !principal.Identity.IsAuthenticated)
                    return null;

                var userData = new WebUserData();

                userData.UserId = principal.FindFirstValue(nameof(userData.UserId));
                userData.UserName = principal.FindFirstValue(nameof(userData.UserName));
                userData.DisplayName = principal.FindFirstValue(nameof(userData.DisplayName));
                userData.Email = principal.FindFirstValue(nameof(userData.Email));
                userData.Photo = principal.FindFirstValue(nameof(userData.Photo));

                userData.Roles = new List<string>();
                foreach (var claim in principal.FindAll(ClaimTypes.Role))
                {
                    userData.Roles.Add(claim.Value);
                }

                return userData;
            }
            catch
            {
                return null;
            }

        }
    }
}
