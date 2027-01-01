using Microsoft.EntityFrameworkCore;
using TradeManager.Application.Specifications;
using TradeManager.Domain.Entities;

namespace TradeManager.Infrastructure.Persistence;

public static class SpecificationEvaluator
{
    public static IQueryable<T> GetQuery<T>(IQueryable<T> query, ISpecification<T> spec)
        where T : BaseEntity
    {
        query = query.Where(spec.Criteria);

        // Id is a tie breaker so pages do not overlap
        if (spec.OrderBy is not null)
            query = query.OrderBy(spec.OrderBy).ThenBy(x => x.Id);
        else if (spec.OrderByDescending is not null)
            query = query.OrderByDescending(spec.OrderByDescending).ThenByDescending(x => x.Id);
        else
            query = query.OrderBy(x => x.Id);

        if (spec.IsPaginationEnabled)
            query = query.Skip(spec.Skip).Take(spec.Take);

        return spec.Includes.Aggregate(query, (current, include) => current.Include(include));
    }
}
