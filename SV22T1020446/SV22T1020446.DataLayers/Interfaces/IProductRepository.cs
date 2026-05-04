using SV22T1020446.Models.Catalog;
using SV22T1020446.Models.Common;

namespace SV22T1020446.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu cho mặt hàng
    /// </summary>
    public interface IProductRepository
    {
        /// <summary>
        /// Tìm kiếm và lấy danh sách mặt hàng dưới dạng phân trang
        /// </summary>
        /// <param name="input">Thông tin tìm kiếm và phân trang</param>
        /// <returns>Danh sách mặt hàng</returns>
        Task<PagedResult<Product>> ListAsync(ProductSearchInput input);

        /// <summary>
        /// Lấy thông tin một mặt hàng
        /// </summary>
        /// <param name="productID">Mã mặt hàng</param>
        /// <returns>Thông tin mặt hàng</returns>
        Task<Product?> GetAsync(int productID);

        /// <summary>
        /// Bổ sung mặt hàng
        /// </summary>
        /// <param name="data">Dữ liệu mặt hàng</param>
        /// <returns>Mã mặt hàng được bổ sung</returns>
        Task<int> AddAsync(Product data);

        /// <summary>
        /// Cập nhật mặt hàng
        /// </summary>
        /// <param name="data">Dữ liệu cần cập nhật</param>
        /// <returns>True nếu thành công, ngược lại False</returns>
        Task<bool> UpdateAsync(Product data);

        /// <summary>
        /// Xóa mặt hàng
        /// </summary>
        /// <param name="productID">Mã mặt hàng</param>
        /// <returns>True nếu thành công</returns>
        Task<bool> DeleteAsync(int productID);

        /// <summary>
        /// Kiểm tra mặt hàng có dữ liệu liên quan hay không
        /// </summary>
        /// <param name="productID">Mã mặt hàng</param>
        /// <returns>True nếu đang được sử dụng</returns>
        Task<bool> IsUsedAsync(int productID);

        // ===== ProductAttribute =====

        /// <summary>
        /// Lấy danh sách thuộc tính của một mặt hàng
        /// </summary>
        /// <param name="productID">Mã mặt hàng</param>
        /// <returns>Danh sách thuộc tính</returns>
        Task<List<ProductAttribute>> ListAttributesAsync(int productID);

        /// <summary>
        /// Lấy thông tin của một thuộc tính
        /// </summary>
        /// <param name="attributeID">Mã thuộc tính</param>
        /// <returns>Thông tin thuộc tính</returns>
        Task<ProductAttribute?> GetAttributeAsync(long attributeID);

        /// <summary>
        /// Bổ sung thuộc tính
        /// </summary>
        /// <param name="data">Dữ liệu thuộc tính</param>
        /// <returns>Mã thuộc tính</returns>
        Task<long> AddAttributeAsync(ProductAttribute data);

        /// <summary>
        /// Cập nhật thuộc tính
        /// </summary>
        /// <param name="data">Dữ liệu cần cập nhật</param>
        /// <returns>True nếu thành công</returns>
        Task<bool> UpdateAttributeAsync(ProductAttribute data);

        /// <summary>
        /// Xóa thuộc tính
        /// </summary>
        /// <param name="attributeID">Mã thuộc tính</param>
        /// <returns>True nếu thành công</returns>
        Task<bool> DeleteAttributeAsync(long attributeID);

        // ===== ProductPhoto =====

        /// <summary>
        /// Lấy danh sách ảnh của một mặt hàng
        /// </summary>
        /// <param name="productID">Mã mặt hàng</param>
        /// <returns>Danh sách ảnh</returns>
        Task<List<ProductPhoto>> ListPhotosAsync(int productID);

        /// <summary>
        /// Lấy thông tin một ảnh của mặt hàng
        /// </summary>
        /// <param name="photoID">Mã ảnh</param>
        /// <returns>Thông tin ảnh</returns>
        Task<ProductPhoto?> GetPhotoAsync(long photoID);

        /// <summary>
        /// Bổ sung ảnh
        /// </summary>
        /// <param name="data">Dữ liệu ảnh</param>
        /// <returns>Mã ảnh</returns>
        Task<long> AddPhotoAsync(ProductPhoto data);

        /// <summary>
        /// Cập nhật ảnh
        /// </summary>
        /// <param name="data">Dữ liệu cần cập nhật</param>
        /// <returns>True nếu thành công</returns>
        Task<bool> UpdatePhotoAsync(ProductPhoto data);

        /// <summary>
        /// Xóa ảnh
        /// </summary>
        /// <param name="photoID">Mã ảnh</param>
        /// <returns>True nếu thành công</returns>
        Task<bool> DeletePhotoAsync(long photoID);
    }
}