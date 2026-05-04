using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020446.BusinessLayers;
using SV22T1020446.Models.Sales;
using SV22T1020446.Shop.AppCodes;

namespace SV22T1020446.Shop.Controllers
{
    public class OrderController : Controller
    {
        private const string ORDER_SEARCH = "CustomerOrderSearch";

        private int GetCustomerId()
        {
            var customerIDClaim = User.FindFirst("CustomerID")?.Value;
            if (int.TryParse(customerIDClaim, out int customerID))
                return customerID;
            return 0;
        }

        [Authorize]
        public async Task<IActionResult> Checkout()
        {
            var cart = ShopCartHelper.GetShoppingCart();
            if (cart.Count == 0)
            {
                TempData["Message"] = "Giỏ hàng trống. Vui lòng thêm sản phẩm vào giỏ hàng.";
                return RedirectToAction("Index", "Home");
            }

            var customerID = GetCustomerId();
            if (customerID == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            var customer = await PartnerDataService.GetCustomerAsync(customerID);
            if (customer != null)
            {
                ViewBag.Customer = customer;
            }

            return View(cart);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> PlaceOrder(string deliveryAddress, string deliveryProvince)
        {
            if (string.IsNullOrWhiteSpace(deliveryAddress))
            {
                return Json(new ApiResult(0, "Vui lòng nhập địa chỉ giao hàng"));
            }

            if (string.IsNullOrWhiteSpace(deliveryProvince))
            {
                return Json(new ApiResult(0, "Vui lòng chọn tỉnh/thành giao hàng"));
            }

            var cart = ShopCartHelper.GetShoppingCart();
            if (cart.Count == 0)
            {
                return Json(new ApiResult(0, "Giỏ hàng trống"));
            }

            var customerID = GetCustomerId();
            if (customerID == 0)
            {
                return Json(new ApiResult(0, "Vui lòng đăng nhập để đặt hàng"));
            }

            try
            {
                var orderID = await SalesDataService.AddOrderAsync(customerID, deliveryAddress, deliveryProvince);
                
                if (orderID <= 0)
                {
                    return Json(new ApiResult(0, "Không thể tạo đơn hàng. Vui lòng thử lại."));
                }

                foreach (var item in cart)
                {
                    await SalesDataService.AddDetailAsync(new OrderDetail()
                    {
                        OrderID = orderID,
                        ProductID = item.ProductID,
                        Quantity = item.Quantity,
                        SalePrice = item.SalePrice
                    });
                }

                ShopCartHelper.ClearCart();

                TempData["SuccessMessage"] = $"Đặt hàng thành công! Mã đơn hàng của bạn là: {orderID}";
                return Json(new ApiResult(orderID, "Đặt hàng thành công"));
            }
            catch (Exception ex)
            {
                return Json(new ApiResult(0, $"Có lỗi xảy ra: {ex.Message}"));
            }
        }

        [Authorize]
        public IActionResult MyOrders()
        {
            var customerID = GetCustomerId();
            if (customerID == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            var input = ShopApplicationContext.GetSessionData<OrderSearchInput>(ORDER_SEARCH);
            if (input == null)
            {
                input = new OrderSearchInput()
                {
                    Page = 1,
                    PageSize = 10,
                    SearchValue = "",
                    Status = (OrderStatusEnum)0,
                    DateFrom = null,
                    DateTo = null
                };
            }

            ViewBag.CurrentFilter = input;
            return View(input);
        }

        [Authorize]
        public async Task<IActionResult> SearchOrders(
            int page = 1,
            string searchValue = "",
            OrderStatusEnum status = 0,
            string dateFrom = "",
            string dateTo = "")
        {
            var customerID = GetCustomerId();
            if (customerID == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            if (page <= 0) page = 1;

            var input = new OrderSearchInput()
            {
                Page = page,
                PageSize = 10,
                SearchValue = searchValue ?? "",
                Status = status,
                DateFrom = ParseDateString(dateFrom),
                DateTo = ParseDateString(dateTo)
            };

            ShopApplicationContext.SetSessionData(ORDER_SEARCH, input);

            var result = await SalesDataService.ListOrdersByCustomerAsync(customerID, input);
            return View("OrderSearchResult", result);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> SearchOrdersJson(
            int page = 1,
            string searchValue = "",
            OrderStatusEnum status = 0,
            string dateFrom = "",
            string dateTo = "")
        {
            var customerID = GetCustomerId();
            if (customerID == 0)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập" });
            }

            if (page <= 0) page = 1;

            var input = new OrderSearchInput()
            {
                Page = page,
                PageSize = 10,
                SearchValue = searchValue ?? "",
                Status = status,
                DateFrom = ParseDateString(dateFrom),
                DateTo = ParseDateString(dateTo)
            };

            var result = await SalesDataService.ListOrdersByCustomerAsync(customerID, input);

            return Json(new
            {
                success = true,
                page = result.Page,
                pageCount = result.PageCount,
                rowCount = result.RowCount,
                dataItems = result.DataItems.Select(o => new
                {
                    orderID = o.OrderID,
                    orderTime = o.OrderTime.ToString("dd/MM/yyyy HH:mm"),
                    status = (int)o.Status,
                    statusText = GetStatusText(o.Status),
                    statusClass = GetStatusClass(o.Status)
                }).ToList()
            });
        }

        [Authorize]
        public async Task<IActionResult> OrderDetail(int id)
        {
            var customerID = GetCustomerId();
            if (customerID == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            var order = await SalesDataService.GetOrderByCustomerAsync(customerID, id);
            if (order == null)
            {
                TempData["Message"] = "Không tìm thấy đơn hàng hoặc bạn không có quyền xem đơn hàng này.";
                return RedirectToAction("MyOrders");
            }

            var details = await SalesDataService.ListDetailsAsync(id);
            ViewBag.OrderDetails = details;

            return View(order);
        }

        [Authorize]
        public async Task<IActionResult> Cancel(int id)
        {
            var customerID = GetCustomerId();
            if (customerID == 0)
            {
                return Json(new ApiResult(0, "Vui lòng đăng nhập"));
            }

            var order = await SalesDataService.GetOrderByCustomerAsync(customerID, id);
            if (order == null)
            {
                return Json(new ApiResult(0, "Không tìm thấy đơn hàng"));
            }

            if (order.Status != OrderStatusEnum.New && order.Status != OrderStatusEnum.Accepted)
            {
                return Json(new ApiResult(0, "Không thể hủy đơn hàng ở trạng thái này"));
            }

            var success = await SalesDataService.CancelOrderAsync(id);
            if (!success)
            {
                return Json(new ApiResult(0, "Không thể hủy đơn hàng. Vui lòng thử lại."));
            }

            return Json(new ApiResult(1, "Đã hủy đơn hàng thành công"));
        }

        [Authorize]
        public async Task<IActionResult> ConfirmReceived(int id)
        {
            var customerID = GetCustomerId();
            if (customerID == 0)
            {
                return Json(new ApiResult(0, "Vui lòng đăng nhập"));
            }

            var order = await SalesDataService.GetOrderByCustomerAsync(customerID, id);
            if (order == null)
            {
                return Json(new ApiResult(0, "Không tìm thấy đơn hàng"));
            }

            if (order.Status != OrderStatusEnum.Shipping)
            {
                return Json(new ApiResult(0, "Chỉ có thể xác nhận khi đơn hàng đang được giao"));
            }

            var success = await SalesDataService.CompleteOrderAsync(id);
            if (!success)
            {
                return Json(new ApiResult(0, "Không thể xác nhận. Vui lòng thử lại."));
            }

            return Json(new ApiResult(1, "Đã xác nhận nhận hàng thành công"));
        }

        private DateTime? ParseDateString(string dateString)
        {
            if (string.IsNullOrWhiteSpace(dateString))
                return null;

            if (DateTime.TryParse(dateString, out var result))
                return result;

            return null;
        }

        private string GetStatusText(OrderStatusEnum status)
        {
            return status switch
            {
                OrderStatusEnum.New => "Chờ xử lý",
                OrderStatusEnum.Accepted => "Đã chấp nhận",
                OrderStatusEnum.Shipping => "Đang giao",
                OrderStatusEnum.Completed => "Hoàn thành",
                OrderStatusEnum.Rejected => "Bị từ chối",
                OrderStatusEnum.Cancelled => "Đã hủy",
                _ => "Không xác định"
            };
        }

        private string GetStatusClass(OrderStatusEnum status)
        {
            return status switch
            {
                OrderStatusEnum.New => "bg-warning text-dark",
                OrderStatusEnum.Accepted => "bg-info",
                OrderStatusEnum.Shipping => "bg-primary",
                OrderStatusEnum.Completed => "bg-success",
                OrderStatusEnum.Rejected => "bg-danger",
                OrderStatusEnum.Cancelled => "bg-secondary",
                _ => "bg-secondary"
            };
        }
    }
}
