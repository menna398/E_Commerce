using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Common
{
    public class ProductQueryParam
    {
        public int? BrandId { get; set; }
        public int? TypeId { get; set; }
        public string? SearchValue { get; set; }
        public productSortingOptions Sort { get; set; }
        public int PageIndex { get; set; } = 1;

        private const int MaxPageSize = 10;
        private const int DeafultPageSize = 5;
        private int pageSize = DeafultPageSize;
        public int PageSize
        {
            get => pageSize;
            set => pageSize = value>MaxPageSize ? MaxPageSize : (value < 1 ? DeafultPageSize : value);
        }
    }

    public enum productSortingOptions
    {
        None =0,
        NameAsc =1,
        NameDesc =2,
        PriceAsc =3,
        PriceDesc =4
    }
}
