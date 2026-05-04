using Microsoft.AspNetCore.Mvc;
using SV22T1020446.BusinessLayers;
using SV22T1020446.Models.Catalog;

namespace SV22T1020446.Shop.Controllers
{
    public class ProductController : Controller
    {
        public async Task<IActionResult> Detail(int id)
        {
            var product = await CatalogDataService.GetProductAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        [HttpGet]
        public async Task<IActionResult> GetProduct(int id)
        {
            var product = await CatalogDataService.GetProductAsync(id);
            if (product == null)
            {
                return Json(new { success = false });
            }

            return Json(new
            {
                success = true,
                product = new
                {
                    productID = product.ProductID,
                    productName = product.ProductName,
                    unit = product.Unit,
                    price = product.Price,
                    photo = product.Photo,
                    isSelling = product.IsSelling
                }
            });
        }
    }
}
