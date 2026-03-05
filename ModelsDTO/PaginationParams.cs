using System;

namespace StudentManagement.ModelsDTO
{
    public class PaginationParams
    {
        private const int MaxPageSize = 100;
        private int _pageSize = 10;

        public int PageNumber
        {
            get => _pageNumber;
            set => _pageNumber = (value < 1) ? 1 : value;
        }
        private int _pageNumber = 1;

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = (value < 1) ? 1 : Math.Min(value, MaxPageSize);
        }

        // Filtering options
        public string? Search { get; set; }
        public int? BranchId { get; set; }
        public string? City { get; set; }
    }
}