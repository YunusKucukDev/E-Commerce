namespace Entities.RequestParameters
{
    public class ProductRequestParameters : RequestParameters
    {
        public int? CategoryId { get; set; }

        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        public bool IsValidPrice => MaxPrice > MinPrice;

        private int _pageNumber;
        private int _pageSize;

        private const int maxPageSize = 50;

        public int PageNumber
        {
            get => _pageNumber == 0 ? 1 : _pageNumber;
            set => _pageNumber = value;
        }

        public int PageSize
        {
            get => _pageSize == 0 ? 6 : _pageSize;
            set => _pageSize = (value > maxPageSize) ? maxPageSize : value;
        }

        public ProductRequestParameters()
        {
        }
    }
}
