using System.Linq.Expressions;
using TradeManager.Application.Models.Common;
using TradeManager.Domain.Entities;

namespace TradeManager.Application.Specifications;

public interface ISpecification<T> where T : BaseEntity
{
    Expression<Func<T, bool>> Criteria { get; }
    List<Expression<Func<T, object>>> Includes { get; }
    Expression<Func<T, object>>? OrderBy { get; }
    Expression<Func<T, object>>? OrderByDescending { get; }
    bool IsPaginationEnabled { get; }
    int Skip { get; }
    int Take { get; }
}

public abstract class BaseSpecification<T> : ISpecification<T> where T : BaseEntity
{
    protected BaseSpecification(Expression<Func<T, bool>> criteria) => Criteria = criteria;

    public Expression<Func<T, bool>> Criteria { get; }
    public List<Expression<Func<T, object>>> Includes { get; } = new();
    public Expression<Func<T, object>>? OrderBy { get; private set; }
    public Expression<Func<T, object>>? OrderByDescending { get; private set; }
    public bool IsPaginationEnabled { get; private set; }
    public int Skip { get; private set; }
    public int Take { get; private set; }

    protected void AddInclude(Expression<Func<T, object>> include) => Includes.Add(include);

    protected void AddOrderBy(Expression<Func<T, object>> expression)
    {
        OrderBy = expression;
        OrderByDescending = null;
    }

    protected void AddOrderByDesc(Expression<Func<T, object>> expression)
    {
        OrderByDescending = expression;
        OrderBy = null;
    }

    protected void ApplyPagination(PagingParams paging)
    {
        IsPaginationEnabled = true;
        Skip = paging.PageSize * (paging.PageIndex - 1);
        Take = paging.PageSize;
    }
}
