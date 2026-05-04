using SV22T1020446.Models.Common;

namespace SV22T1020446.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu cơ bản trên một
    /// kiểu dữ liệu T bất kỳ (T là một Entity/DomainModel).
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IGenericRepository<T> where T : class
    {
        /// <summary>
        /// Truy vấn, tìm kiếm dữ liệu và trả về kết quả dưới dạng phân trang
        /// </summary>
        /// <param name="input">Đầu vào tìm kiếm và phân trang</param>
        /// <returns>Kết quả dữ liệu phân trang</returns>
        Task<PagedResult<T>> ListAsync(PaginationSearchInput input);

        /// <summary>
        /// Lấy dữ liệu của một bản ghi theo mã id (trả về null nếu không tồn tại)
        /// </summary>
        /// <param name="id">Mã của dữ liệu cần lấy</param>
        /// <returns>Đối tượng T hoặc null</returns>
        Task<T?> GetAsync(int id);

        /// <summary>
        /// Bổ sung một bản ghi vào bảng trong CSDL
        /// </summary>
        /// <param name="data">Dữ liệu cần bổ sung</param>
        /// <returns>Mã của dòng dữ liệu được thêm (thường là IDENTITY)</returns>
        Task<int> AddAsync(T data);

        /// <summary>
        /// Cập nhật một bản ghi trong bảng của CSDL
        /// </summary>
        /// <param name="data">Dữ liệu cần cập nhật</param>
        /// <returns>True nếu thành công, ngược lại False</returns>
        Task<bool> UpdateAsync(T data);

        /// <summary>
        /// Xóa bản ghi có mã là id
        /// </summary>
        /// <param name="id">Mã của bản ghi cần xóa</param>
        /// <returns>True nếu xóa thành công, ngược lại False</returns>
        Task<bool> DeleteAsync(int id);

        /// <summary>
        /// Kiểm tra xem bản ghi có mã id có dữ liệu liên quan hay không
        /// </summary>
        /// <param name="id">Mã cần kiểm tra</param>
        /// <returns>True nếu đang được sử dụng, ngược lại False</returns>
        Task<bool> IsUsedAsync(int id);
    }
}