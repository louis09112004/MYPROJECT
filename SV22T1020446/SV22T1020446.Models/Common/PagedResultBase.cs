namespace SV22T1020446.Models.Common
{
    /// <summary>
    /// Lớp cơ sở cho phân trang
    /// </summary>
    public class PagedResultBase
    {
        /// <summary>
        /// Trang đang được hiển thị
        /// </summary>
        public int Page { get; set; }
        
        /// <summary>
        /// Số dòng được hiển thị trên mỗi trang
        /// </summary>
        public int PageSize { get; set; }
        
        /// <summary>
        /// Tổng số dòng dữ liệu được tìm thấy
        /// </summary>
        public int RowCount { get; set; }
        
        /// <summary>
        /// Tổng số trang
        /// </summary>
        public int PageCount
        {
            get
            {
                if (PageSize == 0)
                    return 1;
                return (int)Math.Ceiling((decimal)RowCount / PageSize);
            }
        }
        
        /// <summary>
        /// Có trang trước không?
        /// </summary>
        public bool HasPreviousPage => Page > 1;
        
        /// <summary>
        /// Có trang sau không?
        /// </summary>
        public bool HasNextPage => Page < PageCount;
    }
}
