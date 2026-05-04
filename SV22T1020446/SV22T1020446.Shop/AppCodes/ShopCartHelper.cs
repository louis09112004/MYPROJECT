using SV22T1020446.Models.Sales;

namespace SV22T1020446.Shop.AppCodes
{
    public class ShopCartHelper
    {
        private const string CART_KEY = "CART";

        public static List<OrderDetailViewInfo> GetShoppingCart()
        {
            var cart = ShopApplicationContext.GetSessionData<List<OrderDetailViewInfo>>(CART_KEY);
            return cart ?? new List<OrderDetailViewInfo>();
        }

        public static void SaveShoppingCart(List<OrderDetailViewInfo> cart)
        {
            ShopApplicationContext.SetSessionData(CART_KEY, cart);
        }

        public static void AddToCart(OrderDetailViewInfo item)
        {
            var cart = GetShoppingCart();
            var existingItem = cart.FirstOrDefault(x => x.ProductID == item.ProductID);

            if (existingItem != null)
            {
                existingItem.Quantity += item.Quantity;
            }
            else
            {
                cart.Add(item);
            }

            SaveShoppingCart(cart);
        }

        public static void UpdateCart(int productId, int quantity)
        {
            var cart = GetShoppingCart();
            var item = cart.FirstOrDefault(x => x.ProductID == productId);

            if (item != null)
            {
                if (quantity <= 0)
                {
                    cart.Remove(item);
                }
                else
                {
                    item.Quantity = quantity;
                }
            }

            SaveShoppingCart(cart);
        }

        public static void RemoveFromCart(int productId)
        {
            var cart = GetShoppingCart();
            var item = cart.FirstOrDefault(x => x.ProductID == productId);

            if (item != null)
            {
                cart.Remove(item);
            }

            SaveShoppingCart(cart);
        }

        public static void ClearCart()
        {
            ShopApplicationContext.RemoveSessionData(CART_KEY);
        }

        public static int GetCartCount()
        {
            var cart = GetShoppingCart();
            return cart.Sum(x => x.Quantity);
        }

        public static decimal GetCartTotal()
        {
            var cart = GetShoppingCart();
            return cart.Sum(x => x.Quantity * x.SalePrice);
        }
    }
}
