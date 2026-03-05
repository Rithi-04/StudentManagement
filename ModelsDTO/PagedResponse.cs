using System;
using System.Collections.Generic;

namespace StudentManagement.ModelsDTO
{
    public class PagedResponse<T>
    {
        public IEnumerable<T> Items { get; init; } = Array.Empty<T>();
        public int TotalCount { get; init; }
        public int PageNumber { get; init; }
        public int PageSize { get; init; }
        public int TotalPages { get; init; }

        public PagedResponse(IEnumerable<T> items, int totalCount, int pageNumber, int pageSize)
        {
            Items = items ?? Array.Empty<T>();
            TotalCount = totalCount;
            PageNumber = pageNumber < 1 ? 1 : pageNumber;
            PageSize = pageSize < 1 ? 1 : pageSize;
            TotalPages = (int)Math.Ceiling(totalCount / (double)PageSize);
        }
    }
}