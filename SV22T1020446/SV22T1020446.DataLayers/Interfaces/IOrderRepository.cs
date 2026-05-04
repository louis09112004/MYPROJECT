using SV22T1020446.Models.Common;
using SV22T1020446.Models.Sales;

namespace SV22T1020446.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các chức năng xử lý dữ liệu cho đơn hàng
    /// </summary>
    public interface IOrderRepository
    {
        /// <summary>
        /// Tìm kiếm và lấy danh sách đơn hàng dưới dạng phân trang
        /// </summary>
        /// <param name="input">Thông tin tìm kiếm và phân trang</param>
        /// <returns>Kết quả danh sách đơn hàng</returns>
        Task<PagedResult<OrderSearchInfo>> ListAsync(OrderSearchInput input);

        /// <summary>
        /// Lấy danh sách đơn hàng của một khách hàng dưới dạng phân trang
        /// </summary>
        /// <param name="customerID">Mã khách hàng</param>
        /// <param name="input">Thông tin tìm kiếm và phân trang</param>
        /// <returns>Danh sách đơn hàng của khách hàng</returns>
        Task<PagedResult<OrderSearchInfo>> ListByCustomerAsync(int customerID, OrderSearchInput input);

        /// <summary>
        /// Lấy thông tin một đơn hàng
        /// </summary>
        /// <param name="orderID">Mã đơn hàng</param>
        /// <returns>Thông tin đơn hàng</returns>
        Task<OrderViewInfo?> GetAsync(int orderID);

        /// <summary>
        /// Lấy thông tin một đơn hàng của một khách hàng
        /// </summary>
        /// <param name="customerID">Mã khách hàng</param>
        /// <param name="orderID">Mã đơn hàng</param>
        /// <returns>Thông tin đơn hàng</returns>
        Task<OrderViewInfo?> GetByCustomerAsync(int customerID, int orderID);

        /// <summary>
        /// Bổ sung đơn hàng
        /// </summary>
        /// <param name="data">Dữ liệu đơn hàng</param>
        /// <returns>Mã đơn hàng được bổ sung</returns>
        Task<int> AddAsync(Order data);

        /// <summary>
        /// Cập nhật đơn hàng
        /// </summary>
        /// <param name="data">Dữ liệu cần cập nhật</param>
        /// <returns>True nếu thành công, ngược lại False</returns>
        Task<bool> UpdateAsync(Order data);

        /// <summary>
        /// Xóa đơn hàng
        /// </summary>
        /// <param name="orderID">Mã đơn hàng cần xóa</param>
        /// <returns>True nếu xóa thành công, ngược lại False</returns>
        Task<bool> DeleteAsync(int orderID);

        /// <summary>
        /// Lấy danh sách mặt hàng trong đơn hàng
        /// </summary>
        /// <param name="orderID">Mã đơn hàng</param>
        /// <returns>Danh sách chi tiết đơn hàng</returns>
        Task<List<OrderDetailViewInfo>> ListDetailsAsync(int orderID);

        /// <summary>
        /// Lấy thông tin chi tiết của một mặt hàng trong đơn hàng
        /// </summary>
        /// <param name="orderID">Mã đơn hàng</param>
        /// <param name="productID">Mã mặt hàng</param>
        /// <returns>Thông tin chi tiết</returns>
        Task<OrderDetailViewInfo?> GetDetailAsync(int orderID, int productID);

        /// <summary>
        /// Bổ sung một mặt hàng vào đơn hàng
        /// </summary>
        /// <param name="data">Dữ liệu chi tiết đơn hàng</param>
        /// <returns>True nếu thành công</returns>
        Task<bool> AddDetailAsync(OrderDetail data);

        /// <summary>
        /// Cập nhật số lượng và giá bán của một mặt hàng trong đơn hàng
        /// </summary>
        /// <param name="data">Dữ liệu cần cập nhật</param>
        /// <returns>True nếu thành công</returns>
        Task<bool> UpdateDetailAsync(OrderDetail data);

        /// <summary>
        /// Xóa một mặt hàng khỏi đơn hàng
        /// </summary>
        /// <param name="orderID">Mã đơn hàng</param>
        /// <param name="productID">Mã mặt hàng</param>
        /// <returns>True nếu thành công</returns>
        Task<bool> DeleteDetailAsync(int orderID, int productID);
    }
}