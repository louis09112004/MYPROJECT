using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace SV22T1020446.Shop.AppCodes
{
    public class ShopApplicationContext
    {
        private static IHttpContextAccessor? _httpContextAccessor;

        public static void Configure(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public static HttpContext? Current => _httpContextAccessor?.HttpContext;
        public static bool IsWeb => Current != null;
        
        public static string WebRootPath
        {
            get
            {
                var env = Current?.RequestServices.GetService<IWebHostEnvironment>();
                return env?.WebRootPath ?? "";
            }
        }
        
        public static string ContentRootPath
        {
            get
            {
                var env = Current?.RequestServices.GetService<IWebHostEnvironment>();
                return env?.ContentRootPath ?? "";
            }
        }

        public static ISession? Session => Current?.Session;
        public static IServiceProvider? Services => Current?.RequestServices;

        public static T? GetSessionData<T>(string key) where T : class
        {
            var value = Current?.Session.GetString(key);
            if (string.IsNullOrEmpty(value)) return null;
            return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(value);
        }

        public static void SetSessionData<T>(string key, T data) where T : class
        {
            Current?.Session.SetString(key, Newtonsoft.Json.JsonConvert.SerializeObject(data));
        }

        public static void RemoveSessionData(string key)
        {
            Current?.Session.Remove(key);
        }

        public static string? GetString(string key)
        {
            return Current?.Session.GetString(key);
        }

        public static void SetString(string key, string value)
        {
            Current?.Session.SetString(key, value);
        }
    }
}
