namespace SV22T1020446.Models.Common
{
    /// <summary>
    /// Lớp dùng để biểu diễn kết quả truy vấn/tìm kiếm dữ liệu dưới dạng phân trang
    /// </summary>
    /// <typeparam name="T">Kiểu của dữ liệu truy vấn được</typeparam>
    public class PagedResult<T> : PagedResultBase where T : class
    {
        /// <summary>
        /// Danh sách các dòng dữ liệu được hiển thị trên trang hiện tại
        /// </summary>
        public List<T> DataItems { get; set; } = new List<T>();

        /// <summary>
        /// Lấy danh sách các trang được hiển thị trên thanh phân trang
        /// </summary>
        /// <param name="n">Số lượng trang lân cận trang hiện tại cần được hiển thị</param>
        /// <returns></returns>
        public List<PageItem> GetDisplayPages(int n = 5)
        {
            var result = new List<PageItem>();

            if (PageCount == 0)
                return result;

            n = n > 0 ? n : 5;

            int currentPage = Page;
            if (currentPage < 1) 
                currentPage = 1;
            else if (currentPage > PageCount)
                currentPage = PageCount;

            int displayedPages = 2 * n + 1;
            int startPage = currentPage - n;
            int endPage = currentPage + n;

            if (startPage < 1)
            {
                endPage += (1 - startPage);
                startPage = 1;
            }

            if (endPage > PageCount)
            {
                startPage -= (endPage - PageCount);
                endPage = PageCount;
            }

            if (startPage < 1)
                startPage = 1;

            if (endPage - startPage + 1 > displayedPages)
                endPage = startPage + displayedPages - 1;

            if (startPage > 1)
            {
                result.Add(new PageItem(1, currentPage == 1));
                if (startPage > 2)
                    result.Add(new PageItem(0));
            }

            for (int i = startPage; i <= endPage; i++)
            {
                result.Add(new PageItem(i, i == currentPage));
            }

            if (endPage < PageCount)
            {
                if (endPage < PageCount - 1)
                    result.Add(new PageItem(0));
                result.Add(new PageItem(PageCount, currentPage == PageCount));
            }

            return result;
        }
    }
}
