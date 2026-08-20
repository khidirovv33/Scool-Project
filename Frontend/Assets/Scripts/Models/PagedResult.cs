using System;
using System.Collections.Generic;

namespace ThreeDEducation.Models
{
    [Serializable]
    public class PagedResult<T>
    {
        public List<T> Items;
        public int Page;
        public int PageSize;
        public int TotalCount;
        public int TotalPages;
    }
}
