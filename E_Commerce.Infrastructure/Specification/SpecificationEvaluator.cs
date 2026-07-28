using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Specification
{
    internal static class SpecificationEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity,TKey>(IQueryable<TEntity> inputQuery , ISpecification<TEntity,TKey> specs) where TEntity : BaseEntity<TKey>
        {
            var query = inputQuery;

            if(specs.Criteria is not null)
            {
                query = inputQuery.Where(specs.Criteria);
            }

            if (specs.IncludeExpression.Any())
            {
                //foreach(var expression in specs.IncludeExpression)
                //{
                //    query = query.Include(expression);
                //}

                query = specs.IncludeExpression.Aggregate(query, (current, nextExp) => current.Include(nextExp));

            }

            if(specs.OrderBy is not null)
            {
                query = query.OrderBy(specs.OrderBy);
            }
            else if (specs.OrderByDescending is not null)
            {
                query = query.OrderByDescending(specs.OrderByDescending);
            }

            if (specs.IsPaginated)
            {
                query = query.Skip(specs.Skip).Take(specs.Take);
            }

            return query;

        }
    }
}
