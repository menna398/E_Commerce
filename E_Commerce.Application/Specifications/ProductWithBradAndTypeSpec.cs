using E_Commerce.Application.Common;
using E_Commerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Specifications
{
    internal class ProductWithBradAndTypeSpec : BaseSpecification<Product,int>
    {
        //get all
        public ProductWithBradAndTypeSpec(ProductQueryParam queryparam) 
            : base(P => (!queryparam.BrandId.HasValue || P.BrandId == queryparam.BrandId.Value) 
            && (!queryparam.TypeId.HasValue || P.TypeId == queryparam.TypeId.Value)
            &&(string.IsNullOrWhiteSpace(queryparam.SearchValue) || P.Name.ToLower().Contains(queryparam.SearchValue.ToLower()) ) )
        {
            AddInclude(P => P.ProductBrand);
            AddInclude(P => P.ProductType);

            switch (queryparam.Sort)
            {
                case productSortingOptions.NameAsc:
                    AddOrderBy(P => P.Name);
                    break;

                case productSortingOptions.NameDesc:
                    AddOrderByDesending(P => P.Name);
                    break;

                case productSortingOptions.PriceAsc:
                    AddOrderBy(P => P.Price);
                    break;

                case productSortingOptions.PriceDesc:
                    AddOrderByDesending(P => P.Price);
                    break;

                default:
                    AddOrderBy(P => P.Id);
                    break;
            }

            ApplyPagination(queryparam.PageIndex, queryparam.PageSize);

        }

        //get by id
        public ProductWithBradAndTypeSpec(int id) : base(P=> P.Id == id)
        {
            AddInclude(P=> P.ProductBrand);
            AddInclude(P=> P.ProductType);
        }
    }
}
