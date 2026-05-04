using Microsoft.AspNetCore.Mvc;
using SV22T1020446.BusinessLayers;
using SV22T1020446.Models.Catalog;
using SV22T1020446.Models.Sales;
using SV22T1020446.Shop.AppCodes;

namespace SV22T1020446.Shop.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            var cart = ShopCartHelper.GetShoppingCart();
            return View(cart);
        }

        public async Task<IActionResult> Add(int productId, int quantity = 1)
        {
            if (quantity <= 0) quantity = 1;

            var product = await CatalogDataService.GetProductAsync(productId);
            if (product == null)
            {
                return Json(new ApiResult(0, "Sản phẩm không tồn tại"));
            }

            if (!product.IsSelling)
            {
                return Json(new ApiResult(0, "Sản phẩm hiện đang hết hàng"));
            }

            var item = new OrderDetailViewInfo()
            {
                ProductID = product.ProductID,
                ProductName = product.ProductName,
                Unit = product.Unit,
                Photo = product.Photo ?? "",
                Quantity = quantity,
                SalePrice = product.Price
            };

            ShopCartHelper.AddToCart(item);

            return Json(new ApiResult(1, "Đã thêm sản phẩm vào giỏ hàng"));
        }

        public IActionResult Update(int productId, int quantity)
        {
            if (quantity < 0)
            {
                return Json(new ApiResult(0, "Số lượng không hợp lệ"));
            }

            if (quantity == 0)
            {
                ShopCartHelper.RemoveFromCart(productId);
                return Json(new ApiResult(1, "Đã xóa sản phẩm khỏi giỏ hàng"));
            }

            ShopCartHelper.UpdateCart(productId, quantity);
            return Json(new ApiResult(1, "Đã cập nhật số lượng"));
        }

        public IActionResult Remove(int productId)
        {
            ShopCartHelper.RemoveFromCart(productId);
            return Json(new ApiResult(1, "Đã xóa sản phẩm khỏi giỏ hàng"));
        }

        public IActionResult Clear()
        {
            ShopCartHelper.ClearCart();
            return Json(new ApiResult(1, "Đã xóa toàn bộ giỏ hàng"));
        }

        public IActionResult GetCartCount()
        {
            var count = ShopCartHelper.GetCartCount();
            return Json(new { count });
        }

        public IActionResult GetCart()
        {
            var cart = ShopCartHelper.GetShoppingCart();
            var total = ShopCartHelper.GetCartTotal();
            return Json(new
            {
                count = cart.Sum(x => x.Quantity),
                total = total,
                items = cart
            });
        }
    }
}
