using Microsoft.AspNetCore.Mvc;
using SV22T1020446.BusinessLayers;
using SV22T1020446.Models.Common;
using SV22T1020446.Models.Catalog;

namespace SV22T1020446.Shop.Controllers
{
    public class HomeController : Controller
    {
        private const int PAGE_SIZE = 12;

        public async Task<IActionResult> Index()
        {
            var input = new ProductSearchInput()
            {
                Page = 1,
                PageSize = PAGE_SIZE,
                SearchValue = "",
                CategoryID = 0,
                SupplierID = 0,
                MinPrice = 0,
                MaxPrice = 0
            };

            var result = await CatalogDataService.ListProductsAsync(input);
            
            var categoriesInput = new PaginationSearchInput()
            {
                Page = 1,
                PageSize = 100,
                SearchValue = ""
            };
            ViewBag.Categories = await CatalogDataService.ListCategoriesAsync(categoriesInput);

            return View(result);
        }

        public async Task<IActionResult> Search(
            string searchValue = "",
            int categoryID = 0,
            decimal minPrice = 0,
            decimal maxPrice = 0,
            int page = 1)
        {
            if (page <= 0) page = 1;

            var input = new ProductSearchInput()
            {
                Page = page,
                PageSize = PAGE_SIZE,
                SearchValue = searchValue ?? "",
                CategoryID = categoryID,
                SupplierID = 0,
                MinPrice = minPrice,
                MaxPrice = maxPrice
            };

            var result = await CatalogDataService.ListProductsAsync(input);

            var categoriesInput = new PaginationSearchInput()
            {
                Page = 1,
                PageSize = 100,
                SearchValue = ""
            };
            ViewBag.Categories = await CatalogDataService.ListCategoriesAsync(categoriesInput);

            ViewBag.SearchValue = searchValue;
            ViewBag.CategoryID = categoryID;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;

            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> SearchProducts(
            string searchValue = "",
            int categoryID = 0,
            decimal minPrice = 0,
            decimal maxPrice = 0,
            int page = 1)
        {
            if (page <= 0) page = 1;

            var input = new ProductSearchInput()
            {
                Page = page,
                PageSize = PAGE_SIZE,
                SearchValue = searchValue ?? "",
                CategoryID = categoryID,
                SupplierID = 0,
                MinPrice = minPrice,
                MaxPrice = maxPrice
            };

            var result = await CatalogDataService.ListProductsAsync(input);

            return Json(new
            {
                page = result.Page,
                pageCount = result.PageCount,
                rowCount = result.RowCount,
                dataItems = result.DataItems.Select(p => new
                {
                    productID = p.ProductID,
                    productName = p.ProductName,
                    unit = p.Unit,
                    price = p.Price,
                    photo = p.Photo,
                    isSelling = p.IsSelling
                }).ToList()
            });
        }
    }
}
